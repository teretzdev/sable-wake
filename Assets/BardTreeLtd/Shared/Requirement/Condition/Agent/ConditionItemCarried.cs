using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.Shared.Requirements.Conditions.Agent
{ 
    [CreateAssetMenu(fileName = "ConditionItemCarried", menuName = "BardTreeLtd/Requirement/Condition/Agent/Item Carried", order = 1)]
    public class ConditionItemCarried : ConditionStrategy
    {
        public NullableValueInt itemNameId;

        public override bool IsMet(IAgentService agent)
        {
            return CarriedItemConditionHelper.HasCarriedItem(agent, nameKey: itemNameId.NullableValue);
        }

    }
}
