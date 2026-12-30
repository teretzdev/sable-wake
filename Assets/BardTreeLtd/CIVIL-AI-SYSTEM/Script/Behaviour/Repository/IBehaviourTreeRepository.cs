using BardTreeLtd.CivilAiSystem.Civil.Objects;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public interface IBehaviourTreeRepository
    {
        bool Load(string address);

        IBehaviourNodeRepository GetNodeList(string type);

        BaseNode GetNodeById(string id, string type);

        string[] GetTreeTypeOrdered();

    }
}
