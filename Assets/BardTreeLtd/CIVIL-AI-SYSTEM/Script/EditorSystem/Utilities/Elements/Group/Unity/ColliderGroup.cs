#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group
{
    public class ColliderGroup
    {
        public static VisualElement Create(
            List<Collider> data,
            GameObject gameObject,
            string title = null,
            string titleTooltip = null,
            UnityEngine.Object owner = null
        )
        {
            VisualElement element = new VisualElement();
            element.AddStyleSheets("Inspector/stylesheet.uss");

            if (title != null)
            {
                var titleElement = TextElements.CreateTextElement(title, null, titleTooltip);
                element.Add(titleElement);
            }

            var widget = ColliderWidget.Create(data, gameObject, owner);
            widget.AddClasses("ident02");
            element.Add(widget);

            return element;
        }
    }
}
#endif