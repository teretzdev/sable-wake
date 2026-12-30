
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public class BehaviourNodeData : IBehaviourNodeData
    {
        readonly BaseNode node;
        readonly Iterator iterator;

        public BehaviourNodeData(BaseNode node, Iterator iterator)
        {
            this.node = node;
            this.iterator = iterator;
        }

        public Iterator GetIterator()
        {
            return iterator;
        }

        public BaseNode GetNode()
        {
            return node;
        }

        public bool Reset()
        {
            if(iterator != null)
                iterator.Reset();
            
            return true;
        }
    }
}
