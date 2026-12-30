namespace BardTreeLtd.CivilAiSystem
{
    public enum AI_STATE
    {
        IDLE,
        GOING_TO_WORK,
        WORK,
        HOME,
        DEALING_WITH_NEED,

        // Append only. Saved games store this as its ordinal.
        INTERRUPTED
    }
}
