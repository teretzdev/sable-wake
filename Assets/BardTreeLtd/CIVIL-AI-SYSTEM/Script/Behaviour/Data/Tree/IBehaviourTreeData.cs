using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public interface IBehaviourTreeData 
    {
        BaseNode[] GetNodes();
        BaseNode GetNode(int id);

        Iterator[] GetIterators();
        Iterator GetIterator(int id);

        IBehaviourNodeData GetEntry(int id);

        bool SetEntry(int id, IBehaviourNodeData data);

        bool Reset(); // should clear nodes and iterator except the one in slot 0
    }
}
