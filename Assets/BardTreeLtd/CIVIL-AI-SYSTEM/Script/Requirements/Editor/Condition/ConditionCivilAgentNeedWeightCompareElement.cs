#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Requirements.Conditions;
using BardTreeLtd.Shared.Requirements;
using BardTreeLtd.Shared.Utils.Base;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Requirements.Editor.Conditions
{
    internal static class ConditionCivilAgentNeedWeightCompareElement
    {
        public static VisualElement Create(ConditionCivilAgentNeedWeightCompare condition, VisualElement parent)
        {
            var container = CivilConditionEditorHelper.CreateContainer("Need Weight Compare");

            container.Add(CivilConditionEditorHelper.CreateStringField(condition.needName, "Need Name", value =>
            {
                condition.needName = value;
                ObjectManipulation.SaveScriptableObject(condition);
            }));

            container.Add(CivilConditionEditorHelper.CreateOperatorDropdown(condition.comparisonOperator, value =>
            {
                condition.comparisonOperator = value;
                ObjectManipulation.SaveScriptableObject(condition);
            }));

            container.Add(CivilConditionEditorHelper.CreateFloatField(condition.value, "Value", value =>
            {
                condition.value = value;
                ObjectManipulation.SaveScriptableObject(condition);
            }));

            if (condition.comparisonOperator == NumericComparisonOperator.Within)
            {
                container.Add(CivilConditionEditorHelper.CreateFloatField(condition.secondaryValue, "Upper Bound", value =>
                {
                    condition.secondaryValue = value;
                    ObjectManipulation.SaveScriptableObject(condition);
                }));
            }

            container.Add(CivilConditionEditorHelper.CreateTargetDropdown(condition.target, value =>
            {
                condition.target = value;
                ObjectManipulation.SaveScriptableObject(condition);
            }));

            return container;
        }
    }
}
#endif
