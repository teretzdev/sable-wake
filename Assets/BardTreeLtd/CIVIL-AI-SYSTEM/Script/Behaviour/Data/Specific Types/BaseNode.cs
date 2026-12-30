using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Menu;
using BardTreeLtd.CivilAiSystem.Behaviours.Data;
using System;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects
{
    [System.Serializable]
    public class BaseNode
    {
        public string id; // Guid - limitation with serialization in unity
        [Obsolete]public NodeConnection[] nodeConnection; // TODO: Replace in VR0.11
        public Behaviours.Data.NodeConnection[] nodeConnectionData;
        public NODE_ITERATOR iterator;
        public float globalWeighting = 0.75f;
        public float localWeighting = 0.75f; 

        public BaseNode()
        {
            id = Guid.NewGuid().ToString();
        }

        public bool SetGlobalWeighting(float value)
        {
            if(value == globalWeighting)
            {
                return false;
            }

            if(Validators.IsWithinBand(value, 0f, 1.0f))
            {
                globalWeighting = value;
                return true;
            }
            return false;
        }

        public float GetGlobalWeighting()
        {
            return globalWeighting;
        }

        public bool SetLocalWeighting(float value)
        {
            if (value == localWeighting)
            {
                return false;
            }

            if (Validators.IsWithinBand(value, 0f, 1.0f))
            {
                localWeighting = value;
                return true;
            }
            return false;
        }

        public float GetLocalWeighting()
        {
            return localWeighting;
        }
    }
}
