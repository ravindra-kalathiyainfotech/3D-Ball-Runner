using System;
using BallRunner.Audio;
using BallRunner.SaveSystem;
using UnityEngine;

namespace BallRunner.Core
{
    /// <summary>
    /// Single owner of run state, score, collectibles, combo multiplier, active power-ups,
    /// distance progress, checkpoints, and scene transitions.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public static int SelectedLevel { get; set; } = 1;
        public static int LastRunScore { get; private set; }
        public static int LastRunCoins { get; private set; }
        public static int LastRunGems { get; private set; }
        public static int LastRunDiamonds { get; private set; }
        public static int LastRunStars { get; private set; }
        public static bool LastRunWon { get; private set; }
        public static float LastRunTime { get; private set; }
        public static string LastFailReason { get; private set; } = "Oops! Try Again!";

        public GameState State { get; private set; } = GameState.MainMenu;
        public int CurrentLevel { get; private set; } = 1;
        public int Score { get; private set; }
        public int Coins { get; private set; }
        public int Gems { get; private set; }
        public int Diamonds { get; private set; }
        public int Rewards { get; private set; }
        public int Lives { get; private set; } = 3;
        public float LevelLength { get; private set; } = 180f;
        public float DistanceTraveled { get; private set; }
        public float ProgressNormalized => LevelLength > 0.01f ? Mathf.Clamp01(DistanceTraveled / LevelLength) : 0f;
        public float RunTimer { get; private set; }
        public Vector3 ActiveCheckpoint { get; private set; } = new Vector3(0f, 1.0f, 0f);
        public bool HasCheckpoint { get; private set; }

        // Combo System
        public int ComboCount { get; private set; }
        public int MaxRunCombo { get; private set; }
        public int ComboMultiplier => Mathf.Clamp(1 + ComboCount / 3, 1, 5);
        private float _comboTimer;

        // Power-Up System
        public float MagnetTimer { get; private set; }
        public float ShieldTimer { get; private set; }
        public float SpeedBoostTimer { get; private set; }
        public float DoubleCoinsTimer { get; private set; }
        public float SlowMotionTimer { get; private set; }
        public bool HasShield => ShieldTimer > 0f;
        public float ObstacleTimeScale => SlowMotionTimer > 0f ? 0.45f : 1f;

        public event Action<GameState> OnStateChanged;
        public event Action OnStatsChanged;
        public event Action<CollectibleType, int> OnCollectiblePicked;
        public event Action<PowerUpType> OnPowerUpActivated;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            CurrentLevel = Mathf.Clamp(SelectedLevel, 1, GameConstants.TotalLevels);
            ResetRunStats();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (State != GameState.Playing) return;

            float dt = Time.deltaTime;
            RunTimer += dt;

            if (_comboTimer > 0f)
            {
                _comboTimer -= dt;
                if (_comboTimer <= 0f && ComboCount > 0)
                {
                    ComboCount = 0;
                    OnStatsChanged?.Invoke();
                }
            }

            bool puChanged = false;
            if (MagnetTimer > 0f) { MagnetTimer = Mathf.Max(0f, MagnetTimer - dt); puChanged = true; }
            if (ShieldTimer > 0f) { ShieldTimer = Mathf.Max(0f, ShieldTimer - dt); puChanged = true; }
            if (SpeedBoostTimer > 0f) { SpeedBoostTimer = Mathf.Max(0f, SpeedBoostTimer - dt); puChanged = true; }
            if (DoubleCoinsTimer > 0f) { DoubleCoinsTimer = Mathf.Max(0f, DoubleCoinsTimer - dt); puChanged = true; }
            if (SlowMotionTimer > 0f) { SlowMotionTimer = Mathf.Max(0f, SlowMotionTimer - dt); puChanged = true; }
            if (puChanged) OnStatsChanged?.Invoke();
        }

        public void BeginGameplay(float levelLength, Vector3 startPos)
        {
            CurrentLevel = Mathf.Clamp(SelectedLevel, 1, GameConstants.TotalLevels);
            LevelLength = Mathf.Max(20f, levelLength);
            ActiveCheckpoint = startPos;
            HasCheckpoint = false;
            ResetRunStats();
            Time.timeScale = 1f;
            AudioManager.Instance?.SetDucked(false);
            SetState(GameState.Playing);
        }

        private void ResetRunStats()
        {
            Score = 0;
            Coins = 0;
            Gems = 0;
            Diamonds = 0;
            Rewards = 0;
            Lives = 3;
            DistanceTraveled = 0f;
            RunTimer = 0f;
            ComboCount = 0;
            MaxRunCombo = 0;
            _comboTimer = 0f;
            MagnetTimer = 0f;
            ShieldTimer = 0f;
            SpeedBoostTimer = 0f;
            DoubleCoinsTimer = 0f;
            SlowMotionTimer = 0f;
            OnStatsChanged?.Invoke();
        }

        public void UpdateDistance(float zPosition)
        {
            if (State != GameState.Playing) return;
            DistanceTraveled = Mathf.Max(DistanceTraveled, zPosition);
            OnStatsChanged?.Invoke();
        }

        public void AddCollectible(CollectibleType type)
        {
            if (State != GameState.Playing) return;
            int value = GameConstants.CoinScoreValue;

            switch (type)
            {
                case CollectibleType.Coin:
                    int coinMult = DoubleCoinsTimer > 0f ? 2 : 1;
                    Coins += coinMult;
                    ComboCount++;
                    if (ComboCount > MaxRunCombo) MaxRunCombo = ComboCount;
                    _comboTimer = 2.2f;
                    value = GameConstants.CoinScoreValue * coinMult * ComboMultiplier;
                    if (ComboCount >= 2) AudioManager.Instance?.PlayCombo(ComboCount);
                    else AudioManager.Instance?.PlayCoin();
                    break;
                case CollectibleType.Gem:
                    Gems++;
                    value = GameConstants.GemScoreValue;
                    AudioManager.Instance?.PlayGem();
                    break;
                case CollectibleType.Diamond:
                    Diamonds++;
                    value = GameConstants.DiamondScoreValue;
                    AudioManager.Instance?.PlayDiamond();
                    break;
                case CollectibleType.Crown:
                case CollectibleType.Star:
                    Rewards++;
                    value = GameConstants.RewardScoreValue;
                    AudioManager.Instance?.PlayDiamond();
                    break;
            }

            Score += value;
            OnCollectiblePicked?.Invoke(type, value);
            OnStatsChanged?.Invoke();
        }

        public void ActivatePowerUp(PowerUpType type)
        {
            if (State != GameState.Playing) return;
            switch (type)
            {
                case PowerUpType.Magnet: MagnetTimer = 9f; break;
                case PowerUpType.Shield: ShieldTimer = 12f; break;
                case PowerUpType.SpeedBoost: SpeedBoostTimer = 5f; break;
                case PowerUpType.DoubleCoins: DoubleCoinsTimer = 10f; break;
                case PowerUpType.SlowMotion: SlowMotionTimer = 6f; break;
                case PowerUpType.ExtraLife: Lives = Mathf.Min(5, Lives + 1); break;
            }
            Score += 35;
            SaveManager.IncrementPowerUps();
            AudioManager.Instance?.PlayPowerUp();
            OnPowerUpActivated?.Invoke(type);
            OnStatsChanged?.Invoke();
        }

        public bool TryConsumeShield()
        {
            if (ShieldTimer <= 0f) return false;
            ShieldTimer = 0f;
            AudioManager.Instance?.PlayShieldBreak();
            OnStatsChanged?.Invoke();
            return true;
        }

        public void AddBonusScore(int points)
        {
            if (State != GameState.Playing) return;
            Score += Mathf.Max(0, points);
            OnStatsChanged?.Invoke();
        }

        public void SetCheckpoint(Vector3 pos)
        {
            ActiveCheckpoint = pos + Vector3.up * 0.9f;
            HasCheckpoint = true;
            AudioManager.Instance?.PlayCheckpoint();
        }

        public bool TryRespawnAtCheckpoint(out Vector3 respawnPosition)
        {
            respawnPosition = ActiveCheckpoint;
            if (State != GameState.Playing) return false;

            if (HasCheckpoint && Lives > 1)
            {
                Lives--;
                ComboCount = 0;
                AudioManager.Instance?.PlayHit();
                OnStatsChanged?.Invoke();
                return true;
            }

            return false;
        }

        public void TogglePause()
        {
            if (State == GameState.Playing)
            {
                Time.timeScale = 0f;
                AudioManager.Instance?.SetDucked(true);
                SetState(GameState.Paused);
            }
            else if (State == GameState.Paused)
            {
                Time.timeScale = 1f;
                AudioManager.Instance?.SetDucked(false);
                SetState(GameState.Playing);
            }
        }

        public void TriggerGameOver(string reason = "You Fell Off!")
        {
            if (State != GameState.Playing && State != GameState.Paused) return;
            Time.timeScale = 1f;
            AudioManager.Instance?.SetDucked(false);
            AudioManager.Instance?.PlayGameOver();

            LastRunScore = Score;
            LastRunCoins = Coins;
            LastRunGems = Gems;
            LastRunDiamonds = Diamonds;
            LastRunStars = 0;
            LastRunWon = false;
            LastRunTime = RunTimer;
            LastFailReason = reason;

            SaveManager.RecordPartialCollectibles(Coins, Gems, Diamonds, MaxRunCombo);
            SetState(GameState.GameOver);
            SceneLoader.Load(GameConstants.SceneGameOver, 0.35f);
        }

        public void TriggerLevelComplete()
        {
            if (State != GameState.Playing) return;
            Time.timeScale = 1f;
            AudioManager.Instance?.SetDucked(false);
            AudioManager.Instance?.PlayVictory();

            int bonus = GameConstants.LevelCompleteBonusBase + CurrentLevel * 100;
            Score += bonus;

            int stars = 1;
            if (Coins >= 10 || Gems >= 2) stars = 2;
            if (Coins >= 15 && (Gems >= 3 || Diamonds >= 1)) stars = 3;

            LastRunScore = Score;
            LastRunCoins = Coins;
            LastRunGems = Gems;
            LastRunDiamonds = Diamonds;
            LastRunStars = stars;
            LastRunWon = true;
            LastRunTime = RunTimer;

            bool noDamage = Lives >= 3;
            SaveManager.RecordLevelComplete(CurrentLevel, Score, Coins, Gems, Diamonds, stars, RunTimer, noDamage, MaxRunCombo);
            SetState(GameState.LevelComplete);
            SceneLoader.Load(GameConstants.SceneLevelComplete, 0.4f);
        }

        public void RestartLevel()
        {
            SelectedLevel = CurrentLevel;
            Time.timeScale = 1f;
            AudioManager.Instance?.SetDucked(false);
            SceneLoader.Load(GameConstants.SceneGameplay, 0.25f);
        }

        public void GoToNextLevel()
        {
            SelectedLevel = CurrentLevel < GameConstants.TotalLevels ? CurrentLevel + 1 : 1;
            Time.timeScale = 1f;
            SceneLoader.Load(GameConstants.SceneGameplay, 0.25f);
        }

        public void GoToMainMenu()
        {
            Time.timeScale = 1f;
            AudioManager.Instance?.SetDucked(false);
            SceneLoader.Load(GameConstants.SceneMainMenu, 0.25f);
        }

        public void GoToLevelSelection()
        {
            Time.timeScale = 1f;
            AudioManager.Instance?.SetDucked(false);
            SceneLoader.Load(GameConstants.SceneLevelSelection, 0.25f);
        }

        private void SetState(GameState newState)
        {
            State = newState;
            OnStateChanged?.Invoke(newState);
        }
    }
}
