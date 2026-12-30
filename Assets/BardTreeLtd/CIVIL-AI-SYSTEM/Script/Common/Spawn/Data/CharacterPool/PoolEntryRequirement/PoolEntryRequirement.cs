using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    public abstract class PoolEntryRequirement : ScriptableObject, IPoolEntryRequirement
    {
        public abstract bool IsMet(ICharacterRequirement characterRequirement);

        public abstract void Set(Properties value);

        public abstract Properties Get();
    }
}