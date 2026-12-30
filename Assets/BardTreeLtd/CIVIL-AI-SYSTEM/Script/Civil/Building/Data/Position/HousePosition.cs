
using System;
using BardTreeLtd.CivilAiSystem;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public class HousePosition : IPosition
    {
        public int GetRole()
        {
            return 0;
        }

        public string GetRoleId()
        {
            return null;
        }

        public POSITION_TYPE? GetRoleType()
        {
            return null;
        }

        public TimeWindow GetTimeWindow()
        {
            return null;
        }

        public bool SetRole(int value)
        {
            return false;
        }

        public bool SetRoleId(string id, int legacyIndex)
        {
            return false;
        }

        public bool SetRoleType(POSITION_TYPE? value)
        {
            return false;
        }

        public bool SetTimeWindow(TimeWindow timeWindow)
        {
            return false;
        }
    }
}
