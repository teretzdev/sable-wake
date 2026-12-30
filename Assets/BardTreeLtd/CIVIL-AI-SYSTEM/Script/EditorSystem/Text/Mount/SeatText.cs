#if UNITY_EDITOR
namespace BardTreeLtd.CivilAiSystem.EditorSystem.Text
{
    public static class SeatText
    {
        public static string MOUNT_SEAT_TITLE = "Mount Seat";
        public static string MOUNT_SEAT_DESC = "This is where an agent can sit/use a mount from.";
        
        public static string MOUNT_SEAT_DISTANCE_TOLERANCE = "Distance Tolerance";
        public static string MOUNT_SEAT_DISTANCE_TOLERANCE_TOOLTIP = "How close the agent has to get to the seat or mount location before being 'snapped' to the seat position. Shown via blue wireframe sphere.";

        public static string MOUNT_SEAT_APPLICATOR_ENABLED = "Control Point";
        public static string MOUNT_SEAT_APPLICATOR_ENABLED_TOOLTIP = "When enabled allows the agent to control the mount from this seat. Shown via blue sphere.";

        public static string MOUNT_SEAT_DISMOUNT_SLOT = "Dismount Location";
        public static string MOUNT_SEAT_DISMOUNT_SLOT_TOOLTIP = "When an agent dismounts they will 'snap' to this location, if no dismount slot then the mount location will be used. Shown via green sphere.";

        public static string MOUNT_SEAT_TRANSITION_STYLE = "Transition Style";
        public static string MOUNT_SEAT_TRANSITION_STYLE_TOOLTIP = "How the agent travels between the mount location and the seat while the animation plays. Blend carries it across, which is what a mocap transition clip needs when the animator has Apply Root Motion off. Snap leaves it where it stands and places it at the end, for a clip authored in place. Snap First places it in the seat and then plays the mount animation there, for a mount location with no room to perform it.";

        public static string MOUNT_SEAT_TRANSITION_LEAD_IN = "Transition Lead In";
        public static string MOUNT_SEAT_TRANSITION_LEAD_IN_TOOLTIP = "Seconds to hold still at the start of a blended transition, to cover the animator crossfading into the clip. Match it to the transition duration into the Dynamic states on your agent controller; the shipped one uses 0.25.";

        public static string MOUNT_SEAT_MOUNT_ANIMATION = "Mount Animation";
        public static string MOUNT_SEAT_MOUNT_ANIMATION_TOOLTIP = "Played at the mount location before the agent takes the seat. Leave empty to have the agent sit immediately on arrival.";

        public static string MOUNT_SEAT_DISMOUNT_ANIMATION = "Dismount Animation";
        public static string MOUNT_SEAT_DISMOUNT_ANIMATION_TOOLTIP = "Played from the seat before the agent is moved to the dismount location. Leave empty to have the agent stand immediately.";

        public static string MOUNT_SEAT_MOUNT_SLOT = "Mount Location";
        public static string MOUNT_SEAT_MOUNT_SLOT_TOOLTIP = "When an agent mounts they will do it from this location, it will also be used on dismount if there is no dismount location set. Shown via red sphere.";
    }
}
#endif