using BardTreeLtd.CivilAiSystem.Behaviour.Utils;
using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Requirements;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Requirements.Conditions
{
    [CreateAssetMenu(fileName = "ConditionCivilAgentActiveBehaviourEquals", menuName = "BardTreeLtd/Civil AI/Requirement/Condition/Agent/Active Behaviour Equals", order = 1)]
    public class ConditionCivilAgentActiveBehaviourEquals : ConditionStrategy, IParticipantAwareCondition
    {
        public BehaviourType behaviourType = BehaviourType.Work;
        public DialogueParticipantTarget target = DialogueParticipantTarget.Self;

        public bool IsMet(DialogueParticipants participants)
        {
            return IsMet(participants.Resolve(target));
        }

        public override bool IsMet(Shared.Agent.IAgentService agent)
        {
            if (agent is not Agent.IAgentService civilAgent)
                return false;

            var activeController = civilAgent.GetControllerService()?.GetActiveController();
            return activeController != null && activeController.GetBehaviourType() == behaviourType;
        }
    }
}
