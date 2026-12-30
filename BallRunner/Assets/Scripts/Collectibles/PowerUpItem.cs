using BallRunner.Core;
using BallRunner.Player;
using UnityEngine;

namespace BallRunner.Collectibles
{
    public class PowerUpItem : MonoBehaviour
    {
        public PowerUpType type = PowerUpType.Magnet;
        private Vector3 _basePos;
        private bool _collected;

        private void Start()
        {
            _basePos = transform.position;
        }

        private void Update()
        {
            if (_collected) return;
            transform.Rotate(Vector3.up, 145f * Time.deltaTime, Space.World);
            float y = _basePos.y + Mathf.Sin(Time.time * 3.0f) * 0.24f;
            transform.position = new Vector3(_basePos.x, y, _basePos.z);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;
            if (!other.CompareTag("Player") && other.GetComponent<BallController>() == null) return;
            _collected = true;
            GameManager.Instance?.ActivatePowerUp(type);

            Color c = type switch
            {
                PowerUpType.Magnet => Palette.CoinGold,
                PowerUpType.Shield => Palette.GemCyan,
                PowerUpType.SpeedBoost => Palette.AccentGlowLime,
                PowerUpType.DoubleCoins => Palette.RewardAmber,
                PowerUpType.SlowMotion => Palette.UiAccentPurple,
                _ => Palette.HeartPink
            };
            other.GetComponent<BallVisualFX>()?.PlayCollectEffect(transform.position, c);
            gameObject.SetActive(false);
        }
    }
}
