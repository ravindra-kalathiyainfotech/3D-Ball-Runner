using UnityEngine;

namespace BallRunner.Camera
{
    /// <summary>
    /// Cinematic third-person follow camera with smooth damping, dynamic FOV kick on speed/jumps,
    /// subtle lateral banking, impact shake, and polished menu showcase orbit.
    /// </summary>
    public class RunnerCameraFollow : MonoBehaviour
    {
        public static RunnerCameraFollow Instance { get; private set; }

        [Header("Follow Target")]
        public Transform target;
        public Vector3 offset = new Vector3(0f, 3.85f, -7.2f);
        public Vector3 lookAtOffset = new Vector3(0f, 0.85f, 7.2f);

        [Header("Smoothing & Feel")]
        public float positionSmoothTime = 0.13f;
        public float verticalSmoothTime = 0.22f;
        public float lookSmoothSpeed = 10f;
        public float baseFov = 58f;
        public float maxJumpFovBonus = 7f;

        [Header("Menu Orbit")]
        public bool orbitMode = false;
        public bool orbitPingPong = false;
        public float orbitBaseAngle = 16f;
        public float orbitAmplitude = 18f;
        public float orbitSpeedDeg = 5.2f;
        public float orbitDistance = 11.8f;
        public float orbitHeight = 4.6f;
        public Vector3 orbitCenter = new Vector3(0f, 1.3f, 10f);

        private Vector3 _velX;
        private float _velY;
        private float _shakeTimer;
        private float _shakeIntensity;
        private float _orbitAngle = 32f;
        private UnityEngine.Camera _cam;
        private float _fovVel;

        private void Awake()
        {
            Instance = this;
            _cam = GetComponent<UnityEngine.Camera>();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void LateUpdate()
        {
            if (orbitMode)
            {
                float rad;
                if (orbitPingPong)
                {
                    float sway = orbitBaseAngle + Mathf.Sin(Time.unscaledTime * orbitSpeedDeg * 0.14f) * orbitAmplitude;
                    rad = sway * Mathf.Deg2Rad;
                }
                else
                {
                    _orbitAngle += orbitSpeedDeg * Time.unscaledDeltaTime;
                    rad = _orbitAngle * Mathf.Deg2Rad;
                }
                Vector3 orbitPos = orbitCenter + new Vector3(Mathf.Sin(rad) * orbitDistance, orbitHeight + Mathf.Sin(rad * 1.5f) * 0.35f, -Mathf.Cos(rad) * orbitDistance);
                transform.position = orbitPos;
                transform.LookAt(orbitCenter + Vector3.up * 0.55f);
                return;
            }

            if (target == null) return;

            Vector3 desired = target.position + offset;
            float smoothX = Mathf.SmoothDamp(transform.position.x, desired.x * 0.82f, ref _velX.x, positionSmoothTime);
            float smoothZ = Mathf.SmoothDamp(transform.position.z, desired.z, ref _velX.z, positionSmoothTime * 0.62f);
            float targetY = Mathf.Max(offset.y - 2.0f, desired.y);
            float smoothY = Mathf.SmoothDamp(transform.position.y, targetY, ref _velY, verticalSmoothTime);

            Vector3 nextPos = new Vector3(smoothX, smoothY, smoothZ);

            // Subtle impact camera shake
            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.unscaledDeltaTime;
                Vector2 jitter = Random.insideUnitCircle * _shakeIntensity * Mathf.Clamp01(_shakeTimer * 4.5f);
                nextPos += new Vector3(jitter.x, jitter.y, 0f);
            }

            transform.position = nextPos;

            Vector3 lookPoint = target.position + lookAtOffset;
            Quaternion desiredRot = Quaternion.LookRotation((lookPoint - transform.position).normalized, Vector3.up);
            // Subtle playful bank on lateral movement
            float bank = Mathf.Clamp((desired.x * 0.82f - transform.position.x) * -1.4f, -3.5f, 3.5f);
            desiredRot *= Quaternion.Euler(0f, 0f, bank);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, lookSmoothSpeed * Time.deltaTime);

            // Dynamic FOV response on jumps/boosts
            if (_cam != null)
            {
                float heightBoost = Mathf.Clamp01((target.position.y - 1.2f) / 4.0f) * maxJumpFovBonus;
                float targetFov = baseFov + heightBoost;
                _cam.fieldOfView = Mathf.SmoothDamp(_cam.fieldOfView, targetFov, ref _fovVel, 0.22f);
            }
        }

        public void TriggerShake(float intensity, float duration)
        {
            _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
            _shakeTimer = Mathf.Max(_shakeTimer, duration);
        }

        public void SnapToTarget()
        {
            if (target == null) return;
            transform.position = target.position + offset;
            transform.LookAt(target.position + lookAtOffset);
            _velX = Vector3.zero;
            _velY = 0f;
        }
    }
}
