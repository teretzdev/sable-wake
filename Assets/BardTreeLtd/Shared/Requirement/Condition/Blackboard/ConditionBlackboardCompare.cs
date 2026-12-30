using System;
using BardTreeLtd.Shared.Agent;
using UnityEngine;

namespace BardTreeLtd.Shared.Requirements.Conditions.Blackboard
{
    public enum BlackboardComparisonOperator
    {
        Exists,
        Equals,
        Matches,
        Within,
        Above,
        LessThan,
    }

    [CreateAssetMenu(fileName = "ConditionBlackboardCompare", menuName = "BardTreeLtd/Requirement/Condition/Blackboard/Compare", order = 1)]
    public class ConditionBlackboardCompare : ConditionStrategy, IParticipantAwareCondition
    {
        public BlackboardScope scope = BlackboardScope.Agent;
        public string key = string.Empty;
        public BlackboardValueType valueType = BlackboardValueType.String;
        public BlackboardComparisonOperator comparisonOperator = BlackboardComparisonOperator.Exists;
        public bool boolValue;
        public int intValue;
        public int secondaryIntValue;
        public float floatValue;
        public float secondaryFloatValue;
        public string stringValue = string.Empty;
        public DialogueParticipantTarget target = DialogueParticipantTarget.Self;

        public bool IsMet(DialogueParticipants participants)
        {
            return IsMet(participants.Resolve(target));
        }

        public override bool IsMet(IAgentService agent)
        {
            var blackboard = agent?.GetBlackboardService();

            if (blackboard == null || string.IsNullOrWhiteSpace(key))
                return false;

            if (comparisonOperator == BlackboardComparisonOperator.Exists)
                return blackboard.Has(scope, key);

            switch (valueType)
            {
                case BlackboardValueType.Bool:
                    return blackboard.TryGetBool(scope, key, out var boolCandidate)
                        && EvaluateBool(boolCandidate);
                case BlackboardValueType.Int:
                    return blackboard.TryGetInt(scope, key, out var intCandidate)
                        && EvaluateInt(intCandidate);
                case BlackboardValueType.Float:
                    return blackboard.TryGetFloat(scope, key, out var floatCandidate)
                        && EvaluateFloat(floatCandidate);
                case BlackboardValueType.String:
                    return blackboard.TryGetString(scope, key, out var stringCandidate)
                        && EvaluateString(stringCandidate);
                default:
                    return false;
            }
        }

        bool EvaluateBool(bool candidate)
        {
            switch (comparisonOperator)
            {
                case BlackboardComparisonOperator.Equals:
                    return candidate == boolValue;
                default:
                    return false;
            }
        }

        bool EvaluateInt(int candidate)
        {
            switch (comparisonOperator)
            {
                case BlackboardComparisonOperator.Equals:
                    return candidate == intValue;
                case BlackboardComparisonOperator.Within:
                    return candidate >= Math.Min(intValue, secondaryIntValue)
                        && candidate <= Math.Max(intValue, secondaryIntValue);
                case BlackboardComparisonOperator.Above:
                    return candidate > intValue;
                case BlackboardComparisonOperator.LessThan:
                    return candidate < intValue;
                default:
                    return false;
            }
        }

        bool EvaluateFloat(float candidate)
        {
            switch (comparisonOperator)
            {
                case BlackboardComparisonOperator.Equals:
                    return Mathf.Approximately(candidate, floatValue);
                case BlackboardComparisonOperator.Within:
                    return candidate >= Math.Min(floatValue, secondaryFloatValue)
                        && candidate <= Math.Max(floatValue, secondaryFloatValue);
                case BlackboardComparisonOperator.Above:
                    return candidate > floatValue;
                case BlackboardComparisonOperator.LessThan:
                    return candidate < floatValue;
                default:
                    return false;
            }
        }

        bool EvaluateString(string candidate)
        {
            switch (comparisonOperator)
            {
                case BlackboardComparisonOperator.Equals:
                    return string.Equals(candidate ?? string.Empty, stringValue ?? string.Empty, StringComparison.OrdinalIgnoreCase);
                case BlackboardComparisonOperator.Matches:
                    return (candidate ?? string.Empty).IndexOf(stringValue ?? string.Empty, StringComparison.OrdinalIgnoreCase) >= 0;
                default:
                    return false;
            }
        }
    }
}
