using BardTreeLtd.CivilAiSystem.Behaviour.Utils;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Requirements;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Requirements.Conditions
{
    [CreateAssetMenu(fileName = "ConditionCivilAgentJobEquals", menuName = "BardTreeLtd/Civil AI/Requirement/Condition/Work/Job Equals", order = 0)]
    public class ConditionCivilAgentJobEquals : ConditionStrategy, IParticipantAwareCondition
    {
        public string jobId = string.Empty;

        public string jobName = string.Empty;

        public DialogueParticipantTarget target = DialogueParticipantTarget.Self;

        public bool IsMet(DialogueParticipants participants)
        {
            return IsMet(participants.Resolve(target));
        }

        public override bool IsMet(Shared.Agent.IAgentService agent)
        {
            if (agent is not Agent.IAgentService civilAgent)
                return false;

            var workController = civilAgent.GetControllerService()?.GetController(BehaviourType.Work);
            if (workController?.GetState()?.GetNode(0) is not Job job)
                return false;

            if (!string.IsNullOrWhiteSpace(jobId))
                return string.Equals(job.id, jobId, System.StringComparison.Ordinal);

            return !string.IsNullOrWhiteSpace(jobName)
                && string.Equals(job.name, jobName, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
