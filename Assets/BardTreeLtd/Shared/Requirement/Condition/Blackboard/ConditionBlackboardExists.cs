using BardTreeLtd.Shared.Agent;
using UnityEngine;

namespace BardTreeLtd.Shared.Requirements.Conditions.Blackboard
{
    [CreateAssetMenu(fileName = "ConditionBlackboardExists", menuName = "BardTreeLtd/Requirement/Condition/Blackboard/Exists", order = 1)]
    public class ConditionBlackboardExists : ConditionStrategy, IParticipantAwareCondition
    {
        public BlackboardScope scope = BlackboardScope.Agent;
        public string key = string.Empty;
        public DialogueParticipantTarget target = DialogueParticipantTarget.Self;

        public override bool IsMet(IAgentService agent)
        {
            return agent?.GetBlackboardService()?.Has(scope, key) == true;
        }

        public bool IsMet(DialogueParticipants participants)
        {
            return IsMet(participants.Resolve(target));
        }
    }
}
