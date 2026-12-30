using BardTreeLtd.CivilAiSystem.Civil.Building.Zone;
using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public class BuildingRelationship : IBuildingRelationship
    {
        TimeWindow localTime;
        int role;
        string roleId;
        IBuildingService building;

        public TimeWindow GetLocalTime()
        {
            return localTime;
        }

        public int GetRole()
        {
            return role;
        }

        public string GetRoleId()
        {
            return roleId;
        }

        public IRouteAction GetRoute(PositiveNumberAndZero id)
        {
            var result = building.GetRoute(id);

            if (result == null)
                return null;

            return result[0];
        }

        public IZoneData GetZone(int id)
        {
            return building.GetZoneService().GetZone(id);
        }

        public void Setup(TimeWindow localTime, int role, IBuildingService building)
        {
            Setup(localTime, null, role, building);
        }

        public void Setup(TimeWindow localTime, string roleId, int role, IBuildingService building)
        {
            this.localTime = localTime;
            this.roleId = roleId;
            this.role = role;
            this.building = building;
        }
    }
}
