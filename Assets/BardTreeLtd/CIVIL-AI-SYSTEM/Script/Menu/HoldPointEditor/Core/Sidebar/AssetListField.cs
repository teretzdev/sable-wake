#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal sealed class AssetListField<T> : VisualElement where T : Object
    {
        public event Action<T> SelectionChanged;

        readonly List<T> entries;
        readonly Func<Object, IEnumerable<T>> resolve;
        readonly string settingsKey;
        readonly ListView listView;
        readonly Label emptyHint;

        public AssetListField(string title, string emptyText, Func<Object, IEnumerable<T>> resolve, string settingsKey)
        {
            this.resolve = resolve;
            this.settingsKey = settingsKey;
            entries = HoldPointEditorSettings.GetObjects<T>(settingsKey);

            style.marginTop = 6;

            var header = new VisualElement();
            header.style.flexDirection = FlexDirection.Row;
            header.style.alignItems = Align.Center;
            Add(header);

            var titleLabel = new Label(title);
            titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            titleLabel.style.flexGrow = 1;
            header.Add(titleLabel);

            header.Add(HeaderButton("◀", "Previous", () => Step(-1)));
            header.Add(HeaderButton("▶", "Next", () => Step(1)));
            header.Add(HeaderButton("−", "Remove the selected entry", RemoveSelected));
            header.Add(HeaderButton("Clear", "Remove every entry", ClearEntries));

            listView = new ListView(entries, 18, MakeRow, BindRow)
            {
                selectionType = SelectionType.Single,
                reorderable = true,
                showBorder = true,
                showAlternatingRowBackgrounds = AlternatingRowBackground.ContentOnly,
            };
            listView.style.maxHeight = 160;
            listView.style.minHeight = 40;
            listView.selectedIndicesChanged += _ => OnSelectionChanged();
            listView.itemIndexChanged += (_, _) => Save();
            Add(listView);

            // In the layout, not over the list: overlaid, its wrapped text ran onto the field below.
            emptyHint = new Label(emptyText);
            emptyHint.style.minHeight = 40;
            emptyHint.style.paddingLeft = 6;
            emptyHint.style.paddingRight = 6;
            emptyHint.style.paddingTop = 4;
            emptyHint.style.paddingBottom = 4;
            emptyHint.style.opacity = 0.6f;
            emptyHint.style.whiteSpace = WhiteSpace.Normal;
            emptyHint.style.unityTextAlign = TextAnchor.MiddleLeft;
            SetBorder(emptyHint, new Color(0f, 0f, 0f, 0.35f));
            Add(emptyHint);

            var picker = new ObjectField("Add")
            {
                objectType = typeof(T),
                allowSceneObjects = typeof(Component).IsAssignableFrom(typeof(T)),
                tooltip = $"Add a {ObjectNames.NicifyVariableName(typeof(T).Name)}. Drag a folder or model file onto the list to add everything inside it.",
            };
            picker.labelElement.style.minWidth = 40;
            picker.RegisterValueChangedCallback(evt =>
            {
                if (evt.newValue == null)
                    return;

                AddFrom(new[] { evt.newValue });
                picker.SetValueWithoutNotify(null);
            });
            Add(picker);

            RegisterCallback<DragUpdatedEvent>(OnDragUpdated);
            RegisterCallback<DragPerformEvent>(OnDragPerform);

            RefreshEmptyHint();
        }

        public T Selected => listView.selectedIndex >= 0 && listView.selectedIndex < entries.Count ? entries[listView.selectedIndex] : null;

        // Does not raise SelectionChanged.
        public void RestoreSelection()
        {
            if (entries.Count == 0)
                return;

            var index = entries.IndexOf(HoldPointEditorSettings.GetObject<T>(settingsKey + ".Selected"));
            listView.SetSelectionWithoutNotify(new[] { Mathf.Max(0, index) });
        }

        static Button HeaderButton(string text, string tooltip, Action onClick)
        {
            var button = new Button(onClick) { text = text, tooltip = tooltip };
            button.style.minWidth = 22;
            button.style.marginLeft = 1;
            button.style.marginRight = 1;
            return button;
        }

        static VisualElement MakeRow()
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;

            var icon = new Image();
            icon.style.width = 16;
            icon.style.height = 16;
            icon.style.marginRight = 4;
            row.Add(icon);

            var label = new Label();
            label.style.flexShrink = 1;
            label.style.overflow = Overflow.Hidden;
            label.style.whiteSpace = WhiteSpace.NoWrap;
            label.style.textOverflow = TextOverflow.Ellipsis;
            row.Add(label);

            return row;
        }

        void BindRow(VisualElement row, int index)
        {
            var entry = index < entries.Count ? entries[index] : null;

            row.Q<Image>().image = entry != null ? AssetPreview.GetMiniThumbnail(entry) : null;
            row.Q<Label>().text = entry != null ? DisplayName(entry) : "(missing)";
            row.tooltip = entry != null ? AssetDatabase.GetAssetPath(entry) : "";
        }

        static string DisplayName(T entry)
        {
            // Clips inside an FBX often share names such as "Take 001".
            var path = AssetDatabase.GetAssetPath(entry);
            var file = string.IsNullOrEmpty(path) ? null : Path.GetFileNameWithoutExtension(path);
            var name = entry is Component component ? component.gameObject.name : entry.name;

            return file != null && file != name ? $"{name}  ({file})" : name;
        }

        void OnDragUpdated(DragUpdatedEvent evt)
        {
            if (DragAndDrop.objectReferences.Any(dragged => resolve(dragged).Any()))
                DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
        }

        void OnDragPerform(DragPerformEvent evt)
        {
            DragAndDrop.AcceptDrag();
            AddFrom(DragAndDrop.objectReferences);
        }

        void AddFrom(IEnumerable<Object> objects)
        {
            T firstAdded = null;

            foreach (var entry in objects.SelectMany(resolve))
            {
                if (entry == null || entries.Contains(entry))
                    continue;

                entries.Add(entry);
                firstAdded ??= entry;
            }

            if (firstAdded == null)
                return;

            listView.RefreshItems();
            Save();
            RefreshEmptyHint();
            listView.SetSelection(entries.IndexOf(firstAdded));
        }

        void Step(int direction)
        {
            if (entries.Count == 0)
                return;

            var index = listView.selectedIndex < 0 ? 0 : (listView.selectedIndex + direction + entries.Count) % entries.Count;
            listView.SetSelection(index);
            listView.ScrollToItem(index);
        }

        void RemoveSelected()
        {
            var index = listView.selectedIndex;

            if (index < 0 || index >= entries.Count)
                return;

            entries.RemoveAt(index);
            listView.RefreshItems();
            Save();
            RefreshEmptyHint();

            // The list view reports no change when the next entry slides into the same row.
            listView.SetSelectionWithoutNotify(entries.Count > 0 ? new[] { Mathf.Min(index, entries.Count - 1) } : Array.Empty<int>());
            OnSelectionChanged();
        }

        void ClearEntries()
        {
            entries.Clear();
            listView.RefreshItems();
            listView.SetSelectionWithoutNotify(Array.Empty<int>());
            Save();
            RefreshEmptyHint();
            OnSelectionChanged();
        }

        void OnSelectionChanged()
        {
            HoldPointEditorSettings.SetObject(settingsKey + ".Selected", Selected);
            SelectionChanged?.Invoke(Selected);
        }

        void Save()
        {
            HoldPointEditorSettings.SetObjects(settingsKey, entries);
        }

        void RefreshEmptyHint()
        {
            var empty = entries.Count == 0;

            emptyHint.style.display = empty ? DisplayStyle.Flex : DisplayStyle.None;
            listView.style.display = empty ? DisplayStyle.None : DisplayStyle.Flex;
        }

        static void SetBorder(VisualElement element, Color colour)
        {
            element.style.borderLeftWidth = 1;
            element.style.borderRightWidth = 1;
            element.style.borderTopWidth = 1;
            element.style.borderBottomWidth = 1;
            element.style.borderLeftColor = colour;
            element.style.borderRightColor = colour;
            element.style.borderTopColor = colour;
            element.style.borderBottomColor = colour;
        }
    }
}
#endif
