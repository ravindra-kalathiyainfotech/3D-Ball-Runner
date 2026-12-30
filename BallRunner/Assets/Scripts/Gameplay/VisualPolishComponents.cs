using UnityEngine;

namespace BallRunner.Gameplay
{
    /// <summary>
    /// Scrolls water caustic ripples smoothly for vibrant living oceans below floating sky islands.
    /// </summary>
    public class WaterScroll : MonoBehaviour
    {
        public Vector2 scrollSpeed = new Vector2(0.045f, 0.028f);
        private Renderer _rend;
        private Vector2 _offset;
        private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");

        private void Awake()
        {
            _rend = GetComponentInChildren<Renderer>();
        }

        private void Update()
        {
            if (_rend == null || _rend.material == null) return;
            _offset += scrollSpeed * Time.deltaTime;
            _offset.x = Mathf.Repeat(_offset.x, 1f);
            _offset.y = Mathf.Repeat(_offset.y, 1f);
            if (_rend.material.HasProperty(BaseMapId))
                _rend.material.SetTextureOffset(BaseMapId, _offset);
            else
                _rend.material.mainTextureOffset = _offset;
        }
    }

    /// <summary>
    /// Subtle continuous rotation for under-track brass gears, halo rings, and beacons.
    /// </summary>
    public class AmbientSpin : MonoBehaviour
    {
        public Vector3 axis = Vector3.forward;
        public float speed = 42f;

        private void Update()
        {
            transform.Rotate(axis, speed * Time.deltaTime, Space.Self);
        }
    }

    /// <summary>
    /// Gentle breathing emission glow for finish portals, checkpoints, and reward beams.
    /// </summary>
    public class GlowPulse : MonoBehaviour
    {
        public Color baseColor = new Color(0.18f, 1f, 0.55f);
        public float minIntensity = 0.65f;
        public float maxIntensity = 1.65f;
        public float pulseSpeed = 2.6f;

        private Renderer _rend;
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        private void Awake()
        {
            _rend = GetComponentInChildren<Renderer>();
        }

        private void Update()
        {
            if (_rend == null || _rend.material == null) return;
            float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
            float intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
            var mat = _rend.material;
            if (mat.HasProperty(EmissionId))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor(EmissionId, baseColor * intensity);
            }
        }
    }

    /// <summary>
    /// 4 optimized graphics presets: LOW (entry Android), MEDIUM (standard Android),
    /// HIGH (PC / flagship Android), ULTRA (high-end PC).
    /// </summary>
    public static class GraphicsQualityManager
    {
        public static void ApplyPreset(int preset)
        {
            int p = Mathf.Clamp(preset, 0, 3);
            switch (p)
            {
                case 0: // LOW
                    QualitySettings.globalTextureMipmapLimit = 1;
                    QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
                    QualitySettings.antiAliasing = 0;
                    QualitySettings.shadows = ShadowQuality.Disable;
                    QualitySettings.shadowDistance = 0f;
                    break;
                case 1: // MEDIUM
                    QualitySettings.globalTextureMipmapLimit = 0;
                    QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
                    QualitySettings.antiAliasing = 2;
                    QualitySettings.shadows = ShadowQuality.HardOnly;
                    QualitySettings.shadowDistance = 42f;
                    break;
                case 2: // HIGH
                    QualitySettings.globalTextureMipmapLimit = 0;
                    QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
                    QualitySettings.antiAliasing = 4;
                    QualitySettings.shadows = ShadowQuality.All;
                    QualitySettings.shadowDistance = 68f;
                    break;
                case 3: // ULTRA
                    QualitySettings.globalTextureMipmapLimit = 0;
                    QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
                    QualitySettings.antiAliasing = 4;
                    QualitySettings.shadows = ShadowQuality.All;
                    QualitySettings.shadowDistance = 95f;
                    break;
            }
        }
    }
}
