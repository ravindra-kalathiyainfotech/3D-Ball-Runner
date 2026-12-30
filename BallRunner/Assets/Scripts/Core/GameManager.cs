using System;
using BallRunner.Audio;
using BallRunner.SaveSystem;
using UnityEngine;

namespace BallRunner.Core
{
    /// <summary>
    /// Single owner of run state, score, collectibles, distance progress,
    /// active level selection, checkpoints, and transitions between scenes.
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

        public event Action<GameState> OnStateChanged;
        public event Action OnStatsChanged;
        public event Action<CollectibleType, int> OnCollectiblePicked;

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
            if (State == GameState.Playing)
                RunTimer += Time.deltaTime;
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
                    Coins++;
                    value = GameConstants.CoinScoreValue;
                    AudioManager.Instance?.PlayCoin();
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

            SaveManager.RecordPartialCollectibles(Coins, Gems, Diamonds);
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

            SaveManager.RecordLevelComplete(CurrentLevel, Score, Coins, Gems, Diamonds, stars);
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
            if (CurrentLevel < GameConstants.TotalLevels)
                SelectedLevel = CurrentLevel + 1;
            else
                SelectedLevel = 1;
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
