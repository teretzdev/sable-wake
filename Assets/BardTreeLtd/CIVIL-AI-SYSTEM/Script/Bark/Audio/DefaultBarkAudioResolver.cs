using BardTreeLtd.CivilAiSystem.Agent;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    public sealed class DefaultBarkAudioResolver : IBarkAudioResolver
    {
        public AudioClip Resolve(IAgentService agent, string lineId, AudioClip fallbackClip)
        {
            return fallbackClip;
        }
    }
}
