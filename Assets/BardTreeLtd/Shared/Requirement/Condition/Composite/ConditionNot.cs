using System;
using BardTreeLtd.Shared.Agent;
using UnityEngine;

namespace BardTreeLtd.Shared.Requirements.Conditions.Composite
{
    [CreateAssetMenu(fileName = "ConditionNot", menuName = "BardTreeLtd/Requirement/Condition/Not", order = 1)]
    public class ConditionNot : ConditionStrategy, IParticipantAwareCondition
    {
        public ConditionStrategy child;

        [NonSerialized] bool isEvaluating;

        public override bool IsMet(IAgentService agent)
        {
            return Evaluate(() => child.IsMet(agent));
        }

        public bool IsMet(DialogueParticipants participants)
        {
            return Evaluate(() => child is IParticipantAwareCondition participantAware
                ? participantAware.IsMet(participants)
                : child.IsMet(participants.Speaker));
        }

        bool Evaluate(Func<bool> evaluate)
        {
            if (isEvaluating)
            {
                Debug.LogWarning($"ConditionNot '{name}' is part of a condition reference cycle; treating it as satisfied to avoid infinite recursion.");
                return true;
            }

            if (child == null)
                return true;

            isEvaluating = true;

            try
            {
                return !evaluate();
            }
            finally
            {
                isEvaluating = false;
            }
        }
    }
}
