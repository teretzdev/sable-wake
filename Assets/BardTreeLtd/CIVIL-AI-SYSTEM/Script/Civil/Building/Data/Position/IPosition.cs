using System;
using BardTreeLtd.CivilAiSystem;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public interface IPosition
    {
        TimeWindow GetTimeWindow();

        bool SetTimeWindow(TimeWindow timeWindow);

        /// <summary>
        /// Legacy fallback: the role's position in the Job List. Only consulted when
        /// <see cref="GetRoleId"/> is empty, because a re-ordered list makes it mean a different job.
        /// </summary>
        int GetRole();

        /// <summary>
        /// Legacy fallback setter. Clears the role id, so an index written on its own cannot be
        /// outvoted by a stale id. Prefer <see cref="SetRoleId"/>.
        /// </summary>
        bool SetRole(int value);

        /// <summary>The work role's stable id (BaseNode.id). Empty on data authored before ids existed.</summary>
        string GetRoleId();

        /// <summary>
        /// Writes both representations at once. <paramref name="legacyIndex"/> keeps the index in the
        /// serialised format for older readers; <paramref name="id"/> is what readers prefer. One
        /// atomic setter rather than two, so no call order can leave the pair disagreeing.
        /// </summary>
        bool SetRoleId(string id, int legacyIndex);

        POSITION_TYPE? GetRoleType();

        bool SetRoleType(POSITION_TYPE? value);
    }
}
