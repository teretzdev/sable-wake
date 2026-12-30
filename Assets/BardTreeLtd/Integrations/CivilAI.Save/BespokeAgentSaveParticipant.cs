using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Ownership;
using BardTreeLtd.SaveSystem;
using System;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.Integrations.CivilAI.Save
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PersistentId))]
    public sealed class BespokeAgentSaveParticipant : SaveParticipantBehaviour<BespokeAgentSaveParticipant.BespokeAgentSaveState>
    {
        const string SaveKeyPrefix = "civil.bespoke-agent:";

        PersistentId persistentId;
        IBespokeAgent bespokeAgent;
        IAgentService agentService;

        public override string SaveKey => TryGetPersistentId(out var id)
            ? $"{SaveKeyPrefix}{id.Id}"
            : string.Empty;

        public override SaveRestorePhase RestorePhase => SaveRestorePhase.References;

        public override BespokeAgentSaveState CaptureTypedState(ISaveContext context)
        {
            var data = GetBespokeData();
            var ownershipService = GetAgentService()?.GetOwnershipService();
            if (data == null && ownershipService == null)
            {
                Debug.LogWarning($"{nameof(BespokeAgentSaveParticipant)} on '{name}' could not find Civil AI saveable data.", this);
                return null;
            }

            var home = GetBuilding(data, ownershipService, BUILDING_TYPE.HOUSE);
            var workplace = GetBuilding(data, ownershipService, BUILDING_TYPE.WORKPLACE);

            return new BespokeAgentSaveState
            {
                hasBespokeData = data != null,
                jobId = data != null ? data.GetJob() : default,
                jobSlotId = data?.GetJobSlot(),
                hasHome = home != null,
                homePersistentId = GetBuildingPersistentId(home, "home"),
                hasWorkplace = workplace != null,
                workplacePersistentId = GetBuildingPersistentId(workplace, "workplace"),
            };
        }

        public override void RestoreTypedState(BespokeAgentSaveState state, ISaveContext context)
        {
            if (state == null)
                return;

            var data = GetBespokeData();
            var home = ResolveBuilding(state.hasHome, state.homePersistentId, BUILDING_TYPE.HOUSE, context);
            if (data != null && state.hasBespokeData)
            {
                data.SetJobSlot(state.jobSlotId, state.jobId);
            }

            if (data != null && home != null)
                data.SetHome(home);

            var workplace = ResolveBuilding(state.hasWorkplace, state.workplacePersistentId, BUILDING_TYPE.WORKPLACE, context);
            if (data != null && workplace != null)
                data.SetWorkplace(workplace);

            var ownershipService = GetAgentService()?.GetOwnershipService();
            if (ownershipService == null)
                return;

            if (home != null)
                ownershipService.AddBuilding(BUILDING_TYPE.HOUSE, home);

            if (workplace != null)
                ownershipService.AddBuilding(BUILDING_TYPE.WORKPLACE, workplace);
        }

        IBespokeAgentData GetBespokeData()
        {
            return GetBespokeAgent()?.GetData();
        }

        IBespokeAgent GetBespokeAgent()
        {
            if (bespokeAgent != null)
                return bespokeAgent;

            bespokeAgent = GetComponents<MonoBehaviour>().OfType<IBespokeAgent>().FirstOrDefault();
            return bespokeAgent;
        }

        IAgentService GetAgentService()
        {
            if (agentService != null)
                return agentService;

            agentService = GetComponents<MonoBehaviour>().OfType<IAgentService>().FirstOrDefault();
            return agentService;
        }

        string GetBuildingPersistentId(BuildingService building, string label)
        {
            if (building == null)
                return null;

            var buildingId = building.GetComponent<PersistentId>();
            if (buildingId != null && buildingId.HasValue)
                return buildingId.Id;

            Debug.LogWarning(
                $"{nameof(BespokeAgentSaveParticipant)} on '{name}' cannot save {label} building '{building.name}' without a {nameof(PersistentId)}.",
                this);
            return null;
        }

        BuildingService ResolveBuilding(bool hasBuilding, string buildingPersistentId, BUILDING_TYPE type, ISaveContext context)
        {
            if (!hasBuilding)
                return null;

            if (string.IsNullOrWhiteSpace(buildingPersistentId))
                return null;

            var building = context.Resolve<BuildingService>(buildingPersistentId);
            if (building == null)
            {
                Debug.LogWarning(
                    $"{nameof(BespokeAgentSaveParticipant)} on '{name}' could not resolve {type} building '{buildingPersistentId}'.",
                    this);
            }

            return building;
        }

        static BuildingService GetBuilding(IBespokeAgentData data, IOwnershipService ownershipService, BUILDING_TYPE type)
        {
            var bespokeBuilding = data?.GetBuildings(type)?.FirstOrDefault(entry => entry != null);
            if (bespokeBuilding != null)
                return bespokeBuilding;

            return ownershipService?.GetBuilding(type) as BuildingService;
        }

        bool TryGetPersistentId(out PersistentId id)
        {
            id = persistentId != null ? persistentId : persistentId = GetComponent<PersistentId>();
            if (id != null && id.HasValue)
                return true;

            Debug.LogWarning($"{nameof(BespokeAgentSaveParticipant)} on '{name}' requires a valid {nameof(PersistentId)}.", this);
            return false;
        }

        [Serializable]
        public sealed class BespokeAgentSaveState
        {
            public bool hasBespokeData;
            public int jobId;
            public string jobSlotId;
            public bool hasHome;
            public string homePersistentId;
            public bool hasWorkplace;
            public string workplacePersistentId;
        }
    }
}
