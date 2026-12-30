#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget
{
    public static class BehaviourTreeWidget
    {

        public static ListView Create( // MultiColumnListView
            IBehaviourTreeData data,
            IModuleSettings moduleSettings,
            string[] nodeLvl
        )
        {

            Func<VisualElement> makeItem = () =>
            {
                var box = new VisualElement();
                return box;
            };

            Action<VisualElement, int> bindItem = (e, i) =>
            {
                BaseNode[] entries = data.GetNodes();

                if (entries == null || (entries.Length - 1) < i)
                    return;

                BaseNode entry = entries[i];

                string nodeName;

                if (nodeLvl.Length < i - 1)
                    nodeName = nodeLvl[i];

                CreateRow(e, entry, nodeLvl[i]);
            };

            var table = new ListView() // MultiColumnListView
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Simple,
                itemsSource = data.GetNodes(),
                selectionType = SelectionType.Single,
                makeItem = makeItem,
                bindItem = bindItem,
                fixedItemHeight = 20,
                showAddRemoveFooter = false,
            };

            void CreateRow(VisualElement element, BaseNode entry = null, string nodeName = null)
            {
                element.Clear();
                element.AddStyleSheets("Inspector/stylesheet.uss");
                element.AddClasses("rowLayoutFull");

                if (nodeName != null)
                {
                    var nodeType = TextElements.CreateTextElement($"{nodeName}: ");
                    nodeType.tooltip = entry.id.ToString();
                    nodeType.AddClasses("textOutlined");
                    element.Add(nodeType);
                }

                var id = TextElements.CreateTextElement($"{entry.id}"); // $"{entry.id.Substring(0,5)}..."
                id.tooltip = entry.id.ToString();
                id.AddClasses("textOutlined");
                element.Add(id);

                if(nodeName == "Action")
                {
                    foreach (var node in DisplayActionData((Civil.Objects.V3.Shared.Action)entry)) 
                    {
                        element.Add(node);
                    }
                }
            }

            VisualElement[] DisplayActionData(Civil.Objects.V3.Shared.Action entry)
            {
                var elements = new List<VisualElement>();

                var actionTypeCollection = Resources.Load<ActionTypeCollection>(moduleSettings.GetActionTypeCollectionRepository());

                var actionElement = TextElements.CreateTextElement(actionTypeCollection.GetActionTypeName()[entry.ActionType]);
                actionElement.AddClasses("textOutlined");
                elements.Add(actionElement);


                var itemNeededElement = TextElements.CreateTextElement(
                    entry.itemSearch.NameKey.ToString() == null ? "No Item" : SettingsLoader.GetModuleSettings().GetItemNameCollection().GetKeys()[entry.itemSearch.NameKey.Value]
                );
                itemNeededElement.AddClasses("textOutlined");
                elements.Add(itemNeededElement);

                return elements.ToArray();
            }

            return table;
        }
    }
}
#endif