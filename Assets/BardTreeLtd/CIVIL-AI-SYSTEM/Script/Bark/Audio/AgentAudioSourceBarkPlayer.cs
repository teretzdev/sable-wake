using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.Agent;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    public sealed class AgentAudioSourceBarkPlayer : IBarkAudioPlayer
    {
        sealed class Playing
        {
            public AudioSource source;
            public float endTime;
        }

        readonly BarkModuleSettings settings;
        readonly Dictionary<string, Playing> playing = new Dictionary<string, Playing>();

        readonly HashSet<AudioSource> configured = new HashSet<AudioSource>();

        public AgentAudioSourceBarkPlayer(BarkModuleSettings settings)
        {
            this.settings = settings ?? new BarkModuleSettings();
        }

        public int ActiveCount
        {
            get
            {
                int count = 0;
                float now = Time.time;
                foreach (var entry in playing.Values)
                {
                    if (entry.source != null && entry.endTime > now && entry.source.isPlaying)
                        count++;
                }
                return count;
            }
        }

        public void Play(IAgentService agent, AudioClip clip, float pitch)
        {
            if (agent == null || clip == null || agent.gameObject == null)
                return;

            var source = agent.gameObject.GetComponent<AudioSource>();
            if (source == null)
            {
                source = agent.gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 1f;
                source.rolloffMode = AudioRolloffMode.Logarithmic;
                source.minDistance = 1f;
                configured.Add(source);
            }

            if (configured.Contains(source))
            {
                source.maxDistance = Mathf.Max(1f, settings.audibleDistance);
                if (settings.audioMixerGroup != null)
                    source.outputAudioMixerGroup = settings.audioMixerGroup;
            }

            source.pitch = pitch;
            // Never AudioSource.clip: on a shared source that belongs to dialogue's voice lines.
            source.PlayOneShot(clip);

            playing[agent.GetID()] = new Playing
            {
                source = source,
                endTime = Time.time + clip.length / Mathf.Max(0.01f, pitch),
            };
        }

        public void Stop(IAgentService agent)
        {
            if (agent == null)
                return;

            if (playing.TryGetValue(agent.GetID(), out var entry))
            {
                if (entry.source != null && entry.endTime > Time.time)
                    entry.source.Stop();

                playing.Remove(agent.GetID());
            }
        }

        public void StopAll()
        {
            float now = Time.time;
            foreach (var entry in playing.Values)
            {
                if (entry.source != null && entry.endTime > now)
                    entry.source.Stop();
            }

            playing.Clear();
        }
    }
}
