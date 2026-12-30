#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using System;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget
{
    public static class NeedDataWidget
    {
        public static ListView Create(
            INeedData[] entries
        )
        {

            Func<VisualElement> makeItem = () =>
            {
                var box = new VisualElement();
                return box;
            };

            Action<VisualElement, int> bindItem = (e, i) =>
            {

                if (entries == null || (entries.Length - 1) < i)
                    return;

                INeedData entry = entries[i];


                CreateRow(e, entry);
            };

            var table = new ListView()
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Simple,
                itemsSource = entries,
                selectionType = SelectionType.Single,
                makeItem = makeItem,
                bindItem = bindItem,
                fixedItemHeight = 20,
                showAddRemoveFooter = false,
            };


            void CreateRow(VisualElement element, INeedData entry = null)
            {
                element.Clear();
                element.AddStyleSheets("Inspector/stylesheet.uss");
                element.AddClasses("rowLayoutFull");

                var name = TextElements.CreateTextElement($"{entry.GetName()}: ");
                name.AddClasses("textOutlined");
                element.Add(name);

                var value = TextElements.CreateTextElement(
                    $"{Formatter.RemoveDecimalPlace(entry.GetValue())}/{Formatter.RemoveDecimalPlace(entry.GetMaxValue())}"
                );
                value.AddClasses("textOutlined");
                element.Add(value);

                var weight = TextElements.CreateTextElement($"({Formatter.ConvertNormaliseToPercentage(entry.GetWeight())})");
                weight.AddClasses("textOutlined");
                element.Add(weight);
            }

            return table;
        }
    }
}
#endif