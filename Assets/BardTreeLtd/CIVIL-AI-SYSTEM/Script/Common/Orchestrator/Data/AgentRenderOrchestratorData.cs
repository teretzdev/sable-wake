using BardTreeLtd.CivilAiSystem.Agent;
using System.Collections;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Orchestrator
{
    // Toggles agent renderers by distance band. Reads the shared grouping and disables
    // renderers for bands at or beyond cullFromBand; nearer bands stay visible.
    public class AgentRenderOrchestratorData : IOrchestratorData<IAgentService>
    {
        readonly IAgentGroupingService grouping;

        readonly float tickRate;
        readonly int cullFromBand;

        public AgentRenderOrchestratorData(
            IAgentGroupingService grouping,
            float tickRate,
            int cullFromBand
        )
        {
            this.grouping = grouping;
            this.tickRate = tickRate;
            this.cullFromBand = cullFromBand;
        }

        public float GetTickRate()
        {
            return tickRate;
        }

        public IEnumerator Process()
        {
            while (true)
            {
                var groups = grouping.GetGroups();

                for (int group = 0; group < groups.Count; group++)
                {
                    bool visible = group < cullFromBand;
                    var band = groups[group];

                    for (int character = 0; character < band.Count; character++)
                    {
                        var agent = band[character];
                        agent?.GetRendererController()?.SetRendered(visible);
                    }

                    yield return null;
                }

                yield return new WaitForSeconds(tickRate);
            }
        }
    }
}
