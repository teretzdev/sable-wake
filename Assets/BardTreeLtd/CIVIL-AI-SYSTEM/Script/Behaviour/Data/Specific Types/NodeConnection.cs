using BardTreeLtd.Shared.Requirements;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Behaviours.Data
{
    [System.Serializable]
    public class NodeConnection
    {
        [SerializeReference] string guid;
        [SerializeField] RequirementCollection requirementCollection;

        public NodeConnection(string newGuid, RequirementCollection requirementCollection)
        {
            guid = newGuid;
            this.requirementCollection = requirementCollection;
        }

        public string GetGuid()
        {
            return guid;
        }


        public RequirementCollection GetRequirementData()
        {
            return requirementCollection;
        }

        public static NodeConnection[] SetupNodeConnections(System.Guid[] duties, RequirementCollection[] requirementDatas)
        {
            List<NodeConnection> dutiesImported = new List<NodeConnection>();

            if (duties != null && requirementDatas != null && duties.Length == requirementDatas.Length)
            {
                for (int i = 0; i < duties.Length; i++)
                {
                    dutiesImported.Add(new NodeConnection(duties[i].ToString(), requirementDatas[i]));
                }
            }

            return dutiesImported.ToArray();
        }

        public static NodeConnection[] SetupNodeConnections(System.Guid[] duties, BardTreeLtd.CivilAiSystem.RequirementData[] requirementDatas)
        {
            RequirementCollection[] collections = null;

            if (requirementDatas != null)
            {
                collections = new RequirementCollection[requirementDatas.Length];

                for (int i = 0; i < requirementDatas.Length; i++)
                {
                    collections[i] = RequirementCollection.Create();
                }
            }

            return SetupNodeConnections(duties, collections);
        }
    }
}
