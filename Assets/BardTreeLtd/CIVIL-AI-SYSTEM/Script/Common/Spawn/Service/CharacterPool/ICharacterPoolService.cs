using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.Shared.Utils.Base.Unity;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    public interface ICharacterPoolService : IScriptableObject
    {
        void Setup(ICharacterPoolData[] pools, int deafultPoolId = 0);

        ICharacterPoolData GetPool(int? id);
        IPoolEntry[] GetPossibleEntries(ICharacterRequirement characterRequirement, int? poolId = null);

        IPoolEntry[] GetAllPossibleEntries(ICharacterRequirement characterRequirement);

        ICharacterPoolData GetDefault();

        ICharacterPoolData[] GetAll();

        bool Remove(ICharacterPoolData pool);

        bool RemoveAt(PositiveNumberAndZero i);

        void Add(ICharacterPoolData pool);

        void Set(PositiveNumberAndZero i, ICharacterPoolData pool);

        void SetDefaultPool(int id);

        int GetDefaultPoolId();
    }
}