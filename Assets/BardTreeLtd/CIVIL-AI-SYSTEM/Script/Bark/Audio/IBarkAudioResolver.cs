using BardTreeLtd.CivilAiSystem.Agent;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    public interface IBarkAudioResolver
    {
        AudioClip Resolve(IAgentService agent, string lineId, AudioClip fallbackClip);
    }
}
