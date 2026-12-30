using System;
using UnityEngine;

namespace BardTreeLtd.Shared.Requirements
{
    public enum NumericComparisonOperator
    {
        Equals,
        Within,
        Above,
        LessThan,
    }

    public static class NumericComparison
    {
        public static bool Evaluate(NumericComparisonOperator comparisonOperator, float candidate, float value, float secondaryValue)
        {
            switch (comparisonOperator)
            {
                case NumericComparisonOperator.Equals:
                    return Mathf.Approximately(candidate, value);
                case NumericComparisonOperator.Within:
                    return candidate >= Mathf.Min(value, secondaryValue) && candidate <= Mathf.Max(value, secondaryValue);
                case NumericComparisonOperator.Above:
                    return candidate > value;
                case NumericComparisonOperator.LessThan:
                    return candidate < value;
                default:
                    throw new ArgumentOutOfRangeException(nameof(comparisonOperator), comparisonOperator, null);
            }
        }
    }
}
