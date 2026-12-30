#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public sealed class EditableListField<T> : VisualElement
    {
        public const string RemoveLabel = "-";
        const string RemoveTooltip = "Remove";

        readonly List<T> items;
        readonly Func<T, Action<T>, VisualElement> createRow;
        readonly Func<T> createItem;
        readonly Action<T[]> onChanged;
        readonly VisualElement rows = new VisualElement();

        public EditableListField(string label, IEnumerable<T> items, Func<T, Action<T>, VisualElement> createRow,
            Func<T> createItem, Action<T[]> onChanged, string addLabel)
        {
            this.items = items != null ? new List<T>(items) : new List<T>();
            this.createRow = createRow;
            this.createItem = createItem;
            this.onChanged = onChanged;

            if (!string.IsNullOrEmpty(label))
                Add(new Label(label));

            Add(rows);
            Add(Element.CreateButton(addLabel, AddItem));
            Rebuild();
        }

        public int Count => items.Count;

        void Rebuild()
        {
            rows.Clear();

            for (var i = 0; i < items.Count; i++)
            {
                var index = i;
                var row = new VisualElement { style = { flexDirection = FlexDirection.Row } };

                var content = createRow(items[index], value =>
                {
                    items[index] = value;
                    Notify();
                });
                content.style.flexGrow = 1;
                row.Add(content);

                row.Add(Element.CreateButton(RemoveLabel, () => RemoveAt(index), RemoveTooltip));
                rows.Add(row);
            }
        }

        void AddItem()
        {
            items.Add(createItem != null ? createItem() : default);
            Rebuild();
            Notify();
        }

        void RemoveAt(int index)
        {
            items.RemoveAt(index);
            Rebuild();
            Notify();
        }

        void Notify()
        {
            onChanged?.Invoke(items.ToArray());
        }
    }
}
#endif
