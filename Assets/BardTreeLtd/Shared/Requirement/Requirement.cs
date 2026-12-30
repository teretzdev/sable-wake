using UnityEngine;
using System.Linq;
using BardTreeLtd.Shared.Agent;

namespace BardTreeLtd.Shared.Requirements
{
    public enum RequirementEvaluationMode
    {
        All,
        Any
    }

    [CreateAssetMenu(fileName = "Requirement", menuName = "BardTreeLtd/Requirement/Requirement", order = 1)]
    public class Requirement : ScriptableObject
    {
        public RequirementEvaluationMode mode = RequirementEvaluationMode.All;
        public ConditionStrategy[] conditions;

        public bool IsMet(IAgentService agent)
        {
            if (conditions == null || conditions.Length == 0)
                return true;

            return mode == RequirementEvaluationMode.Any
                ? conditions.Any(condition => condition != null && condition.IsMet(agent))
                : conditions.All(condition => condition == null || condition.IsMet(agent));
        }

        public bool IsMet(DialogueParticipants participants)
        {
            if (conditions == null || conditions.Length == 0)
                return true;

            bool Evaluate(ConditionStrategy condition) => condition is IParticipantAwareCondition participantAwareCondition
                ? participantAwareCondition.IsMet(participants)
                : condition.IsMet(participants.Speaker);

            return mode == RequirementEvaluationMode.Any
                ? conditions.Any(condition => condition != null && Evaluate(condition))
                : conditions.All(condition => condition == null || Evaluate(condition));
        }

        public void AddCondition(ConditionStrategy condition)
        {
            if (conditions == null)
            {
                conditions = new ConditionStrategy[1];
                conditions[0] = condition;
                return;
            }

            conditions = conditions.Append(condition).ToArray();
        }
    }
}
