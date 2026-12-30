using BallRunner.Core;
using BallRunner.Player;
using UnityEngine;

namespace BallRunner.Gameplay
{
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField] private Renderer[] indicatorRenderers;
        private bool _activated;

        private void Start()
        {
            if (indicatorRenderers == null || indicatorRenderers.Length == 0)
                indicatorRenderers = GetComponentsInChildren<Renderer>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_activated) return;
            var ball = other.GetComponent<BallController>();
            if (ball == null) return;

            _activated = true;
            GameManager.Instance?.SetCheckpoint(transform.position);
            other.GetComponent<BallVisualFX>()?.PlayCollectEffect(transform.position + Vector3.up * 1.2f, Palette.CheckpointActive);

            foreach (var r in indicatorRenderers)
            {
                if (r == null || r.gameObject.name.Contains("Deck")) continue;
                var mat = r.material;
                if (mat.HasProperty("_EmissionColor"))
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", Palette.CheckpointActive * 1.4f);
                }
                if (mat.HasProperty("_BaseColor"))
                    mat.SetColor("_BaseColor", Palette.CheckpointActive);
            }
        }
    }

    public class FinishGate : MonoBehaviour
    {
        private bool _triggered;

        private void OnTriggerEnter(Collider other)
        {
            if (_triggered) return;
            var ball = other.GetComponent<BallController>();
            if (ball == null) return;

            _triggered = true;
            ball.HandleFinishLine();
        }
    }

    public class CloudDrift : MonoBehaviour
    {
        public float speed = 0.6f;
        public float bobAmp = 0.35f;
        private Vector3 _basePos;
        private float _phase;

        private void Start()
        {
            _basePos = transform.position;
            _phase = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Update()
        {
            float y = _basePos.y + Mathf.Sin(Time.time * 0.45f + _phase) * bobAmp;
            float x = _basePos.x + Mathf.Sin(Time.time * 0.08f + _phase) * speed * 6f;
            transform.position = new Vector3(x, y, _basePos.z);
        }
    }
}
