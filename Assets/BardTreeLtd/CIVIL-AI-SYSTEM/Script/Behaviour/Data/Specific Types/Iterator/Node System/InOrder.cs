using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Iterators
{
    public class InOrder : Iterator
    {
        [SerializeField] private INodeJoin[] nodes;

        [SerializeField] int position = -1;

        public InOrder()
        {
            
        }

        public Iterator Create()
        {
            return new InOrder();
        }

        public void AddCollection(INodeJoin[] nodesList)
        {
            nodes = nodesList;
        }

        public int GetLength()
        {
            return nodes.Length;
        }

        public int Key()
        {
            return position;
        }

        public INodeJoin Current()
        {
            if(position > nodes.Length - 1 || position < 0)
            {
                return null;
            }

            return nodes[position];
        }

        public INodeJoin MoveBack(IAgentService agent)
        {
            if (nodes == null | position - 1 > nodes.Length - 1 || position - 1 < 0)
            {
                return null;
            }

            if (nodes[position - 1].HasRequirements() == false
                || nodes[position - 1].Get().IsMet(agent))
            {
                position--;
                return nodes[position];
            }

            return null;
        }

        public INodeJoin MoveNext(IAgentService agent)
        {
            if (position + 1 > nodes.Length - 1)
            {
                return null;
            }

            if (nodes[position + 1].HasRequirements() == false
                || nodes[position + 1].Get().IsMet(agent))
            {
                position++;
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