using UnityEngine;

namespace BallRunner.Core
{
    /// <summary>
    /// Single source of truth for the upgraded AAA stylized low-poly Ball Runner art bible palette.
    /// Supports 6 armored glowing ball skins and 5 distinct themed world palettes.
    /// </summary>
    public static class Palette
    {
        // Sky & Atmosphere
        public static readonly Color SkyTop = Hex("#2B8CFF");
        public static readonly Color SkyHorizon = Hex("#D6F3FF");
        public static readonly Color SkyGround = Hex("#4BA3B5");
        public static readonly Color FogTint = Hex("#BDE9FF");
        public static readonly Color SunWarm = Hex("#FFF2D1");
        public static readonly Color AmbientSky = Hex("#A4D8FF");
        public static readonly Color AmbientEquator = Hex("#E8F2FF");
        public static readonly Color AmbientGround = Hex("#7A6252");
        public static readonly Color WaterTurquoise = Hex("#15B8E0");
        public static readonly Color WaterDeep = Hex("#0B78A8");

        // Modular Track & Platforms
        public static readonly Color TrackBlue = Hex("#1E6BFF");
        public static readonly Color TrackWhite = Hex("#F5F9FF");
        public static readonly Color TrackSideTrim = Hex("#0E3B9E");
        public static readonly Color TrackNarrowAccent = Hex("#FF7A18");
        public static readonly Color CobbleWarm = Hex("#D6C7A8");
        public static readonly Color WoodRail = Hex("#C67332");
        public static readonly Color WoodDark = Hex("#804318");
        public static readonly Color StoneTrim = Hex("#8492A6");
        public static readonly Color BrassGear = Hex("#E5A93A");
        public static readonly Color SteelDark = Hex("#3A475A");
        public static readonly Color SteelBright = Hex("#B8C6D8");

        public static readonly Color PlatformMoving = Hex("#1BC8DC");
        public static readonly Color PlatformMovingTrim = Hex("#FFD426");
        public static readonly Color JumpPadBase = Hex("#FF6B1A");
        public static readonly Color JumpPadGlow = Hex("#39FF74");
        public static readonly Color CheckpointIdle = Hex("#35A8FF");
        public static readonly Color CheckpointActive = Hex("#39FF74");

        // Environment
        public static readonly Color GrassTop = Hex("#63D941");
        public static readonly Color GrassBright = Hex("#7BE848");
        public static readonly Color GrassDark = Hex("#34A83A");
        public static readonly Color CliffRock = Hex("#C98E62");
        public static readonly Color CliffShadow = Hex("#8A5838");
        public static readonly Color WoodBridge = Hex("#B5652E");
        public static readonly Color CloudWhite = Hex("#F7FBFF");
        public static readonly Color CloudPink = Hex("#FFE9F5");
        public static readonly Color RockGrey = Hex("#8C9AA8");
        public static readonly Color MountainSnow = Hex("#F0F7FF");
        public static readonly Color FlowerYellow = Hex("#FFD93D");
        public static readonly Color FlowerPink = Hex("#FF6B9D");
        public static readonly Color FlowerPurple = Hex("#9D6BFF");
        public static readonly Color GazeboCream = Hex("#F2E5CF");
        public static readonly Color GazeboRoof = Hex("#E05A47");

        // Collectibles
        public static readonly Color CoinGold = Hex("#FFD426");
        public static readonly Color CoinEdge = Hex("#E68A00");
        public static readonly Color GemCyan = Hex("#1CEBFF");
        public static readonly Color DiamondIce = Hex("#DCF9FF");
        public static readonly Color RewardAmber = Hex("#FF9F1C");
        public static readonly Color HeartPink = Hex("#FF4D79");
        public static readonly Color PortalEmerald = Hex("#2EFF7B");

        // Obstacles
        public static readonly Color ObstacleRed = Hex("#FF334B");
        public static readonly Color ObstacleWhite = Hex("#FAFBFD");
        public static readonly Color ObstaclePurple = Hex("#7935F0");
        public static readonly Color ObstacleStarYellow = Hex("#FFE033");
        public static readonly Color ObstacleYellow = Hex("#FFD026");
        public static readonly Color ObstacleBlue = Hex("#2563EB");
        public static readonly Color ObstacleGreen = Hex("#22C55E");
        public static readonly Color MetalDark = Hex("#2C3748");

        public struct BallSkinDef
        {
            public string Name;
            public Color Primary;
            public Color Secondary;
            public Color Emission;
            public float Metallic;
            public float Smoothness;
            public int CostCoins;
            public int CostGems;
        }

        // 10 Distinct Ball Skins (Coin & Gem unlockable)
        public static readonly BallSkinDef[] BallSkins =
        {
            new BallSkinDef { Name = "Classic",   Primary = Hex("#C6D4E6"), Secondary = Hex("#24344D"), Emission = Hex("#14E5FF"), Metallic = 0.78f, Smoothness = 0.84f, CostCoins = 0,   CostGems = 0 },
            new BallSkinDef { Name = "Crystal",   Primary = Hex("#9AF2FF"), Secondary = Hex("#2A6F9E"), Emission = Hex("#1CEBFF"), Metallic = 0.25f, Smoothness = 0.96f, CostCoins = 40,  CostGems = 0 },
            new BallSkinDef { Name = "Metallic",  Primary = Hex("#DCE3EC"), Secondary = Hex("#4B5563"), Emission = Hex("#93C5FD"), Metallic = 0.95f, Smoothness = 0.90f, CostCoins = 75,  CostGems = 0 },
            new BallSkinDef { Name = "Energy",    Primary = Hex("#1D4ED8"), Secondary = Hex("#0F172A"), Emission = Hex("#38F4FF"), Metallic = 0.55f, Smoothness = 0.86f, CostCoins = 110, CostGems = 0 },
            new BallSkinDef { Name = "Fire",      Primary = Hex("#FF3B30"), Secondary = Hex("#52140E"), Emission = Hex("#FF9F1C"), Metallic = 0.48f, Smoothness = 0.80f, CostCoins = 150, CostGems = 0 },
            new BallSkinDef { Name = "Ice",       Primary = Hex("#E0FAFF"), Secondary = Hex("#3B82F6"), Emission = Hex("#7DF9FF"), Metallic = 0.35f, Smoothness = 0.94f, CostCoins = 190, CostGems = 0 },
            new BallSkinDef { Name = "Nature",    Primary = Hex("#2ED573"), Secondary = Hex("#1B4332"), Emission = Hex("#7BED9F"), Metallic = 0.20f, Smoothness = 0.72f, CostCoins = 0,   CostGems = 3 },
            new BallSkinDef { Name = "Galaxy",    Primary = Hex("#6D28D9"), Secondary = Hex("#1E1B4B"), Emission = Hex("#F472B6"), Metallic = 0.60f, Smoothness = 0.88f, CostCoins = 0,   CostGems = 5 },
            new BallSkinDef { Name = "Robotic",   Primary = Hex("#475569"), Secondary = Hex("#F59E0B"), Emission = Hex("#39FF74"), Metallic = 0.88f, Smoothness = 0.82f, CostCoins = 0,   CostGems = 7 },
            new BallSkinDef { Name = "Legendary", Primary = Hex("#FFD426"), Secondary = Hex("#7C2D12"), Emission = Hex("#FFF3A1"), Metallic = 0.86f, Smoothness = 0.92f, CostCoins = 0,   CostGems = 10 },
        };

        public struct BallAnimDef
        {
            public string Name;
            public int CostCoins;
        }

        public static readonly BallAnimDef[] BallAnims =
        {
            new BallAnimDef { Name = "Classic", CostCoins = 0 },
            new BallAnimDef { Name = "Pulse",   CostCoins = 40 },
            new BallAnimDef { Name = "Orbit",   CostCoins = 90 },
            new BallAnimDef { Name = "Hyper",   CostCoins = 140 },
        };

        public struct LevelTheme
        {
            public string ThemeName;
            public Color SkyTop;
            public Color SkyHorizon;
            public Color FogColor;
            public Color SunColor;
            public float SunIntensity;
            public Color WaterColor;
            public Color TrackTint;
            public Color RailTint;
            public Color IslandTop;
            public Color IslandCliff;
            public Color TreeFoliage;
            public Color AccentGlow;
            public bool UseCobbleTrack;
        }

        public static readonly LevelTheme[] LevelThemes =
        {
            // Level 1: Candy Sky World
            new LevelTheme
            {
                ThemeName = "Candy Sky World",
                SkyTop = Hex("#3FB8FF"), SkyHorizon = Hex("#FFDFF0"), FogColor = Hex("#D8F4FF"),
                SunColor = Hex("#FFF4DC"), SunIntensity = 1.35f,
                WaterColor = Hex("#2AD4F0"), TrackTint = Hex("#FFF8FB"), RailTint = Hex("#FF6B9D"),
                IslandTop = Hex("#6CE868"), IslandCliff = Hex("#E2A478"), TreeFoliage = Hex("#FF85B3"),
                AccentGlow = Hex("#FFD426"), UseCobbleTrack = false
            },
            // Level 2: Tropical Adventure
            new LevelTheme
            {
                ThemeName = "Tropical Adventure",
                SkyTop = Hex("#129BFF"), SkyHorizon = Hex("#D2FAFF"), FogColor = Hex("#A9ECFA"),
                SunColor = Hex("#FFF0C4"), SunIntensity = 1.38f,
                WaterColor = Hex("#10BBD6"), TrackTint = Hex("#FFF3DE"), RailTint = Hex("#C87A35"),
                IslandTop = Hex("#45D150"), IslandCliff = Hex("#D4A16A"), TreeFoliage = Hex("#2EC44A"),
                AccentGlow = Hex("#1CEBFF"), UseCobbleTrack = true
            },
            // Level 3: Crystal Fantasy
            new LevelTheme
            {
                ThemeName = "Crystal Fantasy",
                SkyTop = Hex("#3F2EE0"), SkyHorizon = Hex("#D8A6FF"), FogColor = Hex("#BA92F8"),
                SunColor = Hex("#FFE6FF"), SunIntensity = 1.22f,
                WaterColor = Hex("#2B3CB8"), TrackTint = Hex("#DFD2FF"), RailTint = Hex("#8B4DFF"),
                IslandTop = Hex("#7A49E6"), IslandCliff = Hex("#3B2B5C"), TreeFoliage = Hex("#2CE6FF"),
                AccentGlow = Hex("#FF5EFF"), UseCobbleTrack = false
            },
            // Level 4: Cloud Kingdom
            new LevelTheme
            {
                ThemeName = "Cloud Kingdom",
                SkyTop = Hex("#5E9BFF"), SkyHorizon = Hex("#FFF0D6"), FogColor = Hex("#EFE8FF"),
                SunColor = Hex("#FFF7E4"), SunIntensity = 1.36f,
                WaterColor = Hex("#7EC6FF"), TrackTint = Hex("#FFFFFF"), RailTint = Hex("#E5B44B"),
                IslandTop = Hex("#F5F9FF"), IslandCliff = Hex("#C7D4EC"), TreeFoliage = Hex("#63D982"),
                AccentGlow = Hex("#FFE066"), UseCobbleTrack = true
            },
            // Level 5: Neon Future
            new LevelTheme
            {
                ThemeName = "Neon Future",
                SkyTop = Hex("#101D4D"), SkyHorizon = Hex("#38B6FF"), FogColor = Hex("#243C7A"),
                SunColor = Hex("#D8F5FF"), SunIntensity = 1.25f,
                WaterColor = Hex("#0B244D"), TrackTint = Hex("#263554"), RailTint = Hex("#14E5FF"),
                IslandTop = Hex("#1E2E54"), IslandCliff = Hex("#121A33"), TreeFoliage = Hex("#14E5FF"),
                AccentGlow = Hex("#39FF74"), UseCobbleTrack = false
            }
        };

        // UI & Shell
        public static readonly Color UiScrim = new Color(0.045f, 0.09f, 0.22f, 0.72f);
        public static readonly Color UiPanelDark = Hex("#0E1D42");
        public static readonly Color UiPanelMid = Hex("#19346E");
        public static readonly Color UiPanelLight = Hex("#2A50A4");
        public static readonly Color UiPanelCream = Hex("#F5F9FF");
        public static readonly Color UiTextLight = Hex("#F8FBFF");
        public static readonly Color UiTextMuted = Hex("#BFD4F8");
        public static readonly Color UiTextDark = Hex("#102042");
        public static readonly Color UiAccentGreen = Hex("#26D96B");
        public static readonly Color UiAccentGreenDark = Hex("#129B47");
        public static readonly Color UiAccentGold = Hex("#FFC928");
        public static readonly Color UiAccentGoldDark = Hex("#D48806");
        public static readonly Color UiAccentBlue = Hex("#2196FF");
        public static readonly Color UiAccentBlueDark = Hex("#0F62B5");
        public static readonly Color UiAccentRed = Hex("#FF4757");
        public static readonly Color UiAccentRedDark = Hex("#C22536");
        public static readonly Color UiAccentPurple = Hex("#8B5CF6");
        public static readonly Color UiAccentPurpleDark = Hex("#5B21B6");
        public static readonly Color AccentGlowLime = Hex("#39FF74");

        public static Color Hex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color c))
                return c;
            return Color.magenta;
        }
    }
}
