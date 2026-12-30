using BallRunner.Audio;
using BallRunner.Camera;
using BallRunner.Core;
using BallRunner.SaveSystem;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BallRunner.Player
{
    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
    public class BallController : MonoBehaviour
    {
        [Header("Movement Tuning")]
        public float forwardSpeed = 6.2f;
        public float lateralSpeed = 7.2f;
        public float lateralAcceleration = 24f;
        public float jumpForce = 10.2f;
        public float coyoteTime = 0.14f;
        public float jumpBufferTime = 0.14f;
        public float extraGravity = 18f;
        public float maxLateralSpeed = 8.5f;

        [Header("Visuals & FX")]
        [SerializeField] private Transform visualRoot;
        [SerializeField] private BallVisualFX visualFX;
        [SerializeField] private LayerMask groundMask = ~0;

        private Rigidbody _rb;
        private SphereCollider _col;
        private bool _isGrounded;
        private bool _wasGrounded = true;
        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private bool _usedDoubleJump;
        private float _horizontalInput;
        private float _touchMoveInput;
        private Vector2 _swipeStart;
        private bool _swipeActive;
        private float _swipeLateralPulse;
        private float _swipePulseTimer;
        private float _shieldInvulnTimer;
        private bool _isDead;
        private bool _isFinished;

        public bool IsGrounded => _isGrounded;
        public float ForwardSpeed => forwardSpeed;
        public Rigidbody Rb => _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _col = GetComponent<SphereCollider>();
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            _rb.constraints = RigidbodyConstraints.FreezeRotation;
            _rb.mass = 1.2f;
            _rb.linearDamping = 0.15f;

            if (visualRoot == null)
            {
                var found = transform.Find("Visual");
                visualRoot = found != null ? found : transform;
            }
            if (visualFX == null)
                visualFX = GetComponent<BallVisualFX>();
        }

        private void Update()
        {
            if (GameManager.Instance == null) return;
            var state = GameManager.Instance.State;

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (state == GameState.Playing || state == GameState.Paused)
                    GameManager.Instance.TogglePause();
            }

            if (state != GameState.Playing || _isDead || _isFinished)
            {
                _horizontalInput = 0f;
                return;
            }

            if (_shieldInvulnTimer > 0f)
                _shieldInvulnTimer -= Time.deltaTime;

            ReadKeyboardInput();
            ReadSwipeInput();

            if (_swipePulseTimer > 0f)
            {
                _swipePulseTimer -= Time.deltaTime;
                if (_swipePulseTimer <= 0f) _swipeLateralPulse = 0f;
            }

            float sens = SaveManager.Data.touchSensitivity;
            _horizontalInput = Mathf.Clamp(_horizontalInput + (_touchMoveInput + _swipeLateralPulse) * sens, -1f, 1f);

            if (_coyoteTimer > 0f) _coyoteTimer -= Time.deltaTime;
            if (_jumpBufferTimer > 0f) _jumpBufferTimer -= Time.deltaTime;

            UpdateVisualRoll();
            GameManager.Instance.UpdateDistance(transform.position.z);

            if (transform.position.y < GameConstants.FallDeathY)
                HandleHazardOrFall("You Fell Off!");
        }

        private void FixedUpdate()
        {
            if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing || _isDead || _isFinished)
                return;

            CheckGround();

            Vector3 vel = _rb.linearVelocity;
            float speedMult = GameManager.Instance.SpeedBoostTimer > 0f ? 1.38f : 1f;
            float targetForward = forwardSpeed * speedMult;

            vel.z = Mathf.MoveTowards(vel.z, targetForward, 22f * Time.fixedDeltaTime);

            float airFactor = _isGrounded ? 1f : 0.85f;
            float targetX = _horizontalInput * lateralSpeed * airFactor;
            vel.x = Mathf.MoveTowards(vel.x, targetX, lateralAcceleration * Time.fixedDeltaTime);
            vel.x = Mathf.Clamp(vel.x, -maxLateralSpeed, maxLateralSpeed);

            if (!_isGrounded && vel.y < 1.5f)
                vel.y -= extraGravity * Time.fixedDeltaTime;

            // Grounded jump OR unlockable Double Jump
            if (_jumpBufferTimer > 0f)
            {
                if (_coyoteTimer > 0f)
                {
                    vel.y = jumpForce;
                    _jumpBufferTimer = 0f;
                    _coyoteTimer = 0f;
                    _isGrounded = false;
                    SaveManager.IncrementJumps();
                    AudioManager.Instance?.PlayJump();
                    visualFX?.PlayJumpEffect();
                }
                else if (SaveManager.Data.doubleJumpUnlocked && !_usedDoubleJump)
                {
                    vel.y = jumpForce * 0.92f;
                    _usedDoubleJump = true;
                    _jumpBufferTimer = 0f;
                    SaveManager.IncrementJumps();
                    AudioManager.Instance?.PlayJump();
                    visualFX?.PlayJumpEffect();
                }
            }

            _rb.linearVelocity = vel;
        }

        private void ReadKeyboardInput()
        {
            float keyX = 0f;
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) keyX -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) keyX += 1f;
                if (kb.spaceKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
                    RequestJump();
                // Variable jump height: releasing early trims upward momentum
                if ((kb.spaceKey.wasReleasedThisFrame || kb.wKey.wasReleasedThisFrame) && _rb.linearVelocity.y > 4.5f)
                {
                    var v = _rb.linearVelocity;
                    v.y *= 0.65f;
                    _rb.linearVelocity = v;
                }
            }
            _horizontalInput = keyX;
        }

        private void ReadSwipeInput()
        {
            if ((ControlMode)SaveManager.Data.controlMode != ControlMode.Swipe) return;

            var ts = Touchscreen.current;
            if (ts == null) return;
            var touch = ts.primaryTouch;
            if (touch.press.wasPressedThisFrame)
            {
                _swipeStart = touch.position.ReadValue();
                _swipeActive = true;
            }
            else if (touch.press.isPressed && _swipeActive)
            {
                Vector2 delta = touch.position.ReadValue() - _swipeStart;
                const float threshold = 48f;
                if (Mathf.Abs(delta.x) > threshold && Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                {
                    _swipeLateralPulse = Mathf.Sign(delta.x);
                    _swipePulseTimer = 0.24f;
                    _swipeStart = touch.position.ReadValue();
                }
                else if (delta.y > threshold && Mathf.Abs(delta.y) > Mathf.Abs(delta.x))
                {
                    RequestJump();
                    _swipeStart = touch.position.ReadValue();
                }
            }
            else if (touch.press.wasReleasedThisFrame)
            {
                _swipeActive = false;
            }
        }

        public void SetTouchMove(float value) => _touchMoveInput = Mathf.Clamp(value, -1f, 1f);
        public void RequestJump() => _jumpBufferTimer = jumpBufferTime;

        public void ApplyLaunchPad(float upwardForce, float forwardBoost)
        {
            Vector3 v = _rb.linearVelocity;
            v.y = upwardForce;
            v.z = Mathf.Max(v.z, forwardSpeed + forwardBoost);
            _rb.linearVelocity = v;
            _coyoteTimer = 0f;
            _isGrounded = false;
            _usedDoubleJump = false;
            AudioManager.Instance?.PlayJump();
            visualFX?.PlayJumpEffect();
            RunnerCameraFollow.Instance?.TriggerShake(0.22f, 0.2f);
        }

        private void CheckGround()
        {
            float radius = _col.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y);
            Vector3 origin = transform.position + Vector3.up * 0.08f;
            bool hitGround = Physics.SphereCast(origin, radius * 0.72f, Vector3.down, out _, 0.28f, groundMask, QueryTriggerInteraction.Ignore);

            _isGrounded = hitGround;
            if (_isGrounded)
            {
                _coyoteTimer = coyoteTime;
                _usedDoubleJump = false;
                if (!_wasGrounded && _rb.linearVelocity.y < -2.2f)
                {
                    AudioManager.Instance?.PlayLand();
                    visualFX?.PlayLandEffect();
                    if (_rb.linearVelocity.y < -6.5f)
                        GameManager.Instance?.AddBonusScore(15); // Perfect landing reward
                }
            }
            _wasGrounded = _isGrounded;
        }

        private void UpdateVisualRoll()
        {
            if (visualRoot == null || visualRoot == transform) return;
            Vector3 v = _rb.linearVelocity;
            float r = Mathf.Max(0.2f, GameConstants.BallRadius);
            float pitchDeg = (v.z / r) * Mathf.Rad2Deg * Time.deltaTime;
            float rollDeg = (-v.x / r) * Mathf.Rad2Deg * Time.deltaTime;
            visualRoot.Rotate(Vector3.right, pitchDeg, Space.World);
            visualRoot.Rotate(Vector3.forward, rollDeg, Space.World);
        }

        public void HandleHazardOrFall(string reason)
        {
            if (_isDead || _isFinished || GameManager.Instance == null) return;

            // Shield protects against obstacles (not falling into abyss)
            if (transform.position.y > GameConstants.FallDeathY + 1.5f)
            {
                if (_shieldInvulnTimer > 0f) return;
                if (GameManager.Instance.TryConsumeShield())
                {
                    _shieldInvulnTimer = 1.4f;
                    RunnerCameraFollow.Instance?.TriggerShake(0.30f, 0.25f);
                    visualFX?.PlayCollectEffect(transform.position, Palette.GemCyan);
                    return;
                }
            }

            RunnerCameraFollow.Instance?.TriggerShake(0.45f, 0.35f);
            visualFX?.PlayHitEffect();
#if UNITY_ANDROID || UNITY_IOS
            if (SaveManager.Data.vibrationEnabled) Handheld.Vibrate();
#endif

            if (GameManager.Instance.TryRespawnAtCheckpoint(out Vector3 respawnPos))
            {
                TeleportTo(respawnPos);
            }
            else
            {
                _isDead = true;
                _rb.linearVelocity = Vector3.zero;
                _rb.isKinematic = true;
                GameManager.Instance.TriggerGameOver(reason);
            }
        }

        public void HandleFinishLine()
        {
            if (_isDead || _isFinished || GameManager.Instance == null) return;
            _isFinished = true;
            visualFX?.PlayFinishCelebration();
            _rb.linearVelocity = new Vector3(0f, _rb.linearVelocity.y, 4f);
            GameManager.Instance.TriggerLevelComplete();
        }

        public void TeleportTo(Vector3 pos)
        {
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            transform.position = pos;
            _horizontalInput = 0f;
            _touchMoveInput = 0f;
            _swipeLateralPulse = 0f;
        }
    }
}
