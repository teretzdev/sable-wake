using BardTreeLtd.Shared.Utils.Base.Unity;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    public interface IPoolEntryRequirement : IScriptableObject
    {
        bool IsMet(ICharacterRequirement characterRequirement);

        void Set(Properties value);

        Properties Get();
    }
}