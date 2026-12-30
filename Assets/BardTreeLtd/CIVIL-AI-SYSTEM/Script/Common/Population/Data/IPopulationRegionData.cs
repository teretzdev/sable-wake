using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Region;
using System.Collections.Generic;

namespace BardTreeLtd.CivilAiSystem.Common.Population
{
    public interface IPopulationRegionData 
    {
        int MaxPopulation();

        IAgentService[] GetAgents();

        void SetAgents(IAgentService[] agents);

        void AddAgent(IAgentService agent);

        IBuildingService[] GetBuildings();

        void SetBuildings(IBuildingService[] buildingServices);

        void AddBuilding(IBuildingService buildingService);

        void SetCharacterPoolId(int value);

        int GetCharacterPoolId();

        void SetSpawnStrategyId(int value);

        int GetSpawnStrategyId();

        string GetId();
    }
}
