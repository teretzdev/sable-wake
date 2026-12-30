#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Bark.Editor
{
    public static class BarkSelectorWidget
    {
        public static ListView Create(BarkSelector selector)
        {
            Func<VisualElement> makeItem = () =>
            {
                var card = new VisualElement();
                card.style.marginTop = 4;
                card.style.marginBottom = 4;
                card.style.marginLeft = 4;
                card.style.marginRight = 4;
                card.style.paddingTop = 8;
                card.style.paddingBottom = 8;
                card.style.paddingLeft = 8;
                card.style.paddingRight = 8;
                card.style.borderTopWidth = 1;
                card.style.borderBottomWidth = 1;
                card.style.borderLeftWidth = 1;
                card.style.borderRightWidth = 1;
                var border = new Color(0.15f, 0.15f, 0.15f, 0.5f);
                card.style.borderTopColor = border;
                card.style.borderBottomColor = border;
                card.style.borderLeftColor = border;
                card.style.borderRightColor = border;
                card.style.borderTopLeftRadius = 4;
                card.style.borderTopRightRadius = 4;
                card.style.borderBottomLeftRadius = 4;
                card.style.borderBottomRightRadius = 4;
                card.style.backgroundColor = new Color(0f, 0f, 0f, 0.08f);
                card.style.overflow = Overflow.Visible;
                return card;
            };

            Action<VisualElement, int> bindItem = (element, i) =>
            {
                element.Clear();
                var collection = selector.GetCollection(i);
                if (collection == null)
                {
                    element.Add(new Label("(missing bark collection)"));
                    return;
                }

                var header = new VisualElement();
                header.style.flexDirection = FlexDirection.Row;
                header.style.alignItems = Align.Center;
                header.style.marginBottom = 4;

                var rankLabel = new Label($"#{i}");
                rankLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
                rankLabel.style.minWidth = 28;
                rankLabel.style.opacity = 0.6f;

                header.Add(rankLabel);
                element.Add(header);
                element.Add(BarkCollectionElements.CollectionElement(collection));
            };

            var table = new ListView
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Animated,
                itemsSource = selector.GetCollections(),
                selectionType = SelectionType.Multiple,
                makeItem = makeItem,
                bindItem = bindItem,
                virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
                showAddRemoveFooter = true,
            };
            table.style.flexGrow = 1;

            table.itemsRemoved += items =>
            {
                foreach (object entry in items)
                {
                    if (entry is int index)
                    {
                        selector.RemoveCollection(index);
                        continue;
                    }

                    if (entry is BarkCollection collection)
                    {
                        int found = selector.GetCollections().IndexOf(collection);
                        if (found >= 0)
                        {
                            selector.RemoveCollection(found);
                            continue;
                        }
                    }

                    selector.RemoveCollection();
                }

                AssetDatabase.SaveAssets();
                table.itemsSource = selector.GetCollections();
                table.Rebuild();
            };

            table.itemsAdded += items =>
            {
                selector.AddCollection(BarkEditorAssets.CreateCollection());
                AssetDatabase.SaveAssets();
                table.itemsSource = selector.GetCollections();
                table.Rebuild();
            };

            table.itemIndexChanged += (index, newIndex) =>
            {
                selector.SwapCollection(index, newIndex);
                table.itemsSource = selector.GetCollections();
                table.Rebuild();
            };

            return table;
        }
    }
}
#endif
