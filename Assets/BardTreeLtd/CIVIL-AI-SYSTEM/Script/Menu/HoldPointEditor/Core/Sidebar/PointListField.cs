#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal sealed class PointListField<T> : VisualElement where T : class
    {
        public event Action<T> SelectionChanged;

        public event Action<Rect> AddClicked;

        public event Action RemoveClicked;

        readonly List<T> rows = new List<T>();
        readonly List<string> shownLabels = new List<string>();
        readonly Func<T, string> label;
        readonly Label statusLabel;
        readonly Button addButton;
        readonly Button removeButton;
        readonly ListView listView;
        readonly Label emptyHint;

        public PointListField(string title, string emptyText, Func<T, string> label, string addTooltip)
        {
            this.label = label;

            style.marginTop = 6;

            var header = new VisualElement();
            header.style.flexDirection = FlexDirection.Row;
            header.style.alignItems = Align.Center;
            Add(header);

            var titleLabel = new Label(title);
            titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            header.Add(titleLabel);

            statusLabel = new Label();
            statusLabel.style.marginLeft = 4;
            statusLabel.style.flexGrow = 1;
            statusLabel.style.flexShrink = 1;
            statusLabel.style.overflow = Overflow.Hidden;
            statusLabel.style.whiteSpace = WhiteSpace.NoWrap;
            statusLabel.style.textOverflow = TextOverflow.Ellipsis;
            statusLabel.style.color = new Color(1f, 0.78f, 0.3f);
            header.Add(statusLabel);

            addButton = new Button { text = "+", tooltip = addTooltip };
            addButton.style.minWidth = 22;
            addButton.clicked += () => AddClicked?.Invoke(addButton.worldBound);
            header.Add(addButton);

            removeButton = new Button(() => RemoveClicked?.Invoke()) { text = "−", tooltip = "Remove the selected point" };
            removeButton.style.minWidth = 22;
            header.Add(removeButton);

            listView = new ListView(rows, 18, MakeRow, BindRow)
            {
                selectionType = SelectionType.Single,
                showBorder = true,
                showAlternatingRowBackgrounds = AlternatingRowBackground.ContentOnly,
            };
            listView.style.maxHeight = 140;
            listView.style.minHeight = 40;
            listView.selectedIndicesChanged += _ =>
            {
                var index = listView.selectedIndex;

                if (index >= 0 && index < rows.Count)
                    SelectionChanged?.Invoke(rows[index]);
            };
            Add(listView);

            emptyHint = new Label(emptyText);
            emptyHint.style.minHeight = 40;
            emptyHint.style.paddingLeft = 6;
            emptyHint.style.paddingRight = 6;
            emptyHint.style.opacity = 0.6f;
            emptyHint.style.whiteSpace = WhiteSpace.Normal;
            emptyHint.style.unityTextAlign = TextAnchor.MiddleLeft;
            Add(emptyHint);

            SetRows(Array.Empty<T>(), null);
        }

        static VisualElement MakeRow()
        {
            var row = new Label();
            row.style.unityTextAlign = TextAnchor.MiddleLeft;
            row.style.paddingLeft = 4;
            row.style.overflow = Overflow.Hidden;
            row.style.whiteSpace = WhiteSpace.NoWrap;
            row.style.textOverflow = TextOverflow.Ellipsis;
            return row;
        }

        void BindRow(VisualElement row, int index)
        {
            ((Label)row).text = index < rows.Count ? label(rows[index]) : "";
        }

        // Does not raise SelectionChanged. Called on every step of a gizmo drag, so it skips work when nothing shown changed.
        public void SetRows(IEnumerable<T> values, T selected)
        {
            rows.Clear();
            rows.AddRange(values);

            var labels = rows.Select(label).ToList();

            if (!labels.SequenceEqual(shownLabels))
            {
                shownLabels.Clear();
                shownLabels.AddRange(labels);
                listView.RefreshItems();
            }

            var index = selected != null ? rows.IndexOf(selected) : -1;

            if (index != listView.selectedIndex)
            {
                listView.SetSelectionWithoutNotify(index >= 0 ? new[] { index } : Array.Empty<int>());

                if (index >= 0)
                    listView.ScrollToItem(index);
            }

            var empty = rows.Count == 0;
            listView.style.display = empty ? DisplayStyle.None : DisplayStyle.Flex;
            emptyHint.style.display = empty ? DisplayStyle.Flex : DisplayStyle.None;
            removeButton.SetEnabled(index >= 0);
        }

        public void SetStatus(string text)
        {
            statusLabel.text = text ?? "";
        }

        public void SetCanAdd(bool canAdd)
        {
            addButton.SetEnabled(canAdd);
        }
    }
}
#endif
