using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Common.Population;
using BardTreeLtd.CivilAiSystem.Common.Spawn;

namespace BardTreeLtd.CivilAiSystem.Common.Orchestrator
{
    public interface IPopulationRegionOrchestrator
    {
        bool Register(IPopulationRegionService populationRegionService);

        bool PopulateAll(int? characterPoolId, int? spawnStratgyId = null);

        bool SetupBespokeAgents(ICharacterSpawner characterSpawner, IActionService actionService, ILookingService lookingService);

        bool Reset();
    }
}