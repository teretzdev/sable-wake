using BardTreeLtd.Shared.Utils.Base.Unity;

namespace BardTreeLtd.Shared.Agent
{
    public static class AgentDisplayName
    {
        // Empty for a missing or destroyed agent; the object's name when it has no display name of its own.
        public static string Of(IAgentService agent)
        {
            if (!UnityObjectLifetime.IsLive(agent))
                return string.Empty;

            var name = agent.GetDisplayName();
            return !string.IsNullOrEmpty(name) ? name : agent.name;
        }
    }
}
