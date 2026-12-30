#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.Shared.Utils.Base;
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget
{
    public static class RoomWidget
    {
        public static ListView Create(ISuiteService service, Transform parent, UnityEngine.Object owner = null)
        {
            Func<VisualElement> makeItem = () =>
            {
                var box = new VisualElement();
                box.name = "entry";
                box.style.flexDirection = FlexDirection.Row;

                var typeSelection = Element.CreateDropDownField(
                    0,
                    BuildingText.ROOM_SELECT_TYPE,
                    Enum.GetNames(typeof(ROOM_TYPE)), callback => { });
                typeSelection.name = "typeSelection";
                typeSelection.style.width = Length.Percent(40);

                var itemsCount = TextElements.CreateTextElement();
                itemsCount.name = "itemsCount";
                itemsCount.style.width = Length.Percent(30);

                var selectionButton = Element.CreateButton("Select", () => { });
                selectionButton.name = "selectionButton";
                selectionButton.AddStyleSheets("Inspector/stylesheet.uss");
                selectionButton.style.width = Length.Percent(25);

                box.Add(typeSelection);
                box.Add(itemsCount);
                box.Add(selectionButton);

                return box;
            };

            ListView table = null;

            Action<VisualElement, int> bindItem = (e, i) =>
            {
                IRoomService[] rooms = service.GetRooms();

                if (rooms == null || rooms.Length < i + 1)
                    return;

                IRoomService room = rooms[i];

                var dropdown = e.Q<DropdownField>("typeSelection");
                if (dropdown != null)
                {
                    dropdown.SetValueWithoutNotify(room.GetCurrentType().ToString());
                    dropdown.UnregisterValueChangedCallback(null);
                    dropdown.RegisterValueChangedCallback(callback =>
                    {
                        if (Enum.TryParse<ROOM_TYPE>(callback.newValue, out var newType))
                        {
                            room.SetType(newType);
                            EditorChangeRecorder.MarkChanged(room as UnityEngine.Object, owner);
                        }
                    });
                }

                var itemsText = e.Q<TextElement>("itemsCount");
                if (itemsText != null)
                {
                    int count = 0;
                    try { count = room.GetItems()?.Length ?? 0; } catch { }
                    itemsText.text = $"Items: {count}";
                }

                var selectBtn = e.Q<Button>("selectionButton");
                if (selectBtn != null)
                {
                    selectBtn.clickable = new Clickable(() =>
                    {
                        var go = room.GetGameObject();
                        if (go != null)
                        {
                            Selection.activeGameObject = go;
                            EditorGUIUtility.PingObject(go);
                        }
                    });
                }
            };

            table = new ListView()
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Simple,
                itemsSource = service.GetRooms(),
                selectionType = SelectionType.Single,
                makeItem = makeItem,
                bindItem = bindItem,
                fixedItemHeight = 20,
                showAddRemoveFooter = true,
            };

            table.itemsRemoved += (items) =>
            {
                var rooms = service.GetRooms();

                foreach (var entry in items)
                {
                    if (entry < rooms.Length)
                    {
                        var entity = rooms[entry];
                        if (service.RemoveRoom(entity))
                            ObjectManipulation.Destory(entity.GetGameObject());
                    }
                }

                EditorChangeRecorder.MarkChanged(owner);

                table.itemsSource = service.GetRooms();
                table.Rebuild();
            };

            table.itemsAdded += (items) =>
            {
                GameObject candidate = new GameObject();
                candidate.name = "New Room";
                candidate.transform.parent = parent;
                IRoomService newSet = candidate.AddComponent<RoomService>();
                newSet.Setup(new RoomData());

                service.AddRoom(newSet);

                EditorChangeRecorder.MarkChanged(newSet as UnityEngine.Object, owner);

                table.itemsSource = service.GetRooms();
                table.Rebuild();
            };

            return table;
        }
    }
}
#endif
