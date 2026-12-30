using BardTreeLtd.Shared.Requirements;
using System;
using UnityEngine;


namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    [Serializable]
    public class FlowchartConnection
    {
        public string entryId;
        [Obsolete, SerializeField] RequirementData requirementData = null;
        [SerializeField] RequirementCollection requirementCollection = null;

        public FlowchartConnection(Guid entryIDNew, RequirementCollection data = null)
        {
            entryId = entryIDNew.ToString();
            requirementCollection = data;
        }

        public void CreateRequirementCollection()
        {
           requirementCollection = RequirementCollection.Create();
        }

        public FlowchartConnection GetConnection()
        {
            return this;
        }

        public void SetRequirementData(RequirementData newRequirementData)
        {
            requirementData = newRequirementData;
        }

        public RequirementData GetRequirementData()
        {
            return requirementData;
        }

        public void SetRequirementCollection(RequirementCollection newRequirementCollection)
        {
            requirementCollection = newRequirementCollection;
        }

        public RequirementCollection GetRequirementCollection()
        {
            return requirementCollection;
        }

        public string GetEntryID()
        {
            return entryId;
        }
    }
}
