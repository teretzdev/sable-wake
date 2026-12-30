#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group
{
    public class RoomServiceGroup
    {
        public static VisualElement CreateRoomDisplay(
            ISuiteService service,
            UnityEngine.Transform transform, 
            string title = null,
            string toggleText = null,
            string titleTooltip = null,
            string toggleTooltip = null,
            UnityEngine.Object owner = null
        )
        {

            VisualElement element = new VisualElement();
            element.AddStyleSheets("Inspector/stylesheet.uss");

            if (title != null)
            {
                var roomServiceTitle = TextElements.CreateTextElement(title, null, titleTooltip);
                roomServiceTitle.AddClasses("title02");
                element.Add(roomServiceTitle);
            }

            VisualElement roomWidgetContainer = new VisualElement();

            void RebuildRoomWidget()
            {
                roomWidgetContainer.Clear();
                if (service.IsEnabled())
                {
                    var roomWidget = RoomWidget.Create(service, transform, owner);
                    roomWidget.AddClasses("ident02");
                    roomWidgetContainer.Add(roomWidget);
                }
            }

            if (toggleText != null)
                element.Add(Element.CreateToggle(
                    service.IsEnabled(),
                    toggleText,
                    callback =>
                    {
                        service.SetEnabled(callback.newValue);
                        EditorChangeRecorder.MarkChanged(owner);
                        RebuildRoomWidget();
                    },
                    toggleTooltip
                ));

            RebuildRoomWidget();
            element.Add(roomWidgetContainer);

            return element;
        }
    }
}
#endif