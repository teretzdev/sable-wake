#if UNITY_EDITOR
using System;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.Shared.Requirements.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Bark.Editor
{
    public static class BarkCollectionElements
    {
        public static VisualElement CollectionElement(BarkCollection collection)
        {
            var element = new VisualElement();
            element.style.flexGrow = 1;

            var name = TextElements.CreateTextField(collection.collectionName, "Name:", callback =>
            {
                collection.collectionName = callback.newValue;
                collection.MarkDirty();
            });

            var probability = NumberElements.CreateSlider(collection.probability, 0f, 1f, "Probability", callback =>
            {
                collection.probability = callback.newValue;
                collection.MarkDirty();
            });
            probability.tooltip = "Chance that a tick which reaches this collection produces a bark.";

            var cooldown = NumberElements.CreateFloatElement(collection.cooldownSeconds, "Cooldown (seconds)", callback =>
            {
                collection.cooldownSeconds = Mathf.Max(0f, callback.newValue);
                collection.MarkDirty();
            }, "Once an agent barks from this collection it waits at least this long before using it again.", 0f);

            var requirements = RequirementElements.CreateRequirementCollection(collection.GetRequirementCollection());

            var linesFoldout = Element.CreateFoldout("Lines", collapsed: false);
            linesFoldout.Add(CreateLinesList(collection));

            element.Add(name);
            element.Add(probability);
            element.Add(cooldown);
            element.Add(requirements);
            element.Add(linesFoldout);
            element.AddToClassList("ds-node__custom-data-container");

            return element;
        }

        static ListView CreateLinesList(BarkCollection collection)
        {
            Func<VisualElement> makeItem = () =>
            {
                var row = new VisualElement();
                row.style.marginBottom = 4;
                return row;
            };

            Action<VisualElement, int> bindItem = (element, i) =>
            {
                element.Clear();
                var entries = collection.entries;
                if (entries == null || i < 0 || i >= entries.Length || entries[i] == null)
                {
                    element.Add(new Label("(missing line)"));
                    return;
                }

                var entry = entries[i];

                var header = new VisualElement();
                header.style.flexDirection = FlexDirection.Row;
                header.style.alignItems = Align.Center;

                var barkField = ObjectElements.CreateObjectField(entry.bark, typeof(BarkData), "Line", callback =>
                {
                    entry.bark = callback.newValue as BarkData;
                    collection.MarkDirty();
                });
                barkField.style.flexGrow = 1;

                var weight = NumberElements.CreateFloatElement(entry.weight, "Weight", callback =>
                {
                    entry.weight = Mathf.Max(0f, callback.newValue);
                    collection.MarkDirty();
                }, "Relative chance of this line against the others in the collection.", 0f);
                weight.style.minWidth = 140;

                header.Add(barkField);
                header.Add(weight);
                element.Add(header);

                if (entry.bark != null)
                    element.Add(LineElement(entry.bark));
            };

            var list = new ListView
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Animated,
                itemsSource = collection.GetEntries(),
                selectionType = SelectionType.Single,
                makeItem = makeItem,
                bindItem = bindItem,
                virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
                showAddRemoveFooter = true,
            };

            list.itemsAdded += items =>
            {
                collection.AddEntry(BarkEditorAssets.CreateLine());
                AssetDatabase.SaveAssets();
                list.itemsSource = collection.GetEntries();
                list.Rebuild();
            };

            list.itemsRemoved += items =>
            {
                foreach (object item in items)
                {
                    if (item is int index)
                        collection.RemoveEntry(index);
                }

                AssetDatabase.SaveAssets();
                list.itemsSource = collection.GetEntries();
                list.Rebuild();
            };

            list.itemIndexChanged += (index, newIndex) =>
            {
                collection.SwapEntries(index, newIndex);
                list.itemsSource = collection.GetEntries();
                list.Rebuild();
            };

            return list;
        }

        static VisualElement LineElement(BarkData bark)
        {
            var foldout = Element.CreateFoldout("Details", collapsed: true);

            var text = TextElements.CreateTextArea(bark.text, "Text", callback =>
            {
                bark.text = callback.newValue;
                EditorUtility.SetDirty(bark);
            });

            var repeat = NumberElements.CreateFloatElement(bark.minimumRepeatSeconds, "Minimum Repeat (seconds)", callback =>
            {
                bark.minimumRepeatSeconds = Mathf.Max(0f, callback.newValue);
                EditorUtility.SetDirty(bark);
            }, "An agent will not say this exact line again within this many seconds.", 0f);

            var clip = ObjectElements.CreateObjectField(bark.audioClip, typeof(AudioClip), "Audio Clip", callback =>
            {
                bark.audioClip = callback.newValue as AudioClip;
                EditorUtility.SetDirty(bark);
            });

            foldout.Add(text);
            foldout.Add(repeat);
            foldout.Add(clip);

            return foldout;
        }
    }
}
#endif
