using System.Collections;
using BallRunner.Audio;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BallRunner.Core
{
    /// <summary>
    /// Handles smooth palette-tinted fade transitions between all game scenes.
    /// </summary>
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        private Canvas _canvas;
        private Image _overlay;
        private bool _isLoading;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureExists()
        {
            if (Instance != null) return;
            var go = new GameObject("SceneLoader");
            go.AddComponent<SceneLoader>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildOverlay();
        }

        private void BuildOverlay()
        {
            var canvasGo = new GameObject("FadeCanvas");
            canvasGo.transform.SetParent(transform, false);
            _canvas = canvasGo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 999;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);

            var imgGo = new GameObject("FadeOverlay");
            imgGo.transform.SetParent(canvasGo.transform, false);
            _overlay = imgGo.AddComponent<Image>();
            Color c = Palette.UiPanelDark;
            c.a = 0f;
            _overlay.color = c;
            _overlay.raycastTarget = false;

            var rt = _overlay.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        public static void Load(string sceneName, float fadeDuration = 0.25f)
        {
            if (Instance == null) EnsureExists();
            if (Instance._isLoading) return;
            Time.timeScale = 1f;
            AudioManager.Instance?.SetDucked(false);
            Instance.StartCoroutine(Instance.FadeAndLoad(sceneName, fadeDuration));
        }

        private IEnumerator FadeAndLoad(string sceneName, float duration)
        {
            _isLoading = true;
            _overlay.raycastTarget = true;

            yield return Ease.Tween(duration, t =>
            {
                Color c = Palette.UiPanelDark;
                c.a = t;
                _overlay.color = c;
            }, Ease.OutCubic, true);

            SceneManager.LoadScene(sceneName);
            yield return null;

            yield return Ease.Tween(duration, t =>
            {
                Color c = Palette.UiPanelDark;
                c.a = 1f - t;
                _overlay.color = c;
            }, Ease.OutCubic, true);

            _overlay.raycastTarget = false;
            _isLoading = false;
        }
    }
}
