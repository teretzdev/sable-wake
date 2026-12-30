namespace BardTreeLtd.Shared.Agent
{
    public static class AgentLifecycle
    {
        public static event System.Action<IAgentService> AgentStarted;

        public static void NotifyAgentStarted(IAgentService agent)
        {
            AgentStarted?.Invoke(agent);
        }
    }
}
