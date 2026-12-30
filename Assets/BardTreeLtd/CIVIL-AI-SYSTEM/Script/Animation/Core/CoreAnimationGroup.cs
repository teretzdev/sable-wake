using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.Shared.Requirements;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Animation.Core
{
    [System.Serializable]
    [CreateAssetMenu(fileName = "CoreAnimationGroup", menuName = "BardTreeLtd/Civil AI/Animation/Core/Group", order = 1)]
    public class CoreAnimationGroup : ScriptableObject, ICoreAnimationGroup
    {
        [SerializeField] public string modeName;
        [SerializeField] public RequirementCollection requirementCollection;
        [SerializeField] public CoreAnimationSet set;
        [SerializeField] private string id;

        public CoreAnimationGroup()
        {
            modeName = "New Group";
            set = new CoreAnimationSet();
            id = Guid.NewGuid().ToString();
        }

        public bool CheckRequirement(IAgentService agent)
        {
            if (requirementCollection == null)
                return true;

            return requirementCollection.IsMet(agent);
        }

        public void Apply(IAgentService agent)
        {
            agent.GetApplicatorService().GetAnimationService().SetCoreSet(set, modeName);
        }

        public void AddRequirement(Requirement trigger)
        {
            if (requirementCollection == null)
                requirementCollection = RequirementCollection.Create(true);

            requirementCollection.Add(trigger);
        }

        public RequirementCollection GetRequirementCollection()
        {
            if(requirementCollection == null)
                requirementCollection = RequirementCollection.Create(true);

            return requirementCollection;
        }

        public ICoreAnimationSet GetAnimationSet()
        {
            return set;
        }

        public string GetUniqueId()
        {
            return id; 
        }
    }
}