using System;
using System.Collections.Generic;
using BallRunner.Core;

namespace BallRunner.SaveSystem
{
    public struct MissionDef
    {
        public int Id;
        public string Title;
        public int Target;
        public int RewardCoins;
        public int RewardGems;
    }

    public struct AchievementDef
    {
        public int Id;
        public string Title;
        public string Description;
        public int Target;
        public int RewardGems;
    }

    public static class ProgressionManager
    {
        public static readonly MissionDef[] Missions =
        {
            new MissionDef { Id = 0, Title = "Collect 50 Total Coins",  Target = 50,  RewardCoins = 30, RewardGems = 1 },
            new MissionDef { Id = 1, Title = "Collect 5 Total Gems",    Target = 5,   RewardCoins = 45, RewardGems = 1 },
            new MissionDef { Id = 2, Title = "Use 3 Power-Ups",         Target = 3,   RewardCoins = 50, RewardGems = 1 },
            new MissionDef { Id = 3, Title = "Reach a 5x Coin Combo",   Target = 5,   RewardCoins = 40, RewardGems = 2 },
            new MissionDef { Id = 4, Title = "Win Without Losing Life", Target = 1,   RewardCoins = 60, RewardGems = 3 },
        };

        public static readonly AchievementDef[] Achievements =
        {
            new AchievementDef { Id = 0, Title = "First Victory",   Description = "Unlock Level 2",              Target = 2,   RewardGems = 2 },
            new AchievementDef { Id = 1, Title = "Coin Collector",  Description = "Collect 200 Total Coins",     Target = 200, RewardGems = 3 },
            new AchievementDef { Id = 2, Title = "Master Jumper",   Description = "Perform 50 Jumps",            Target = 50,  RewardGems = 2 },
            new AchievementDef { Id = 3, Title = "Perfect Runner",  Description = "Earn 3 Stars on any Level",   Target = 3,   RewardGems = 4 },
            new AchievementDef { Id = 4, Title = "No Damage Run",   Description = "Win with full lives",         Target = 1,   RewardGems = 3 },
            new AchievementDef { Id = 5, Title = "Gem Hunter",      Description = "Collect 15 Total Gems",       Target = 15,  RewardGems = 4 },
            new AchievementDef { Id = 6, Title = "Speed Master",    Description = "Finish a level under 35s",    Target = 1,   RewardGems = 5 },
        };

        public static int GetMissionProgress(int id)
        {
            var d = SaveManager.Data;
            return id switch
            {
                0 => d.totalCoins,
                1 => d.totalGems,
                2 => d.totalPowerUpsUsed,
                3 => d.highestCombo,
                4 => d.noDamageWins,
                _ => 0
            };
        }

        public static bool IsMissionClaimed(int id) => (SaveManager.Data.claimedMissionsMask & (1 << id)) != 0;

        public static bool TryClaimMission(int id)
        {
            if (id < 0 || id >= Missions.Length || IsMissionClaimed(id)) return false;
            var m = Missions[id];
            if (GetMissionProgress(id) < m.Target) return false;
            SaveManager.Data.claimedMissionsMask |= (1 << id);
            SaveManager.Data.totalCoins += m.RewardCoins;
            SaveManager.Data.totalGems += m.RewardGems;
            SaveManager.Save();
            return true;
        }

        public static int GetAchievementProgress(int id)
        {
            var d = SaveManager.Data;
            switch (id)
            {
                case 0: return d.unlockedLevel;
                case 1: return d.totalCoins;
                case 2: return d.totalJumps;
                case 3:
                    int maxStars = 0;
                    for (int i = 1; i <= GameConstants.TotalLevels; i++)
                        maxStars = Math.Max(maxStars, SaveManager.GetBestStars(i));
                    return maxStars;
                case 4: return d.noDamageWins;
                case 5: return d.totalGems;
                case 6:
                    for (int i = 1; i <= GameConstants.TotalLevels; i++)
                    {
                        float t = SaveManager.GetBestTime(i);
                        if (t > 0.1f && t <= 35f) return 1;
                    }
                    return 0;
                default: return 0;
            }
        }

        public static bool IsAchievementClaimed(int id) => (SaveManager.Data.claimedAchievementsMask & (1 << id)) != 0;

        public static bool TryClaimAchievement(int id)
        {
            if (id < 0 || id >= Achievements.Length || IsAchievementClaimed(id)) return false;
            var a = Achievements[id];
            if (GetAchievementProgress(id) < a.Target) return false;
            SaveManager.Data.claimedAchievementsMask |= (1 << id);
            SaveManager.Data.totalGems += a.RewardGems;
            SaveManager.Save();
            return true;
        }

        public static int DailyTarget => 40;

        public static bool TryClaimDailyChallenge()
        {
            SaveManager.RefreshDailyChallenge();
            var d = SaveManager.Data;
            if (d.dailyChallengeClaimed || d.dailyChallengeProgress < DailyTarget) return false;
            d.dailyChallengeClaimed = true;
            d.totalCoins += 60;
            d.totalGems += 2;
            SaveManager.Save();
            return true;
        }
    }
}
