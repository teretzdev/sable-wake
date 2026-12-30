#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group
{
    public class ZoneGroup
    {
        public static VisualElement CreateZoneGroupElement(
            IBuildingService buildingService,
            string title = null,
            string titleTooltip = null,
            string centre = null,
            string centreTooltip = null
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

            var widget = ZoneWidget.Create(
                buildingService.GetZoneService(),
                centre,
                centreTooltip,
                buildingService as UnityEngine.Object
            );
            widget.AddClasses("ident02");
            element.Add(widget);

            return element;
        }
    }
}
#endif