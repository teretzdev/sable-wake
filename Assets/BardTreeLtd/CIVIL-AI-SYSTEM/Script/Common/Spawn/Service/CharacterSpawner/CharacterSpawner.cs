using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using UnityEngine;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Common.Save;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Utils.Base.Unity;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    public class CharacterSpawner : ICharacterSpawner
    {
        public bool Validate(IBuildingService[] buildingServices, GameObject agentModel, IActionService actionService, ILookingService lookingService, int? jobId)
        {
            if (buildingServices == null || buildingServices.Length < 2)
                return false;

            var workplace = buildingServices.FirstOrDefault(entry => entry != null && entry.GetCurrentType() == BUILDING_TYPE.WORKPLACE);
            if (workplace == null)
                return false;

            var house = buildingServices.FirstOrDefault(entry => entry != null && entry.GetCurrentType() == BUILDING_TYPE.HOUSE);
            if (house == null)
                return false;

            // Spawn indexes the workplace's positions by jobId, so an out of range or
            // already taken slot has to fail here rather than throw out of the caller.
            var jobPositions = workplace.GetAgentPositionService()?.Get();
            if (jobPositions == null || jobPositions.Length == 0)
                return false;

            if (jobId.HasValue)
            {
                if (jobId.Value < 0 || jobId.Value >= jobPositions.Length)
                    return false;

                if (jobPositions[jobId.Value] == null || jobPositions[jobId.Value].IsFilled())
                    return false;
            }
            else if (ResolveOpenPosition(workplace.GetAgentPositionService()) == null)
            {
                return false;
            }

            if (ResolveOpenPosition(house.GetAgentPositionService()) == null)
                return false;

            if(agentModel == null)
                return false;

            if (actionService == null)
                return false;

            if (lookingService == null)
                return false;

            return true;
        }

        public IAgentService Spawn(IBuildingService[] buildingServices, ICharacterPoolData characterPoolData, IActionService actionService, ILookingService lookingService, int? characterId = null)
        {
            IBuildingService workplace = buildingServices.First(entry => entry.GetCurrentType() == BUILDING_TYPE.WORKPLACE);
            IAgentPosition job = workplace.GetAgentPositionService().Get().First(entry => !entry.IsFilled());

            IBuildingService house = buildingServices.First(entry => entry.GetCurrentType() == BUILDING_TYPE.HOUSE);
            IAgentPosition livingSpace = house.GetAgentPositionService().Get().First( entry => !entry.IsFilled());

            ICharacterRequirement characterRequirement = new CharacterRequirement(job.Get().GetRoleId(), job.Get().GetRole());

            var characterPool = characterPoolData.GetAll().Where(entry => entry.IsRequirementMet(characterRequirement)).ToArray();

            // TODO; Add in support for specific Character
            if (characterPool.Length == 0)
            {
                Debug.LogWarning($"No character can be found to meet role requirement {job.Get().GetRoleId() ?? job.Get().GetRole().ToString()}");
                return null;
            }

            var instance = characterPool[Random.Range(0, characterPool.Length)];

            // Create instance & position
            Quaternion rotation = new Quaternion();
            GameObject candidate = Object.Instantiate(instance.Get(), house.GetEntrance(), rotation);
            var spawnedAgent = candidate.GetOrAddComponent<SpawnedCivilAgent>();

            string displayName = ResolveNamePool()?.GenerateName();
            spawnedAgent.Configure(instance.Get(), null, displayName);

            IAgentService agentService = candidate.GetComponent<IAgentService>()
                ?? candidate.AddComponent<AgentService>();

            var agentId = System.Guid.NewGuid().ToString();
            candidate.name = FormatHierarchyName(displayName, agentId);

            agentService.Setup(SetupBehaviourRepositories(agentService, job.Get(), workplace, livingSpace.Get(), house), actionService, lookingService);

            if (!string.IsNullOrEmpty(displayName))
                agentService.GetAgentState()?.SetDisplayName(displayName);

            SetupBuilding(agentService, job, workplace, BUILDING_TYPE.WORKPLACE, candidate.name);
            SetupBuilding(agentService, livingSpace, house, BUILDING_TYPE.HOUSE, candidate.name);

            return agentService;
        }

        public IAgentService SpawnExact(IBuildingService[] buildingServices, GameObject sourcePrefab, string persistentId, IActionService actionService, ILookingService lookingService, int? jobId)
        {
            if (sourcePrefab == null)
                return null;

            var house = buildingServices.First(entry => entry.GetCurrentType() == BUILDING_TYPE.HOUSE);
            var workplace = buildingServices.First(entry => entry.GetCurrentType() == BUILDING_TYPE.WORKPLACE);
            var candidate = Object.Instantiate(sourcePrefab, house.GetEntrance(), Quaternion.identity);

            var spawnedAgent = candidate.GetOrAddComponent<SpawnedCivilAgent>();
            spawnedAgent.Configure(sourcePrefab, persistentId);

            var existingName = spawnedAgent.DisplayName;
            candidate.name = FormatHierarchyName(existingName, persistentId);

            return Spawn(buildingServices, candidate, actionService, lookingService, jobId);
        }

        public IAgentService SpawnExactForRestore(IBuildingService house, IBuildingService workplace, GameObject sourcePrefab, string persistentId, IActionService actionService, ILookingService lookingService, int? preferredJobId, out string failureReason)
        {
            failureReason = null;

            if (house == null)
            {
                failureReason = "home building could not be resolved";
                return null;
            }

            if (workplace == null)
            {
                failureReason = "workplace building could not be resolved";
                return null;
            }

            if (sourcePrefab == null)
            {
                failureReason = "source prefab could not be resolved";
                return null;
            }

            if (actionService == null || lookingService == null)
            {
                failureReason = "spawn services are unavailable";
                return null;
            }

            var livingSpace = ResolveOpenPosition(house.GetAgentPositionService());
            if (livingSpace == null)
            {
                failureReason = "home living slot could not be resolved";
                return null;
            }

            var job = ResolveRestoreJobPosition(workplace.GetAgentPositionService(), preferredJobId);
            if (job == null)
            {
                failureReason = "workplace job slot could not be resolved";
                return null;
            }

            var workPosition = job.Get();
            if (workPosition == null)
            {
                failureReason = "workplace job data could not be resolved";
                return null;
            }

            var homePosition = livingSpace.Get();
            if (homePosition == null)
            {
                failureReason = "home living data could not be resolved";
                return null;
            }

            var candidate = Object.Instantiate(sourcePrefab, house.GetEntrance(), Quaternion.identity);

            var spawnedAgent = candidate.GetOrAddComponent<SpawnedCivilAgent>();
            spawnedAgent.Configure(sourcePrefab, persistentId);

            var existingName = spawnedAgent.DisplayName;
            candidate.name = FormatHierarchyName(existingName, persistentId);

            var agentService = candidate.GetComponent<IAgentService>()
                ?? candidate.AddComponent<AgentService>();

            if (!agentService.Setup(SetupBehaviourRepositories(agentService, workPosition, workplace, homePosition, house), actionService, lookingService))
            {
                failureReason = "agent setup failed";
                DestroyCandidate(candidate);
                return null;
            }

            if (!string.IsNullOrEmpty(existingName))
                agentService.GetAgentState()?.SetDisplayName(existingName);

            var assignedWorkplace = false;
            var assignedHome = false;
            if (!TrySetupBuilding(agentService, job, workplace, BUILDING_TYPE.WORKPLACE, candidate.name, out failureReason)
                || !(assignedWorkplace = true)
                || !TrySetupBuilding(agentService, livingSpace, house, BUILDING_TYPE.HOUSE, candidate.name, out failureReason)
                || !(assignedHome = true))
            {
                if (assignedHome)
                    livingSpace.Remove(agentService);

                if (assignedWorkplace)
                    job.Remove(agentService);

                DestroyCandidate(candidate);
                return null;
            }

            return agentService;
        }

        public IAgentService Spawn(IBuildingService[] buildingServices, GameObject agentModel, IActionService actionService, ILookingService lookingService, int? jobId)
        {
            IBuildingService workplace = buildingServices.First(entry => entry.GetCurrentType() == BUILDING_TYPE.WORKPLACE);
            IAgentPosition job = jobId == null ?
                workplace.GetAgentPositionService().Get().First(entry => !entry.IsFilled())
                : workplace.GetAgentPositionService().Get(jobId.Value);

            IBuildingService house = buildingServices.First(entry => entry.GetCurrentType() == BUILDING_TYPE.HOUSE);
            IAgentPosition livingSpace = house.GetAgentPositionService().Get().First(entry => !entry.IsFilled());

            // Create instance & position
            Quaternion rotation = new Quaternion();
            IAgentService agentService = agentModel.GetComponent<IAgentService>()
                ?? agentModel.AddComponent<AgentService>();

            agentService.Setup(SetupBehaviourRepositories(agentService, job.Get(), workplace, livingSpace.Get(), house), actionService, lookingService);

            var bespokeAgent = agentModel.GetComponent<BespokeAgent>();
            var displayName = bespokeAgent?.GetData()?.GetDisplayName();
            if (!string.IsNullOrEmpty(displayName))
                agentService.GetAgentState()?.SetDisplayName(displayName);

            SetupBuilding(agentService, job, workplace, BUILDING_TYPE.WORKPLACE, agentModel.name);
            SetupBuilding(agentService, livingSpace, house, BUILDING_TYPE.HOUSE, agentModel.name);

            return agentService;
        }

        private IBehaviourApplicator[] SetupBehaviourRepositories(IAgentService agentService, IPosition workPosition, IBuildingService workplace, IPosition needPosition, IBuildingService home)
        {
            return BehaviourApplicatorFactory.Create(agentService, workPosition, workplace, needPosition, home);
        }

        static IAgentPosition ResolveOpenPosition(IAgentPositionService agentPositionService)
        {
            return agentPositionService?.Get()?.FirstOrDefault(entry => entry != null && !entry.IsFilled());
        }

        static IAgentPosition ResolveRestoreJobPosition(IAgentPositionService agentPositionService, int? preferredJobId)
        {
            var positions = agentPositionService?.Get();
            if (positions == null || positions.Length == 0)
                return null;

            if (preferredJobId.HasValue)
            {
                var preferred = preferredJobId.Value >= 0 && preferredJobId.Value < positions.Length
                    ? positions[preferredJobId.Value]
                    : null;
                if (preferred != null && !preferred.IsFilled())
                    return preferred;
            }

            return positions.FirstOrDefault(entry => entry != null && !entry.IsFilled());
        }

        static void DestroyCandidate(GameObject candidate)
        {
            if (candidate == null)
                return;

            if (Application.isPlaying)
                Object.Destroy(candidate);
            else
                Object.DestroyImmediate(candidate);
        }

        bool TrySetupBuilding(IAgentService agentService, IAgentPosition position, IBuildingService building, BUILDING_TYPE buildingType, string agentName, out string failureReason)
        {
            failureReason = null;

            var ownershipService = agentService?.GetOwnershipService();
            if (ownershipService == null)
            {
                failureReason = $"ownership service could not be resolved for {agentName}";
                return false;
            }

            if (!ownershipService.AddBuilding(buildingType, building))
            {
                failureReason = $"building {buildingType} could not be added for {agentName}";
                return false;
            }

            if (!position.Add(agentService))
            {
                failureReason = $"building slot {buildingType} could not be assigned for {agentName}";
                return false;
            }

            return true;
        }

        private void SetupBuilding(IAgentService agentService, IAgentPosition position, IBuildingService building, BUILDING_TYPE buildingType, string agentName)
        {
            var ownershipService = agentService.GetOwnershipService();

            if (!ownershipService.AddBuilding(buildingType, building))
                throw new System.ArgumentException($"Building could not be added for {agentName}");

            if (!position.Add(agentService))
                throw new System.ArgumentException($"Position could not be added for {agentName}");
        }

        static CharacterNamePool ResolveNamePool()
        {
            return (SettingsLoader.GetModuleSettings() as CivilAIModuleSettings)?.GetCharacterNamePool();
        }

        static string FormatHierarchyName(string displayName, string id)
        {
            if (string.IsNullOrEmpty(displayName))
                return $"Agent({id})";

            var shortId = id != null && id.Length >= 6 ? id.Substring(0, 6) : id;
            return $"{displayName} ({shortId})";
        }
    }
}
