#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit
{
    /// <summary>
    /// The handful of node styles that used to come from DSNodeStyles.uss.
    /// </summary>
    /// <remarks>
    /// Those sheets were keyed on class names GraphView put on its own elements, so they stopped
    /// applying the moment nodes stopped being GraphView nodes. The Dialogue system's canvas
    /// styles inline and this follows it: only five rules were ever used from that sheet, and
    /// keeping them as code puts them next to the elements they describe.
    ///
    /// Values are carried across unchanged, resolved from DSVariables.uss.
    /// </remarks>
    public static class FlowchartNodeStyles
    {
        static readonly Color NodeSurface = new Color32(0x1D, 0x1D, 0x1E, 0xFF);
        static readonly Color DataSurface = new Color32(0x21, 0x23, 0x25, 0xFF);

        /// <summary>A boxed-off section within a node body.</summary>
        public static VisualElement AsDataContainer(this VisualElement element)
        {
            element.style.backgroundColor = DataSurface;
            SetBorderRadius(element, 4);
            SetPadding(element, 8);

            return element;
        }

        /// <summary>A narrow boxed-off cell, used by the animation slots.</summary>
        public static VisualElement AsCompactDataContainer(this VisualElement element)
        {
            element.style.backgroundColor = DataSurface;
            SetBorderRadius(element, 4);
            SetPadding(element, 0);
            element.style.maxWidth = 70;

            return element;
        }

        public static VisualElement AsNodeSurface(this VisualElement element)
        {
            element.style.backgroundColor = NodeSurface;

            return element;
        }

        public static VisualElement AsNodeExtension(this VisualElement element)
        {
            element.style.backgroundColor = NodeSurface;
            SetPadding(element, 8);

            return element;
        }

        static void SetBorderRadius(VisualElement element, float radius)
        {
            element.style.borderTopLeftRadius = radius;
            element.style.borderTopRightRadius = radius;
            element.style.borderBottomLeftRadius = radius;
            element.style.borderBottomRightRadius = radius;
        }

        static void SetPadding(VisualElement element, float padding)
        {
            element.style.paddingLeft = padding;
            element.style.paddingRight = padding;
            element.style.paddingTop = padding;
            element.style.paddingBottom = padding;
        }
    }
}
#endif
