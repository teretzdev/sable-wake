using System;
using System.Linq;
using BardTreeLtd.Shared.Agent;
using UnityEngine;

namespace BardTreeLtd.Shared.Requirements.Conditions.Composite
{
    public enum ConditionGroupMode
    {
        All,
        Any
    }

    [CreateAssetMenu(fileName = "ConditionGroup", menuName = "BardTreeLtd/Requirement/Condition/Group", order = 0)]
    public class ConditionGroup : ConditionStrategy, IParticipantAwareCondition
    {
        public ConditionGroupMode mode = ConditionGroupMode.All;
        public ConditionStrategy[] children;

        [NonSerialized] bool isEvaluating;

        public override bool IsMet(IAgentService agent)
        {
            return Evaluate(child => child.IsMet(agent));
        }

        public bool IsMet(DialogueParticipants participants)
        {
            return Evaluate(child => child is IParticipantAwareCondition participantAwareCondition
                ? participantAwareCondition.IsMet(participants)
                : child.IsMet(participants.Speaker));
        }

        bool Evaluate(Func<ConditionStrategy, bool> evaluate)
        {
            // Guards against a hand-authored reference cycle (this group nested inside one of its own children)
            // recursing infinitely; the flag is instance state on the shared asset, so it catches cycles that a
            // fresh per-call visited-set couldn't, without changing the ConditionStrategy contract for every condition.
            if (isEvaluating)
            {
                Debug.LogWarning($"ConditionGroup '{name}' is part of a condition reference cycle; treating it as satisfied to avoid infinite recursion.");
                return true;
            }

            if (children == null || children.Length == 0)
                return true;

            isEvaluating = true;

            try
            {
                var nonNullChildren = children.Where(child => child != null);

                return mode == ConditionGroupMode.Any
                    ? nonNullChildren.Any(evaluate)
                    : nonNullChildren.All(evaluate);
            }
            finally
            {
                isEvaluating = false;
            }
        }

        public void AddChild(ConditionStrategy child)
        {
            children = children == null
                ? new[] { child }
                : children.Append(child).ToArray();
        }
    }
}
