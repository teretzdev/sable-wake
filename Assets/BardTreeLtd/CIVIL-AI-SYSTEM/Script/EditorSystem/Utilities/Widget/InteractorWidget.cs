#if UNITY_EDITOR
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget
{
    public static class InteractorWidget
    {
        public static ListView Create(List<Interactor> data, GameObject parentObj, UnityEngine.Object owner = null)
        {
            Func<VisualElement> makeItem = () =>
            {
                var box = new VisualElement();
                return box;
            };

            Action<VisualElement, int> bindItem = (e, i) =>
            {

                if (data == null)
                    data = new List<Interactor>();
                    
                if (data.Count - 1 < i)
                    return;

                Interactor entry = data[i];

                CreateRow(e, entry, i);
            };

            var table = new ListView()
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Simple,
                itemsSource = data,
                selectionType = SelectionType.Single,
                makeItem = makeItem,
                bindItem = bindItem,
                fixedItemHeight = 20,
                showAddRemoveFooter = true,
            };

            table.itemsRemoved += (items) => {
                foreach (var entry in items)
                {
                    var entity = data[entry];

                    if (entity == null)
                        return;

                    if(entity.gameObject == parentObj)
                        ObjectManipulation.Destory(entity);
                }

                EditorChangeRecorder.MarkChanged(owner);
            };

            table.itemsAdded += (items) => {
                var newItem = parentObj.AddComponent<Interactor>();
                data[data.Count - 1] = newItem;
                EditorChangeRecorder.MarkChanged(newItem, owner);
            };

            void CreateRow(VisualElement element, Interactor position, int index)
            {
                element.Clear();
                element.AddStyleSheets("Inspector/stylesheet.uss");

                var interactorElement = ObjectElements.CreateObjectField(
                   position,
                   typeof(Interactor),
                   "",
                   callback =>
                   {
                       // Assigning the parameter alone left the pick in the field and nowhere
                       // else, so the row read back as whatever the list still held.
                       position = (Interactor)callback.newValue;
                       data[index] = position;
                       EditorChangeRecorder.MarkChanged(owner);
                   },
                   true
                );
                element.Add(interactorElement);
            }
            
            return table;
        }

    }
}
#endif
