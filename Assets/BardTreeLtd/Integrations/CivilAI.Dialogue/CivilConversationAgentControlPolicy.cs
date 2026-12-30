using System;
using System.Collections;
using System.Collections.Generic;
using BardTreeLtd.DialogueSystem.Conversation.Policy;
using BardTreeLtd.DialogueSystem.Settings;
using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;
using SharedAgentService = BardTreeLtd.Shared.Agent.IAgentService;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    public sealed class CivilConversationAgentControlPolicy : IConversationAgentControlPolicy
    {
        readonly ConversationApproachSettings settings;

        [Obsolete("Pass the ConversationApproachSettings. This keeps the 1.0 tuning: the factory settings.")]
        public CivilConversationAgentControlPolicy() : this(new ConversationApproachSettings())
        {
        }

        public CivilConversationAgentControlPolicy(ConversationApproachSettings settings)
        {
            this.settings = settings ?? new ConversationApproachSettings();
        }

        public bool Handles(SharedAgentService agent)
        {
            return CivilAgents.Of(agent) != null;
        }

        public void Acquire(SharedAgentService agent)
        {
            CivilAgents.Of(agent)?.GetPauseService()?.SetPaused(true);
        }

        public void AcquireAsync(SharedAgentService agent, SharedAgentService conversationPartner, Action onReady)
        {
            AcquireAsync(agent, conversationPartner, null, onReady);
        }

        public void AcquireAsync(
            SharedAgentService agent,
            SharedAgentService conversationPartner,
            IReadOnlyList<SharedAgentService> others,
            Action onReady)
        {
            var civilAgent = CivilAgents.Of(agent);
            if (civilAgent == null)
            {
                onReady?.Invoke();
                return;
            }

            civilAgent.GetPauseService()?.SetPaused(true);

            var applicator = civilAgent.GetApplicatorService();
            if (applicator == null
                || UnityObjectLifetime.TransformOf(civilAgent) == null
                || UnityObjectLifetime.TransformOf(conversationPartner) == null)
            {
                onReady?.Invoke();
                return;
            }

            var approach = new CivilConversationApproach(civilAgent, applicator, settings, () => Time.unscaledDeltaTime);
            var routine = TryTakeGroupSlot(agent, others, out var slot)
                ? approach.TakePlace(slot)
                : approach.ApproachAndFace(conversationPartner);

            EnumeratorService host = null;
            host = EnumeratorService.Create(Finish(routine, onReady, () => host?.CleanUp()));
            host.StartProcess();
        }

        public void Release(SharedAgentService agent)
        {
            CivilAgents.Of(agent)?.GetPauseService()?.SetPaused(false);
        }

        // Every participant builds the ring from the same positions, so they agree on the slots without talking.
        bool TryTakeGroupSlot(SharedAgentService agent, IReadOnlyList<SharedAgentService> others, out ConversationCircleSlot slot)
        {
            slot = default;
            if (others == null || others.Count + 1 < DialogueConstants.MinimumFormationParticipants)
                return false;

            var group = new List<SharedAgentService>(others.Count + 1) { agent };
            for (var i = 0; i < others.Count; i++)
            {
                if (UnityObjectLifetime.TransformOf(others[i]) != null)
                    group.Add(others[i]);
            }

            if (group.Count < DialogueConstants.MinimumFormationParticipants)
                return false;

            var slots = new List<ConversationCircleSlot>(group.Count);
            ConversationCircle.Build(group, settings.ConversationDistance, slots);
            slot = slots[0];
            return true;
        }

        static IEnumerator Finish(IEnumerator routine, Action onReady, Action onFinished)
        {
            yield return routine;
            onReady?.Invoke();
            onFinished?.Invoke();
        }
    }
}
