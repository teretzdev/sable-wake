using BardTreeLtd.Shared.Utils.Base;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    [CreateAssetMenu(fileName = "Character Pool Service", menuName = "BardTreeLtd/Civil AI/Spawn/Character Pool Service", order = 2)]
    public class CharacterPoolService : ScriptableObject, ICharacterPoolService
    {
        [SerializeField] CharacterPoolDataCollection pools;
        [Tooltip("This must be less than collection length and must be positive (valuer is position of pool starting from 0) - interface is coming")]
        [SerializeField] int defaultPoolId; // Should update to positive number when migrating to 2023 Unity

        public void Reset()
        {
            pools = new();
            defaultPoolId = 0;
        }

        public void Setup(ICharacterPoolData[] pools, int deafultPoolId = 0)
        {
            this.pools = new CharacterPoolDataCollection(pools);
            this.defaultPoolId = deafultPoolId;
        }

        public IPoolEntry[] GetPossibleEntries(ICharacterRequirement characterRequirement, int? poolId = null)
        {
            if(poolId.HasValue)
                return pools.Get(PositiveNumberAndZero.From(poolId.Value))
                    .GetAll()
                    .Where(entry => entry.IsRequirementMet(characterRequirement))
                    .ToArray();

            return pools.Get(PositiveNumberAndZero.From(defaultPoolId))
                .GetAll()
                .Where(entry => entry.IsRequirementMet(characterRequirement))
                .ToArray();
        }

        public IPoolEntry[] GetAllPossibleEntries(ICharacterRequirement characterRequirement)
        {
            List<IPoolEntry> poolEntries = new List<IPoolEntry>();

            foreach(ICharacterPoolData entry in pools.GetAll())
            {
                poolEntries.AddRange(
                    entry.GetAll()
                        .Where(entry => entry != null && entry.IsRequirementMet(characterRequirement))
                        .ToArray()
                );
            }

            return poolEntries.ToArray();
        }

        public ICharacterPoolData GetPool(int? id)
        {
            if (pools == null || pools.Count == 0)
                return null;

            // A null id means "no pool preference" -- PopulationRegionService passes exactly
            // that when a region declares no pool of its own. An id past the end, or a
            // negative one, falls back the same way rather than throwing, which is what the
            // range check here was always reaching for.
            if (!id.HasValue || id.Value < 0 || id.Value >= pools.Count)
                return pools.Get(PositiveNumberAndZero.From(GetDefaultPoolId()));

            return pools.Get(PositiveNumberAndZero.From(id.Value));
        }

        public ICharacterPoolData GetDefault()
        {
            // >= not >: an index equal to Count is one past the end.
            if (pools == null || defaultPoolId >= pools.Count)
                throw new System.ArgumentOutOfRangeException("Out of range of character pool");

            return pools.Get(PositiveNumberAndZero.From(defaultPoolId));
        }

        public ICharacterPoolData[] GetAll()
        {
            return pools.GetAll().ToArray();
        }

        public bool Remove(ICharacterPoolData pool)
        {
            return pools.Remove(pool);
        }

        public void Add(ICharacterPoolData pool)
        {
            pools.Add(pool);
        }

        public bool RemoveAt(PositiveNumberAndZero i)
        {
            if(pools.Count <= i.ValueOf())
                return false;

            return pools.RemoveAt(i);
        }

        public void Set(PositiveNumberAndZero id, ICharacterPoolData poolData)
        {
            pools.Set(id, poolData);
        }

        public void SetDefaultPool(int id)
        {
            CheckValidRange(id);
            defaultPoolId = id;
        }

        public int GetDefaultPoolId()
        {
            if(defaultPoolId >= pools.Count)
                return 0;

            return defaultPoolId;
        }

        private PositiveNumberAndZero CheckValidRange(int id)
        {
            if (pools == null || id >= pools.Count)
                throw new System.ArgumentOutOfRangeException("Out of range of character pool");

            return PositiveNumberAndZero.From(id);
        }
    }
}
