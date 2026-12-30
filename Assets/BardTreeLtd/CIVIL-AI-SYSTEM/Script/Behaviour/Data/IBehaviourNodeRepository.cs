using BardTreeLtd.CivilAiSystem.Civil.Objects;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public interface IBehaviourNodeRepository
    {
        void Set(BaseNode[] nodes);

        BaseNode Get(string name);

        BaseNode[] Get(System.Guid[] ids);

        BaseNode[] GetAll();

        string[] GetNames();
    }
}
