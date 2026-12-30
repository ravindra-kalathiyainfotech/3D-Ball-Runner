using BallRunner.Audio;
using BallRunner.Core;
using BallRunner.Player;
using BallRunner.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace BallRunner.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        public GameObject settingsModal;
        public GameObject skinModal;
        public GameObject missionsModal;

        public Text totalCoinsText;
        public Text totalGemsText;
        public Text shopCoinsText;
        public Button playButton;
        public Button levelsButton;
        public Button skinsButton;
        public Button missionsButton;
        public Button settingsButton;
        public Button closeSettingsButton;
        public Button closeSkinsButton;
        public Button closeMissionsButton;

        public Slider musicSlider;
        public Slider sfxSlider;
        public Slider sensitivitySlider;
        public Button controlButtonsToggle;
        public Button controlSwipeToggle;
        public Button vibrationToggle;
        public Button qualityLowBtn;
        public Button qualityMedBtn;
        public Button qualityHighBtn;
        public Button qualityUltraBtn;
        public Text controlStatusText;
        public Text vibrationStatusText;
        public Text skinNameText;
        public Text currentStageText;
        public Text activeSkinBadgeText;
        public RectTransform titleLogo;

        public Button[] skinButtons;
        public Button[] animButtons;
        public Button doubleJumpButton;

        public Button[] missionButtons;
        public Button[] achievementButtons;
        public Button dailyChallengeButton;

        private void Start()
        {
            Time.timeScale = 1f;
            AudioManager.Instance?.SetDucked(false);
            RefreshTotals();

            playButton?.onClick.AddListener(() =>
            {
                GameManager.SelectedLevel = Mathf.Clamp(SaveManager.Data.unlockedLevel, 1, GameConstants.TotalLevels);
                SceneLoader.Load(GameConstants.SceneGameplay);
            });
            levelsButton?.onClick.AddListener(() => SceneLoader.Load(GameConstants.SceneLevelSelection));
            skinsButton?.onClick.AddListener(() => { if (skinModal != null) skinModal.SetActive(true); UpdateShopUI(); });
            missionsButton?.onClick.AddListener(() => { if (missionsModal != null) missionsModal.SetActive(true); UpdateMissionsUI(); });
            settingsButton?.onClick.AddListener(() => { if (settingsModal != null) settingsModal.SetActive(true); SyncSettingsUI(); });
            closeSettingsButton?.onClick.AddListener(() => { if (settingsModal != null) settingsModal.SetActive(false); });
            closeSkinsButton?.onClick.AddListener(() => { if (skinModal != null) skinModal.SetActive(false); });
            closeMissionsButton?.onClick.AddListener(() => { if (missionsModal != null) missionsModal.SetActive(false); });

            if (musicSlider != null)
            {
                musicSlider.value = SaveManager.Data.musicVolume;
                musicSlider.onValueChanged.AddListener(v => AudioManager.Instance?.SetMusicVolume(v));
            }
            if (sfxSlider != null)
            {
                sfxSlider.value = SaveManager.Data.sfxVolume;
                sfxSlider.onValueChanged.AddListener(v => AudioManager.Instance?.SetSfxVolume(v));
            }
            if (sensitivitySlider != null)
            {
                sensitivitySlider.minValue = 0.5f;
                sensitivitySlider.maxValue = 2.0f;
                sensitivitySlider.value = SaveManager.Data.touchSensitivity;
                sensitivitySlider.onValueChanged.AddListener(v => SaveManager.SetTouchSensitivity(v));
            }

            controlButtonsToggle?.onClick.AddListener(() => { SaveManager.SetControlMode(ControlMode.Buttons); SyncSettingsUI(); });
            controlSwipeToggle?.onClick.AddListener(() => { SaveManager.SetControlMode(ControlMode.Swipe); SyncSettingsUI(); });
            vibrationToggle?.onClick.AddListener(() => { SaveManager.SetVibration(!SaveManager.Data.vibrationEnabled); SyncSettingsUI(); });
            qualityLowBtn?.onClick.AddListener(() => SaveManager.SetGraphicsQuality(0));
            qualityMedBtn?.onClick.AddListener(() => SaveManager.SetGraphicsQuality(1));
            qualityHighBtn?.onClick.AddListener(() => SaveManager.SetGraphicsQuality(2));
            qualityUltraBtn?.onClick.AddListener(() => SaveManager.SetGraphicsQuality(3));

            if (skinButtons != null)
            {
                for (int i = 0; i < skinButtons.Length; i++)
                {
                    int idx = i;
                    skinButtons[i]?.onClick.AddListener(() =>
                    {
                        if (SaveManager.TrySelectOrUnlockSkin(idx, out string msg))
                        {
                            AudioManager.Instance?.PlayCoin();
                            FindAnyObjectByType<BallSkinApplier>()?.RefreshFromSave();
                        }
                        else AudioManager.Instance?.PlayHit();
                        UpdateShopUI(msg);
                    });
                }
            }

            if (animButtons != null)
            {
                for (int i = 0; i < animButtons.Length; i++)
                {
                    int idx = i;
                    animButtons[i]?.onClick.AddListener(() =>
                    {
                        if (SaveManager.TrySelectOrUnlockAnim(idx, out string msg))
                        {
                            AudioManager.Instance?.PlayCheckpoint();
                            FindAnyObjectByType<BallSkinApplier>()?.RefreshFromSave();
                        }
                        else AudioManager.Instance?.PlayHit();
                        UpdateShopUI(msg);
                    });
                }
            }

            doubleJumpButton?.onClick.AddListener(() =>
            {
                if (SaveManager.TryUnlockDoubleJump(out string msg)) AudioManager.Instance?.PlayPowerUp();
                else AudioManager.Instance?.PlayHit();
                UpdateShopUI(msg);
            });

            if (missionButtons != null)
            {
                for (int i = 0; i < missionButtons.Length; i++)
                {
                    int id = i;
                    missionButtons[i]?.onClick.AddListener(() =>
                    {
                        if (ProgressionManager.TryClaimMission(id)) AudioManager.Instance?.PlayVictory();
                        UpdateMissionsUI();
                        RefreshTotals();
                    });
                }
            }

            if (achievementButtons != null)
            {
                for (int i = 0; i < achievementButtons.Length; i++)
                {
                    int id = i;
                    achievementButtons[i]?.onClick.AddListener(() =>
                    {
                        if (ProgressionManager.TryClaimAchievement(id)) AudioManager.Instance?.PlayVictory();
                        UpdateMissionsUI();
                        RefreshTotals();
                    });
                }
            }

            dailyChallengeButton?.onClick.AddListener(() =>
            {
                if (ProgressionManager.TryClaimDailyChallenge()) AudioManager.Instance?.PlayVictory();
                UpdateMissionsUI();
                RefreshTotals();
            });

            UpdateShopUI();
            UpdateMissionsUI();
            SyncSettingsUI();
        }

        private void Update()
        {
            if (titleLogo != null)
            {
                float s = 1f + Mathf.Sin(Time.unscaledTime * 2.1f) * 0.028f;
                titleLogo.localScale = new Vector3(s, s, 1f);
            }
            if (playButton != null && (settingsModal == null || !settingsModal.activeSelf) && (skinModal == null || !skinModal.activeSelf) && (missionsModal == null || !missionsModal.activeSelf))
            {
                float p = 1f + Mathf.Sin(Time.unscaledTime * 3.2f) * 0.024f;
                playButton.transform.localScale = new Vector3(p, p, 1f);
            }
        }

        private void RefreshTotals()
        {
            if (totalCoinsText != null) totalCoinsText.text = SaveManager.Data.totalCoins.ToString();
            if (totalGemsText != null) totalGemsText.text = SaveManager.Data.totalGems.ToString();
            if (shopCoinsText != null) shopCoinsText.text = $"COINS: {SaveManager.Data.totalCoins}   •   GEMS: {SaveManager.Data.totalGems}";
            if (currentStageText != null)
            {
                int lvl = Mathf.Clamp(SaveManager.Data.unlockedLevel, 1, GameConstants.TotalLevels);
                currentStageText.text = $"STAGE {lvl}  •  {Levels.LevelDefinitions.GetLevel(lvl).levelName.ToUpper()}";
            }
            if (activeSkinBadgeText != null)
            {
                int sel = Mathf.Clamp(SaveManager.Data.selectedSkinIndex, 0, Palette.BallSkins.Length - 1);
                activeSkinBadgeText.text = $"{Palette.BallSkins[sel].Name.ToUpper()} BALL";
            }
        }

        private void SyncSettingsUI()
        {
            if (controlStatusText != null)
                controlStatusText.text = "Touch Mode: " + ((ControlMode)SaveManager.Data.controlMode == ControlMode.Buttons ? "Buttons" : "Swipe");
            if (vibrationStatusText != null)
                vibrationStatusText.text = "Vibration: " + (SaveManager.Data.vibrationEnabled ? "ON" : "OFF");
        }

        private void UpdateShopUI(string statusMsg = null)
        {
            RefreshTotals();
            int selSkin = SaveManager.Data.selectedSkinIndex;
            int selAnim = SaveManager.Data.selectedAnimIndex;

            if (skinNameText != null)
            {
                skinNameText.text = !string.IsNullOrEmpty(statusMsg)
                    ? statusMsg
                    : $"{Palette.BallSkins[selSkin].Name} Ball  •  {Palette.BallAnims[selAnim].Name} Roll";
            }

            if (skinButtons != null)
            {
                for (int i = 0; i < skinButtons.Length && i < Palette.BallSkins.Length; i++)
                {
                    var lbl = skinButtons[i]?.GetComponentInChildren<Text>();
                    if (lbl == null) continue;
                    var skin = Palette.BallSkins[i];
                    if (i == selSkin) lbl.text = $"{skin.Name.ToUpper()}\nEQUIPPED";
                    else if (SaveManager.IsSkinUnlocked(i)) lbl.text = $"{skin.Name.ToUpper()}\nSELECT";
                    else if (skin.CostGems > 0) lbl.text = $"{skin.Name.ToUpper()}\n{skin.CostGems} GEMS";
                    else lbl.text = $"{skin.Name.ToUpper()}\n{skin.CostCoins} COINS";
                }
            }

            if (animButtons != null)
            {
                for (int i = 0; i < animButtons.Length && i < Palette.BallAnims.Length; i++)
                {
                    var lbl = animButtons[i]?.GetComponentInChildren<Text>();
                    if (lbl == null) continue;
                    var anim = Palette.BallAnims[i];
                    if (i == selAnim) lbl.text = $"{anim.Name.ToUpper()}\nEQUIPPED";
                    else if (SaveManager.IsAnimUnlocked(i)) lbl.text = $"{anim.Name.ToUpper()}\nSELECT";
                    else lbl.text = $"{anim.Name.ToUpper()}\n{anim.CostCoins} COINS";
                }
            }

            if (doubleJumpButton != null)
            {
                var lbl = doubleJumpButton.GetComponentInChildren<Text>();
                if (lbl != null)
                    lbl.text = SaveManager.Data.doubleJumpUnlocked
                        ? "DOUBLE JUMP: UNLOCKED"
                        : $"DOUBLE JUMP ({GameConstants.DoubleJumpUnlockCostCoins} COINS)";
            }
        }

        private void UpdateMissionsUI()
        {
            if (missionButtons != null)
            {
                for (int i = 0; i < missionButtons.Length && i < ProgressionManager.Missions.Length; i++)
                {
                    var m = ProgressionManager.Missions[i];
                    int prog = Mathf.Min(ProgressionManager.GetMissionProgress(i), m.Target);
                    bool claimed = ProgressionManager.IsMissionClaimed(i);
                    var lbl = missionButtons[i]?.GetComponentInChildren<Text>();
                    if (lbl != null)
                    {
                        string status = claimed ? "CLAIMED" : (prog >= m.Target ? $"CLAIM +{m.RewardCoins}C +{m.RewardGems}G" : $"{prog}/{m.Target}");
                        lbl.text = $"{m.Title}  [{status}]";
                    }
                    if (missionButtons[i] != null) missionButtons[i].interactable = !claimed && prog >= m.Target;
                }
            }

            if (achievementButtons != null)
            {
                for (int i = 0; i < achievementButtons.Length && i < ProgressionManager.Achievements.Length; i++)
                {
                    var a = ProgressionManager.Achievements[i];
                    int prog = Mathf.Min(ProgressionManager.GetAchievementProgress(i), a.Target);
                    bool claimed = ProgressionManager.IsAchievementClaimed(i);
                    var lbl = achievementButtons[i]?.GetComponentInChildren<Text>();
                    if (lbl != null)
                    {
                        string status = claimed ? "DONE" : (prog >= a.Target ? $"CLAIM +{a.RewardGems}G" : $"{prog}/{a.Target}");
                        lbl.text = $"{a.Title}: {a.Description}  [{status}]";
                    }
                    if (achievementButtons[i] != null) achievementButtons[i].interactable = !claimed && prog >= a.Target;
                }
            }

            if (dailyChallengeButton != null)
            {
                SaveManager.RefreshDailyChallenge();
                int prog = Mathf.Min(SaveManager.Data.dailyChallengeProgress, ProgressionManager.DailyTarget);
                bool claimed = SaveManager.Data.dailyChallengeClaimed;
                var lbl = dailyChallengeButton.GetComponentInChildren<Text>();
                if (lbl != null)
                {
                    string status = claimed ? "COMPLETED" : (prog >= ProgressionManager.DailyTarget ? "CLAIM +60C +2G" : $"{prog}/{ProgressionManager.DailyTarget}");
                    lbl.text = $"DAILY: Collect {ProgressionManager.DailyTarget} Coins  [{status}]";
                }
                dailyChallengeButton.interactable = !claimed && prog >= ProgressionManager.DailyTarget;
            }
        }
    }
}
