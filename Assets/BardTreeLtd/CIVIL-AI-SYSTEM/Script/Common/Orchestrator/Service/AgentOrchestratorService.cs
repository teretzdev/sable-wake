using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Bark;

namespace BardTreeLtd.CivilAiSystem.Common.Orchestrator
{
    public class AgentOrchestratorService : OrchestratorService<IAgentService>, IAgentActionOrchestratorService, IAgentNeedOrchestratorService, IAgentRenderOrchestratorService, IAgentBarkOrchestratorService
    {
        public AgentOrchestratorService(IOrchestratorData<IAgentService> data) : base(data)
        {
        }
    }
}
