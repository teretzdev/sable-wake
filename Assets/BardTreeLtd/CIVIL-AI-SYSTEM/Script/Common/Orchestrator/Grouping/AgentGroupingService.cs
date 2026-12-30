using System.Collections;
using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Orchestrator
{
    // Groups agents into distance bands for LOD. A regroup is an O(n) rebucket (no sort -
    // processing order within a band is irrelevant) using squared distances against
    // pre-squared thresholds. Each rebucket builds a fresh snapshot and publishes it with a
    // single reference assignment; any orchestrator still iterating the previous snapshot
    // keeps a stable, never-mutated list (safe for any number of concurrent readers).
    // Rebuckets happen at most ~once per groupingTickRate, so the per-regroup allocation is
    // negligible.
    public class AgentGroupingService : IAgentGroupingService
    {
        readonly List<IAgentService> source = new List<IAgentService>();

        List<List<IAgentService>> front;   // published snapshot (read by orchestrators)

        float[] sqrThresholds = System.Array.Empty<float>();
        int bandCount = 1;

        readonly float groupingTickRate;
        readonly float sqrMoveThreshold;

        bool dirty = true;

        EnumeratorService enumeratorServiceOrder;

        public AgentGroupingService(float[] thresholds, float groupingTickRate, float moveThreshold)
        {
            this.groupingTickRate = Mathf.Max(0f, groupingTickRate);
            this.sqrMoveThreshold = moveThreshold * moveThreshold;
            SetThresholds(thresholds);
        }

        public int GroupCount => bandCount;

        public void SetThresholds(float[] thresholds)
        {
            thresholds ??= System.Array.Empty<float>();

            // Pre-square the thresholds once so the per-agent lookup avoids a sqrt.
            sqrThresholds = new float[thresholds.Length];
            for (int i = 0; i < thresholds.Length; i++)
                sqrThresholds[i] = thresholds[i] * thresholds[i];

            bandCount = thresholds.Length + 1;

            front = NewBuffer(bandCount);
            dirty = true;
        }

        static List<List<IAgentService>> NewBuffer(int bands)
        {
            var buffer = new List<List<IAgentService>>(bands);
            for (int i = 0; i < bands; i++)
                buffer.Add(new List<IAgentService>());
            return buffer;
        }

        public void Set(List<IAgentService> agents)
        {
            source.Clear();
            if (agents != null)
                source.AddRange(agents);
            dirty = true;
        }

        public void Add(IAgentService agent)
        {
            if (agent == null || source.Contains(agent))
                return;
            source.Add(agent);
            dirty = true;
        }

        public void Remove(IAgentService agent)
        {
            if (agent != null && source.Remove(agent))
                dirty = true;
        }

        public IReadOnlyList<IReadOnlyList<IAgentService>> GetGroups() => front;

        int BandOf(Vector3 position, Vector3 focalPoint)
        {
            float sqr = (position - focalPoint).sqrMagnitude;
            for (int i = 0; i < sqrThresholds.Length; i++)
            {
                if (sqr <= sqrThresholds[i])
                    return i;
            }
            return bandCount - 1;
        }

        void Rebucket(Vector3 focalPoint)
        {
            var next = NewBuffer(bandCount);

            for (int i = 0; i < source.Count; i++)
            {
                var agent = source[i];
                if (!UnityObjectLifetime.IsLive(agent))
                    continue;

                next[BandOf(agent.transform.position, focalPoint)].Add(agent);
            }

            // Single-assignment publish: any consumer holding the old 'front' keeps
            // iterating a stable, never-mutated list.
            front = next;
        }

        public IEnumerator Order(Transform focalPoint)
        {
            if (focalPoint == null)
                yield break;

            Vector3 lastFocalPoint = focalPoint.position;
            float timer = 0f;

            Rebucket(lastFocalPoint);
            dirty = false;

            while (true)
            {
                yield return null;

                if (focalPoint == null)
                    yield break;

                timer += Time.deltaTime;

                bool timeDue = timer >= groupingTickRate;
                bool cameraJumped = sqrMoveThreshold > 0f
                    && (focalPoint.position - lastFocalPoint).sqrMagnitude >= sqrMoveThreshold;

                if (dirty || timeDue || cameraJumped)
                {
                    Rebucket(focalPoint.position);
                    lastFocalPoint = focalPoint.position;
                    timer = 0f;
                    dirty = false;
                }
            }
        }

        public bool OrderStart(Transform focalPoint)
        {
            if (enumeratorServiceOrder != null)
                enumeratorServiceOrder.CleanUp();

            enumeratorServiceOrder = EnumeratorService.Create(Order(focalPoint));
            enumeratorServiceOrder.StartProcess();
            return true;
        }

        public bool OrderStop()
        {
            if (enumeratorServiceOrder != null)
                return enumeratorServiceOrder.StopProcess();

            return false;
        }
    }
}
