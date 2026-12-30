#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group
{
    public class BehaviourTreeDisplayGroup
    {
        public static VisualElement Create(
            IBehaviourApplicator data,
            IModuleSettings moduleSettings,
            string title,
            string titleTooltip,
            string desc,
            string[] nodeLvl
        )
        {
            VisualElement element = new VisualElement();
            element.AddStyleSheets("Inspector/stylesheet.uss");

            if (title != null)
            {
                var serviceTitleElement = TextElements.CreateTextElement(title, null, titleTooltip);
                serviceTitleElement.AddClasses("title03");
                element.Add(serviceTitleElement);
            }

            if(desc != null)
            {
                var descElement = TextElements.CreateTextElement(desc);
                if(title != null)
                    descElement.AddClasses("ident02");
                element.Add(descElement);
            }

            var nodeWidegt = BehaviourTreeWidget.Create(data.GetState(), moduleSettings, nodeLvl);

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