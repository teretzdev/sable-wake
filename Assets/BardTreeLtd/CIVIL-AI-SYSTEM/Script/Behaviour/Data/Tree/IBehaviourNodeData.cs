
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public interface IBehaviourNodeData
    {
        Iterator GetIterator();

        BaseNode GetNode();

        bool Reset();
    }
}
