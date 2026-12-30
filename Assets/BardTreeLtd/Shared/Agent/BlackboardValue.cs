using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Scripting.APIUpdating;

namespace BardTreeLtd.Shared.Agent
{
    [MovedFrom(false, sourceClassName: "BlackboardSeedEntry", sourceNamespace: "BardTreeLtd.Shared.Agent")]
    [Serializable]
    public class BlackboardValue
    {
        public BlackboardScope scope = BlackboardScope.Agent;
        public string key = string.Empty;
        public BlackboardValueType valueType = BlackboardValueType.Bool;
        public bool boolValue;
        public int intValue;
        public float floatValue;
        public string stringValue = string.Empty;

        public void Apply(IBlackboardService blackboard)
        {
            if (blackboard == null || string.IsNullOrWhiteSpace(key))
                return;

            switch (valueType)
            {
                case BlackboardValueType.Bool:
                    blackboard.SetBool(scope, key, boolValue);
                    return;
                case BlackboardValueType.Int:
                    blackboard.SetInt(scope, key, intValue);
                    return;
                case BlackboardValueType.Float:
                    blackboard.SetFloat(scope, key, floatValue);
                    return;
                case BlackboardValueType.String:
                    blackboard.SetString(scope, key, stringValue);
                    return;
            }
        }

        public string GetDisplayValue()
        {
            switch (valueType)
            {
                case BlackboardValueType.Bool:
                    return boolValue.ToString();
                case BlackboardValueType.Int:
                    return intValue.ToString();
                case BlackboardValueType.Float:
                    return floatValue.ToString("0.###");
                case BlackboardValueType.String:
                    return stringValue ?? string.Empty;
                default:
                    return string.Empty;
            }
        }
    }

    [MovedFrom(false, sourceClassName: "BlackboardSeedTemplate", sourceNamespace: "BardTreeLtd.Shared.Agent")]
    [CreateAssetMenu(fileName = "BlackboardValueTemplate", menuName = "BardTreeLtd/Agent/Blackboard Value Template", order = 1)]
    public sealed class BlackboardValueTemplate : ScriptableObject
    {
        [FormerlySerializedAs("entries")]
        [SerializeField] BlackboardValue[] values = new BlackboardValue[0];

        public BlackboardValue[] GetValues()
        {
            values ??= Array.Empty<BlackboardValue>();
            return values;
        }

        public void SetValues(BlackboardValue[] nextValues)
        {
            values = nextValues ?? Array.Empty<BlackboardValue>();
        }
    }
}
