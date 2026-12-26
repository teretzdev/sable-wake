// Shared uGUI look for Sable-Wake screens (T41 style). GarageUI and JunkyardHud build their
// screens from these helpers, so both use one style: dark translucent steel panels with a thin
// amber accent line, off-white text, flat steel buttons and hazard-orange highlights.
// Every colour comes from SablePalette.

using Breachline.World;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Breachline.UI
{
    public static class SableUi
    {
        public static readonly Vector2 RefResolution = new Vector2(1280f, 720f);

        public static Canvas MakeCanvas(Transform parent, string name)
        {
            var canvasGo = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(parent, false);
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = RefResolution;
            scaler.matchWidthOrHeight = 0f;
            return canvas;
        }

        public static Font DefaultFont()
        {
            Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Segoe UI" }, 16);
            return f;
        }

        /// <summary>Anchors a rect to the top-left corner of its parent at the given offset and size.</summary>
        public static RectTransform Rect(GameObject go, Transform parent, Vector2 topLeft, Vector2 size)
        {
            RectTransform rt = go.GetComponent<RectTransform>();
            if (rt == null) rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = topLeft;
            rt.sizeDelta = size;
            return rt;
        }

        public static RectTransform Rect(string name, Transform parent, Vector2 topLeft, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            return Rect(go, parent, topLeft, size);
        }

        /// <summary>Flat panel. A non-null accent colour adds a 3 px line across the top edge.</summary>
        public static GameObject Panel(Transform parent, string name, Vector2 topLeft, Vector2 size, Color color, Color? accent = null)
        {
            var go = new GameObject(name, typeof(Image));
            Rect(go, parent, topLeft, size);
            Image img = go.GetComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            if (accent.HasValue)
                Panel(go.transform, "Accent", Vector2.zero, new Vector2(size.x, 3f), accent.Value);
            return go;
        }

        /// <summary>Plain image block (bars, fills, lines) with no raycast target.</summary>
        public static Image Block(Transform parent, string name, Vector2 topLeft, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(Image));
            Rect(go, parent, topLeft, size);
            Image img = go.GetComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        public static Text Label(Transform parent, string name, string text, int fontSize, TextAnchor align,
            Vector2 pos, Vector2 size, Color color, bool bold = false)
        {
            var go = new GameObject(name);
            Rect(go, parent, pos, size);
            var t = go.AddComponent<Text>();
            t.font = DefaultFont();
            t.fontSize = fontSize;
            t.alignment = align;
            t.color = color;
            t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.text = text;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        /// <summary>Flat steel button with a palette ColorTint and a centred label.</summary>
        public static Button Button(Transform parent, string name, string label, Vector2 pos, Vector2 size,
            UnityAction onClick, out Text text, bool primary = false)
        {
            var go = new GameObject(name, typeof(Image));
            Rect(go, parent, pos, size);
            Image img = go.GetComponent<Image>();
            img.color = Color.white;
            var b = go.AddComponent<Button>();
            b.targetGraphic = img;
            b.transition = Selectable.Transition.ColorTint;
            ColorBlock cb = b.colors;
            cb.normalColor = primary ? SablePalette.UiButtonPrimary : SablePalette.UiButton;
            cb.highlightedColor = SablePalette.UiButtonHot;
            cb.pressedColor = SablePalette.UiButtonPressed;
            cb.selectedColor = cb.normalColor;
            cb.disabledColor = SablePalette.UiDisabled;
            cb.colorMultiplier = 1f;
            cb.fadeDuration = 0.08f;
            b.colors = cb;
            b.onClick.AddListener(onClick);
            // Thin top edge line so the button reads as a steel plate.
            Block(go.transform, "Edge", Vector2.zero, new Vector2(size.x, 1f), SablePalette.UiLine);
            text = Label(go.transform, "Label", label, 18, TextAnchor.MiddleCenter, Vector2.zero, size, SablePalette.UiText);
            RectTransform trt = text.rectTransform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.pivot = new Vector2(0.5f, 0.5f);
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            return b;
        }
    }
}
