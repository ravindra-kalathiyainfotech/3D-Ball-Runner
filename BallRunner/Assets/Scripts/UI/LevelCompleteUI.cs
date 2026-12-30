using BallRunner.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BallRunner.UI
{
    public class LevelCompleteUI : MonoBehaviour
    {
        public Text titleText;
        public Text starsText;
        public Text scoreText;
        public Text rewardsText;
        public Button nextLevelButton;
        public Button menuButton;
        public RectTransform bannerTransform;

        private void Start()
        {
            int lvl = GameManager.SelectedLevel;
            if (titleText != null) titleText.text = $"LEVEL {lvl} COMPLETE!";
            if (starsText != null)
            {
                int s = Mathf.Clamp(GameManager.LastRunStars, 1, 3);
                starsText.text = new string('★', s) + new string('☆', 3 - s);
            }
            if (scoreText != null) scoreText.text = GameManager.LastRunScore.ToString();
            if (rewardsText != null) rewardsText.text = $"{GameManager.LastRunCoins} Coins  •  {GameManager.LastRunGems + GameManager.LastRunDiamonds} Gems";

            nextLevelButton?.onClick.AddListener(() =>
            {
                GameManager.SelectedLevel = lvl < GameConstants.TotalLevels ? lvl + 1 : 1;
                SceneLoader.Load(GameConstants.SceneGameplay);
            });
            menuButton?.onClick.AddListener(() => SceneLoader.Load(GameConstants.SceneMainMenu));

            if (bannerTransform != null)
            {
                bannerTransform.localScale = Vector3.zero;
                StartCoroutine(Ease.Tween(0.45f, t =>
                {
                    bannerTransform.localScale = Vector3.one * t;
                }, Ease.OutBack, true));
            }
        }
    }
}
