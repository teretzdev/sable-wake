using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Common.Marks;
using BardTreeLtd.CivilAiSystem.Interrupt;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.Shared.Requirements;
using System;
using System.Collections.Generic;
using UnityEngine;
using BardTreeLtd.Shared.Utils.Base.Unity;

namespace BardTreeLtd.CivilAiSystem.Interest
{
    [DisallowMultipleComponent]
    public sealed class InterestSpot : MonoBehaviour, IInterruptSource
    {
        [SerializeField, Tooltip("The interrupt kind a passing agent is offered. A reaction for it must exist in the reactive tree.")]
        InterruptKind kind;

        [SerializeField] InterestSpotShape shape = InterestSpotShape.Solo;

        [SerializeField, Tooltip("The per-activity switch. Off, the spot makes no offers at all.")]
        bool activityEnabled = true;

        [SerializeField, Range(0f, 1f), Tooltip("Chance an eligible passer-by stops. Rolled once per visit to the volume.")]
        float probability = 0.15f;

        [SerializeField, Min(0f), Tooltip("Seconds after an accepted offer before the spot offers again.")]
        float spotCooldownSeconds = 20f;

        [SerializeField, Tooltip("Optional. Agents that fail these are never offered.")]
        RequirementCollection requirements;

        [SerializeField, Tooltip("Solo: the item whose use spot the agent stands at. Defaults to the Item on this object.")]
        Item anchor;

        [SerializeField, Tooltip("Gathering: the marks the audience occupies.")]
        MarkGroup audienceMarks;

        readonly List<Lease> leases = new List<Lease>();
        readonly HashSet<IAgentService> rolled = new HashSet<IAgentService>();

        IAgentService soloHolder;
        float nextOfferTime = float.NegativeInfinity;
        string sourceId;

        internal IRandomSource Random { get; set; } = UnityRandomSource.Instance;

        internal Func<float> Clock = () => Time.time;

        public InterruptKind Kind => kind;

        public InterestSpotShape Shape => shape;

        public bool ActivityEnabled
        {
            get => activityEnabled;
            set => activityEnabled = value;
        }

        public float Probability => probability;

        public int ActiveVisitorCount => leases.Count;

        public string SourceId => sourceId ??= $"interest:{UnityObjectIdentity.KeyOf(this)}";

        Item Anchor => anchor != null ? anchor : anchor = GetComponent<Item>();

        void OnDisable()
        {
            CancelAll();
        }

        public bool IsSoloHolder(IAgentService agent)
        {
            return agent != null && ReferenceEquals(soloHolder, agent);
        }

        public bool HasCapacity()
        {
            switch (shape)
            {
                case InterestSpotShape.Gathering:
                    return audienceMarks != null && audienceMarks.HasSpace();
                default:
                    return !UnityObjectLifetime.IsLive(soloHolder) && Anchor != null && !Anchor.IsReserved() && !Anchor.IsInUse();
            }
        }

        public InterestGateResult EvaluateSpot(float now)
        {
            return InterestSpotGate.EvaluateSpot(activityEnabled, kind != null, now, nextOfferTime, HasCapacity());
        }

        public InterestGateResult TryOffer(AgentInterruptReceiver receiver, float now)
        {
            var agent = receiver != null ? receiver.Agent : null;

            if (agent == null)
                return InterestGateResult.Declined;

            var spotGate = EvaluateSpot(now);

            if (spotGate != InterestGateResult.Allowed)
                return spotGate;

            bool alreadyRolled = rolled.Contains(agent);
            bool requirementsMet = requirements == null || requirements.IsMet(agent);
            float roll = alreadyRolled ? 0f : Random.Value01();

            var agentGate = InterestSpotGate.EvaluateAgent(
                IsVisiting(agent), receiver.IsInterrupted, alreadyRolled, requirementsMet, roll, probability);

            if (agentGate == InterestGateResult.RollFailed || agentGate == InterestGateResult.RequirementsNotMet)
                rolled.Add(agent);

            if (agentGate != InterestGateResult.Allowed)
                return agentGate;

            rolled.Add(agent);

            var target = Claim(agent);

            if (target == null)
                return InterestGateResult.NoCapacity;

            var request = new InterruptRequest(kind, this, target, AbandonTier.Polite, issuedAt: now);
            var response = receiver.Offer(request);

            if (!response.Accepted)
            {
                Release(target);
                return InterestGateResult.Declined;
            }

            leases.Add(new Lease(receiver, request, target));
            nextOfferTime = now + spotCooldownSeconds;
            return InterestGateResult.Allowed;
        }

        public void OnOccupantLeft(IAgentService agent)
        {
            if (agent != null)
                rolled.Remove(agent);
        }

        public void SweepLeases()
        {
            for (int i = leases.Count - 1; i >= 0; i--)
            {
                var lease = leases[i];

                if (lease.Receiver == null || !ReferenceEquals(lease.Receiver.Active, lease.Request))
                {
                    Release(lease.Target);
                    leases.RemoveAt(i);
                }
            }
        }

        public void CancelAll()
        {
            for (int i = leases.Count - 1; i >= 0; i--)
            {
                var lease = leases[i];
                leases.RemoveAt(i);

                if (lease.Receiver != null && ReferenceEquals(lease.Receiver.Active, lease.Request))
                    lease.Receiver.TryCancel();

                Release(lease.Target);
            }

            rolled.Clear();
        }

        public void OnInterruptEnded(IAgentService agent, InterruptRequest request, InterruptOutcome outcome)
        {
            for (int i = leases.Count - 1; i >= 0; i--)
            {
                if (!ReferenceEquals(leases[i].Request, request))
                    continue;

                Release(leases[i].Target);
                leases.RemoveAt(i);
            }
        }

        bool IsVisiting(IAgentService agent)
        {
            for (int i = 0; i < leases.Count; i++)
            {
                if (ReferenceEquals(leases[i].Receiver?.Agent, agent))
                    return true;
            }

            return false;
        }

        IInterruptTargetProvider Claim(IAgentService agent)
        {
            switch (shape)
            {
                case InterestSpotShape.Gathering:
                    return audienceMarks != null && audienceMarks.TryReserveNearest(agent, out var claim) ? claim : null;

                default:
                    if (UnityObjectLifetime.IsLive(soloHolder) || Anchor == null)
                        return null;

                    soloHolder = agent;
                    return new ItemUseSpotTarget(this, Anchor, agent);
            }
        }

        void Release(IInterruptTargetProvider target)
        {
            switch (target)
            {
                case MarkClaim claim:
                    claim.Release();
                    break;
                case ItemUseSpotTarget solo when ReferenceEquals(soloHolder, solo.Holder):
                    soloHolder = null;
                    break;
            }
        }

        sealed class Lease
        {
            public Lease(AgentInterruptReceiver receiver, InterruptRequest request, IInterruptTargetProvider target)
            {
                Receiver = receiver;
                Request = request;
                Target = target;
            }

            public AgentInterruptReceiver Receiver { get; }
            public InterruptRequest Request { get; }
            public IInterruptTargetProvider Target { get; }
        }
    }
}
