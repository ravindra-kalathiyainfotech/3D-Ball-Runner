using BallRunner.Audio;
using BallRunner.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BallRunner.UI
{
    /// <summary>
    /// Tactile squash/pop juice for every UI button, plus automatic click sound.
    /// </summary>
    public class UIButtonJuice : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        private Vector3 _baseScale;
        private Button _button;

        private void Awake()
        {
            _baseScale = transform.localScale;
            _button = GetComponent<Button>();
            if (_button != null)
                _button.onClick.AddListener(() => AudioManager.Instance?.PlayButton());
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_button != null && !_button.interactable) return;
            StopAllCoroutines();
            StartCoroutine(Ease.Tween(0.08f, t =>
            {
                transform.localScale = Vector3.Lerp(_baseScale, _baseScale * 0.91f, t);
            }, Ease.OutCubic, true));
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (_button != null && !_button.interactable) return;
            StopAllCoroutines();
            StartCoroutine(Ease.Tween(0.14f, t =>
            {
                transform.localScale = Vector3.Lerp(_baseScale * 0.91f, _baseScale, t);
            }, Ease.OutBack, true));
        }
    }
}
