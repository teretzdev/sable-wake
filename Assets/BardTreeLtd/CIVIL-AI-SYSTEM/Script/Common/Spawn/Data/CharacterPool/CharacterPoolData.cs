using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    [CreateAssetMenu(fileName = "New Character Pool", menuName = "BardTreeLtd/Civil AI/Spawn/Character Pool", order = 1)]
    public class CharacterPoolData : ScriptableObject, ICharacterPoolData
    {
        [SerializeReference]IPoolEntry[] entries;

        // A constructor with an optional parameter is still a one-argument constructor, so
        // ScriptableObject.CreateInstance cannot call it and entries would stay null. The
        // parameterless overload is what CreateInstance uses.
        public CharacterPoolData() : this(null) { }

        public CharacterPoolData(IPoolEntry[] entries = null)
        {
            this.entries = entries != null ? entries : new IPoolEntry[0];
        }

        public void AddCharacter(GameObject character, PoolEntryRequirement[] requirement)
        {
            IPoolEntry entry = new PoolEntry(character, requirement);
            List<IPoolEntry> poolEntries = new List<IPoolEntry>(EnsureEntries()) { entry };
            entries = poolEntries.ToArray();
        }

        public bool RemoveCharacter(IPoolEntry entry)
        {
            List<IPoolEntry> poolEntries = new List<IPoolEntry>(EnsureEntries());
            if (!poolEntries.Remove(entry)) return false;
            entries = poolEntries.ToArray();
            return true;
        }

        public IPoolEntry[] GetAll()
        {
            // TODO: Remove this check and do before run within editor
            return EnsureEntries().Where(x => x.Get() != null).ToArray();
        }

        // Assets serialised before the array had a default still deserialise with a null
        // entries field, so every accessor has to tolerate it.
        IPoolEntry[] EnsureEntries()
        {
            if (entries == null)
                entries = new IPoolEntry[0];

            return entries;
        }
    }
}