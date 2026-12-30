using System;
using BardTreeLtd.CivilAiSystem.Behaviours.Data;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3
{
    [Serializable]
    public class Job : BaseNode
    {
        public string name;
        public string desc;
        public float startTime;
        public float endTime;
        public float weighting;
        public bool useGlobals;
        public bool checkIn;

        public Job()
        {
            name = "";
        }

        public Job(string name, string desc, float startTime, float endTime, Guid[] newDuties, RequirementData[] requirementDatas, bool setUseGlobals, float weighting = 0.7f, bool checkIn = true)
        {
            id = Guid.NewGuid().ToString();
            this.name = name;
            this.desc = desc;
            this.startTime = startTime;
            this.endTime = endTime;
            this.iterator = NODE_ITERATOR.IN_ORDER;
            nodeConnection = NodeConnection.SetupNodeConnections(newDuties, requirementDatas);
            useGlobals = setUseGlobals;
            this.weighting = weighting;
            this.checkIn = checkIn;
        }
    }
}
