#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group
{
    public class ControllerQueueGroup
    {
        public static VisualElement Create(
            AIControllerQueue aiControllerQueue,
            string title,
            string titleTooltip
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

            var controllerQueueWidget = ControllerQueueWidget.Create(aiControllerQueue);

            if (title != null)
            {
                controllerQueueWidget.AddClasses("ident02");
            }
            element.Add(controllerQueueWidget);

            return element;
        }
    }
}
#endif
