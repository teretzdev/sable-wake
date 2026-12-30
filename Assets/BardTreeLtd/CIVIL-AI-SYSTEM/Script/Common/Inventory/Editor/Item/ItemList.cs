#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Common.Inventory.EditorElement;
using BardTreeLtd.CivilAiSystem.Common.Inventory.Menu;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.POISystem.Editor
{
    public class ItemList
    {
        VisualTreeAsset uxml;
        MultiColumnListView table;
        List<Item> data;
        ITEM_SOURCE source;

        ItemNameCollection nameCollection;
        ItemTypeCollection typeCollection;
        ItemSizeCollection sizeCollection;

        public ItemList(IModuleSettings moduleSettings, string? address = null)
        {
            var entry = address ?? "Assets/Editor Default Resources/Inspector/table.uxml";

            uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(entry);

            nameCollection = moduleSettings?.GetItemNameCollection();
            typeCollection = moduleSettings?.GetItemTypeCollection();
            sizeCollection = moduleSettings?.GetItemSizeCollection();
        }

        public VisualElement Create(List<Item> data, ITEM_SOURCE source)
        {
            VisualElement element = new VisualElement();
            Refresh(data, source);

            if (uxml != null)
            {
                uxml.CloneTree(element);
                table = element.Q<MultiColumnListView>();
            }

            table ??= CreateFallbackTable();
            if (table.parent == null)
            {
                element.Add(table);
            }

            table.itemsSource = this.data;

            table.columns["abc"].makeCell = () => new Label();
            table.columns["name"].makeCell = () => new Label();
            table.columns["type"].makeCell = () => new Label();
            table.columns["size"].makeCell = () => new Label();
            table.columns["quantity"].makeCell = () => new Label();
            table.columns["animator"].makeCell = () => new Label();
            table.columns["poi"].makeCell = () => new Label();
            table.columns["interactor"].makeCell = () => new Label();


            table.columns["abc"].bindCell = (VisualElement element, int index) =>
            {
                element.Clear();

                var button = new Button()
                {
                    text = "o"
                };
                button.clicked += () =>
                {
                    if (index < 0 || index >= this.data.Count || this.data[index] == null)
                        return;

                    var entry = this.data[index].gameObject;

                    if (this.source == ITEM_SOURCE.PROJECT)
                    {
                        while (entry.transform.parent != null)
                        {
                            entry = entry.transform.parent.gameObject;
                        }
                    }
                    Selection.activeObject = entry;
                    EditorWindowHelper.FocusInspectorWindow();
                    EditorWindowHelper.FocusProjectWindow();
                };
                element.Add(button);

                element.AddClasses("selectIcon");
                element.AddStyleSheets("Inspector/stylesheet.uss");
            };
                
            table.columns["name"].bindCell = (VisualElement element, int index) =>
                (element as Label).text = ItemElements.LookupProperty(nameCollection, this.data[index].nameKey);
            table.columns["type"].bindCell = (VisualElement element, int index) =>
                (element as Label).text = ItemElements.LookupProperty(typeCollection, this.data[index].typeKey);
            table.columns["size"].bindCell = (VisualElement element, int index) =>
                (element as Label).text = ItemElements.LookupProperty(sizeCollection, this.data[index].sizeKey);

            table.columns["quantity"].bindCell = (VisualElement element, int index) =>
                (element as Label).text = this.data[index].quanity.ToString();
            table.columns["animator"].bindCell = (VisualElement element, int index) =>
                (element as Label).text = this.data[index].animator == null ? "false" : "true";

            table.columns["poi"].bindCell = (VisualElement element, int index) =>
                (element as Label).text = this.data[index].poiCollection == null 
                ? "none" 
                : this.data[index].poiCollection.GetAllPOIs().Length.ToString();
            table.columns["interactor"].bindCell = (VisualElement element, int index) =>
                (element as Label).text = this.data[index].interactors == null 
                ? "none" 
                : this.data[index].interactors.Count.ToString();

            table.columnSortingChanged -= Reorder;
            table.columnSortingChanged += Reorder;
            table.Rebuild();

            return element;
        }

        private MultiColumnListView CreateFallbackTable()
        {
            var listView = new MultiColumnListView
            {
                fixedItemHeight = 22,
                showAlternatingRowBackgrounds = AlternatingRowBackground.ContentOnly,
                style =
                {
                    flexGrow = 1,
                    minHeight = 240
                }
            };

            listView.columns.Add(CreateTextColumn("abc", "", 36));
            listView.columns.Add(CreateTextColumn("name", "Name", 180));
            listView.columns.Add(CreateTextColumn("type", "Type", 140));
            listView.columns.Add(CreateTextColumn("size", "Size", 100));
            listView.columns.Add(CreateTextColumn("quantity", "Qty", 60));
            listView.columns.Add(CreateTextColumn("animator", "Animator", 80));
            listView.columns.Add(CreateTextColumn("poi", "POI", 60));
            listView.columns.Add(CreateTextColumn("interactor", "Interactor", 90));

            return listView;
        }

        private Column CreateTextColumn(string name, string title, int width)
        {
            return new Column
            {
                name = name,
                title = title,
                width = width,
                stretchable = true,
                sortable = name == "name"
            };
        }

        public void Refresh(List<Item> data, ITEM_SOURCE source)
        {
            this.source = source;
            this.data = (data ?? new List<Item>())
                .Where(entry => entry != null)
                .OrderBy(entry => ItemElements.LookupProperty(nameCollection, entry.nameKey))
                .ToList();

            if (table == null)
                return;

            table.itemsSource = this.data;
            table.Rebuild();
        }

        public void Filter(string filter)
        {
        }

        // Not supported in Unity 2022.3
        public void Reorder()
        {
            var sortColumn = table.sortColumnDescriptions != null ? table.sortColumnDescriptions[0] : null;

            if (sortColumn == null)
                return;

            switch (sortColumn.columnName)
            {
                case "name":
                    Debug.Log("ordering by name");
                    this.data = data.OrderBy(entry => ItemElements.LookupProperty(nameCollection, entry.nameKey)).ToList();
                    table.RefreshItems();
                    break;
            }
        }

    }
}
#endif
