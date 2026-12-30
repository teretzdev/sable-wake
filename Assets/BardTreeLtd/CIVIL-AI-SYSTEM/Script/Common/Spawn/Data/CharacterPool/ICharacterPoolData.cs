using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    public interface ICharacterPoolData : IScriptableObject
    {
        void AddCharacter(GameObject character, PoolEntryRequirement[] requirement);

        bool RemoveCharacter(IPoolEntry entry);

        IPoolEntry[] GetAll();
    }
}
