using BallRunner.Core;
using BallRunner.Levels;
using BallRunner.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace BallRunner.UI
{
    public class LevelSelectionUI : MonoBehaviour
    {
        public Button backButton;
        public Button[] levelButtons;
        public Text[] levelLabels;
        public Text[] starLabels;

        private void Start()
        {
            backButton?.onClick.AddListener(() => SceneLoader.Load(GameConstants.SceneMainMenu));

            for (int i = 0; i < GameConstants.TotalLevels; i++)
            {
                int levelNum = i + 1;
                bool unlocked = SaveManager.IsLevelUnlocked(levelNum);
                var def = LevelDefinitions.GetLevel(levelNum);

                if (levelButtons != null && i < levelButtons.Length && levelButtons[i] != null)
                {
                    levelButtons[i].interactable = unlocked;
                    levelButtons[i].onClick.AddListener(() =>
                    {
                        GameManager.SelectedLevel = levelNum;
                        SceneLoader.Load(GameConstants.SceneGameplay);
                    });
                }

                if (levelLabels != null && i < levelLabels.Length && levelLabels[i] != null)
                {
                    levelLabels[i].text = unlocked
                        ? $"LEVEL {levelNum}\n{def.levelName}"
                        : $"LEVEL {levelNum}\nLOCKED";
                }

                if (starLabels != null && i < starLabels.Length && starLabels[i] != null)
                {
                    int stars = SaveManager.GetBestStars(levelNum);
                    int best = SaveManager.GetBestScore(levelNum);
                    starLabels[i].text = unlocked ? $"★ {stars}/3  •  BEST {best}" : "COMPLETE PREV LEVEL";
                }
            }
        }
    }
}
