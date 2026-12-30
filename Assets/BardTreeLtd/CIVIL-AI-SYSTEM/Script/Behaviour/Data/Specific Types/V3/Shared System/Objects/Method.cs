using System;
using BardTreeLtd.CivilAiSystem.Behaviours.Data;
using BardTreeLtd.CivilAiSystem.Interrupt;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared
{
    [Serializable]
    public class Method : BaseNode, IEventBranchNode
    {
        public string name;
        public string desc;
        public float[] range = new float[2];
        public float affect;

        public InterruptKind eventKind;

        public InterruptKind GetEventKind()
        {
            return eventKind;
        }

        public Method()
        {
            name = "";
        }

        public Method(string name, string desc, float lowestValue, float highestValue, float affect, Guid[] methods, RequirementData[] requirementDatas)
        {
            id = Guid.NewGuid().ToString();
            this.name = name;
            this.desc = desc;
            this.range[0] = lowestValue;
            this.range[1] = highestValue;
            this.affect = affect;
            nodeConnection = NodeConnection.SetupNodeConnections(methods, requirementDatas);
        }
    }
}
