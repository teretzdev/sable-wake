#if UNITY_EDITOR
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget
{
    public static class SeatWidget
    {
        public static ListView Create(List<ISeatService> seatServices, GameObject gameObject, IMountService mountService)
        {

            Func<VisualElement> makeItem = () =>
            {
                var box = new VisualElement();
                return box;
            };

            Action<VisualElement, int> bindItem = (e, i) =>
            {
                if (seatServices == null || seatServices.Count < i)
                    return;

                ISeatService entry = seatServices[i];
                CreateRow(e, entry);
            };

            var table = new ListView()
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Simple,
                itemsSource = seatServices,
                selectionType = SelectionType.Single,
                makeItem = makeItem,
                bindItem = bindItem,
                fixedItemHeight = 20,
                showAddRemoveFooter = true,
            };

            table.itemsRemoved += (items) => {
                var seatService = seatServices[items.First()];
                ObjectManipulation.Destory(seatService.gameObject);
                EditorChangeRecorder.MarkChanged(mountService as UnityEngine.Object);
            };

            table.itemsAdded += (items) => {
                var newItem = new GameObject("Seat");
                newItem.transform.position = gameObject.transform.position;
                newItem.transform.SetParent(gameObject.transform);
                var seat = newItem.AddComponent<SeatService>();
                seat.Setup(new SeatData(true, null));
                mountService.RemoveSeat(null);
                mountService.AddSeat(seat);
                EditorChangeRecorder.MarkChanged(seat, mountService as UnityEngine.Object);
            };

            void CreateRow(VisualElement element, ISeatService entry)
            {
                element.Clear();

                element.AddStyleSheets("Inspector/stylesheet.uss");
                element.AddClasses("rowLayoutFull");

                var applicator = TextElements.CreateTextElement(entry.IsControlSeat() ? "Is Control Point" : "Not Control Seat");
                element.Add(applicator);

                // Select
                var selectionButton = Element.CreateButton("Select", () => {
                    Selection.activeGameObject = entry.gameObject;
                    SceneView.FrameLastActiveSceneView();
                });
                selectionButton.AddStyleSheets("Inspector/stylesheet.uss");

                element.Add(selectionButton);
            }

            return table;
        }
    }
}
#endif