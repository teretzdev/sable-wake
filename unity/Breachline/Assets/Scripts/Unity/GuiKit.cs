// IMGUI helpers: coloured panels, labels, buttons, bars. No textures are imported.

using System.Collections.Generic;
using UnityEngine;

namespace Breachline.UnityRuntime
{
    public static class GuiKit
    {
        private static Texture2D _white;
        private static readonly Dictionary<string, Texture2D> TexCache = new Dictionary<string, Texture2D>();
        private static readonly Dictionary<string, GUIStyle> StyleCache = new Dictionary<string, GUIStyle>();

        public static Texture2D White
        {
            get
            {
                if (_white == null)
                {
                    _white = new Texture2D(1, 1);
                    _white.SetPixel(0, 0, Color.white);
                    _white.Apply();
                }
                return _white;
            }
        }

        public static Texture2D Solid(Color c)
        {
            string key = Mathf.RoundToInt(c.r * 255) + "_" + Mathf.RoundToInt(c.g * 255) + "_" + Mathf.RoundToInt(c.b * 255) + "_" + Mathf.RoundToInt(c.a * 255);
            if (TexCache.TryGetValue(key, out var t)) return t;
            t = new Texture2D(1, 1);
            t.SetPixel(0, 0, c);
            t.Apply();
            TexCache[key] = t;
            return t;
        }

        public static void Fill(Rect r, Color c)
        {
            Color old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, White);
            GUI.color = old;
        }

        public static void Frame(Rect r, Color c, float t = 1f)
        {
            Fill(new Rect(r.x, r.y, r.width, t), c);
            Fill(new Rect(r.x, r.y + r.height - t, r.width, t), c);
            Fill(new Rect(r.x, r.y, t, r.height), c);
            Fill(new Rect(r.x + r.width - t, r.y, t, r.height), c);
        }

        public static GUIStyle Label(int size, Color color, TextAnchor anchor = TextAnchor.UpperLeft, bool bold = false, bool wrap = false)
        {
            string key = "L" + size + "_" + Mathf.RoundToInt(color.r * 255) + "_" + Mathf.RoundToInt(color.g * 255) + "_" + Mathf.RoundToInt(color.b * 255)
                + "_" + Mathf.RoundToInt(color.a * 255) + "_" + (int)anchor + "_" + (bold ? 1 : 0) + "_" + (wrap ? 1 : 0);
            if (StyleCache.TryGetValue(key, out var st)) return st;
            st = new GUIStyle();
            st.fontSize = size;
            st.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            st.alignment = anchor;
            st.wordWrap = wrap;
            st.richText = true;
            st.normal.textColor = color;
            StyleCache[key] = st;
            return st;
        }

        public static GUIStyle ButtonStyle(int size, bool primary = false)
        {
            string key = "B" + size + (primary ? "p" : "n");
            if (StyleCache.TryGetValue(key, out var st)) return st;
            st = new GUIStyle();
            st.fontSize = size;
            st.fontStyle = FontStyle.Bold;
            st.alignment = TextAnchor.MiddleCenter;
            st.normal.textColor = primary ? Pal.Bg : Pal.TextMain;
            st.hover.textColor = primary ? Pal.Bg : Pal.Accent;
            st.active.textColor = Pal.Bg;
            st.normal.background = Solid(primary ? Pal.Accent : Pal.PanelLight);
            st.hover.background = Solid(primary ? Pal.Hex("#ffc44f") : Pal.Hex("#27323e"));
            st.active.background = Solid(Pal.Accent);
            st.border = new RectOffset(0, 0, 0, 0);
            StyleCache[key] = st;
            return st;
        }

        public static void Text(Rect r, string s, int size, Color c, TextAnchor anchor = TextAnchor.UpperLeft, bool bold = false, bool wrap = false)
        {
            GUI.Label(r, s, Label(size, c, anchor, bold, wrap));
        }

        public static bool Btn(Rect r, string s, int size = 16, bool primary = false)
        {
            return GUI.Button(r, s, ButtonStyle(size, primary));
        }

        public static void Bar(Rect r, float t, Color fill, Color back)
        {
            Fill(r, back);
            float clamped = Mathf.Clamp01(t);
            if (clamped > 0f) Fill(new Rect(r.x, r.y, r.width * clamped, r.height), fill);
        }

        public static void Panel(Rect r, Color bg, Color line)
        {
            Fill(r, bg);
            Frame(r, line);
        }
    }
}
