#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.Shared.Editor.Welcome
{
    /// <summary>
    /// The Bard Tree Ltd editor palette and the shared styles built from it.
    ///
    /// Colours are the brand values used across the product marks: ground #171D1F, ink
    /// #F3F2F2 on dark and #201E1D on light, accent #F2542D. Art is always reached through
    /// serialized Texture2D references on the product/catalogue assets - never through
    /// EditorGUIUtility.Load, which resolves out of Assets/Editor Default Resources; that
    /// folder ships with every product but carries only the shared USS/UXML, not brand art.
    /// </summary>
    public static class BardTreeBrand
    {
        public static readonly Color Accent = new Color32(0xF2, 0x54, 0x2D, 0xFF);
        public static readonly Color Ground = new Color32(0x17, 0x1D, 0x1F, 0xFF);
        public static readonly Color InkOnDark = new Color32(0xF3, 0xF2, 0xF2, 0xFF);
        public static readonly Color InkOnLight = new Color32(0x20, 0x1E, 0x1D, 0xFF);

        /// <summary>The header band reads as brand ground on dark skins and brand ink on light.</summary>
        public static Color HeaderBackground =>
            EditorGUIUtility.isProSkin ? Ground : new Color32(0xE9, 0xE9, 0xE8, 0xFF);

        public static Color HeaderInk =>
            EditorGUIUtility.isProSkin ? InkOnDark : InkOnLight;

        /// <summary>Picks the mark cut for the current skin, falling back to whichever exists.</summary>
        public static Texture2D Mark(BardTreeProductInfo product)
        {
            if (product == null)
                return null;

            if (EditorGUIUtility.isProSkin)
                return product.iconDark != null ? product.iconDark : product.iconLight;

            return product.iconLight != null ? product.iconLight : product.iconDark;
        }

        static GUIStyle titleStyle;
        static GUIStyle headingStyle;
        static GUIStyle bodyStyle;
        static GUIStyle versionStyle;

        public static GUIStyle Title => titleStyle ??= new GUIStyle(EditorStyles.boldLabel)
        {
            fontSize = 20,
            alignment = TextAnchor.MiddleLeft,
            normal = { textColor = HeaderInk }
        };

        public static GUIStyle Heading => headingStyle ??= new GUIStyle(EditorStyles.boldLabel)
        {
            fontSize = 13
        };

        public static GUIStyle Body => bodyStyle ??= new GUIStyle(EditorStyles.wordWrappedLabel);

        public static GUIStyle Version => versionStyle ??= new GUIStyle(EditorStyles.miniLabel)
        {
            alignment = TextAnchor.MiddleRight
        };

        /// <summary>Body text sitting on the header band, which has its own ink colour.</summary>
        public static GUIStyle HeaderBody => headerBodyStyle ??= new GUIStyle(EditorStyles.label)
        {
            normal = { textColor = HeaderInk }
        };

        static GUIStyle headerBodyStyle;

        /// <summary>Editor skin changes invalidate the cached colours baked into the styles.</summary>
        public static void ResetStyles()
        {
            titleStyle = null;
            headingStyle = null;
            bodyStyle = null;
            versionStyle = null;
            headerBodyStyle = null;
        }

        /// <summary>A thin accent rule, used to separate the header from the body.</summary>
        public static void DrawAccentRule(float height = 2f)
        {
            var rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Height(height));
            EditorGUI.DrawRect(rect, Accent);
        }

        /// <summary>
        /// Draws a mark inside a rect, keeping the aspect and leaving the clear space the
        /// brand guide asks for (4 of 32 grid units, i.e. 12.5% of the icon width).
        /// </summary>
        public static void DrawMark(Rect rect, Texture2D mark, bool onWhitePlate = false)
        {
            if (mark == null)
                return;

            if (onWhitePlate)
                EditorGUI.DrawRect(rect, Color.white);

            var inset = rect.width * 0.125f;
            var inner = new Rect(rect.x + inset, rect.y + inset, rect.width - inset * 2f, rect.height - inset * 2f);
            GUI.DrawTexture(inner, mark, ScaleMode.ScaleToFit);
        }
    }
}
#endif
