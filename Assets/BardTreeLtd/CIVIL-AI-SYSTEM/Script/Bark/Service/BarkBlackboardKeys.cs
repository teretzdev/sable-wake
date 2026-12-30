namespace BardTreeLtd.CivilAiSystem.Bark
{
    public static class BarkBlackboardKeys
    {
        public const string AgentUntil = "bark.agent.until";
        public const string HushUntil = "bark.hush.until";

        public static string CollectionUntil(BarkCollection collection)
        {
            return "bark.collection." + collection.GetUniqueId() + ".until";
        }

        public static string LineUntil(BarkData bark)
        {
            return "bark.line." + bark.GetLineId() + ".until";
        }
    }
}
