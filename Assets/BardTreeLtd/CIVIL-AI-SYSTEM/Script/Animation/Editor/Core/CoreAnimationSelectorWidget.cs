#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Animation.Core;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Animation.Editor.Core
{
    public static class CoreAnimationSelectorWidget
    {
        public static ListView Create(CoreAnimationSelector animationSelector)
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
                card.style.borderTopColor = new Color(0.15f, 0.15f, 0.15f, 0.5f);
                card.style.borderBottomColor = new Color(0.15f, 0.15f, 0.15f, 0.5f);
                card.style.borderLeftColor = new Color(0.15f, 0.15f, 0.15f, 0.5f);
                card.style.borderRightColor = new Color(0.15f, 0.15f, 0.15f, 0.5f);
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
                var entry = animationSelector.GetCollection(i);
                if (entry == null)
                {
                    element.Add(new Label("(missing animation group)"));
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

                var animationGroupElement = CoreAnimationGroupElements.AnimationGroupElement(entry);
                element.Add(animationGroupElement);
            };

            var table = new ListView()
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Animated,
                itemsSource = animationSelector.GetCollections(),
                selectionType = SelectionType.Multiple,
                makeItem = makeItem,
                bindItem = bindItem,
                virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
                showAddRemoveFooter = true
            };
            table.style.flexGrow = 1;

            table.itemsRemoved += (items) => {
                foreach (object entry in items)
                {
                    if (entry is int index)
                    {
                        animationSelector.RemoveAnimationGroup(index);
                        continue;
                    }

                    var group = entry as CoreAnimationGroup;
                    if (group != null)
                    {
                        int found = animationSelector.GetCollections().IndexOf(group);
                        if (found >= 0)
                        {
                            animationSelector.RemoveAnimationGroup(found);
                            continue;
                        }
                    }

                    animationSelector.RemoveAnimationGroup();
                }

                table.Rebuild();
            };

            table.itemsAdded += (items) => {
                CoreAnimationGroup newSet = ScriptableObject.CreateInstance<CoreAnimationGroup>();

                string fileAddress = $"{SettingsLoader.GetResourceFileAddress()}/AnimationSystem/Core/Set/";
                AssetDatabase.CreateAsset(newSet, fileAddress + Guid.NewGuid().ToString() + ".asset");
                animationSelector.AddAnimationGroup(newSet);
                table.Rebuild();
            };

            table.itemIndexChanged += (index, newIndex) =>
            {
                animationSelector.SwapAnimationGroup(
                    index,
                    newIndex
                );

                table.Rebuild();
            };

            return table;
        }
    }
}
#endif
