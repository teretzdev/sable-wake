namespace BardTreeLtd.CivilAiSystem
{
    public enum LOOKING_TYPES
    {
        NONE,
        FACE_CLOSEST_ITEM,
        FACE_CLOSEST_OWNED_ITEM,
        FACE_SAME_AS_GOAL_ITEM,
        FACE_SAME_AS_CLOSEST_ITEM,

        // Append only. These serialize as ints into every authored action, so inserting a
        // member above this line silently re-maps the LookAt of every existing node.
        FACE_USE_SPOT_FORWARD,

        FACE_INTERRUPT_TARGET
    }
}
