using System.Collections;

namespace BardTreeLtd.CivilAiSystem.Common.Orchestrator
{
    // Backing strategy for an orchestrator. Grouping / ordering moved to
    // IAgentGroupingService, so a data strategy only exposes its tick rate and its
    // processing coroutine (which reads the shared grouping).
    public interface IOrchestratorData<T>
    {
        float GetTickRate();

        IEnumerator Process();
    }
}
