using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.Shared.Requirements.Conditions.Agent
{
    [CreateAssetMenu(fileName = "ConditionItemTypeCarried", menuName = "BardTreeLtd/Requirement/Condition/Agent/Item Type Carried", order = 1)]
    public class ConditionItemTypeCarried : ConditionStrategy
    {
        public NullableValueInt itemTypeKey;

        public override bool IsMet(IAgentService agent)
        {
            return CarriedItemConditionHelper.HasCarriedItem(agent, typeKey: itemTypeKey.NullableValue);
        }
    }
};
