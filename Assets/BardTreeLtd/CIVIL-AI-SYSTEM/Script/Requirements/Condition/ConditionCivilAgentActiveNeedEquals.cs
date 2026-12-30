using BardTreeLtd.CivilAiSystem.Behaviour.Utils;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Requirements;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Requirements.Conditions
{
    [CreateAssetMenu(fileName = "ConditionCivilAgentActiveNeedEquals", menuName = "BardTreeLtd/Civil AI/Requirement/Condition/Need/Active Need Equals", order = 3)]
    public class ConditionCivilAgentActiveNeedEquals : ConditionStrategy, IParticipantAwareCondition
    {
        public string needName = string.Empty;
        public DialogueParticipantTarget target = DialogueParticipantTarget.Self;

        public bool IsMet(DialogueParticipants participants)
        {
            return IsMet(participants.Resolve(target));
        }

        public override bool IsMet(Shared.Agent.IAgentService agent)
        {
            if (agent is not Agent.IAgentService civilAgent || string.IsNullOrWhiteSpace(needName))
                return false;

            if (civilAgent.GetControllerService()?.GetController(BehaviourType.Need) is not NeedBehaviourApplicator needApplicator)
                return false;

            var active = needApplicator.GetNeedService()?.GetActive();
            return active != null && string.Equals(active.GetName(), needName, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
