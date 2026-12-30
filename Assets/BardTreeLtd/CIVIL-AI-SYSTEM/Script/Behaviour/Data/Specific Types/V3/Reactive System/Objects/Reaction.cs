using BardTreeLtd.CivilAiSystem.Behaviours.Data;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Interrupt;
using System;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Reactive
{
    [Serializable]
    public class Reaction : BaseNode, IEventBranchNode
    {
        public string name;
        public string desc;
        public InterruptKind kind;

        public Reaction()
        {
            name = "";
            iterator = NODE_ITERATOR.IN_ORDER;
        }

        public Reaction(string name, string desc, InterruptKind kind, Guid[] steps, RequirementData[] requirementDatas)
        {
            id = Guid.NewGuid().ToString();
            this.name = name;
            this.desc = desc;
            this.kind = kind;
            iterator = NODE_ITERATOR.IN_ORDER;
            nodeConnection = NodeConnection.SetupNodeConnections(steps, requirementDatas);
        }

        public string GetName()
        {
            return name;
        }

        public InterruptKind GetEventKind()
        {
            return kind;
        }
    }
}
