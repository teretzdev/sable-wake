#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Actions.RouteSystem
{
    public class RouteSystemActionElements
    {
        public static VisualElement Create(
            IRouteAction[] routeActions,
            IBuildingService buildingService,
            EditorInspectorInterface<IBuildingService> properties
        )
        {
            var element = new VisualElement();
            element.AddClasses("groupBreak");

            var title = TextElements.CreateTextElement("Route");
            title.AddClasses("title02");

            var widget = new VisualElement();

            if (routeActions == null || routeActions.Length == 0)
            {
                Vector3[] array = new Vector3[] { };
                buildingService.AddRoute(new RouteAction(array));
            }

            widget.Add(RouteWidget<IRouteAction>.Create(
                buildingService.GetRoute().First(),
                buildingService,
                0,
                properties
                )
            );
            widget.AddClasses("ident02");

            element.Add(title);
            element.Add(widget);



            return element;
        }

    }
}

#endif
