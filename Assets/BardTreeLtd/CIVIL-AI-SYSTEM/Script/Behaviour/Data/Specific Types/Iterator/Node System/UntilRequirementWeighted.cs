using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Common.Weighting;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Iterators.NodeSystem
{
    public class UntilRequirementWeighted : Iterator
    {
        [SerializeField]
        private INodeJoin[] nodes;

        [SerializeField]
        int position = -1;

        public UntilRequirementWeighted()
        {

        }

        public Iterator Create()
        {
            return new UntilRequirementWeighted();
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
            do
            {
                position--;

                if (position > nodes.Length - 1 || position < 0)
                {
                    return null;
                }

                if (nodes[position].HasRequirements()
                && nodes[position].Get().IsMet(agent))
                {
                    return nodes[position];
                }

            } while (position > 0);

            return null;
        }

        public INodeJoin MoveNext(IAgentService agent)
        {
            do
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

            } while (position < nodes.Length);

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