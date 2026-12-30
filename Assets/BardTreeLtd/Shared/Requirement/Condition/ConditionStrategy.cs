using BardTreeLtd.Shared.Agent;
using UnityEngine;

namespace BardTreeLtd.Shared.Requirements
{
    public abstract class ConditionStrategy : ScriptableObject, IConditionStrategy
    {
        public abstract bool IsMet(IAgentService agent);
    }
}