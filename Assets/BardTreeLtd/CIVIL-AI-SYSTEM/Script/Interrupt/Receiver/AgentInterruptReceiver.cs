using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviour.Utils;
using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Module;
using System;
using System.Collections.Generic;
using UnityEngine;
using IAgentService = BardTreeLtd.CivilAiSystem.Agent.IAgentService;

namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    [DisallowMultipleComponent]
    public sealed class AgentInterruptReceiver : MonoBehaviour, IInterruptReceiver
    {
        public const string ActiveKey = "interrupt.active";
        public const string KindKey = "interrupt.kind";
        public const string LastKey = "interrupt.last";
        public const string CountKeyPrefix = "interrupt.count.";

        static readonly BehaviourType[] HostOrder = { BehaviourType.Work, BehaviourType.Need, BehaviourType.Reactive };

        readonly Dictionary<InterruptKind, float> kindCooldownUntil = new Dictionary<InterruptKind, float>();
        readonly Dictionary<(InterruptKind, string), float> sourceCooldownUntil = new Dictionary<(InterruptKind, string), float>();

        IAgentService agent;
        IInterruptService service;
        bool holdsCapacity;

        internal Func<float> Clock = () => Time.time;

        public InterruptRequest Active { get; private set; }

        public IInterruptHost ActiveHost { get; private set; }

        public bool IsInterrupted => Active != null;

        public IInterruptTargetProvider ActiveTarget => Active?.Target;

        public IAgentService Agent => agent ??= GetComponent<IAgentService>();

        IInterruptService Service => service ??= ModuleInitializer.GetService<IInterruptService>();

        internal void UseService(IInterruptService candidate) { service = candidate; }

        void OnDisable()
        {
            TryCancel();
        }

        public InterruptResponse Offer(InterruptRequest request)
        {
            var response = Decide(request);
            Trace(request, response.ToString());
            return response;
        }

        public bool TryCancel()
        {
            if (ActiveHost == null)
                return false;

            ActiveHost.Cancel(Agent);
            return true;
        }

        public void NotifyEnded(InterruptRequest request, InterruptOutcome outcome)
        {
            if (request == null || !ReferenceEquals(request, Active))
                return;

            Active = null;
            ActiveHost = null;

            float now = Clock();

            kindCooldownUntil[request.Kind] = now + request.Kind.AgentCooldownSeconds;

            if (request.Source != null && request.Kind.SourceCooldownSeconds > 0f)
                sourceCooldownUntil[(request.Kind, request.Source.SourceId)] = now + request.Kind.SourceCooldownSeconds;

            ReleaseHeldCapacity();

            var blackboard = Agent?.GetBlackboardService();
            if (blackboard != null)
            {
                blackboard.SetBool(BlackboardScope.Agent, ActiveKey, false);
                blackboard.Remove(BlackboardScope.Agent, KindKey);
                blackboard.SetString(BlackboardScope.Agent, LastKey, request.Kind.name);
                blackboard.Increment(BlackboardScope.Agent, CountKeyPrefix + request.Kind.name);
            }

            Trace(request, outcome.ToString());
            request.Source?.OnInterruptEnded(Agent, request, outcome);
        }

        InterruptResponse Decide(InterruptRequest request)
        {
            if (request?.Kind == null)
                return InterruptResponse.Declined(InterruptDeclineReason.NoHandlerForKind);

            if (Service == null || !Service.Enabled)
                return InterruptResponse.Declined(InterruptDeclineReason.Disabled);

            if (Agent == null || Agent.GetControllerService() == null || !Agent.HasRuntimeBehaviourControllers())
                return InterruptResponse.Declined(InterruptDeclineReason.AgentNotReady);

            if (Agent.GetPauseService()?.IsPaused() == true)
                return InterruptResponse.Declined(InterruptDeclineReason.AgentPaused);

            if (IsInterrupted || AnyHostHandling())
                return InterruptResponse.Declined(InterruptDeclineReason.AlreadyInterrupted);

            if (IsOnCooldown(request))
                return InterruptResponse.Declined(InterruptDeclineReason.OnCooldown);

            if (request.Target != null && !request.Target.IsValid)
                return InterruptResponse.Declined(InterruptDeclineReason.TargetInvalid);

            var host = FindHost(request.Kind, out bool hasFlowSomewhere);

            if (host == null)
                return InterruptResponse.Declined(hasFlowSomewhere ? InterruptDeclineReason.HostUnavailable : InterruptDeclineReason.NoHandlerForKind);

            var processor = Agent.GetActionProcessor();
            bool mounted = Agent.GetApplicatorService()?.GetMoveApplicator()?.HasMount() == true;
            var gate = AbandonGate.Evaluate(request.Tier, processor?.GetActionProcessState(), mounted);

            if (gate != AbandonResult.Abandoned && gate != AbandonResult.NoAction)
                return InterruptResponse.Declined(InterruptDeclineReason.AbandonRefused);

            if (!Service.TryAcquireCapacity())
                return InterruptResponse.Declined(InterruptDeclineReason.GlobalCapReached);

            holdsCapacity = true;

            if (!host.Accept(request, this))
            {
                ReleaseHeldCapacity();
                return InterruptResponse.Declined(InterruptDeclineReason.AlreadyInterrupted);
            }

            Active = request;
            ActiveHost = host;

            var blackboard = Agent.GetBlackboardService();
            if (blackboard != null)
            {
                blackboard.SetBool(BlackboardScope.Agent, ActiveKey, true);
                blackboard.SetString(BlackboardScope.Agent, KindKey, request.Kind.name);
            }

            return InterruptResponse.AcceptedNow(host.HostKind);
        }

        IInterruptHost FindHost(InterruptKind kind, out bool hasFlowSomewhere)
        {
            hasFlowSomewhere = false;

            for (int i = 0; i < HostOrder.Length; i++)
            {
                var host = HostFor(HostOrder[i]);

                if (host == null || !host.HasFlowFor(kind))
                    continue;

                hasFlowSomewhere = true;

                if (host.CanHandle(kind, Agent))
                    return host;
            }

            return null;
        }

        bool AnyHostHandling()
        {
            for (int i = 0; i < HostOrder.Length; i++)
            {
                if (HostFor(HostOrder[i])?.IsHandling == true)
                    return true;
            }

            return false;
        }

        IInterruptHost HostFor(BehaviourType type)
        {
            try
            {
                return Agent.GetControllerService().GetController(type) as IInterruptHost;
            }
            catch (KeyNotFoundException)
            {
                return null;
            }
        }

        bool IsOnCooldown(InterruptRequest request)
        {
            float now = Clock();

            if (kindCooldownUntil.TryGetValue(request.Kind, out float until) && now < until)
                return true;

            return request.Source != null
                && sourceCooldownUntil.TryGetValue((request.Kind, request.Source.SourceId), out float sourceUntil)
                && now < sourceUntil;
        }

        void ReleaseHeldCapacity()
        {
            if (!holdsCapacity)
                return;

            holdsCapacity = false;
            Service?.ReleaseCapacity();
        }

        void Trace(InterruptRequest request, string result)
        {
            Service?.Trace(new InterruptTraceEntry(
                Clock(),
                request?.Source?.SourceId ?? "?",
                Agent?.GetID() ?? name,
                request?.Kind != null ? request.Kind.name : "?",
                result));
        }
    }
}
