using BardTreeLtd.Shared.Agent;
using UnityEngine;

namespace BardTreeLtd.Shared.Requirements.Conditions.Blackboard
{
    [CreateAssetMenu(fileName = "ConditionBlackboardBoolEquals", menuName = "BardTreeLtd/Requirement/Condition/Blackboard/Bool Equals", order = 1)]
    public class ConditionBlackboardBoolEquals : ConditionStrategy, IParticipantAwareCondition
    {
        public BlackboardScope scope = BlackboardScope.Agent;
        public string key = string.Empty;
        public bool expectedValue;
        public DialogueParticipantTarget target = DialogueParticipantTarget.Self;

        public override bool IsMet(IAgentService agent)
        {
            return agent?.GetBlackboardService()?.TryGetBool(scope, key, out var value) == true
                && value == expectedValue;
        }

        public bool IsMet(DialogueParticipants participants)
        {
            return IsMet(participants.Resolve(target));
        }
    }
}
