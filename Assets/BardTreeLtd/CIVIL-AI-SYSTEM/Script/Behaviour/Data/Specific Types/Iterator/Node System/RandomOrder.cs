using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviours;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Iterators
{
    public class RandomOrder : Iterator
    {
        [SerializeField] private INodeJoin[] nodes;

        [SerializeField] int position = -1;
        [SerializeField] int previous;
        [SerializeField] int count;

        public RandomOrder()
        {
        }

        public Iterator Create()
        {
            return new RandomOrder();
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
            count--;

            position = previous;

            INodeJoin candidate = nodes[position];

            return candidate;
        }

        public INodeJoin MoveNext(IAgentService agent)
        {
            if(position != -1)
            {
                previous = position;
            }

            while(count <= nodes.Length)
            {
                position = Random.Range(0, nodes.Length - 1);
                count++;

                if (nodes[position].HasRequirements() == false
                || nodes[position].Get().IsMet(agent))
                {
                    INodeJoin candidate = nodes[position];
                    return candidate;
                }
            }

            return null;
        }

        public bool HasNext()
        {
            return count < nodes.Length - 1;
        }

        public void Reset()
        {
            position = 0;
            count = 0;
        }
    }
}
