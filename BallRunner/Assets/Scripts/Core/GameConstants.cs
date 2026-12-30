namespace BallRunner.Core
{
    public static class GameConstants
    {
        public const string SceneMainMenu = "MainMenu";
        public const string SceneLevelSelection = "LevelSelection";
        public const string SceneGameplay = "Gameplay";
        public const string SceneGameOver = "GameOver";
        public const string SceneLevelComplete = "LevelComplete";

        public const int TotalLevels = 5;
        public const int CoinScoreValue = 10;
        public const int GemScoreValue = 50;
        public const int DiamondScoreValue = 150;
        public const int RewardScoreValue = 250;
        public const int LevelCompleteBonusBase = 500;

        public const string SaveKey = "BallRunner_SaveData_v1";
        public const float BallRadius = 0.5f;
        public const float FallDeathY = -8.5f;
        public const int DoubleJumpUnlockCostCoins = 120;
    }

    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver,
        LevelComplete
    }

    public enum ControlMode
    {
        Buttons = 0,
        Swipe = 1
    }

    public enum CollectibleType
    {
        Coin = 0,
        Gem = 1,
        Diamond = 2,
        Crown = 3,
        Star = 4
    }

    public enum PowerUpType
    {
        Magnet = 0,
        Shield = 1,
        SpeedBoost = 2,
        DoubleCoins = 3,
        SlowMotion = 4,
        ExtraLife = 5
    }
}
