#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Building.Zone;
using BardTreeLtd.Shared.Utils.Editor.Unity;
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget
{
    public static class ZoneWidget
    {

        public static ListView Create(
            IZoneService data,
            string centreText = null,
            string centreTooltip = null,
            UnityEngine.Object owner = null
        )
        {

            Func<VisualElement> makeItem = () =>
            {
                var box = new VisualElement();
                return box;
            };

            Action<VisualElement, int> bindItem = (e, i) =>
            {
                if (i > data.GetZones().Length - 1)
                    data.AddZone((new ZoneData(new Vector3(0, 0, 0))));

                CreateRow(e, data.GetZone(i), i);
            };

            var table = new ListView()
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Simple,
                itemsSource = data.GetZones(),
                selectionType = SelectionType.Single,
                makeItem = makeItem,
                bindItem = bindItem,
                fixedItemHeight = 20,
                showAddRemoveFooter = true,
            };

            table.itemsRemoved += (items) => {
                var entries = data.GetZones();
                
                foreach (var entry in items)
                {
                    data.RemoveZone(entries[entry]);
                }

                EditorChangeRecorder.MarkChanged(owner);
            };

            table.itemsAdded += (items) => {
                data.AddZone(new ZoneData(new Vector3(0,0,0)));
                EditorChangeRecorder.MarkChanged(owner);
            };

            void CreateRow(VisualElement element, IZoneData value, int entryId)
            {
                element.Clear();
                element.AddStyleSheets("Inspector/stylesheet.uss");
                element.AddClasses("rowLayout");

                var characterGameObject = Vector3Elements.CreateVector3(
                   value.GetCentre(),
                   true,
                   callback =>
                   {
                       value = new ZoneData(callback.newValue);
                       data.SetZone(value, entryId);
                       EditorChangeRecorder.MarkChanged(owner);
                   },
                   centreText,
                   centreTooltip
                );
                characterGameObject.name = "characterGameObject";

                element.Insert(0, characterGameObject);

            }

            return table;
        }
    }
}
#endif
