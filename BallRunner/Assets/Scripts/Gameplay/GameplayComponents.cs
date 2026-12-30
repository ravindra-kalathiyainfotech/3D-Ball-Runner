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

        private void Start()
        {
            _startPos = transform.position;
        }

        private void FixedUpdate()
        {
            float offset = Mathf.Sin(Time.time * speed + phaseOffset) * amplitude;
            transform.position = _startPos + moveAxis.normalized * offset;
        }
    }

    public class RotatingObstacle : MonoBehaviour
    {
        public Vector3 spinAxis = Vector3.up;
        public float degreesPerSecond = 95f;

        private void Update()
        {
            transform.Rotate(spinAxis, degreesPerSecond * Time.deltaTime, Space.Self);
        }
    }

    public class SwingingMallet : MonoBehaviour
    {
        public float maxAngle = 58f;
        public float swingSpeed = 2.2f;
        public float phaseOffset = 0f;

        private Quaternion _baseRot;

        private void Start()
        {
            _baseRot = transform.localRotation;
        }

        private void Update()
        {
            float zAngle = Mathf.Sin(Time.time * swingSpeed + phaseOffset) * maxAngle;
            transform.localRotation = _baseRot * Quaternion.Euler(0f, 0f, zAngle);
        }
    }

    public class MovingBlock : MonoBehaviour
    {
        public Vector3 axis = Vector3.right;
        public float distance = 2.5f;
        public float speed = 2.1f;
        public float phaseOffset = 0f;

        private Vector3 _startPos;

        private void Start()
        {
            _startPos = transform.position;
        }

        private void Update()
        {
            float d = Mathf.Sin(Time.time * speed + phaseOffset) * distance;
            transform.position = _startPos + axis.normalized * d;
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
