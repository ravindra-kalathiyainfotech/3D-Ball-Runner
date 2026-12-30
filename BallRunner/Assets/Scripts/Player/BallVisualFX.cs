using System.Collections;
using BallRunner.Core;
using UnityEngine;

namespace BallRunner.Player
{
    /// <summary>
    /// Lightweight mobile-friendly pooled particle & squash-stretch VFX attached to the player ball.
    /// </summary>
    public class BallVisualFX : MonoBehaviour
    {
        [SerializeField] private Transform visualRoot;
        private ParticleSystem _jumpPuff;
        private ParticleSystem _collectBurst;
        private ParticleSystem _hitBurst;
        private ParticleSystem _confetti;
        private Coroutine _squashRoutine;
        private Vector3 _baseScale = Vector3.one;

        private void Awake()
        {
            if (visualRoot == null)
            {
                var found = transform.Find("Visual");
                visualRoot = found != null ? found : transform;
            }
            _baseScale = visualRoot.localScale;
            BuildParticleSystems();
        }

        private void BuildParticleSystems()
        {
            Shader psShader = Shader.Find("Sprites/Default");
            if (psShader == null) psShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");

            _jumpPuff = CreateBurstSystem("FX_JumpPuff", psShader, Palette.CloudWhite, 8, 0.35f, 2.5f, 0.22f, false);
            _collectBurst = CreateBurstSystem("FX_CollectBurst", psShader, Palette.CoinGold, 12, 0.45f, 4.2f, 0.18f, false);
            _hitBurst = CreateBurstSystem("FX_HitBurst", psShader, Palette.ObstacleRed, 18, 0.55f, 6.0f, 0.22f, true);
            _confetti = CreateBurstSystem("FX_FinishConfetti", psShader, Palette.AccentGlowLime, 45, 1.35f, 9.0f, 0.25f, true);
        }

        private ParticleSystem CreateBurstSystem(string name, Shader shader, Color color, int maxCount, float lifetime, float speed, float size, bool useGravity)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = Vector3.zero;
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 0.5f;
            main.startLifetime = lifetime;
            main.startSpeed = speed;
            main.startSize = size;
            main.startColor = color;
            main.maxParticles = maxCount;
            main.gravityModifier = useGravity ? 1.4f : 0.2f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var em = ps.emission;
            em.enabled = false;

            var shape = ps.shape;
            shape.shapeType = name.Contains("Confetti") ? ParticleSystemShapeType.Cone : ParticleSystemShapeType.Sphere;
            shape.radius = 0.35f;

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f)));

            var rend = ps.GetComponent<ParticleSystemRenderer>();
            if (shader != null)
            {
                var mat = new Material(shader) { color = color };
                rend.material = mat;
            }
            return ps;
        }

        public void PlayJumpEffect()
        {
            EmitAt(_jumpPuff, transform.position + Vector3.down * 0.35f, 7, Palette.CloudWhite);
            TriggerSquash(new Vector3(0.84f, 1.22f, 0.84f), 0.14f);
        }

        public void PlayLandEffect()
        {
            EmitAt(_jumpPuff, transform.position + Vector3.down * 0.42f, 6, Palette.TrackWhite);
            TriggerSquash(new Vector3(1.20f, 0.78f, 1.20f), 0.13f);
        }

        public void PlayCollectEffect(Vector3 worldPos, Color tint)
        {
            EmitAt(_collectBurst, worldPos, 10, tint);
        }

        public void PlayHitEffect()
        {
            EmitAt(_hitBurst, transform.position, 16, Palette.ObstacleRed);
            TriggerSquash(new Vector3(1.28f, 0.72f, 1.28f), 0.16f);
        }

        public void PlayFinishCelebration()
        {
            EmitAt(_confetti, transform.position + Vector3.up * 0.8f, 36, Palette.CoinGold);
            EmitAt(_collectBurst, transform.position + Vector3.up * 0.5f, 16, Palette.AccentGlowLime);
        }

        private void EmitAt(ParticleSystem ps, Vector3 worldPos, int count, Color color)
        {
            if (ps == null) return;
            ps.transform.position = worldPos;
            var main = ps.main;
            main.startColor = color;
            ps.Emit(count);
        }

        private void TriggerSquash(Vector3 targetScaleMult, float duration)
        {
            if (visualRoot == null) return;
            if (_squashRoutine != null) StopCoroutine(_squashRoutine);
            _squashRoutine = StartCoroutine(SquashCoroutine(targetScaleMult, duration));
        }

        private IEnumerator SquashCoroutine(Vector3 mult, float duration)
        {
            Vector3 squashed = Vector3.Scale(_baseScale, mult);
            yield return Ease.Tween(duration * 0.45f, t =>
            {
                visualRoot.localScale = Vector3.Lerp(_baseScale, squashed, t);
            }, Ease.OutCubic, false);

            yield return Ease.Tween(duration * 0.55f, t =>
            {
                visualRoot.localScale = Vector3.Lerp(squashed, _baseScale, t);
            }, Ease.OutBack, false);

            visualRoot.localScale = _baseScale;
            _squashRoutine = null;
        }
    }
}
