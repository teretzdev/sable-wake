using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviours;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Iterators.NodeSystem
{
    public class UntilFail : Iterator
    {
        [SerializeField] private INodeJoin[] nodes;

        [SerializeField] int position = -1;

        public UntilFail()
        {

        }

        public Iterator Create()
        {
            return new UntilFail();
        }

        public void AddCollection(INodeJoin[] nodesList)
        {
            nodes = nodesList;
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

            if(position == -1)
            {
                position = 0;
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
                Reset();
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

