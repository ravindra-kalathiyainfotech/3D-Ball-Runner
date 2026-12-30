using System;
using BallRunner.Core;
using UnityEngine;

namespace BallRunner.SaveSystem
{
    public static class SaveManager
    {
        private static SaveData _cached;

        public static SaveData Data
        {
            get
            {
                if (_cached == null) Load();
                return _cached;
            }
        }

        public static void Load()
        {
            string json = PlayerPrefs.GetString(GameConstants.SaveKey, string.Empty);
            if (!string.IsNullOrEmpty(json))
            {
                try { _cached = JsonUtility.FromJson<SaveData>(json); }
                catch { _cached = new SaveData(); }
            }

            if (_cached == null)
                _cached = new SaveData();

            EnsureArraySizes();
            _cached.unlockedLevel = Mathf.Clamp(_cached.unlockedLevel, 1, GameConstants.TotalLevels);
            _cached.selectedSkinIndex = Mathf.Clamp(_cached.selectedSkinIndex, 0, Palette.BallSkins.Length - 1);
            _cached.selectedAnimIndex = Mathf.Clamp(_cached.selectedAnimIndex, 0, Palette.BallAnims.Length - 1);
            _cached.unlockedSkinsMask |= 1;
            _cached.unlockedAnimsMask |= 1;
            _cached.touchSensitivity = Mathf.Clamp(_cached.touchSensitivity <= 0.1f ? 1f : _cached.touchSensitivity, 0.5f, 2.0f);
            _cached.musicVolume = Mathf.Clamp01(_cached.musicVolume);
            _cached.sfxVolume = Mathf.Clamp01(_cached.sfxVolume);
            RefreshDailyChallenge();
        }

        public static void Save()
        {
            EnsureArraySizes();
            string json = JsonUtility.ToJson(_cached);
            PlayerPrefs.SetString(GameConstants.SaveKey, json);
            PlayerPrefs.Save();
        }

        public static void ResetAll()
        {
            _cached = new SaveData();
            Save();
        }

        public static void RefreshDailyChallenge()
        {
            int today = DateTime.UtcNow.DayOfYear + DateTime.UtcNow.Year * 1000;
            if (_cached.dailyChallengeDay != today)
            {
                _cached.dailyChallengeDay = today;
                _cached.dailyChallengeProgress = 0;
                _cached.dailyChallengeClaimed = false;
                Save();
            }
        }

        public static bool IsSkinUnlocked(int index) => index == 0 || (Data.unlockedSkinsMask & (1 << index)) != 0;
        public static bool IsAnimUnlocked(int index) => index == 0 || (Data.unlockedAnimsMask & (1 << index)) != 0;

        public static bool TrySelectOrUnlockSkin(int index, out string message)
        {
            index = Mathf.Clamp(index, 0, Palette.BallSkins.Length - 1);
            var skin = Palette.BallSkins[index];
            if (IsSkinUnlocked(index))
            {
                Data.selectedSkinIndex = index;
                Save();
                message = $"Equipped: {skin.Name} Ball";
                return true;
            }
            if (skin.CostGems > 0)
            {
                if (Data.totalGems >= skin.CostGems)
                {
                    Data.totalGems -= skin.CostGems;
                    Data.unlockedSkinsMask |= (1 << index);
                    Data.selectedSkinIndex = index;
                    Save();
                    message = $"Unlocked {skin.Name} Ball!";
                    return true;
                }
                message = $"Need {skin.CostGems - Data.totalGems} more Gems!";
                return false;
            }
            if (Data.totalCoins >= skin.CostCoins)
            {
                Data.totalCoins -= skin.CostCoins;
                Data.unlockedSkinsMask |= (1 << index);
                Data.selectedSkinIndex = index;
                Save();
                message = $"Unlocked {skin.Name} Ball!";
                return true;
            }
            message = $"Need {skin.CostCoins - Data.totalCoins} more Coins!";
            return false;
        }

        public static bool TrySelectOrUnlockAnim(int index, out string message)
        {
            index = Mathf.Clamp(index, 0, Palette.BallAnims.Length - 1);
            var anim = Palette.BallAnims[index];
            if (IsAnimUnlocked(index))
            {
                Data.selectedAnimIndex = index;
                Save();
                message = $"Equipped: {anim.Name} Style";
                return true;
            }
            if (Data.totalCoins >= anim.CostCoins)
            {
                Data.totalCoins -= anim.CostCoins;
                Data.unlockedAnimsMask |= (1 << index);
                Data.selectedAnimIndex = index;
                Save();
                message = $"Unlocked {anim.Name} Style!";
                return true;
            }
            message = $"Need {anim.CostCoins - Data.totalCoins} more Coins!";
            return false;
        }

        public static bool TryUnlockDoubleJump(out string message)
        {
            if (Data.doubleJumpUnlocked)
            {
                message = "Double Jump Already Active!";
                return true;
            }
            if (Data.totalCoins >= GameConstants.DoubleJumpUnlockCostCoins)
            {
                Data.totalCoins -= GameConstants.DoubleJumpUnlockCostCoins;
                Data.doubleJumpUnlocked = true;
                Save();
                message = "Double Jump Unlocked!";
                return true;
            }
            message = $"Need {GameConstants.DoubleJumpUnlockCostCoins - Data.totalCoins} more Coins!";
            return false;
        }

        public static void RecordLevelComplete(int levelIndex, int score, int coins, int gems, int diamonds, int stars, float runTime, bool noDamage, int maxCombo)
        {
            var data = Data;
            EnsureArraySizes();
            int idx = Mathf.Clamp(levelIndex - 1, 0, GameConstants.TotalLevels - 1);
            if (score > data.bestScores[idx]) data.bestScores[idx] = score;
            if (stars > data.bestStars[idx]) data.bestStars[idx] = stars;
            if (data.bestTimes[idx] <= 0.01f || runTime < data.bestTimes[idx]) data.bestTimes[idx] = runTime;

            data.totalCoins += Mathf.Max(0, coins);
            data.totalGems += Mathf.Max(0, gems);
            data.totalDiamonds += Mathf.Max(0, diamonds);
            if (noDamage) data.noDamageWins++;
            if (maxCombo > data.highestCombo) data.highestCombo = maxCombo;
            data.dailyChallengeProgress += coins;

            if (levelIndex >= data.unlockedLevel && levelIndex < GameConstants.TotalLevels)
                data.unlockedLevel = levelIndex + 1;
            Save();
        }

        public static void RecordPartialCollectibles(int coins, int gems, int diamonds, int maxCombo)
        {
            var data = Data;
            data.totalCoins += Mathf.Max(0, coins);
            data.totalGems += Mathf.Max(0, gems);
            data.totalDiamonds += Mathf.Max(0, diamonds);
            if (maxCombo > data.highestCombo) data.highestCombo = maxCombo;
            data.dailyChallengeProgress += coins;
            Save();
        }

        public static void IncrementJumps() { Data.totalJumps++; }
        public static void IncrementPowerUps() { Data.totalPowerUpsUsed++; Save(); }
        public static void SetControlMode(ControlMode mode) { Data.controlMode = (int)mode; Save(); }
        public static void SetTouchSensitivity(float sens) { Data.touchSensitivity = Mathf.Clamp(sens, 0.5f, 2.0f); Save(); }
        public static void SetVibration(bool enabled) { Data.vibrationEnabled = enabled; Save(); }
        public static void SetVolumes(float music, float sfx) { Data.musicVolume = Mathf.Clamp01(music); Data.sfxVolume = Mathf.Clamp01(sfx); Save(); }
        public static void SetGraphicsQuality(int level) { Data.graphicsQuality = Mathf.Clamp(level, 0, 3); BallRunner.Gameplay.GraphicsQualityManager.ApplyPreset(Data.graphicsQuality); Save(); }
        public static void SetFullscreen(bool fullscreen) { Data.fullscreen = fullscreen; Screen.fullScreen = fullscreen; Save(); }
        public static bool IsLevelUnlocked(int levelNumber) => levelNumber <= Data.unlockedLevel;

        public static int GetBestScore(int levelNumber)
        {
            EnsureArraySizes();
            return Data.bestScores[Mathf.Clamp(levelNumber - 1, 0, GameConstants.TotalLevels - 1)];
        }

        public static int GetBestStars(int levelNumber)
        {
            EnsureArraySizes();
            return Data.bestStars[Mathf.Clamp(levelNumber - 1, 0, GameConstants.TotalLevels - 1)];
        }

        public static float GetBestTime(int levelNumber)
        {
            EnsureArraySizes();
            return Data.bestTimes[Mathf.Clamp(levelNumber - 1, 0, GameConstants.TotalLevels - 1)];
        }

        private static void EnsureArraySizes()
        {
            _cached.bestScores = ResizeInt(_cached.bestScores, GameConstants.TotalLevels);
            _cached.bestStars = ResizeInt(_cached.bestStars, GameConstants.TotalLevels);
            if (_cached.bestTimes == null || _cached.bestTimes.Length != GameConstants.TotalLevels)
            {
                var next = new float[GameConstants.TotalLevels];
                if (_cached.bestTimes != null) Array.Copy(_cached.bestTimes, next, Mathf.Min(_cached.bestTimes.Length, next.Length));
                _cached.bestTimes = next;
            }
        }

        private static int[] ResizeInt(int[] src, int len)
        {
            if (src != null && src.Length == len) return src;
            var next = new int[len];
            if (src != null) Array.Copy(src, next, Mathf.Min(src.Length, len));
            return next;
        }
    }
}
