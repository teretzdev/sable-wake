using System;
using System.Collections.Generic;
using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Module;
using UnityEngine;
using IAgentService = BardTreeLtd.CivilAiSystem.Agent.IAgentService;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    public sealed class BarkService : IBarkService
    {
        sealed class ActiveBark
        {
            public IAgentService agent;
            public float endTime;
        }

        readonly BarkModuleSettings settings;
        readonly BarkServiceDependencies dependencies;
        readonly Func<float> clock;
        readonly Func<float> random;
        readonly IBarkAudioResolver fallbackResolver;
        readonly List<IBarkSource> sources = new List<IBarkSource>();
        readonly Dictionary<string, ActiveBark> active = new Dictionary<string, ActiveBark>();

        IDialogueEventingService dialogueEvents;

        public BarkService(BarkModuleSettings settings, BarkServiceDependencies dependencies)
        {
            this.settings = settings ?? new BarkModuleSettings();
            this.dependencies = dependencies ?? new BarkServiceDependencies();
            clock = this.dependencies.Clock ?? (() => Time.time);
            random = this.dependencies.Random ?? (() => UnityEngine.Random.value);
            fallbackResolver = new DefaultBarkAudioResolver();
        }

        public IReadOnlyList<IBarkSource> Sources => sources;

        public void AddSource(IBarkSource source)
        {
            if (source != null && !sources.Contains(source))
                sources.Add(source);
        }

        public void InsertSource(int index, IBarkSource source)
        {
            if (source == null || sources.Contains(source))
                return;

            sources.Insert(Mathf.Clamp(index, 0, sources.Count), source);
        }

        public bool RemoveSource(IBarkSource source)
        {
            return sources.Remove(source);
        }

        public bool TryBark(IAgentService agent)
        {
            if (!settings.enabled || agent == null)
                return false;

            if (IsInConversation(agent))
            {
                if (active.ContainsKey(agent.GetID()))
                    CancelInternal(agent);
                return false;
            }

            if (agent.GetPauseService()?.IsPaused() == true)
                return false;

            if (IsBarking(agent))
                return false;

            float now = clock();
            var blackboard = agent.GetBlackboardService();

            if (IsBefore(blackboard, BarkBlackboardKeys.HushUntil, now)
                || IsBefore(blackboard, BarkBlackboardKeys.AgentUntil, now))
                return false;

            if (!IsAvailable(agent))
                return false;

            var collection = FindCollection(agent);
            if (collection == null)
                return false;

            if (IsBefore(blackboard, BarkBlackboardKeys.CollectionUntil(collection), now))
                return false;

            float chance = Mathf.Clamp01(collection.probability * settings.probabilityScale);
            if (chance <= 0f || random() >= chance)
                return false;

            var bark = collection.Select(
                line => !IsBefore(blackboard, BarkBlackboardKeys.LineUntil(line), now),
                random());

            if (bark == null)
                return false;

            return Play(agent, bark, collection, now);
        }

        public bool Bark(IAgentService agent, BarkData bark, bool ignoreCooldowns = false)
        {
            if (agent == null || bark == null || !bark.HasContent())
                return false;

            if (IsInConversation(agent))
                return false;

            if (!IsAvailable(agent))
                return false;

            float now = clock();
            var blackboard = agent.GetBlackboardService();

            if (!ignoreCooldowns
                && (IsBefore(blackboard, BarkBlackboardKeys.HushUntil, now)
                    || IsBefore(blackboard, BarkBlackboardKeys.AgentUntil, now)
                    || IsBefore(blackboard, BarkBlackboardKeys.LineUntil(bark), now)))
                return false;

            if (active.ContainsKey(agent.GetID()))
                CancelInternal(agent);

            return Play(agent, bark, null, now);
        }

        public void Cancel(IAgentService agent)
        {
            if (agent != null)
                CancelInternal(agent);
        }

        public void CancelAll()
        {
            dependencies.Presentation?.Invoke()?.CancelAll();
            dependencies.AudioPlayer?.Invoke()?.StopAll();
            active.Clear();
        }

        public bool IsBarking(IAgentService agent)
        {
            if (agent == null || !active.TryGetValue(agent.GetID(), out var entry))
                return false;

            if (entry.endTime > clock())
                return true;

            active.Remove(agent.GetID());
            return false;
        }

        public void AttachDialogueEvents(IDialogueEventingService events)
        {
            DetachDialogueEvents();

            if (events == null)
                return;

            dialogueEvents = events;
            dialogueEvents.ConversationStarted += OnConversationStarted;
            dialogueEvents.ConversationEnded += OnConversationEnded;
        }

        public void DetachDialogueEvents()
        {
            if (dialogueEvents == null)
                return;

            dialogueEvents.ConversationStarted -= OnConversationStarted;
            dialogueEvents.ConversationEnded -= OnConversationEnded;
            dialogueEvents = null;
        }

        void OnConversationStarted(DialogueConversationEvent evt)
        {
            ForEachParticipant(evt.Participants, participant => CancelInternal(participant));
        }

        void OnConversationEnded(DialogueConversationEvent evt)
        {
            float until = clock() + settings.postConversationHushSeconds;
            ForEachParticipant(evt.Participants, participant =>
                participant.GetBlackboardService()?.SetFloat(BlackboardScope.Agent, BarkBlackboardKeys.HushUntil, until));
        }

        static void ForEachParticipant(DialogueParticipants participants, Action<IAgentService> action)
        {
            if (participants.Speaker is IAgentService speaker)
                action(speaker);

            var others = participants.Others;
            if (others == null)
                return;

            for (int i = 0; i < others.Count; i++)
            {
                if (others[i] is IAgentService other)
                    action(other);
            }
        }

        BarkCollection FindCollection(IAgentService agent)
        {
            for (int i = 0; i < sources.Count; i++)
            {
                var collection = sources[i]?.FindCollection(agent);
                if (collection != null)
                    return collection;
            }

            return null;
        }

        bool Play(IAgentService agent, BarkData bark, BarkCollection collection, float now)
        {
            string text = ResolveText(bark);
            var resolver = dependencies.AudioResolver?.Invoke() ?? fallbackResolver;
            var clip = resolver.Resolve(agent, bark.GetLineId(), bark.audioClip);

            bool hasText = settings.showText && !string.IsNullOrEmpty(text);
            if (!hasText && clip == null)
                return false;

            float duration = CalculateDuration(hasText ? text : null, clip);

            if (hasText)
                dependencies.Presentation?.Invoke()?.Present(agent, text, duration);

            if (clip != null)
            {
                var player = dependencies.AudioPlayer?.Invoke();
                if (player != null && player.ActiveCount < settings.maxConcurrentAudio)
                    player.Play(agent, clip, GetPitch(agent));
            }

            var blackboard = agent.GetBlackboardService();
            if (blackboard != null)
            {
                blackboard.SetFloat(BlackboardScope.Agent, BarkBlackboardKeys.AgentUntil, now + settings.agentCooldownSeconds);
                blackboard.SetFloat(BlackboardScope.Agent, BarkBlackboardKeys.LineUntil(bark), now + bark.minimumRepeatSeconds);

                if (collection != null)
                    blackboard.SetFloat(BlackboardScope.Agent, BarkBlackboardKeys.CollectionUntil(collection), now + collection.cooldownSeconds);
            }

            active[agent.GetID()] = new ActiveBark { agent = agent, endTime = now + duration };
            return true;
        }

        void CancelInternal(IAgentService agent)
        {
            dependencies.Presentation?.Invoke()?.Cancel(agent);
            dependencies.AudioPlayer?.Invoke()?.Stop(agent);
            active.Remove(agent.GetID());
        }

        bool IsInConversation(IAgentService agent)
        {
            var conversation = dependencies.Conversation?.Invoke();
            return conversation != null && conversation.IsInConversation(agent);
        }

        bool IsAvailable(IAgentService agent)
        {
            var checks = dependencies.AvailabilityChecks?.Invoke();
            if (checks == null)
                return true;

            for (int i = 0; i < checks.Count; i++)
            {
                if (checks[i] != null && !checks[i].CanBark(agent))
                    return false;
            }

            return true;
        }

        string ResolveText(BarkData bark)
        {
            var localisation = dependencies.Localisation?.Invoke();
            return localisation != null
                ? localisation.Resolve(bark.GetLineId(), bark.text)
                : bark.text;
        }

        public float CalculateDuration(string text, AudioClip clip)
        {
            float hold = 0f;
            if (!string.IsNullOrEmpty(text))
            {
                hold = Mathf.Clamp(
                    text.Length / Mathf.Max(1f, settings.charactersPerSecond),
                    settings.minimumHoldSeconds,
                    Mathf.Max(settings.minimumHoldSeconds, settings.maximumHoldSeconds));
            }

            float clipLength = clip != null ? clip.length : 0f;
            return Mathf.Max(hold, clipLength);
        }

        public float GetPitch(IAgentService agent)
        {
            if (settings.pitchVariation <= 0f || agent == null)
                return 1f;

            float unit = Hash01(agent.GetID() ?? string.Empty);
            return 1f + settings.pitchVariation * (unit * 2f - 1f);
        }

        // FNV-1a: string.GetHashCode differs per process, so an agent's voice would change between sessions.
        static float Hash01(string value)
        {
            uint hash = 2166136261u;
            for (int i = 0; i < value.Length; i++)
            {
                hash ^= value[i];
                hash *= 16777619u;
            }

            return (hash % 10000u) / 10000f;
        }

        static bool IsBefore(IBlackboardService blackboard, string key, float now)
        {
            return blackboard != null
                && blackboard.TryGetFloat(BlackboardScope.Agent, key, out var until)
                && until > now;
        }
    }
}
