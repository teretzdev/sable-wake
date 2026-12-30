using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Agent;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.Shared.Utils.Base;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Population
{
    [System.Serializable]
    public class PopulationRegionData : EntityObject<string>, IPopulationRegionData
    {
        [SerializeField] int maxPopulation;

        // Held as MonoBehaviour rather than the concrete AgentService/BuildingService.
        // Unity cannot serialize a list of interfaces ([SerializeReference] does not support
        // UnityEngine.Object), but MonoBehaviour is wide enough for any IAgentService or
        // IBuildingService component. The previous concrete lists silently discarded every
        // other implementation passed in, with no error at the call site. Both serialize as
        // the same PPtr list, so existing scene and prefab data still loads.
        [SerializeField] List<MonoBehaviour> agents;
        [SerializeField] List<MonoBehaviour> buildingServices;

        [SerializeField] int characterPoolId;
        [SerializeField] int spawnStrategyId;

        public PopulationRegionData(
            int maxPopulation, 
            int characterPoolId, 
            int spawnStrategyId,
            List<IBuildingService> buildingServices = null,
            List<IAgentService> agents = null
        ) : base(System.Guid.NewGuid().ToString())
        {
            this.maxPopulation = maxPopulation;
            this.characterPoolId = characterPoolId;
            this.spawnStrategyId = spawnStrategyId;
            this.buildingServices = ToComponentList<IBuildingService>(buildingServices);
            this.agents = ToComponentList<IAgentService>(agents);
        }

        public IAgentService[] GetAgents()
        {
            return OfServiceType<IAgentService>(agents);
        }

        public void SetAgents(IAgentService[] agents)
        {
            this.agents = ToComponentList<IAgentService>(agents);
        }

        public void AddAgent(IAgentService agent)
        {
            agents ??= new List<MonoBehaviour>();

            if (agent is MonoBehaviour behaviour)
                agents.Add(behaviour);
        }

        public IBuildingService[] GetBuildings()
        {
            return OfServiceType<IBuildingService>(buildingServices);
        }

        public void SetBuildings(IBuildingService[] buildingServices)
        {
            this.buildingServices = ToComponentList<IBuildingService>(buildingServices);
        }

        public void AddBuilding(IBuildingService buildingService)
        {
            buildingServices ??= new List<MonoBehaviour>();

            if (buildingService is MonoBehaviour behaviour)
                buildingServices.Add(behaviour);
        }

        // Reads skip anything that no longer satisfies the interface -- entries can be null
        // after their GameObject is destroyed, and the serialized list is only typed as
        // MonoBehaviour.
        static TService[] OfServiceType<TService>(List<MonoBehaviour> source) where TService : class
        {
            if (source == null)
                return System.Array.Empty<TService>();

            var result = new List<TService>(source.Count);

            for (var i = 0; i < source.Count; i++)
            {
                if (source[i] is TService service)
                    result.Add(service);
            }

            return result.ToArray();
        }

        static List<MonoBehaviour> ToComponentList<TService>(IEnumerable<TService> source) where TService : class
        {
            var list = new List<MonoBehaviour>();

            if (source == null)
                return list;

            foreach (var service in source)
            {
                if (service is MonoBehaviour behaviour)
                    list.Add(behaviour);
            }

            return list;
        }

        public int MaxPopulation()
        {
            return maxPopulation;
        }

        public int GetCharacterPoolId()
        {
            return characterPoolId;
        }

        public void SetCharacterPoolId(int value)
        {
            characterPoolId = value;
        }

        public void SetSpawnStrategyId(int value)
        {
            spawnStrategyId = value;
        }

        public int GetSpawnStrategyId()
        {
            return spawnStrategyId;
        }
    }
}
