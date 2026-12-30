using BallRunner.Core;
using BallRunner.Player;
using UnityEngine;

namespace BallRunner.Gameplay
{
    public class MovingPlatform : MonoBehaviour
    {
        public Vector3 moveAxis = Vector3.right;
        public float amplitude = 2.6f;
        public float speed = 1.6f;
        public float phaseOffset = 0f;

        private Vector3 _startPos;
        private float _t;

        private void Start() => _startPos = transform.position;

        private void FixedUpdate()
        {
            float scale = GameManager.Instance != null ? GameManager.Instance.ObstacleTimeScale : 1f;
            _t += Time.fixedDeltaTime * speed * scale;
            transform.position = _startPos + moveAxis.normalized * (Mathf.Sin(_t + phaseOffset) * amplitude);
        }
    }

    public class RotatingObstacle : MonoBehaviour
    {
        public Vector3 spinAxis = Vector3.up;
        public float degreesPerSecond = 95f;

        private void Update()
        {
            float scale = GameManager.Instance != null ? GameManager.Instance.ObstacleTimeScale : 1f;
            transform.Rotate(spinAxis, degreesPerSecond * scale * Time.deltaTime, Space.Self);
        }
    }

    public class SwingingMallet : MonoBehaviour
    {
        public float maxAngle = 58f;
        public float swingSpeed = 2.2f;
        public float phaseOffset = 0f;

        private Quaternion _baseRot;
        private float _t;

        private void Start() => _baseRot = transform.localRotation;

        private void Update()
        {
            float scale = GameManager.Instance != null ? GameManager.Instance.ObstacleTimeScale : 1f;
            _t += Time.deltaTime * swingSpeed * scale;
            transform.localRotation = _baseRot * Quaternion.Euler(0f, 0f, Mathf.Sin(_t + phaseOffset) * maxAngle);
        }
    }

    public class MovingBlock : MonoBehaviour
    {
        public Vector3 axis = Vector3.right;
        public float distance = 2.5f;
        public float speed = 2.1f;
        public float phaseOffset = 0f;

        private Vector3 _startPos;
        private float _t;

        private void Start() => _startPos = transform.position;

        private void Update()
        {
            float scale = GameManager.Instance != null ? GameManager.Instance.ObstacleTimeScale : 1f;
            _t += Time.deltaTime * speed * scale;
            transform.position = _startPos + axis.normalized * (Mathf.Sin(_t + phaseOffset) * distance);
        }
    }

    public class FallingBlock : MonoBehaviour
    {
        public float triggerDistance = 7.5f;
        public float fallSpeed = 12f;
        private bool _triggered;
        private float _delay = 0.45f;
        private BallController _player;

        private void Start() => _player = FindAnyObjectByType<BallController>();

        private void Update()
        {
            if (_player == null) return;
            if (!_triggered && Vector3.Distance(transform.position, _player.transform.position) < triggerDistance)
                _triggered = true;
            if (_triggered)
            {
                if (_delay > 0f)
                {
                    _delay -= Time.deltaTime;
                    transform.position += Vector3.right * (Mathf.Sin(Time.time * 45f) * 0.03f);
                }
                else
                {
                    transform.position += Vector3.down * (fallSpeed * Time.deltaTime);
                }
            }
        }
    }

    public class HazardTrigger : MonoBehaviour
    {
        public string failMessage = "Hit an Obstacle!";

        private void OnCollisionEnter(Collision collision)
        {
            var ball = collision.collider.GetComponent<BallController>();
            if (ball != null)
                ball.HandleHazardOrFall(failMessage);
        }

        private void OnTriggerEnter(Collider other)
        {
            var ball = other.GetComponent<BallController>();
            if (ball != null)
                ball.HandleHazardOrFall(failMessage);
        }
    }

    public class JumpPad : MonoBehaviour
    {
        public float upwardForce = 15.5f;
        public float forwardBoost = 2.5f;

        private void OnTriggerEnter(Collider other)
        {
            var ball = other.GetComponent<BallController>();
            if (ball != null)
                ball.ApplyLaunchPad(upwardForce, forwardBoost);
        }

        private void OnCollisionEnter(Collision collision)
        {
            var ball = collision.collider.GetComponent<BallController>();
            if (ball != null)
                ball.ApplyLaunchPad(upwardForce, forwardBoost);
        }
    }
}
