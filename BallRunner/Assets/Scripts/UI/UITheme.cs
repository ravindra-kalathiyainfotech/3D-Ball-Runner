using BallRunner.Core;
using BallRunner.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace BallRunner.UI
{
    /// <summary>
    /// Builds crisp rounded casual-arcade UI panels, buttons, icons, and text purely using
    /// Palette colors and generated rounded sprites (no default grey Unity skins).
    /// </summary>
    public static class UITheme
    {
        private static Sprite _roundedRect;
        private static Sprite _pillSprite;
        private static Sprite _buttonSprite;
        private static Sprite _circleSprite;
        private static Font _defaultFont;

        public static Font DefaultFont
        {
            get
            {
                if (_defaultFont == null)
                {
                    _defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                    if (_defaultFont == null)
                        _defaultFont = Font.CreateDynamicFontFromOSFont("Arial", 32);
                }
                return _defaultFont;
            }
        }

        public static Sprite RoundedSprite
        {
            get
            {
                if (_roundedRect == null)
                    _roundedRect = CreateRoundedRectSprite(128, 128, 28);
                return _roundedRect;
            }
        }

        public static Sprite PillSprite
        {
            get
            {
                if (_pillSprite == null)
                    _pillSprite = CreateRoundedRectSprite(128, 128, 60);
                return _pillSprite;
            }
        }

        public static Sprite ButtonSprite
        {
            get
            {
                if (_buttonSprite == null)
                    _buttonSprite = CreateRoundedRectSprite(256, 128, 28);
                return _buttonSprite;
            }
        }

        public static Sprite CircleSprite
        {
            get
            {
                if (_circleSprite == null)
                    _circleSprite = CreateRoundedRectSprite(192, 192, 95);
                return _circleSprite;
            }
        }

        public static Sprite CreateRoundedRectSprite(int w, int h, int radius)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            Color[] pixels = new Color[w * h];
            float r = Mathf.Min(radius, Mathf.Min(w, h) * 0.48f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Abs(x - (w - 1) * 0.5f) - (w * 0.5f - r));
                    float dy = Mathf.Max(0f, Mathf.Abs(y - (h - 1) * 0.5f) - (h * 0.5f - r));
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(r - dist + 0.5f);
                    pixels[y * w + x] = new Color(1f, 1f, 1f, alpha);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            int b = Mathf.RoundToInt(r);
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
        }

        public static RectTransform CreatePanel(Transform parent, string name, Color color, Vector2 size, bool usePill = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = usePill ? PillSprite : RoundedSprite;
            img.type = Image.Type.Sliced;
            img.color = color;
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;
            return rt;
        }

        public static Button CreateArcadeButton(Transform parent, string name, string label, Color faceColor, Color shadowColor, Vector2 size, int fontSize = 36)
        {
            // Sleek modern squircle arcade button: crisp dark frame + extruded lip + clean rim highlight
            var root = CreatePanel(parent, name, Color.Lerp(shadowColor, Color.black, 0.45f), size, false);
            root.GetComponent<Image>().sprite = ButtonSprite;
            var btn = root.gameObject.AddComponent<Button>();

            var lipGo = new GameObject("Lip");
            lipGo.transform.SetParent(root, false);
            var lipImg = lipGo.AddComponent<Image>();
            lipImg.sprite = ButtonSprite;
            lipImg.type = Image.Type.Sliced;
            lipImg.color = shadowColor;
            var lipRt = lipGo.GetComponent<RectTransform>();
            lipRt.anchorMin = Vector2.zero; lipRt.anchorMax = Vector2.one;
            lipRt.offsetMin = new Vector2(3f, 3f); lipRt.offsetMax = new Vector2(-3f, -3f);

            var faceGo = new GameObject("Face");
            faceGo.transform.SetParent(root, false);
            var faceImg = faceGo.AddComponent<Image>();
            faceImg.sprite = ButtonSprite;
            faceImg.type = Image.Type.Sliced;
            faceImg.color = faceColor;
            var faceRt = faceGo.GetComponent<RectTransform>();
            faceRt.anchorMin = Vector2.zero;
            faceRt.anchorMax = Vector2.one;
            faceRt.offsetMin = new Vector2(3f, 10f);
            faceRt.offsetMax = new Vector2(-3f, -3f);

            // Subtle crisp top-edge specular rim (clean, no giant oval blob)
            var glossGo = new GameObject("TopRim");
            glossGo.transform.SetParent(faceGo.transform, false);
            var glossImg = glossGo.AddComponent<Image>();
            glossImg.sprite = ButtonSprite;
            glossImg.type = Image.Type.Sliced;
            glossImg.color = new Color(1f, 1f, 1f, 0.16f);
            glossImg.raycastTarget = false;
            var glossRt = glossGo.GetComponent<RectTransform>();
            glossRt.anchorMin = new Vector2(0.03f, 0.78f);
            glossRt.anchorMax = new Vector2(0.97f, 0.96f);
            glossRt.offsetMin = Vector2.zero;
            glossRt.offsetMax = Vector2.zero;

            var txt = CreateText(faceGo.transform, "Label", label, fontSize, Palette.UiTextLight, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(txt.rectTransform);
            var sh = txt.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.42f);
            sh.effectDistance = new Vector2(0f, -3f);

            btn.targetGraphic = faceImg;
            root.gameObject.AddComponent<UIButtonJuice>();
            return btn;
        }

        public static Button CreateCircularTouchButton(Transform parent, string name, string icon, Color faceColor, Color rimColor, float diameter, int fontSize = 54)
        {
            var root = CreatePanel(parent, name, rimColor, new Vector2(diameter, diameter), false);
            root.GetComponent<Image>().sprite = CircleSprite;
            root.GetComponent<Image>().type = Image.Type.Simple;
            var btn = root.gameObject.AddComponent<Button>();

            var faceGo = new GameObject("Face");
            faceGo.transform.SetParent(root, false);
            var faceImg = faceGo.AddComponent<Image>();
            faceImg.sprite = CircleSprite;
            faceImg.type = Image.Type.Simple;
            faceImg.color = faceColor;
            var faceRt = faceGo.GetComponent<RectTransform>();
            faceRt.anchorMin = Vector2.zero; faceRt.anchorMax = Vector2.one;
            faceRt.offsetMin = new Vector2(6f, 10f); faceRt.offsetMax = new Vector2(-6f, -6f);

            var txt = CreateText(faceGo.transform, "Label", icon, fontSize, Palette.UiTextLight, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(txt.rectTransform);
            var sh = txt.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.40f);
            sh.effectDistance = new Vector2(0f, -3f);

            btn.targetGraphic = faceImg;
            root.gameObject.AddComponent<UIButtonJuice>();
            return btn;
        }

        public static Text CreateText(Transform parent, string name, string content, int fontSize, Color color, TextAnchor align = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Bold)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var txt = go.AddComponent<Text>();
            txt.font = DefaultFont;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = align;
            txt.fontStyle = style;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            return txt;
        }

        public static void Stretch(RectTransform rt, float pad = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(pad, pad);
            rt.offsetMax = new Vector2(-pad, -pad);
        }

        /// <summary>
        /// Commercial casual mobile game dialog box: outer dark frame, inset body,
        /// protruding top ribbon title banner, glossy highlight, and pop-in animation.
        /// </summary>
        public static RectTransform CreateGameDialog(Transform parent, string name, string title, Color ribbonColor, Vector2 size, out Button closeBtn, bool includeClose = true)
        {
            var outer = CreatePanel(parent, name, Palette.UiPanelDark, size);
            var sh = outer.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.55f);
            sh.effectDistance = new Vector2(0f, -12f);

            var body = CreatePanel(outer, "Body", Palette.UiPanelMid, Vector2.zero);
            Stretch(body, 10f);

            var tray = CreatePanel(body, "InnerTray", new Color(0.05f, 0.11f, 0.28f, 0.42f), Vector2.zero);
            tray.anchorMin = new Vector2(0f, 0f); tray.anchorMax = new Vector2(1f, 1f);
            tray.offsetMin = new Vector2(26f, 26f); tray.offsetMax = new Vector2(-26f, -72f);

            // Top protruding title ribbon
            var ribbonOuter = CreatePanel(outer, "TitleRibbon", Palette.UiPanelDark, new Vector2(Mathf.Min(size.x - 80f, 520f), 96f), true);
            ribbonOuter.anchorMin = new Vector2(0.5f, 1f); ribbonOuter.anchorMax = new Vector2(0.5f, 1f);
            ribbonOuter.anchoredPosition = new Vector2(0f, -8f);

            var ribbonFace = CreatePanel(ribbonOuter, "Face", ribbonColor, Vector2.zero, true);
            ribbonFace.anchorMin = Vector2.zero; ribbonFace.anchorMax = Vector2.one;
            ribbonFace.offsetMin = new Vector2(6f, 10f); ribbonFace.offsetMax = new Vector2(-6f, -6f);

            var ribbonGloss = CreatePanel(ribbonFace, "Gloss", new Color(1f, 1f, 1f, 0.24f), Vector2.zero, true);
            ribbonGloss.anchorMin = new Vector2(0.06f, 0.55f); ribbonGloss.anchorMax = new Vector2(0.94f, 0.92f);
            ribbonGloss.offsetMin = Vector2.zero; ribbonGloss.offsetMax = Vector2.zero;
            ribbonGloss.GetComponent<Image>().raycastTarget = false;

            var hdr = CreateText(ribbonFace, "Header", title, 40, Palette.UiTextLight);
            Stretch(hdr.rectTransform);
            var tsh = hdr.gameObject.AddComponent<Shadow>();
            tsh.effectColor = new Color(0f, 0f, 0f, 0.42f);
            tsh.effectDistance = new Vector2(0f, -3f);

            closeBtn = null;
            if (includeClose)
            {
                closeBtn = CreateArcadeButton(outer, "CloseBtn", "X", Palette.UiAccentRed, Palette.UiAccentRedDark, new Vector2(76f, 76f), 32);
                var crt = closeBtn.GetComponent<RectTransform>();
                crt.anchorMin = new Vector2(1f, 1f); crt.anchorMax = new Vector2(1f, 1f);
                crt.anchoredPosition = new Vector2(-24f, -24f);
            }

            outer.gameObject.AddComponent<UIModalPop>();
            return outer;
        }

        public static RectTransform CreateStatBadge(Transform parent, string name, string tag, out Text valueText, Color tagColor, Vector2 size)
        {
            var pill = CreatePanel(parent, name, Palette.UiPanelDark, size, true);
            var tagPill = CreatePanel(pill, "Tag", tagColor, new Vector2(size.x * 0.44f, size.y - 12f), true);
            tagPill.anchorMin = new Vector2(0f, 0.5f); tagPill.anchorMax = new Vector2(0f, 0.5f);
            tagPill.anchoredPosition = new Vector2(size.x * 0.22f + 6f, 0f);
            var tagTxt = CreateText(tagPill, "TagTxt", tag, 24, Palette.UiTextLight);
            Stretch(tagTxt.rectTransform);

            valueText = CreateText(pill, "Val", "0", 34, Palette.UiTextLight);
            valueText.rectTransform.anchorMin = new Vector2(0.46f, 0f);
            valueText.rectTransform.anchorMax = new Vector2(1f, 1f);
            valueText.rectTransform.offsetMin = Vector2.zero;
            valueText.rectTransform.offsetMax = new Vector2(-16f, 0f);
            return pill;
        }
    }

    public class UIModalPop : MonoBehaviour
    {
        private void OnEnable()
        {
            StopAllCoroutines();
            transform.localScale = Vector3.one * 0.78f;
            StartCoroutine(Ease.Tween(0.24f, t =>
            {
                transform.localScale = Vector3.LerpUnclamped(Vector3.one * 0.78f, Vector3.one, t);
            }, Ease.OutBack, true));
        }
    }
}
