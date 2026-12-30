using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using System.Linq;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public class BehaviourTreeData : IBehaviourTreeData
    {
        IBehaviourNodeData[] nodes;

        public BehaviourTreeData(IBehaviourNodeData[] nodes)
        {
            this.nodes = nodes;
        }

        public Iterator GetIterator(int id)
        {
            return nodes[id].GetIterator();
        }

        public Iterator[] GetIterators()
        {
            return nodes.Select(node => node?.GetIterator()).ToArray();
        }

        public BaseNode GetNode(int id)
        {
            return nodes[id]?.GetNode();
        }

        public BaseNode[] GetNodes()
        {
            return nodes.Select(node => node?.GetNode()).ToArray();
        }

        public IBehaviourNodeData GetEntry(int id)
        {
            return id >= 0 && id < nodes.Length ? nodes[id] : null;
        }

        public bool Reset()
        {
            foreach (var node in nodes)
            {
                if(node.Reset() == false)
                    return false;
            }

            return true;
        }

        public bool SetEntry(int id, IBehaviourNodeData data)
        {
            if(id >= nodes.Length)
            {
                var newEntries = new IBehaviourNodeData[id + 1];
                nodes.CopyTo(newEntries, 0);
                nodes = newEntries;
            }

            nodes[id] = data;
            return true;
        }

    }
}
