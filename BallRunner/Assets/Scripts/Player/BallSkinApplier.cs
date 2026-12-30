using BallRunner.Core;
using BallRunner.SaveSystem;
using UnityEngine;

namespace BallRunner.Player
{
    /// <summary>
    /// Applies the player's selected multi-layer ball skin and unlockable roll animation style
    /// (Classic, Pulse, Orbit, Hyper) both in Gameplay and on the MainMenu 3D showcase ball.
    /// </summary>
    public class BallSkinApplier : MonoBehaviour
    {
        [SerializeField] private Renderer shellRenderer;
        [SerializeField] private Renderer accentRenderer;
        [SerializeField] private Renderer glowRenderer;
        [SerializeField] private TrailRenderer trailRenderer;
        [SerializeField] private Light heroLight;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int MetallicId = Shader.PropertyToID("_Metallic");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private int _activeAnim;
        private Color _activeEmission;
        private Transform _visualRoot;

        private void Start()
        {
            AutoWireRenderers();
            RefreshFromSave();
        }

        public void RefreshFromSave()
        {
            ApplySkin(SaveManager.Data.selectedSkinIndex);
            ApplyAnim(SaveManager.Data.selectedAnimIndex);
        }

        private void Update()
        {
            if (_activeAnim == 1) // Pulse
            {
                float p = (Mathf.Sin(Time.unscaledTime * 4.5f) + 1f) * 0.5f;
                if (_visualRoot != null)
                    _visualRoot.localScale = Vector3.one * Mathf.Lerp(0.97f, 1.07f, p);
                if (glowRenderer != null && glowRenderer.material.HasProperty(EmissionColorId))
                    glowRenderer.material.SetColor(EmissionColorId, _activeEmission * Mathf.Lerp(1.2f, 2.6f, p));
            }
            else if (_activeAnim == 2) // Orbit
            {
                if (glowRenderer != null)
                    glowRenderer.transform.Rotate(new Vector3(110f, 160f, 75f) * Time.unscaledDeltaTime, Space.Self);
            }
            else if (_activeAnim == 3) // Hyper
            {
                if (_visualRoot != null)
                    _visualRoot.Rotate(Vector3.up, 90f * Time.unscaledDeltaTime, Space.Self);
                if (glowRenderer != null)
                    glowRenderer.transform.Rotate(Vector3.forward, 240f * Time.unscaledDeltaTime, Space.Self);
            }
        }

        private void AutoWireRenderers()
        {
            if (_visualRoot == null)
                _visualRoot = transform.Find("Visual") ?? transform;
            if (shellRenderer != null) return;
            foreach (var r in GetComponentsInChildren<Renderer>())
            {
                string n = r.gameObject.name;
                if (n.Contains("Glow") || n.Contains("Core") || n.Contains("Ring"))
                    glowRenderer = r;
                else if (n.Contains("Accent") || n.Contains("Hub") || n.Contains("Trim"))
                    accentRenderer = r;
                else if (r is MeshRenderer && shellRenderer == null)
                    shellRenderer = r;
            }
            if (trailRenderer == null) trailRenderer = GetComponentInChildren<TrailRenderer>();
            if (heroLight == null) heroLight = GetComponentInChildren<Light>();
        }

        public void ApplyAnim(int animIndex)
        {
            _activeAnim = Mathf.Clamp(animIndex, 0, Palette.BallAnims.Length - 1);
            if (_visualRoot != null) _visualRoot.localScale = Vector3.one;
            if (trailRenderer != null)
            {
                trailRenderer.time = _activeAnim == 3 ? 0.48f : 0.28f;
                trailRenderer.startWidth = _activeAnim == 3 ? 0.72f : 0.54f;
            }
        }

        public void ApplySkin(int skinIndex)
        {
            AutoWireRenderers();
            int idx = Mathf.Clamp(skinIndex, 0, Palette.BallSkins.Length - 1);
            var skin = Palette.BallSkins[idx];
            _activeEmission = skin.Emission;

            if (shellRenderer != null)
            {
                var mat = shellRenderer.material;
                if (mat.HasProperty(BaseColorId)) mat.SetColor(BaseColorId, skin.Primary);
                if (mat.HasProperty(ColorId)) mat.SetColor(ColorId, skin.Primary);
                if (mat.HasProperty(MetallicId)) mat.SetFloat(MetallicId, skin.Metallic);
                if (mat.HasProperty(SmoothnessId)) mat.SetFloat(SmoothnessId, skin.Smoothness);
                if (mat.HasProperty(EmissionColorId))
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor(EmissionColorId, skin.Emission * 0.9f);
                }
            }

            if (accentRenderer != null)
            {
                var mat = accentRenderer.material;
                if (mat.HasProperty(BaseColorId)) mat.SetColor(BaseColorId, skin.Secondary);
                if (mat.HasProperty(MetallicId)) mat.SetFloat(MetallicId, 0.72f);
                if (mat.HasProperty(SmoothnessId)) mat.SetFloat(SmoothnessId, 0.78f);
            }

            if (glowRenderer != null)
            {
                var mat = glowRenderer.material;
                if (mat.HasProperty(BaseColorId)) mat.SetColor(BaseColorId, skin.Emission);
                if (mat.HasProperty(EmissionColorId))
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor(EmissionColorId, skin.Emission * 1.9f);
                }
            }

            if (trailRenderer != null)
            {
                if (trailRenderer.sharedMaterial == null)
                {
                    var sh = Shader.Find("Sprites/Default");
                    if (sh != null) trailRenderer.material = new Material(sh);
                }
                var g = new Gradient();
                g.SetKeys(
                    new[] { new GradientColorKey(skin.Emission, 0f), new GradientColorKey(skin.Primary, 0.6f), new GradientColorKey(Color.white, 1f) },
                    new[] { new GradientAlphaKey(0.85f, 0f), new GradientAlphaKey(0.32f, 0.55f), new GradientAlphaKey(0f, 1f) });
                trailRenderer.colorGradient = g;
            }

            if (heroLight != null)
                heroLight.color = skin.Emission;
        }
    }
}
