#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Module;
using System;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget
{
    public static class ItemWidget
    {
        public static ListView Create(IBuildingService service, bool sceneItemsAllowed)
        {

            Func<VisualElement> makeItem = () =>
            {
                var box = new VisualElement();
                return box;
            };

            Action<VisualElement, int> bindItem = (e, i) =>
            {
                if (i > service.GetItems().Count - 1)
                    return;

                CreateRow(e, service.GetItems()[i], i);
            };

            var table = new ListView()
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Simple,
                itemsSource = service.GetItems(),
                selectionType = SelectionType.Single,
                makeItem = makeItem,
                bindItem = bindItem,
                fixedItemHeight = 20,
                showAddRemoveFooter = true,
            };

            void CreateRow(VisualElement element, Item value, int entryId)
            {
                element.Clear();
                element.AddStyleSheets("Inspector/stylesheet.uss");
                element.AddClasses("rowLayout");

                var objectSelection = ObjectElements.CreateObjectField(
                    value,
                    typeof(ItemSystem.Item),
                    value == null ? "No Item" : SettingsLoader.GetModuleSettings().GetItemNameCollection().GetKeys()[value.GetNameKey()],
                    callback => {
                        service.AddItem((Item)callback.newValue);
                        service.RemoveItem((Item)callback.previousValue);
                        EditorChangeRecorder.MarkChanged(service as UnityEngine.Object);
                    },
                    sceneItemsAllowed
                );
                objectSelection.name = "objectSelection";

                element.Insert(0, objectSelection);

            }

            return table;
        }
    }
}
#endif
