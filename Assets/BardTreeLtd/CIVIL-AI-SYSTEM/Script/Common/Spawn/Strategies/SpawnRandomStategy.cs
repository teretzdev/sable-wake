using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Common.Population;
using BardTreeLtd.CivilAiSystem.Common.Region;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    public class SpawnRandomStategy : ISpawnStrategy
    {
        public IPopulationRegionData Populate(
            ISpawnService spawnService,
            IBuildingService[] buildingServices,
            ICharacterPoolData characterPool,
            IRegionService regionService,
            IActionService actionService,
            ILookingService lookingService,
            int? characterPoolId
        )
        {
            if (buildingServices == null || buildingServices.Length == 0)
                throw new System.MissingFieldException("Populate must have buildings");

            int runIteration = 0;
            int currentPopulation = 0;
            List<IAgentService> agents = new List<IAgentService>();

            List<IBuildingService> houses = GetBuildingsOfType(buildingServices, BUILDING_TYPE.HOUSE)
                .Where(entry => entry.GetAgentPositionService().SpaceLeft() > 0).ToList();

            if (houses.Count == 0)
                Debug.LogWarning($"region TODO:REGION ID has no houses so will not spawn any agents");

            List<IBuildingService> workplaces = GetBuildingsOfType(buildingServices, BUILDING_TYPE.WORKPLACE)
                .Where(entry => entry.GetAgentPositionService().SpaceLeft() > 0).ToList();

            if (workplaces.Count == 0)
                Debug.LogWarning($"region TODO:REGION ID has no workplaces so will not spawn any agents");


            int maxPopulation = Mathf.Min(
                houses.Sum(entry => entry.GetAgentPositionService().SpaceLeft()),
                workplaces.Sum(entry => entry.GetAgentPositionService().SpaceLeft())
            );

            while (currentPopulation < maxPopulation)
            {
                if (runIteration > (maxPopulation - 1) * 10)
                {
                    break;
                }

                if (houses.Count == 0 || workplaces.Count == 0)
                {
                    Debug.LogError($"Population Region {regionService.name} ran out of houses or workplace ({houses.Count}/{workplaces.Count})");
                    break;
                }

                int home = Random.Range(0, houses.Count);
                int workplace = Random.Range(0, workplaces.Count);

                IBuildingService currentHouse = houses[home];
                IBuildingService currentWorkplace = workplaces[workplace];

                if (!currentHouse.GetAgentPositionService().IsFilled())
                {
                    if (!currentWorkplace.GetAgentPositionService().IsFilled())
                    {
                        IAgentService character = spawnService.GetCharacterSpawner().Spawn(
                            new IBuildingService[2] { currentHouse, currentWorkplace },
                            characterPool,
                            actionService,
                            lookingService
                        );

                        if (character == null)
                        {
                            Debug.Log($"Character is missing in spawn service for buildings positions: house {currentHouse.GetAgentPositionService().GetType()}, workplace {currentWorkplace.GetAgentPositionService().GetType()}");
                            runIteration++;
                            continue;
                        }

                        agents.Add(character);
                        currentPopulation++;
                    }
                    else
                    {
                        workplaces.Remove(currentWorkplace);
                    }
                }
                else
                {
                    houses.Remove(currentHouse);
                }

                runIteration++;
            }

            return new PopulationRegionData(
                maxPopulation,
                characterPoolId.HasValue ? characterPoolId.Value : spawnService.GetDefaultId(),
                (int)SpawnStrategyType.RANDOM,
                buildingServices.ToList(), 
                agents
            );

        }

        public int CalculateMaxPopulation(
            IBuildingService[] buildingServices,
            IRegionService regionService
        )
        {
            List<IBuildingService> houses = GetBuildingsOfType(buildingServices, BUILDING_TYPE.HOUSE);
            List<IBuildingService> workplaces = GetBuildingsOfType(buildingServices, BUILDING_TYPE.WORKPLACE);

            if (houses.Count == 0 || workplaces.Count == 0)
                return 0;

            return Mathf.Min(
                houses.Sum(entry => entry.GetAgentPositionService().Max()),
                workplaces.Sum(entry => entry.GetAgentPositionService().Max())
            );
        }

        private List<IBuildingService> GetBuildingsOfType(IBuildingService[] buildingServices, BUILDING_TYPE type)
        {
            List<IBuildingService> buildings = buildingServices.Where(
                entry => entry.IsEnabled() && entry.GetCurrentType() == type
            ).ToList();

            return buildings;
        }
    }
}
