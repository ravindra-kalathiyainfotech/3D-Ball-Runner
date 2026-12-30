using BallRunner.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BallRunner.UI
{
    public class GameOverUI : MonoBehaviour
    {
        public Text reasonText;
        public Text scoreText;
        public Text coinsText;
        public Text gemsText;
        public Button retryButton;
        public Button menuButton;

        private void Start()
        {
            if (reasonText != null) reasonText.text = GameManager.LastFailReason;
            if (scoreText != null) scoreText.text = GameManager.LastRunScore.ToString();
            if (coinsText != null) coinsText.text = GameManager.LastRunCoins.ToString();
            if (gemsText != null) gemsText.text = (GameManager.LastRunGems + GameManager.LastRunDiamonds).ToString();

            retryButton?.onClick.AddListener(() => SceneLoader.Load(GameConstants.SceneGameplay));
            menuButton?.onClick.AddListener(() => SceneLoader.Load(GameConstants.SceneMainMenu));
        }
    }
}
