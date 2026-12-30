using System;
using BardTreeLtd.CivilAiSystem.Behaviours.Data;
using BardTreeLtd.CivilAiSystem.Common.Weighting;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Needs
{
    [System.Serializable]
    public class Need : BaseNode
    {
        public string name;
        public string desc;
        public Curve weighting;
        public float[] range = new float[2];

        public Need()
        {
            name = "";
        }
        public Need(string name, string desc, Curve weighting, float lowestValue, float highestValue, Guid[] methods, RequirementData[] requirementDatas)
        {
            id = Guid.NewGuid().ToString();
            this.name = name;
            this.desc = desc;
            this.weighting = weighting == null ? new Curve(UnityEngine.AnimationCurve.EaseInOut(0, 1, 1, 0)) : weighting;
            this.range[0] = lowestValue;
            this.range[1] = highestValue;
            nodeConnection = NodeConnection.SetupNodeConnections(methods, requirementDatas);
        }

        public string GetName()
        {
            return name;
        }
    }
}
