namespace BardTreeLtd.Shared.Agent
{
    public static class DialogueConstants
    {
        // A cap, not a default: only the headless session opens with more than two.
        public const int MaxParticipants = 8;

        // Below this a conversation stands on a line; at or above it, on a ring.
        public const int MinimumFormationParticipants = 3;
    }
}
