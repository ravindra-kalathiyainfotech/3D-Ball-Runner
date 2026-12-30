using BallRunner.Audio;
using BallRunner.Core;
using BallRunner.Player;
using BallRunner.SaveSystem;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BallRunner.UI
{
    public class GameplayHUD : MonoBehaviour
    {
        [Header("HUD Elements")]
        public Text coinText;
        public Text gemText;
        public Text scoreText;
        public Text levelText;
        public Text livesText;
        public Text comboText;
        public Text powerUpText;
        public Image progressFill;
        public Button pauseButton;

        [Header("Pause Modal")]
        public GameObject pausePanel;
        public Button resumeButton;
        public Button restartButton;
        public Button menuButton;
        public Slider musicSlider;
        public Slider sfxSlider;

        [Header("Touch Controls")]
        public GameObject touchButtonsGroup;
        public BallController playerBall;

        private void Start()
        {
            if (pausePanel != null) pausePanel.SetActive(false);

            pauseButton?.onClick.AddListener(() => GameManager.Instance?.TogglePause());
            resumeButton?.onClick.AddListener(() => GameManager.Instance?.TogglePause());
            restartButton?.onClick.AddListener(() => GameManager.Instance?.RestartLevel());
            menuButton?.onClick.AddListener(() => GameManager.Instance?.GoToMainMenu());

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

            if (touchButtonsGroup != null)
            {
                bool useButtons = (ControlMode)SaveManager.Data.controlMode == ControlMode.Buttons;
                touchButtonsGroup.SetActive(useButtons);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStatsChanged += RefreshStats;
                GameManager.Instance.OnStateChanged += OnStateChanged;
            }
            RefreshStats();
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStatsChanged -= RefreshStats;
                GameManager.Instance.OnStateChanged -= OnStateChanged;
            }
        }

        private void OnStateChanged(GameState state)
        {
            if (pausePanel != null)
                pausePanel.SetActive(state == GameState.Paused);
        }

        private void RefreshStats()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            if (coinText != null) coinText.text = $"COIN {gm.Coins}";
            if (gemText != null) gemText.text = $"GEM {gm.Gems + gm.Diamonds}";
            if (scoreText != null) scoreText.text = $"PTS {gm.Score}";
            if (levelText != null) levelText.text = $"LVL {gm.CurrentLevel}";
            if (livesText != null) livesText.text = $"HP {Mathf.Max(0, gm.Lives)}";
            if (progressFill != null) progressFill.fillAmount = gm.ProgressNormalized;

            if (comboText != null)
            {
                bool showCombo = gm.ComboCount >= 2;
                comboText.gameObject.SetActive(showCombo);
                if (showCombo)
                    comboText.text = $"x{gm.ComboMultiplier} COMBO ({gm.ComboCount})";
            }

            if (powerUpText != null)
            {
                var sb = new System.Text.StringBuilder();
                if (gm.MagnetTimer > 0f) sb.Append($"MAGNET {Mathf.CeilToInt(gm.MagnetTimer)}s  ");
                if (gm.ShieldTimer > 0f) sb.Append($"SHIELD {Mathf.CeilToInt(gm.ShieldTimer)}s  ");
                if (gm.SpeedBoostTimer > 0f) sb.Append($"BOOST {Mathf.CeilToInt(gm.SpeedBoostTimer)}s  ");
                if (gm.DoubleCoinsTimer > 0f) sb.Append($"2X COINS {Mathf.CeilToInt(gm.DoubleCoinsTimer)}s  ");
                if (gm.SlowMotionTimer > 0f) sb.Append($"SLOW-MO {Mathf.CeilToInt(gm.SlowMotionTimer)}s  ");
                powerUpText.text = sb.ToString().Trim();
                powerUpText.gameObject.SetActive(sb.Length > 0);
            }
        }
    }

    public class TouchHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public BallController ball;
        public float moveValue = -1f;
        public bool isJump = false;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (ball == null) return;
            if (isJump) ball.RequestJump();
            else ball.SetTouchMove(moveValue);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (ball == null || isJump) return;
            ball.SetTouchMove(0f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (ball == null || isJump) return;
            ball.SetTouchMove(0f);
        }
    }
}
