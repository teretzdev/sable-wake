using BardTreeLtd.CivilAiSystem.Behaviour.Utils;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Requirements;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Requirements.Conditions
{
    [CreateAssetMenu(fileName = "ConditionCivilAgentNeedCompare", menuName = "BardTreeLtd/Civil AI/Requirement/Condition/Need/Need Compare", order = 1)]
    public class ConditionCivilAgentNeedCompare : ConditionStrategy, IParticipantAwareCondition
    {
        public string needName = string.Empty;
        public NumericComparisonOperator comparisonOperator = NumericComparisonOperator.Above;
        public float value;
        public float secondaryValue;
        public DialogueParticipantTarget target = DialogueParticipantTarget.Self;

        public bool IsMet(DialogueParticipants participants)
        {
            return IsMet(participants.Resolve(target));
        }

        public override bool IsMet(Shared.Agent.IAgentService agent)
        {
            var needData = CivilConditionHelper.FindNeed(agent, needName);
            if (needData == null)
                return false;

            return NumericComparison.Evaluate(comparisonOperator, needData.GetValue(), value, secondaryValue);
        }
    }
}
