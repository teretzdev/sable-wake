using System;
using BardTreeLtd.Shared.Utils.Base.Unity;

namespace BardTreeLtd.CivilAiSystem
{
    [Serializable]
    public class WorkPlaceStateRequirment
    {
        bool enabled;
        int numberOfWorkers;
        OPERATORS op;
        BardTreeLtd.CivilAiSystem.Civil.Objects.BaseNode subNode;

        public bool isEnabled() => enabled;
        public void setEnable(bool value) => enabled = value;
        public int getNumberOfWorkers() => numberOfWorkers;
        public void setNumberOfWorkers(int value) => numberOfWorkers = value;
        public OPERATORS getOperator() => op;
        public void setOperator(int value) => op = (OPERATORS)value;
        public BardTreeLtd.CivilAiSystem.Civil.Objects.BaseNode GetSubNode() => subNode;
        public void SetSubNode(BardTreeLtd.CivilAiSystem.Civil.Objects.BaseNode value) => subNode = value;
    }

    [Serializable]
    public class RequirementGeneral : RequirementData
    {
        public TimeWindow timeWindow;
        public NullableValueInt itemNeeded = new NullableValueInt(null);
        public WorkPlaceStateRequirment workPlaceStateRequirment;
        public string nodeType;

        public RequirementGeneral(TimeWindow timeWindow, int? itemNeeded, WorkPlaceStateRequirment workPlaceStateRequirment, string nodeType)
        {
            this.timeWindow = timeWindow;
            this.itemNeeded = new NullableValueInt(itemNeeded);
            this.workPlaceStateRequirment = workPlaceStateRequirment;
            this.nodeType = nodeType;
        }
    }

    [Serializable]
    public class RequirementNeed : RequirementData
    {
        public float[] band = new float[2];
        public float[] maxBand = new float[2];
        public NullableValueInt itemType = new NullableValueInt(null);
        public bool onlyOwned = true;

        public RequirementNeed(float min, float max)
        {
            band[0] = min;
            band[1] = max;
            maxBand[0] = min;
            maxBand[1] = max;
        }
    }
}
