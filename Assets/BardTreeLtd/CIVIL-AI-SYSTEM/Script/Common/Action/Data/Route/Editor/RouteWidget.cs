#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Actions.RouteSystem
{
    public static class RouteWidget<T>
    {
        public static ListView Create(
            IRouteAction data,
            IBuildingService buildingService,
            int routeActionId,
            EditorInspectorInterface<IBuildingService> properties
        )
        {
            ListView table = null;
            List<Vector3> nodes = new List<Vector3>(data.GetNodes());

            Func<VisualElement> makeItem = () =>
            {
                var box = new VisualElement();
                return box;
            };

            Action<VisualElement, int> bindItem = (e, i) =>
            {
                Vector3 entry = i < nodes.Count ? nodes[i] : Vector3.zero;
                CreateRow(e, entry, i);
            };

            table = new ListView()
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Simple,
                itemsSource = nodes,
                selectionType = SelectionType.Single,
                makeItem = makeItem,
                bindItem = bindItem,
                fixedItemHeight = 20,
                showAddRemoveFooter = true,
            };

            table.itemsAdded += (items) => {
                if (nodes.Count > 1)
                    nodes[nodes.Count - 1] = nodes[nodes.Count - 2];

                data = new RouteAction(nodes.ToArray());
                SaveRouteAction(data);
                table.Rebuild();
            };

            table.itemsRemoved += (items) => {
                data = new RouteAction(nodes.ToArray());
                SaveRouteAction(data);
                table.Rebuild();
            };


            void CreateRow(VisualElement element, Vector3 position, int index)
            {
                element.Clear();
                element.style.flexDirection = FlexDirection.Row;

                var indexText = TextElements.CreateTextElement($"{index}. ");
                indexText.AddClasses("verticalCentre");
                indexText.style.width = Length.Percent(10);
                element.Add(indexText);

                var vector3Element = EditorSystem.Utilities.Elements.Unity.Vector3Elements.CreateVector3(
                   position,
                   true,
                   callback =>
                   {
                       nodes[index] = callback.newValue;
                       data = new RouteAction(nodes.ToArray());
                       SaveRouteAction(data);
                   }
                );
                vector3Element.style.width = Length.Percent(55);
                element.Add(vector3Element);

                var transformElement = ObjectElements.CreateObjectField(
                   null,
                   Type.GetType("UnityEngine.Transform, UnityEngine"),
                   "",
                   callback =>
                   {
                       position = ((Transform)callback.newValue).position;
                       nodes[index] = position;
                       data = new RouteAction(nodes.ToArray());
                       SaveRouteAction(data);
                       CreateRow(element, position, index);
                   },
                   true,
                   "Use to set to the same as a transform position"
                );
                transformElement.style.width = Length.Percent(30);
                element.Add(transformElement);
            }

            void SaveRouteAction(IRouteAction routeAction)
            {
                buildingService.AddRoute(routeAction, PositiveNumberAndZero.From(routeActionId));
                properties.MarkChanged();
            }

            return table;
        }

    }
}
#endif