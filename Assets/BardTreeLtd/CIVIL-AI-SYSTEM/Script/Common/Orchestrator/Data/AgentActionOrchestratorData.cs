using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.Shared.Timing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Orchestrator
{
    // Ticks agent action/behaviour processing. Reads the shared grouping and applies
    // frequency-only LOD: nearer bands are processed every tick, farther bands every Nth
    // tick per the data-driven bandInterval array.
    public class AgentActionOrchestratorData : IOrchestratorData<IAgentService>
    {
        readonly IAgentGroupingService grouping;
        readonly ITimeService timeService;

        readonly int maxBatchSize;
        readonly float tickRate;
        readonly int[] bandInterval;

        public AgentActionOrchestratorData(
            IAgentGroupingService grouping,
            int maxBatchSize,
            float tickRate,
            int[] bandInterval,
            ITimeService timeService
        )
        {
            this.grouping = grouping;
            this.timeService = timeService;
            this.maxBatchSize = maxBatchSize;
            this.tickRate = tickRate;
            this.bandInterval = bandInterval;
        }

        public float GetTickRate()
        {
            return tickRate;
        }

        int BandInterval(int group)
        {
            if (bandInterval == null || bandInterval.Length == 0)
                return 1;

            return Mathf.Max(1, bandInterval[Mathf.Min(group, bandInterval.Length - 1)]);
        }

        public IEnumerator Process()
        {
            int tick = 0;

            while (true)
            {
                var groups = grouping.GetGroups();
                float currentTime = timeService.GetTimeOfDay();
                int processCount = 0;

                for (int group = 0; group < groups.Count; group++)
                {
                    if (tick % BandInterval(group) != 0)
                        continue;

                    var band = groups[group];
                    for (int character = 0; character < band.Count; character++)
                    {
                        var agent = band[character];
                        if (agent == null)
                            continue;

                        if (agent.GetControllerService().UpdateWeighting(agent, currentTime))
                            processCount++;

                        agent.UpdateProcess(timeService);

                        if (maxBatchSize > 0 && processCount % maxBatchSize == 0)
                            yield return null;
                    }
                    yield return null;
                }

                tick++;
                yield return new WaitForSeconds(tickRate);
            }
        }
    }
}
