using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.Agent;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Orchestrator
{
    // Owns the single distance-band grouping of agents that the Action / Need / Render
    // orchestrators all consume. Grouping is computed once per ordering cycle against a
    // focal point (the player camera) so the orchestrators no longer each re-sort the
    // population.
    public interface IAgentGroupingService
    {
        // Replace the whole agent set. Cheap - only updates the source list; the next
        // rebucket reflects it.
        void Set(List<IAgentService> agents);

        // Add / remove a single agent from the source set.
        void Add(IAgentService agent);
        void Remove(IAgentService agent);

        // Configure the distance-band thresholds. Band count is thresholds.Length + 1
        // (the final band is the "> last threshold" data-point band).
        void SetThresholds(float[] thresholds);

        // The current published grouping snapshot. Outer index = distance band
        // (0 = nearest), inner list = agents in that band.
        IReadOnlyList<IReadOnlyList<IAgentService>> GetGroups();

        // Number of distance bands (thresholds.Length + 1).
        int GroupCount { get; }

        // Start / stop the regroup coroutine that keeps the grouping current relative to
        // the focal point.
        bool OrderStart(Transform focalPoint);
        bool OrderStop();
    }
}
