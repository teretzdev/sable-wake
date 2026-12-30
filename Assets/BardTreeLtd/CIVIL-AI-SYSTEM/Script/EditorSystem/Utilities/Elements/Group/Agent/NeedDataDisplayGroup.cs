#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group
{
    public class NeedDataDisplayGroup
    {
        public static VisualElement Create(
            INeedData[] data,
            string title,
            string titleTooltip,
            string desc
        )
        {
            VisualElement element = new VisualElement();
            element.AddStyleSheets("Inspector/stylesheet.uss");

            if (title != null)
            {
                var serviceTitleElement = TextElements.CreateTextElement(title, null, titleTooltip);
                serviceTitleElement.AddClasses("title02");
                element.Add(serviceTitleElement);
            }

            if(desc != null)
            {
                var descElement = TextElements.CreateTextElement(desc);
                if(title != null)
                    descElement.AddClasses("ident02");
                element.Add(descElement);
            }

            var nodeWidegt = NeedDataWidget.Create(data);

            if (title != null)
            {
                nodeWidegt.AddClasses("ident02");
            }
            element.Add(nodeWidegt);

            return element;
        }
    }
}
#endif