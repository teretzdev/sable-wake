using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Requirements;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Requirements.Conditions
{
    [CreateAssetMenu(fileName = "ConditionCivilAgentStateEquals", menuName = "BardTreeLtd/Civil AI/Requirement/Condition/Agent/State Equals", order = 0)]
    public class ConditionCivilAgentStateEquals : ConditionStrategy, IParticipantAwareCondition
    {
        public AI_STATE state = AI_STATE.IDLE;
        public DialogueParticipantTarget target = DialogueParticipantTarget.Self;

        public bool IsMet(DialogueParticipants participants)
        {
            return IsMet(participants.Resolve(target));
        }

        public override bool IsMet(Shared.Agent.IAgentService agent)
        {
            if (agent is not Agent.IAgentService civilAgent)
                return false;

            return civilAgent.GetAgentState().GetStatus() == state;
        }
    }
}
