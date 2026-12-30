#if UNITY_EDITOR
namespace BardTreeLtd.CivilAiSystem.EditorSystem.Text
{
    public static class MountText
    {
        public static string MOUNT_TITLE = "Mount";
        public static string MOUNT_DESC = "A form of transportation which can have one or more seats.";
        
        public static string MOUNT_OBJECT = "Mount Transform";
        public static string MOUNT_OBJECT_TOOLTIP = "The root (highest parent) transform object of the mount.";

        public static string MOUNT_SEAT_WIDGET = "Seats";

        public static string MOUNT_REQUIREMENT = "Mount";
        public static string MOUNT_REQUIREMENT_TOOLTIP = "What this action needs of a seated agent. AUTO: stay seated for Idle, Await for Mount to be Filled, a Mount of a compatible item and a Locate whose POI action that item performs seated; stand up from a passenger seat before anything that travels; keep driving from a control seat. KEEP: never stand up for this action. UNMOUNTED: always stand up first, even from a control seat.";
    }
}
#endif