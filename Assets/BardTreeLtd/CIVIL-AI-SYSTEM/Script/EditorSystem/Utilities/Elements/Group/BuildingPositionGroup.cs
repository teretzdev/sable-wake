#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group
{
    public class BuildingPositionGroup
    {
        public static VisualElement CreateBuildingPositionGroup(
            IAgentPositionService service,
            string title,
            string titleTooltip,
            string dropdownText,
            string dropdownTooltip,
            string outOfText,
            string outOfTooltip,
            IAgentPosition newObjectTemplate,
            UnityEngine.Object owner = null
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

            var widget = BuildingPositionWidget.Create(
                service,
                dropdownText,
                dropdownTooltip,
                outOfText,
                outOfTooltip,
                newObjectTemplate,
                owner
            );
            widget.AddClasses("ident02");
            element.Add(widget);

            return element;
        }
    }
}
#endif