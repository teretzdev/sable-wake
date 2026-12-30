using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Agent;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Orchestrator
{
    public class RenderGrouping : IRenderGrouping
    {
        public List<List<T>> GroupByDistance<T>(List<T> list, Vector3 mainCameraPosition, float[] range)
        {
            if (typeof(T) == typeof(IAgentService))
            {
                var groupedAgents = GroupAgentsByDistance(list as List<IAgentService>, mainCameraPosition, range);
                var typedResult = new List<List<T>>(groupedAgents.Count);
                for (int i = 0; i < groupedAgents.Count; i++)
                {
                    typedResult.Add(groupedAgents[i].Cast<T>().ToList());
                }

                return typedResult;
            }

            int currentGroup = 0;
            bool rangeComplete = false;
            List<List<T>> result = new List<List<T>>();

            list = list.OrderBy(x => {
                var gameObject = GetObject<GameObject, T>(x, "gameObject");
                return Vector3.Distance(gameObject.transform.position, mainCameraPosition);
            }).ToList();

            result.Add(new List<T>());

            for (int i = 0; i < list.Count; i++)
            {
                var value = list[i];
                var gameObject = GetObject<GameObject, T>(value, "gameObject");

                float distance = Vector3.Distance(gameObject.transform.position, mainCameraPosition);

                if (!rangeComplete)
                {
                    if (distance > range[currentGroup])
                    {
                        currentGroup++;
                        result.Add(new List<T>());

                        if (currentGroup == range.Length)
                        {
                            rangeComplete = true;
                        }
                    }
                }
                result[currentGroup].Add(list[i]);
            }

            return result;
        }

        public int FindGroupId(Vector3 position, Vector3 mainCameraPosition, float[] range)
        {
            float distanceFromCamera = Vector3.Distance(position, mainCameraPosition);

            for(int i = 0; i < range.Length; i++)
            {
                if(distanceFromCamera < range[i])
                    return i;
            }

            return range.Length - 1;
        }

        private O GetObject<O, I>(I obj, string propertyName)
        {
            var type = obj.GetType();
            var prop = type.GetProperty(propertyName);
            return (O)prop.GetValue(obj, null);
        }

        private static List<List<IAgentService>> GroupAgentsByDistance(List<IAgentService> agents, Vector3 mainCameraPosition, float[] range)
        {
            var result = new List<List<IAgentService>>();
            if (agents == null)
            {
                return result;
            }

            if (range == null || range.Length == 0)
            {
                result.Add(new List<IAgentService>(agents));
                return result;
            }

            var sortedAgents = agents
                .Where(agent => agent != null)
                .OrderBy(agent => Vector3.Distance(agent.transform.position, mainCameraPosition))
                .ToList();

            int currentGroup = 0;
            bool rangeComplete = false;
            result.Add(new List<IAgentService>());

            for (int i = 0; i < sortedAgents.Count; i++)
            {
                var agent = sortedAgents[i];
                float distance = Vector3.Distance(agent.transform.position, mainCameraPosition);

                if (!rangeComplete && distance > range[currentGroup])
                {
                    currentGroup++;
                    result.Add(new List<IAgentService>());

                    if (currentGroup == range.Length)
                    {
                        rangeComplete = true;
                    }
                }

                result[currentGroup].Add(agent);
            }

            return result;
        }
    }
}
