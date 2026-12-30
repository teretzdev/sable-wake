using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Common.Weighting;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Iterators.NodeSystem
{
    public class Weighted : Iterator
    {
        [SerializeField]
        private INodeJoin[] nodes;

        [SerializeField]
        int position = -1;

        public Weighted()
        {
        }

        public Iterator Create()
        {
            return new Weighted();
        }

        public void AddCollection(INodeJoin[] nodesList)
        {
            nodes = Aggregator.GetInstance().OrderLocalWeightingGroup(nodesList);
        }

        public int Key()
        {
            return position;
        }

        public int GetLength()
        {
            return nodes.Length;
        }

        public INodeJoin Current()
        {
            if (position > nodes.Length - 1 || position < 0)
            {
                return null;
            }

            return nodes[position];
        }

        public INodeJoin MoveBack(IAgentService agent)
        {
            position--;

            if (position < 0)
            {
                return null;
            }

            if (nodes[position].HasRequirements()
                && nodes[position].Get().IsMet(agent))
            {
                return nodes[position];
            }

            return null;
        }

        public INodeJoin MoveNext(IAgentService agent)
        {
            position++;

            if (position > nodes.Length - 1)
            {
                return null;
            }

            if (nodes[position].HasRequirements() == false
                || nodes[position].Get().IsMet(agent))
            {
                return nodes[position];
            }

            return null;
        }

        public bool HasNext()
        {
            return position < nodes.Length - 1;
        }

        public void Reset()
        {
            position = 0;
        }
    }
}