using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Requirements;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Requirements.Conditions
{
    [CreateAssetMenu(fileName = "ConditionCivilAgentHasAction", menuName = "BardTreeLtd/Civil AI/Requirement/Condition/Agent/Has Action", order = 2)]
    public class ConditionCivilAgentHasAction : ConditionStrategy, IParticipantAwareCondition
    {
        public DialogueParticipantTarget target = DialogueParticipantTarget.Self;

        public bool IsMet(DialogueParticipants participants)
        {
            return IsMet(participants.Resolve(target));
        }

        public override bool IsMet(Shared.Agent.IAgentService agent)
        {
            if (agent is not Agent.IAgentService civilAgent)
                return false;

            return civilAgent.GetAgentState().HasAction();
        }
    }
}
