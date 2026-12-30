using BallRunner.Core;
using BallRunner.Player;
using UnityEngine;

namespace BallRunner.Collectibles
{
    public class CollectibleItem : MonoBehaviour
    {
        public CollectibleType type = CollectibleType.Coin;
        public float rotateSpeed = 120f;
        public float bobAmplitude = 0.22f;
        public float bobFrequency = 2.6f;

        private Vector3 _basePos;
        private float _phase;
        private bool _collected;
        private BallController _player;

        private void Start()
        {
            _basePos = transform.position;
            _phase = (_basePos.x * 0.7f + _basePos.z * 0.35f) % (Mathf.PI * 2f);
            _player = FindAnyObjectByType<BallController>();
        }

        private void Update()
        {
            if (_collected) return;
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);

            // Magnet Power-Up attraction
            if (type == CollectibleType.Coin && GameManager.Instance != null && GameManager.Instance.MagnetTimer > 0f && _player != null)
            {
                float dist = Vector3.Distance(transform.position, _player.transform.position);
                if (dist < 8.5f)
                {
                    transform.position = Vector3.MoveTowards(transform.position, _player.transform.position + Vector3.up * 0.2f, 18f * Time.deltaTime);
                    _basePos = transform.position;
                    return;
                }
            }

            float yOffset = Mathf.Sin(Time.time * bobFrequency + _phase) * bobAmplitude;
            transform.position = new Vector3(_basePos.x, _basePos.y + yOffset, _basePos.z);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;
            if (!other.CompareTag("Player") && other.GetComponent<BallController>() == null) return;

            _collected = true;
            GameManager.Instance?.AddCollectible(type);

            var fx = other.GetComponent<BallVisualFX>();
            Color burstColor = type switch
            {
                CollectibleType.Gem => Palette.GemCyan,
                CollectibleType.Diamond => Palette.DiamondIce,
                CollectibleType.Crown => Palette.RewardAmber,
                CollectibleType.Star => Palette.CoinGold,
                _ => Palette.CoinGold
            };
            fx?.PlayCollectEffect(transform.position, burstColor);

            gameObject.SetActive(false);
        }
    }
}
