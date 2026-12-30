#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Requirements.Conditions;
using BardTreeLtd.Shared.Requirements.Editor.Conditions;
using UnityEditor;

namespace BardTreeLtd.CivilAiSystem.Requirements.Editor.Conditions
{
    internal static class CivilConditionEditorRegistration
    {
        [InitializeOnLoadMethod]
        static void Register()
        {
            SharedAnimationConditionElementMapper.RegisterElement(
                typeof(ConditionCivilAgentStateEquals),
                (condition, parent) => ConditionCivilAgentStateEqualsElement.Create((ConditionCivilAgentStateEquals)condition, parent));

            SharedAnimationConditionElementMapper.RegisterElement(
                typeof(ConditionCivilAgentActiveBehaviourEquals),
                (condition, parent) => ConditionCivilAgentActiveBehaviourEqualsElement.Create((ConditionCivilAgentActiveBehaviourEquals)condition, parent));

            SharedAnimationConditionElementMapper.RegisterElement(
                typeof(ConditionCivilAgentNeedCompare),
                (condition, parent) => ConditionCivilAgentNeedCompareElement.Create((ConditionCivilAgentNeedCompare)condition, parent));

            SharedAnimationConditionElementMapper.RegisterElement(
                typeof(ConditionCivilAgentNeedWeightCompare),
                (condition, parent) => ConditionCivilAgentNeedWeightCompareElement.Create((ConditionCivilAgentNeedWeightCompare)condition, parent));

            SharedAnimationConditionElementMapper.RegisterElement(
                typeof(ConditionCivilAgentActiveNeedEquals),
                (condition, parent) => ConditionCivilAgentActiveNeedEqualsElement.Create((ConditionCivilAgentActiveNeedEquals)condition, parent));

            SharedAnimationConditionElementMapper.RegisterElement(
                typeof(ConditionCivilAgentHighestNeedEquals),
                (condition, parent) => ConditionCivilAgentHighestNeedEqualsElement.Create((ConditionCivilAgentHighestNeedEquals)condition, parent));

            SharedAnimationConditionElementMapper.RegisterElement(
                typeof(ConditionCivilAgentJobEquals),
                (condition, parent) => ConditionCivilAgentJobEqualsElement.Create((ConditionCivilAgentJobEquals)condition, parent));

            SharedAnimationConditionElementMapper.RegisterElement(
                typeof(ConditionCivilAgentHasAction),
                (condition, parent) => ConditionCivilAgentHasActionElement.Create((ConditionCivilAgentHasAction)condition, parent));
        }
    }
}
#endif
