using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    public interface IPoolEntry
    {
        bool IsRequirementMet(ICharacterRequirement characterRequirement);

        GameObject Get();

        void Set(GameObject characterGameObject);

        void SetRequirement(PoolEntryRequirement[] requirements);

        PoolEntryRequirement[] GetRequirements();
    }
}
