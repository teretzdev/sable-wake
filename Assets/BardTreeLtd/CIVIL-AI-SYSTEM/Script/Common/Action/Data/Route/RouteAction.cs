using System;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Actions.Route
{
    public class RouteAction : IRouteAction
    {
        [SerializeField] int position = 0;
        [SerializeField] Vector3[] nodes;

        public RouteAction(Vector3[] nodes)
        {
            this.nodes = nodes;
        }

        public RouteAction(Vector3[] nodes, bool reverse)
        {
            if(reverse)
                System.Array.Reverse(nodes);

            this.nodes = nodes;
        }

        public Vector3? GetNextNode()
        {
            position++;
            
            if (position > nodes.Length - 1)
                return null;
            
            return nodes[position];
        }

        public Vector3? GetCurrentNode()
        {
            if(position > nodes.Length - 1)
                return null;
            
            return nodes[position];
        }

        public Vector3[] GetNodes()
        {
            return nodes;
        }

        public int GetPositionIndex()
        {
            return position;
        }

        public void SetPositionIndex(int index)
        {
            if (nodes == null || nodes.Length == 0)
            {
                position = 0;
                return;
            }

            position = Mathf.Clamp(index, 0, nodes.Length - 1);
        }

        public void Reset()
        {
            position = 0;
        }

        public void Reverse()
        {
            System.Array.Reverse(nodes);
        }

    }
}
