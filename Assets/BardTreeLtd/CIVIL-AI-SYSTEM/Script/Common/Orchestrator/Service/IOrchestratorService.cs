namespace BardTreeLtd.CivilAiSystem.Common.Orchestrator
{
    // An orchestrator drives one processing concern (action, need, render) over the shared
    // agent grouping. Grouping / ordering now lives in IAgentGroupingService, so an
    // orchestrator only needs to start and stop its processing coroutine.
    public interface IOrchestratorService<T>
    {
        bool Start();

        bool Stop();

        bool IsRunning();

        float GetRateTicker();
    }
}
