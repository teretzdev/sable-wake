using BardTreeLtd.CivilAiSystem.Agent;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    public interface IBarkAudioPlayer
    {
        int ActiveCount { get; }

        void Play(IAgentService agent, AudioClip clip, float pitch);

        void Stop(IAgentService agent);

        void StopAll();
    }
}
