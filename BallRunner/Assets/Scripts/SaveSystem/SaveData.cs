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
        public int unlockedSkinsMask = 1; // Bit 0 (Classic) unlocked by default
        public int unlockedAnimsMask = 1; // Bit 0 (Classic) unlocked by default
        public bool doubleJumpUnlocked = false;

        public int totalCoins = 0;
        public int totalGems = 0;
        public int totalDiamonds = 0;
        public int totalJumps = 0;
        public int totalPowerUpsUsed = 0;
        public int highestCombo = 0;
        public int noDamageWins = 0;

        public int[] bestScores = new int[GameConstants.TotalLevels];
        public int[] bestStars = new int[GameConstants.TotalLevels];
        public float[] bestTimes = new float[GameConstants.TotalLevels];

        public int claimedMissionsMask = 0;
        public int claimedAchievementsMask = 0;
        public int dailyChallengeDay = -1;
        public int dailyChallengeProgress = 0;
        public bool dailyChallengeClaimed = false;

        public int controlMode = (int)ControlMode.Buttons;
        public float touchSensitivity = 1.0f;
        public bool vibrationEnabled = true;
        public float musicVolume = 0.65f;
        public float sfxVolume = 0.85f;
        public int graphicsQuality = 2;
        public bool fullscreen = true;
    }
}
