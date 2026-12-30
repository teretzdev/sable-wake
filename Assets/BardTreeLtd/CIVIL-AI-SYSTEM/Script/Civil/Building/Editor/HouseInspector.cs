#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Civil.Building.Inspector
{
    public static class HouseInspector
    {
        public static VisualElement Display(IBuildingService candidate, BuildingInspector parentInspector, EditorInspectorInterface<IBuildingService> properties)
        {
            VisualElement inspector = new VisualElement();

            var title = TextElements.CreateTextElement(BuildingText.HOUSE_TITLE);
            title.AddClasses("title01");
            title.AddStyleSheets("Inspector/stylesheet.uss");

            var text = TextElements.CreateTextElement(BuildingText.HOUSE_DESC);

            inspector.Add(title);
            inspector.Add(text);

            VisualElement parameters = new VisualElement();
            parameters.AddStyleSheets("Inspector/stylesheet.uss");

            // Residents
            var residentsTitle = TextElements.CreateTextElement(BuildingText.HOUSE_RESIDENTS_TITLE);
            residentsTitle.AddClasses("title02", "groupBreak");
            parameters.Add(residentsTitle);

            var residentsContent = new VisualElement();
            residentsContent.AddClasses("ident01");
            residentsContent.Add(OutOfElement.CreateOutOfElement(
                candidate.GetAgentPositionService().Filled(),
                candidate.GetAgentPositionService().Max(),
                false,
                true,
                BuildingText.RESIDENT_TEXT,
                BuildingText.RESIDENT_TOOLTIP,
                null,
                callback => {
                    candidate.GetAgentPositionService().Get(0).SetSpace(callback.newValue);
                    properties.UpdateProperty<IAgentPositionService>("agentPosition", candidate.GetAgentPositionService());
                    properties.MarkChanged();
                }
            ));
            parameters.Add(residentsContent);

            // Room System
            var room = RoomServiceGroup.CreateRoomDisplay(
                candidate.GetSuiteService(),
                candidate.transform,
                BuildingText.ROOM_WIDGET_TITLE,
                BuildingText.ROOM_MODE_TOGGLE,
                BuildingText.ROOM_WIDGET_TITLE_TOOLTIP,
                BuildingText.ROOM_MODE_TOGGLE_TOOLTIP,
                candidate as UnityEngine.Object
            );
            room.AddClasses("groupBreak");
            parameters.Add(room);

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
