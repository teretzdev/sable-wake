using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviours;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Iterators.NodeSystem
{
    public class RandomUniqueOrder : Iterator
    {
        [SerializeField] private INodeJoin[] nodes;
        [SerializeField] private List<INodeJoin> nodesLeft;

        [SerializeField] int position = -1;
        [SerializeField] INodeJoin previous;
        [SerializeField] INodeJoin current;

        public RandomUniqueOrder()
        {
        }

        public Iterator Create()
        {
            return new RandomUniqueOrder();
        }
        public void AddCollection(INodeJoin[] nodesList)
        {
            nodes = nodesList;
            nodesLeft = new List<INodeJoin>(nodesList);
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
            if (nodes[position].HasRequirements()
                && nodes[position].Get().IsMet(agent))
            {
                return previous;
            }

            return null;
        }

        public INodeJoin MoveNext(IAgentService agent)
        {
            if(current != null)
            {
                previous = current;
            }

            if (nodesLeft.Count > 0)
            {
                position = Random.Range(0, nodesLeft.Count - 1);

                INodeJoin candidate = nodesLeft[position];
                current = candidate;
                nodesLeft.Remove(candidate);

                if (nodes[position].HasRequirements()
                && nodes[position].Get().IsMet(agent))
                {
                    return candidate;
                }
            }

            return null;
        }

        public bool HasNext()
        {
            return nodesLeft.Count > 0;
        }

        public void Reset()
        {
            position = 0;
        }
    }
}

