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
        public Text totalCoinsText;
        public Text totalGemsText;
        public Text shopCoinsText;
        public Button playButton;
        public Button levelsButton;
        public Button skinsButton;
        public Button settingsButton;
        public Button closeSettingsButton;
        public Button closeSkinsButton;
        public Slider musicSlider;
        public Slider sfxSlider;
        public Button controlButtonsToggle;
        public Button controlSwipeToggle;
        public Button qualityLowBtn;
        public Button qualityMedBtn;
        public Button qualityHighBtn;
        public Text controlStatusText;
        public Text skinNameText;
        public RectTransform titleLogo;
        public Button[] skinButtons;
        public Button[] animButtons;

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
            settingsButton?.onClick.AddListener(() => { if (settingsModal != null) settingsModal.SetActive(true); SyncSettingsUI(); });
            closeSettingsButton?.onClick.AddListener(() => { if (settingsModal != null) settingsModal.SetActive(false); });
            closeSkinsButton?.onClick.AddListener(() => { if (skinModal != null) skinModal.SetActive(false); });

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

            controlButtonsToggle?.onClick.AddListener(() => { SaveManager.SetControlMode(ControlMode.Buttons); SyncSettingsUI(); });
            controlSwipeToggle?.onClick.AddListener(() => { SaveManager.SetControlMode(ControlMode.Swipe); SyncSettingsUI(); });
            qualityLowBtn?.onClick.AddListener(() => SaveManager.SetGraphicsQuality(0));
            qualityMedBtn?.onClick.AddListener(() => SaveManager.SetGraphicsQuality(1));
            qualityHighBtn?.onClick.AddListener(() => SaveManager.SetGraphicsQuality(2));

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
                        else
                        {
                            AudioManager.Instance?.PlayHit();
                        }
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
                        else
                        {
                            AudioManager.Instance?.PlayHit();
                        }
                        UpdateShopUI(msg);
                    });
                }
            }

            UpdateShopUI();
            SyncSettingsUI();
        }

        private void Update()
        {
            if (titleLogo != null)
            {
                float s = 1f + Mathf.Sin(Time.unscaledTime * 2.2f) * 0.035f;
                titleLogo.localScale = new Vector3(s, s, 1f);
            }
        }

        private void RefreshTotals()
        {
            if (totalCoinsText != null) totalCoinsText.text = SaveManager.Data.totalCoins.ToString();
            if (totalGemsText != null) totalGemsText.text = SaveManager.Data.totalGems.ToString();
            if (shopCoinsText != null) shopCoinsText.text = $"COINS: {SaveManager.Data.totalCoins}";
        }

        private void SyncSettingsUI()
        {
            if (controlStatusText != null)
                controlStatusText.text = "Touch Mode: " + ((ControlMode)SaveManager.Data.controlMode == ControlMode.Buttons ? "Buttons" : "Swipe");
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
        }
    }
}
