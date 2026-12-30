using System;
using BallRunner.Core;

namespace BallRunner.SaveSystem
{
    [Serializable]
    public class SaveData
    {
        public int unlockedLevel = 1;
        public int selectedSkinIndex = 0;
        public int selectedAnimIndex = 0;
        public int unlockedSkinsMask = 1; // Bit 0 (Aero) unlocked by default
        public int unlockedAnimsMask = 1; // Bit 0 (Classic) unlocked by default
        public int totalCoins = 0;
        public int totalGems = 0;
        public int totalDiamonds = 0;
        public int[] bestScores = new int[GameConstants.TotalLevels];
        public int[] bestStars = new int[GameConstants.TotalLevels];
        public int controlMode = (int)ControlMode.Buttons;
        public float musicVolume = 0.65f;
        public float sfxVolume = 0.85f;
        public int graphicsQuality = 2;
        public bool fullscreen = true;
    }
}
