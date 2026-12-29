// Shared uGUI look for Sable-Wake screens (T41 style). GarageUI, JunkyardHud, MainMenuUI and
// PauseMenu build their screens from these helpers, so all use one style: dark translucent steel
// panels with a thin amber accent line, off-white text, flat steel buttons and amber highlights.
// Also holds the menu helpers: the one EventSystem, arrow-key and Tab navigation, the amber
// keyboard-focus mark on the selected button, and the scene-load and quit hooks.
// Every colour comes from SablePalette.

using System;
using Breachline.World;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Breachline.UI
{
    public static class SableUi
    {
        public static readonly Vector2 RefResolution = new Vector2(1920f, 1080f);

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

        /// <summary>Pins a top-left anchored rect to the top-right corner of its parent, keeping its y.</summary>
        public static void PinRight(RectTransform rt, float rightMargin)
        {
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-rightMargin, rt.anchoredPosition.y);
        }

        /// <summary>Flat panel. A non-null accent colour adds a 3 px line across the top edge.</summary>
        public static GameObject Panel(Transform parent, string name, Vector2 topLeft, Vector2 size, Color color, Color? accent = null)
        {
            var go = new GameObject(name, typeof(Image));
            Rect(go, parent, topLeft, size);
            Image img = go.GetComponent<Image>();
            color.a *= accent.HasValue ? 0.55f : 0.8f; // floating: low-alpha panels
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
            Vector2 pos, Vector2 size, Color color, bool bold = false, bool wrap = false)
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
            t.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        /// <summary>Flat steel button with a palette ColorTint, a centred label and a hidden amber focus mark.</summary>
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
            cb.selectedColor = SablePalette.UiButtonHot; // keyboard focus uses the same amber as hover
            cb.disabledColor = SablePalette.UiDisabled;
            cb.colorMultiplier = 1f;
            cb.fadeDuration = 0.08f;
            b.colors = cb;
            b.onClick.AddListener(onClick);
            // Thin top edge line so the button reads as a steel plate.
            Block(go.transform, "Edge", Vector2.zero, new Vector2(size.x, 1f), SablePalette.UiLine);
            // Amber bar on the left edge: on only while a menu has the keyboard focus on this button.
            Image mark = Block(go.transform, SelectMarkName, new Vector2(0f, -2f), new Vector2(4f, size.y - 4f), SablePalette.SignalAmber);
            mark.gameObject.SetActive(false);
            text = Label(go.transform, "Label", label, 18, TextAnchor.MiddleCenter, Vector2.zero, size, SablePalette.UiText);
            RectTransform trt = text.rectTransform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.pivot = new Vector2(0.5f, 0.5f);
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            return b;
        }

        // ----- Menus (keyboard and mouse) -----

        public const string SelectMarkName = "SelectMark";

        // Scene changes and quitting go through these hooks, so edit-mode self-tests can record them.
        public static Action<string> LoadScene = DefaultLoadScene;
        public static Action QuitGame = DefaultQuit;

        public static void DefaultLoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        public static void DefaultQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        /// <summary>The scene EventSystem: EventSystem.current in play mode, a lookup when no update loop runs.</summary>
        public static EventSystem ActiveEventSystem()
        {
            EventSystem es = EventSystem.current;
            if (es == null) es = UnityEngine.Object.FindFirstObjectByType<EventSystem>();
            return es;
        }

        /// <summary>Finds or creates the one EventSystem the uGUI screens use for keyboard and mouse input.</summary>
        public static EventSystem EnsureEventSystem()
        {
            EventSystem es = ActiveEventSystem();
            if (es != null) return es;
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            return go.GetComponent<EventSystem>();
        }

        /// <summary>Gives the keyboard focus (the selected button) to a menu object.</summary>
        public static void Select(GameObject go)
        {
            EnsureEventSystem().SetSelectedGameObject(go);
        }

        public static void ClearSelection()
        {
            EventSystem es = ActiveEventSystem();
            if (es != null) es.SetSelectedGameObject(null);
        }

        /// <summary>
        /// Arrow-key navigation for a vertical menu: down moves to the next button, up to the
        /// previous one, and both wrap around at the ends. Left and right do nothing.
        /// </summary>
        public static void WireVerticalMenu(Button[] buttons, Button initial)
        {
            if (buttons == null || buttons.Length == 0) return;
            for (int i = 0; i < buttons.Length; i++)
            {
                Button b = buttons[i];
                if (b == null) continue;
                var nav = new Navigation { mode = Navigation.Mode.Explicit };
                nav.selectOnUp = buttons[(i - 1 + buttons.Length) % buttons.Length];
                nav.selectOnDown = buttons[(i + 1) % buttons.Length];
                b.navigation = nav;
            }
            Select((initial != null ? initial : buttons[0]).gameObject);
        }

        /// <summary>Turns the amber left-edge mark of a button on or off.</summary>
        public static void MarkSelected(Button button, bool on)
        {
            if (button == null) return;
            Transform mark = button.transform.Find(SelectMarkName);
            if (mark != null && mark.gameObject.activeSelf != on) mark.gameObject.SetActive(on);
        }
    }
}
