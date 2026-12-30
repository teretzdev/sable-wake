using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Common.Population;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Orchestrator
{
    public class PopulationRegionOrchestrator : IPopulationRegionOrchestrator
    {
        Dictionary<System.Guid, IPopulationRegionService> entries;

        public PopulationRegionOrchestrator(IPopulationRegionService[] entries = null)
        {
            this.entries ??= new();

            if (entries != null)
            {
                foreach (var entry in entries)
                {
                    this.entries.Add(entry.GetId(), entry);
                }
            }
        }

        public bool Register(IPopulationRegionService populationRegionService)
        {
            System.Guid id = populationRegionService.GetId();

            if (entries.ContainsKey(id))
                return false;

            entries[id] = populationRegionService;
            return true;
        }

        public bool PopulateAll(int? characterPoolId, int? spawnStratgyId = null)
        {
            foreach (var item in entries)
            {
                if(!item.Value.Populate(characterPoolId, spawnStratgyId))
                    return false;
            }

            return true;
        }

        public bool SetupBespokeAgents(ICharacterSpawner characterSpawner, IActionService actionService, ILookingService lookingService)
        {
            var agents = Resources.FindObjectsOfTypeAll<BespokeAgent>()
                .Where(entry => entry.gameObject.activeInHierarchy == true);

            foreach (var agent in agents)
            {
                if (!agent.Create(characterSpawner, actionService, lookingService))
                {
                    Debug.LogWarning($"Bespoke agent failed setup - {agent.name}.", agent.gameObject);
                    return false;
                }
            }

            return true;
        }

        public bool Reset()
        {
            // TODO: need to reset all bits
            return false;
        }
    }
}
