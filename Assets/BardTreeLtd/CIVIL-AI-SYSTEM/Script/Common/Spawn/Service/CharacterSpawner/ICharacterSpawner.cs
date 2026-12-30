using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    public interface ICharacterSpawner
    {
        bool Validate(IBuildingService[] buildingServices, GameObject agentModel, IActionService actionService, ILookingService lookingService, int? jobId);

        IAgentService Spawn(IBuildingService[] buildingServices, ICharacterPoolData characterPoolData, IActionService actionService, ILookingService lookingService, int? characterId = null);

        IAgentService Spawn(IBuildingService[] buildingServices, GameObject agentModel, IActionService actionService, ILookingService lookingService, int? jobId);

        IAgentService SpawnExact(IBuildingService[] buildingServices, GameObject sourcePrefab, string persistentId, IActionService actionService, ILookingService lookingService, int? jobId);
    }
}
