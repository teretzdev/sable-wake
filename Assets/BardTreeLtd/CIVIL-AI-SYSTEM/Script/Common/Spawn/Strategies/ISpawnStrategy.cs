

using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Common.Population;
using BardTreeLtd.CivilAiSystem.Common.Region;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    public interface ISpawnStrategy 
    {
        IPopulationRegionData Populate(
            ISpawnService spawnService,
            IBuildingService[] buildingServices,
            ICharacterPoolData characterPool,
            IRegionService regionService,
            IActionService actionService,
            ILookingService lookingService,
            int? characterPoolId
        );

        int CalculateMaxPopulation(
            IBuildingService[] buildingServices,
            IRegionService regionService
        );
    }
}
