using BardTreeLtd.CivilAiSystem.Civil.Building;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public interface IBespokeAgentData
    {
        void SetHome(BuildingService building);

        void SetWorkplace(BuildingService building);

        /// <summary>
        /// Legacy fallback setter for the workplace slot. Clears the slot id, so an index written
        /// on its own cannot be outvoted by a stale id. Prefer <see cref="SetJobSlot"/>.
        /// </summary>
        void SetJob(int name);

        /// <summary>Legacy fallback: the slot's position in the workplace list.</summary>
        int GetJob();

        /// <summary>Writes the workplace slot id and its index together.</summary>
        void SetJobSlot(string slotId, int legacyIndex);

        /// <summary>The workplace slot's stable id. Empty on data authored before slot ids existed.</summary>
        string GetJobSlot();

        BuildingService[] GetBuildings(BUILDING_TYPE? type = null);

        GameObject GetAgentModel();

        string GetDisplayName();
    }
}
