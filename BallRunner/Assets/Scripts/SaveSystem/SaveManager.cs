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
                try
                {
                    _cached = JsonUtility.FromJson<SaveData>(json);
                }
                catch
                {
                    _cached = new SaveData();
                }
            }

            if (_cached == null)
                _cached = new SaveData();

            EnsureArraySizes();
            _cached.unlockedLevel = Mathf.Clamp(_cached.unlockedLevel, 1, GameConstants.TotalLevels);
            _cached.selectedSkinIndex = Mathf.Clamp(_cached.selectedSkinIndex, 0, Palette.BallSkins.Length - 1);
            _cached.selectedAnimIndex = Mathf.Clamp(_cached.selectedAnimIndex, 0, Palette.BallAnims.Length - 1);
            _cached.unlockedSkinsMask |= 1;
            _cached.unlockedAnimsMask |= 1;
            _cached.musicVolume = Mathf.Clamp01(_cached.musicVolume);
            _cached.sfxVolume = Mathf.Clamp01(_cached.sfxVolume);
        }

        public static bool IsSkinUnlocked(int index)
        {
            if (index == 0) return true;
            return (Data.unlockedSkinsMask & (1 << index)) != 0;
        }

        public static bool IsAnimUnlocked(int index)
        {
            if (index == 0) return true;
            return (Data.unlockedAnimsMask & (1 << index)) != 0;
        }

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

        public static void RecordLevelComplete(int levelIndex, int score, int coins, int gems, int diamonds, int stars)
        {
            var data = Data;
            EnsureArraySizes();
            int idx = Mathf.Clamp(levelIndex - 1, 0, GameConstants.TotalLevels - 1);
            if (score > data.bestScores[idx]) data.bestScores[idx] = score;
            if (stars > data.bestStars[idx]) data.bestStars[idx] = stars;
            data.totalCoins += Mathf.Max(0, coins);
            data.totalGems += Mathf.Max(0, gems);
            data.totalDiamonds += Mathf.Max(0, diamonds);
            if (levelIndex >= data.unlockedLevel && levelIndex < GameConstants.TotalLevels)
                data.unlockedLevel = levelIndex + 1;
            Save();
        }

        public static void RecordPartialCollectibles(int coins, int gems, int diamonds)
        {
            var data = Data;
            data.totalCoins += Mathf.Max(0, coins);
            data.totalGems += Mathf.Max(0, gems);
            data.totalDiamonds += Mathf.Max(0, diamonds);
            Save();
        }

        public static void SetSkin(int index)
        {
            Data.selectedSkinIndex = Mathf.Clamp(index, 0, Palette.BallSkins.Length - 1);
            Save();
        }

        public static void SetControlMode(ControlMode mode)
        {
            Data.controlMode = (int)mode;
            Save();
        }

        public static void SetVolumes(float music, float sfx)
        {
            Data.musicVolume = Mathf.Clamp01(music);
            Data.sfxVolume = Mathf.Clamp01(sfx);
            Save();
        }

        public static void SetGraphicsQuality(int level)
        {
            Data.graphicsQuality = Mathf.Clamp(level, 0, 3);
            BallRunner.Gameplay.GraphicsQualityManager.ApplyPreset(Data.graphicsQuality);
            Save();
        }

        public static void SetFullscreen(bool fullscreen)
        {
            Data.fullscreen = fullscreen;
            Screen.fullScreen = fullscreen;
            Save();
        }

        public static bool IsLevelUnlocked(int levelNumber)
        {
            return levelNumber <= Data.unlockedLevel;
        }

        public static int GetBestScore(int levelNumber)
        {
            EnsureArraySizes();
            int idx = Mathf.Clamp(levelNumber - 1, 0, GameConstants.TotalLevels - 1);
            return Data.bestScores[idx];
        }

        public static int GetBestStars(int levelNumber)
        {
            EnsureArraySizes();
            int idx = Mathf.Clamp(levelNumber - 1, 0, GameConstants.TotalLevels - 1);
            return Data.bestStars[idx];
        }

        private static void EnsureArraySizes()
        {
            if (_cached.bestScores == null || _cached.bestScores.Length != GameConstants.TotalLevels)
            {
                var next = new int[GameConstants.TotalLevels];
                if (_cached.bestScores != null)
                    Array.Copy(_cached.bestScores, next, Mathf.Min(_cached.bestScores.Length, next.Length));
                _cached.bestScores = next;
            }
            if (_cached.bestStars == null || _cached.bestStars.Length != GameConstants.TotalLevels)
            {
                var next = new int[GameConstants.TotalLevels];
                if (_cached.bestStars != null)
                    Array.Copy(_cached.bestStars, next, Mathf.Min(_cached.bestStars.Length, next.Length));
                _cached.bestStars = next;
            }
        }
    }
}
