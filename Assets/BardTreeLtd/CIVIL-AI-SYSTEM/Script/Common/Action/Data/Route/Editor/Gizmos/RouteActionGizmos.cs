#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent.Inspector.Gizmo
{
    public static class RouteActionGizmos
    {

        public static void Display(IRouteAction routeAction)
        {
            if(routeAction == null)
                return;

            Gizmos.color = Color.magenta;
            var nodes = routeAction.GetNodes();
            for (int i = 0; i < nodes.Length; i++ )
            {
                Gizmos.DrawSphere(nodes[i], 0.25f);

                if (i < nodes.Length - 1)
                {
                    Gizmos.DrawLine(nodes[i], nodes[i + 1]);
                }
                else
                {
                    Gizmos.DrawLine(nodes[i], nodes[0]);
                }
            }
        }
    }
}
#endif
