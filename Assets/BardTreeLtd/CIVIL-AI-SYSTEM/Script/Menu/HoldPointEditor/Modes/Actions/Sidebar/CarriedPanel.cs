#if UNITY_EDITOR
using System;
using System.Linq;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions
{
    internal sealed class CarriedPanel
    {
        readonly CarriedItems carried;
        readonly Action changed;
        readonly VisualElement rows;
        readonly HelpBox help;

        public CarriedPanel(CarriedItems carried, Action changed)
        {
            this.carried = carried;
            this.changed = changed;

            Root = new VisualElement();
            Root.Add(SidebarElements.Header("Carried"));

            rows = new VisualElement();
            Root.Add(rows);

            help = SidebarElements.Help();
            Root.Add(help);

            Refresh();
        }

        public VisualElement Root { get; }

        public void Refresh()
        {
            rows.Clear();

            foreach (var entry in carried.Entries)
                rows.Add(Field(entry));

            SidebarElements.FitFieldsToWidth(rows);
            SidebarElements.ShowHelp(help, carried.Entries.Count == 0 ? "Pick an agent with hold points to carry items in them." : null);
        }

        ObjectField Field(CarriedItems.Entry entry)
        {
            var item = HoldPointEditorSettings.GetObject<Item>(entry.Key);
            carried.Show(entry, item);

            var field = new ObjectField(Label(entry))
            {
                objectType = typeof(Item),
                allowSceneObjects = true,
                tooltip = $"An item to show in the hold point \"{entry.Source.name}\" while the action plays. It is for display only: edit its hold points in the Hold tab. Hold points added there appear here once saved.",
            };
            field.SetValueWithoutNotify(item);
            field.RegisterValueChangedCallback(evt =>
            {
                var chosen = evt.newValue as Item;

                HoldPointEditorSettings.SetObject(entry.Key, chosen);
                carried.Show(entry, chosen);
                changed();
            });

            return field;
        }

        string Label(CarriedItems.Entry entry)
        {
            var type = entry.Source.slotType;
            var name = InventoryNames.TypeName(type);

            return carried.Entries.Count(other => other.Source.slotType == type) > 1 ? $"{name} {entry.Ordinal + 1}" : name;
        }
    }
}
#endif
