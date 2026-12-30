namespace BardTreeLtd.CivilAiSystem.Common.Objects
{
    /// <summary>
    /// Supplies the movement backend for the agent it sits on, in place of the module's Nav Mode.
    /// </summary>
    /// <remarks>
    /// Implement it on a component on the agent's GameObject. The agent is configured with the
    /// module's navigation settings once created, exactly as the built-in backends are.
    /// </remarks>
    public interface INavMeshAgentProvider
    {
        INavMeshAgent CreateNavMeshAgent();
    }
}
