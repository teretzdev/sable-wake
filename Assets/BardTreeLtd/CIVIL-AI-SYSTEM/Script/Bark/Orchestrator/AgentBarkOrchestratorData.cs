using System;
using System.Collections;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Common.Orchestrator;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    public class AgentBarkOrchestratorData : IOrchestratorData<IAgentService>
    {
        readonly IAgentGroupingService grouping;
        readonly IBarkService barkService;
        readonly float tickRate;
        readonly float tickJitter;
        readonly int barkUpToBand;
        readonly Func<float> random;

        public AgentBarkOrchestratorData(
            IAgentGroupingService grouping,
            IBarkService barkService,
            float tickRate,
            float tickJitter,
            int barkUpToBand,
            Func<float> random = null)
        {
            this.grouping = grouping;
            this.barkService = barkService;
            this.tickRate = Mathf.Max(0f, tickRate);
            this.tickJitter = Mathf.Clamp01(tickJitter);
            this.barkUpToBand = Mathf.Max(1, barkUpToBand);
            this.random = random ?? (() => UnityEngine.Random.value);
        }

        public float GetTickRate()
        {
            return tickRate;
        }

        public float NextDelay()
        {
            float offset = tickJitter * (random() * 2f - 1f);
            return Mathf.Max(0f, tickRate * (1f + offset));
        }

        public IEnumerator Process()
        {
            while (true)
            {
                var groups = grouping.GetGroups();
                int bands = Mathf.Min(groups.Count, barkUpToBand);

                for (int group = 0; group < bands; group++)
                {
                    var band = groups[group];
                    for (int character = 0; character < band.Count; character++)
                    {
                        var agent = band[character];
                        if (!UnityObjectLifetime.IsLive(agent))
                            continue;

                        barkService.TryBark(agent);
                    }

                    yield return null;
                }

                yield return new WaitForSeconds(NextDelay());
            }
        }
    }
}
