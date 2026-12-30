#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Common;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget
{
    public static class ControllerQueueWidget
    {
        public static ListView Create(
            AIControllerQueue data
        )
        {

            Func<VisualElement> makeItem = () =>
            {
                var box = new VisualElement();
                return box;
            };

            Action<VisualElement, int> bindItem = (e, i) =>
            {
                ControllerCandidate[] entries = data.GetAll().ToArray();

                if (entries == null || (entries.Length - 1) < i)
                    return;

                ControllerCandidate entry = entries[i];

                CreateRow(e, entry);
            };

            var table = new ListView()
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Simple,
                itemsSource = data.GetAll(),
                selectionType = SelectionType.Single,
                makeItem = makeItem,
                bindItem = bindItem,
                fixedItemHeight = 20,
                showAddRemoveFooter = false,
            };


            void CreateRow(VisualElement element, ControllerCandidate entry = null)
            {
                element.Clear();
                element.AddStyleSheets("Inspector/stylesheet.uss");
                element.AddClasses("rowLayoutFull");

                var name = TextElements.CreateTextElement($"Type: {entry.GetController()}");
                name.AddClasses("textOutlined");
                element.Add(name);

                var weighting = TextElements.CreateTextElement($"Weighting: {Formatter.ConvertNormaliseToPercentage(entry.GetWeight())}");
                weighting.AddClasses("textOutlinedSpaced", "textOutlined");
                element.Add(weighting);
            }

            return table;
        }
    }
}
#endif
