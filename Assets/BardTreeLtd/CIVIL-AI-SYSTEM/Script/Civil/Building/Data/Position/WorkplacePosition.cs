using System;
using BardTreeLtd.CivilAiSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public class WorkplacePosition : IPosition
    {
        [SerializeField] int role;
        [SerializeField] string roleId;
        [SerializeReference] TimeWindow customWorkShift;
        [SerializeField] POSITION_TYPE? roleType = POSITION_TYPE.WORK;

        public int GetRole()
        {
            return role;
        }

        public string GetRoleId()
        {
            return roleId;
        }

        public POSITION_TYPE? GetRoleType()
        {
            return roleType;
        }

        public TimeWindow GetTimeWindow()
        {
            return customWorkShift;
        }

        public bool SetRole(int value)
        {
            role = value;
            // A caller writing only the index is authoring against the list order, so any id
            // sitting here is now stale and must not outvote what was just written.
            roleId = null;
            return true;
        }

        public bool SetRoleId(string id, int legacyIndex)
        {
            roleId = id;
            role = legacyIndex;
            return true;
        }

        public bool SetRoleType(POSITION_TYPE? value)
        {
            roleType = value;
            return true;
        }

        public bool SetTimeWindow(TimeWindow timeWindow)
        {
            customWorkShift = timeWindow;
            return true;
        }
    }
}
