using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.Shared.Utils.Base.Unity;
using BardTreeLtd.Shared.Requirements;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Animation.Core
{
    public interface ICoreAnimationGroup : IScriptableObject
    {
        public bool CheckRequirement(IAgentService agent);

        public void Apply(IAgentService agent);

        public void AddRequirement(Requirement trigger);

        public RequirementCollection GetRequirementCollection();

        public ICoreAnimationSet GetAnimationSet();
    }
}