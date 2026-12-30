using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    public enum InterruptOutcome
    {
        Completed,
        Failed,
        Cancelled,
        AbandonRefused
    }

    public interface IInterruptSource
    {
        string SourceId { get; }

        void OnInterruptEnded(IAgentService agent, InterruptRequest request, InterruptOutcome outcome);
    }

    public interface IInterruptTargetProvider
    {
        bool IsValid { get; }

        Item GoalItem { get; }

        bool TryGetStandPoint(IAgentService agent, out Vector3 position, out Vector3? facing);
    }

    public sealed class InterruptRequest
    {
        public InterruptRequest(
            InterruptKind kind,
            IInterruptSource source,
            IInterruptTargetProvider target = null,
            AbandonTier? tierOverride = null,
            float? weightOverride = null,
            float issuedAt = 0f)
        {
            Kind = kind;
            Source = source;
            Target = target;
            Tier = tierOverride ?? kind.DefaultTier;
            Weight = Mathf.Clamp01(weightOverride ?? kind.DefaultWeight);
            IssuedAt = issuedAt;
        }

        public InterruptKind Kind { get; }

        public AbandonTier Tier { get; }

        public float Weight { get; }

        public IInterruptSource Source { get; }

        public IInterruptTargetProvider Target { get; }

        public float IssuedAt { get; }
    }
}
