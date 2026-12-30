namespace BardTreeLtd.CivilAiSystem.Common.Objects
{
    /// <summary>
    /// Implemented by nav agents whose pathfinding backend stops at the end of the computed
    /// path rather than at the goal that was asked for.
    /// </summary>
    /// <remarks>
    /// A* Pathfinding Project is the case this exists for. Its AIPath ends movement once it
    /// reaches the last node of the path, which sits on the graph -- so a goal that is off the
    /// graph, or between nodes, leaves the agent short of where the action wanted it. The
    /// system's arrival check measures the real distance to the goal, so the agent never
    /// arrives and the action stalls.
    ///
    /// Kept separate from <see cref="INavMeshAgent"/> deliberately: Unity's NavMeshAgent and
    /// Agents Navigation have no equivalent switch, and custom nav agents written against the
    /// existing interface must keep compiling. Backends that can honour the request opt in.
    /// </remarks>
    public interface IExactDestinationNavMeshAgent
    {
        /// <summary>
        /// When true, the agent keeps moving to the exact goal position after it reaches the
        /// end of its path. When false, the backend's own close-to-destination behaviour stands.
        /// </summary>
        void SetContinueToExactDestination(bool value);
    }
}
