using BardTreeLtd.Shared.Agent;
using UnityEngine;

namespace BardTreeLtd.Shared.Requirements.Conditions.Blackboard
{
    [CreateAssetMenu(fileName = "ConditionBlackboardIntAtLeast", menuName = "BardTreeLtd/Requirement/Condition/Blackboard/Int At Least", order = 1)]
    public class ConditionBlackboardIntAtLeast : ConditionStrategy, IParticipantAwareCondition
    {
        public BlackboardScope scope = BlackboardScope.Agent;
        public string key = string.Empty;
        public int minimumValue;
        public DialogueParticipantTarget target = DialogueParticipantTarget.Self;

        public override bool IsMet(IAgentService agent)
        {
            return agent?.GetBlackboardService()?.TryGetInt(scope, key, out var value) == true
                && value >= minimumValue;
        }

        public bool IsMet(DialogueParticipants participants)
        {
            return IsMet(participants.Resolve(target));
        }
    }
}
