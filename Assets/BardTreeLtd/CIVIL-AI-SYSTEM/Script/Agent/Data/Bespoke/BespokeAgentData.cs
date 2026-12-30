using BardTreeLtd.CivilAiSystem.Civil.Building;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public class BespokeAgentData : IBespokeAgentData
    {
        [SerializeReference] BuildingService[] buildingServices;
        [SerializeField] GameObject agentModel;
        // Two different "job" identities meet on this class, and they are not interchangeable:
        // jobId/jobSlotId address which *slot* at the workplace this agent takes, while the role
        // (WorkplacePosition.role / roleId) on that slot says which job the slot is for.
        [SerializeField] int jobId;
        [SerializeField] string jobSlotId;
        [SerializeField] string displayName;

        public void SetHome(BuildingService building)
        {
            List<BuildingService> candidates = new List<BuildingService>();

            if (buildingServices != null)
            {
                foreach (var buildingService in buildingServices)
                {
                    if (buildingService.GetCurrentType().Value != BUILDING_TYPE.HOUSE)
                        candidates.Add(buildingService);
                }
            }

            candidates.Add(building);

            buildingServices = candidates.ToArray();
        }

        public void SetWorkplace(BuildingService building)
        {
            List<BuildingService> candidates = new List<BuildingService>();

            if (buildingServices != null)
            {
                foreach (var buildingService in buildingServices)
                {
                    if (buildingService.GetCurrentType().Value != BUILDING_TYPE.WORKPLACE)
                        candidates.Add(buildingService);
                }
            }

            candidates.Add(building);

            buildingServices = candidates.ToArray();
        }

        public void SetJob(int id)
        {
            jobId = id;
            jobSlotId = null;
        }

        public int GetJob()
        {
            return jobId;
        }

        public void SetJobSlot(string slotId, int legacyIndex)
        {
            jobSlotId = slotId;
            jobId = legacyIndex;
        }

        public string GetJobSlot()
        {
            return jobSlotId;
        }

        public BuildingService[] GetBuildings(BUILDING_TYPE? type = null)
        {
            if (!type.HasValue)
                return buildingServices;

            switch(type.Value)
            { 
                case BUILDING_TYPE.WORKPLACE:
                    return new BuildingService[] { GetBuildingService(BUILDING_TYPE.WORKPLACE) };
                case BUILDING_TYPE.HOUSE:
                    return new BuildingService[] { GetBuildingService(BUILDING_TYPE.HOUSE) };
                default:
                    return buildingServices;
            }
        }

        public GameObject GetAgentModel()
        {
            return agentModel;
        }

        public BuildingService GetBuildingService(BUILDING_TYPE type)
        {
            if (buildingServices == null)
                return null;

            foreach (var buildingService in buildingServices)
            {
                if (buildingService.GetCurrentType().Value == type)
                    return buildingService;
            }

            return null;
        }

        public string GetDisplayName() => displayName;
    }
}
