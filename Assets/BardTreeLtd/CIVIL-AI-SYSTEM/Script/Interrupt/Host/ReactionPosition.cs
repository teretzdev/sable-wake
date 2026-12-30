using BardTreeLtd.CivilAiSystem.Civil.Building;

namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    public sealed class ReactionPosition : IPosition
    {
        public string ReactionId { get; set; }

        public string GetRoleId() { return ReactionId; }

        public int GetRole() { return -1; }

        public bool SetRoleId(string id, int legacyIndex) { return false; }

        public bool SetRole(int value) { return false; }

        public TimeWindow GetTimeWindow() { return null; }

        public bool SetTimeWindow(TimeWindow timeWindow) { return false; }

        public POSITION_TYPE? GetRoleType() { return null; }

        public bool SetRoleType(POSITION_TYPE? value) { return false; }
    }
}
