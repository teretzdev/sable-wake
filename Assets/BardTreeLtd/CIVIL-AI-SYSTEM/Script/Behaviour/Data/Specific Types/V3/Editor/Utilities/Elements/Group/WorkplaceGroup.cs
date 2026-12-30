#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public static class WorkplaceGroup
    {
        public static VisualElement CreateWorkPlaceStateGroup(string title,
            bool enabled,
            int numOfWorkers,
            int operatorInt,
            int subNode,
            string[] nodeList,
            EventCallback<ChangeEvent<bool>> onValueChangedEnabled,
            EventCallback<ChangeEvent<int>> onValueChangedNumOfWorkers,
            EventCallback<ChangeEvent<string>> onValueChangedOperator,
            EventCallback<ChangeEvent<string>> onValueChangedSubNode)
        {
            List<string> shortHandOp = WorkplaceStateDisplay.GetShortHandOperator();

            VisualElement element = new VisualElement();

            TextElement titleField = EditorSystem.Utilities.Elements.TextElements.CreateTextElement(title);

            VisualElement workplaceToggle = EditorSystem.Utilities.Elements.Element.CreateToggle(enabled, "Enabled", onValueChangedEnabled);

            VisualElement workplaceNumberOfWorkers = EditorSystem.Utilities.Elements.NumberElements.CreateIntElement(
                numOfWorkers, "Num of workers", onValueChangedNumOfWorkers
            );

            VisualElement operatorSelector = EditorSystem.Utilities.Elements.Element.CreateDropDownField(
                operatorInt, "Operator", shortHandOp.ToArray(), onValueChangedOperator
             );

            VisualElement subNodesElement = EditorSystem.Utilities.Elements.Element.CreateDropDownField(
                (int)subNode, "Node", nodeList, onValueChangedSubNode
            );

            element.AsDataContainer();

            element.Add(titleField);
            element.Add(workplaceToggle);
            element.Add(workplaceNumberOfWorkers);
            element.Add(operatorSelector);
            element.Add(subNodesElement);

            return element;
        }
    }

}
#endif