using System;
using UnityEngine;

namespace BardTreeLtd.Shared.Agent
{
    [Serializable]
    public enum BlackboardMutationType
    {
        Set,
        Increment,
        Remove,
    }

    [Serializable]
    public enum BlackboardValueType
    {
        Bool,
        Int,
        Float,
        String,
    }

    [Serializable]
    public class BlackboardEffect
    {
        public BlackboardScope scope = BlackboardScope.Agent;
        public string key = string.Empty;
        public BlackboardMutationType mutationType = BlackboardMutationType.Set;
        public BlackboardValueType valueType = BlackboardValueType.Bool;
        public bool boolValue;
        public int intValue;
        public float floatValue;
        public string stringValue = string.Empty;
        public DialogueParticipantTarget target = DialogueParticipantTarget.Self;

        public void Apply(DialogueParticipants participants)
        {
            Apply(participants.Resolve(target));
        }

        public void Apply(IAgentService agent)
        {
            var blackboard = agent?.GetBlackboardService();

            if (blackboard == null || string.IsNullOrWhiteSpace(key))
                return;

            switch (mutationType)
            {
                case BlackboardMutationType.Remove:
                    blackboard.Remove(scope, key);
                    return;
                case BlackboardMutationType.Increment:
                    blackboard.Increment(scope, key, intValue);
                    return;
                case BlackboardMutationType.Set:
                    ApplySet(blackboard);
                    return;
            }
        }

        void ApplySet(IBlackboardService blackboard)
        {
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
    }
}
