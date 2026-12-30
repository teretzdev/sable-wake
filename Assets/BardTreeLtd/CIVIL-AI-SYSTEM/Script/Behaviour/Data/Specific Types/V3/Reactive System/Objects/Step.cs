using BardTreeLtd.CivilAiSystem.Behaviours.Data;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using System;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Reactive
{
    [Serializable]
    public class Step : BaseNode
    {
        public string name;
        public string desc;

        public Step()
        {
            name = "";
            iterator = NODE_ITERATOR.IN_ORDER;
        }

        public Step(string name, string desc, Guid[] actions, RequirementData[] requirementDatas)
        {
            id = Guid.NewGuid().ToString();
            this.name = name;
            this.desc = desc;
            iterator = NODE_ITERATOR.IN_ORDER;
            nodeConnection = NodeConnection.SetupNodeConnections(actions, requirementDatas);
        }
    }
}
