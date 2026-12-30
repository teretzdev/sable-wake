using BardTreeLtd.CivilAiSystem.Behaviour.Utils;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    public interface ICharacterRequirement
    {
        /// <summary>Legacy fallback: the role's position in the Job List. See <see cref="GetBehaviourSubTypeId"/>.</summary>
        int? GetBehaviourSubType(BehaviourType behaviourType);

        /// <summary>The role's stable id, or null when the position it came from predates role ids.</summary>
        string GetBehaviourSubTypeId(BehaviourType behaviourType);
    }
}
