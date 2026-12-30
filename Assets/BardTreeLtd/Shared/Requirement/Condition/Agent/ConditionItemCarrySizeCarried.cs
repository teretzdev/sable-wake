using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.Shared.Requirements.Conditions.Agent
{
    [CreateAssetMenu(fileName = "ConditionItemCarrySizeCarried", menuName = "BardTreeLtd/Requirement/Condition/Agent/Item Size Carried", order = 1)]
    public class ConditionItemCarrySizeCarried : ConditionStrategy
    {
        public NullableValueInt itemSizeKey;

        public override bool IsMet(IAgentService agent)
        {
            return CarriedItemConditionHelper.HasCarriedItem(agent, sizeKey: itemSizeKey.NullableValue);
        }
    }
};
