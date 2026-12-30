using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    // [Serializable] and a parameterless constructor are both required for CharacterPoolData's
    // [SerializeReference] entries array. Without them Unity drops every entry on save, so a
    // character pool asset reloads empty.
    [Serializable]
    public class PoolEntry : IPoolEntry
    {
        public GameObject characterGameObject;
        [SerializeField]PoolEntryRequirement[] poolEntryRequirements;

        public PoolEntry()
        {
            poolEntryRequirements = Array.Empty<PoolEntryRequirement>();
        }

        public PoolEntry(GameObject characterGameObject, PoolEntryRequirement[] poolEntryRequirements)
        {
            this.characterGameObject = characterGameObject;
            this.poolEntryRequirements = poolEntryRequirements;
        }

        public GameObject Get()
        {
            return characterGameObject;
        }

        public void Set(GameObject characterGameObject)
        {
            this.characterGameObject = characterGameObject;
        }

        public bool IsRequirementMet(ICharacterRequirement characterRequirement)
        {
            if (poolEntryRequirements == null || poolEntryRequirements.Length == 0 || poolEntryRequirements[0] == null)
                return true;

            foreach(var poolEntryRequirement in poolEntryRequirements)
            {
                if (!poolEntryRequirement.IsMet(characterRequirement))
                    return false;
            }

            return true;
        }

        public void SetRequirement(PoolEntryRequirement[] requirements)
        {
            poolEntryRequirements = requirements;
        }

        public PoolEntryRequirement[] GetRequirements()
        {
            poolEntryRequirements ??= new PoolEntryRequirement[0];

            return poolEntryRequirements;
        }
    }
}
