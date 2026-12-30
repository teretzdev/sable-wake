#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using BardTreeLtd.CivilAiSystem.Common.Actions.RouteSystem;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Civil.Building.Inspector
{
    public static class WorkplaceInspector
    {
        public static VisualElement Display(
            IBuildingService candidate,
            BuildingInspector parentInspector,
            EditorInspectorInterface<IBuildingService> properties
        )
        {
            VisualElement inspector = new VisualElement();

            var title = TextElements.CreateTextElement(BuildingText.WORKPLACE_TITLE);
            title.AddClasses("title01");
            title.AddStyleSheets("Inspector/stylesheet.uss");

            var text = TextElements.CreateTextElement(BuildingText.WORKPLACE_DESC);

            inspector.Add(title);
            inspector.Add(text);

            VisualElement parameters = new VisualElement();
            parameters.AddStyleSheets("Inspector/stylesheet.uss");

            // Work Roles
            var roleData = BuildingPositionGroup.CreateBuildingPositionGroup(
                candidate.GetAgentPositionService(),
                BuildingText.JOB_TITLE,
                BuildingText.JOB_TITLE_TOOLTIP,
                BuildingText.JOB_TEXT,
                BuildingText.JOB_TOOLTIP,
                BuildingText.JOB_PLACES,
                BuildingText.JOB_PLACES_TOOLTIP,
                new AgentPosition(null, new WorkplacePosition(), 1, null, candidate),
                candidate as UnityEngine.Object
            );
            roleData.AddClasses("groupBreak");
            parameters.Add(roleData);

            // Zones
            var zoneList = ZoneGroup.CreateZoneGroupElement(
                candidate,
                BuildingText.ZONE_TITLE,
                BuildingText.ZONE_TITLE_TOOLTIP,
                BuildingText.ZONE_ENTRY_CENTRE,
                BuildingText.ZONE_ENTRY_CENTRE_TOOLTIP
            );
            zoneList.AddClasses("groupBreak");
            parameters.Add(zoneList);

            // Routes
            var routes = RouteSystemActionElements.Create(
                candidate.GetRoute(),
                candidate,
                properties
            );
            parameters.Add(routes);

            // Owned Items
            var itemList = ItemGroupElements.CreateItemList(
                candidate,
                BuildingText.ITEM_TITLE,
                BuildingText.ITEM_TITLE_TOOLTIP,
                true
            );
            itemList.AddClasses("groupBreak");
            parameters.Add(itemList);

            inspector.Add(parameters);

            var resetButton = Element.CreateButton(
                BuildingText.BUILDING_SERVICE_RESET_BUTTON,
                () => {
                    inspector.Clear();
                    candidate.Setup(null, null);
                    parentInspector.CreateInspectorGUI();
                },
                BuildingText.BUILDING_SERVICE_RESET_TOOLTIP
            );
            resetButton.AddStyleSheets("Inspector/stylesheet.uss");
            resetButton.AddClasses("groupBreak");
            inspector.Add(resetButton);

            return inspector;
        }
    }
}
#endif
