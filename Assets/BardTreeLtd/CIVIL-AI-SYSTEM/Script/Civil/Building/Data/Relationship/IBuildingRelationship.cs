using BardTreeLtd.CivilAiSystem.Civil.Building.Zone;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public interface IBuildingRelationship
    {
        void Setup(TimeWindow localTime, int role, IBuildingService building);

        void Setup(TimeWindow localTime, string roleId, int role, IBuildingService building);

        TimeWindow GetLocalTime();

        /// <summary>Legacy fallback: the role's position in the Job List. See <see cref="GetRoleId"/>.</summary>
        int GetRole();

        /// <summary>The work role's stable id. Empty when the position predates role ids.</summary>
        string GetRoleId();

        IRouteAction GetRoute(PositiveNumberAndZero id);

        IZoneData GetZone(int id);

    }

}
