using BardTreeLtd.CivilAiSystem.Animation.Core;
using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Animation
{
    [Serializable]
    public sealed class AnimationModuleSettings
    {
        [Header("Assets")]
        [Tooltip("Ordered core animation groups. The first whose requirements the agent meets supplies its idle, move and rotate clips.")]
        public CoreAnimationSelector coreSelector;

        [Tooltip("Layer stack every agent's playback graph is built from. Without one, agents play locomotion only.")]
        public AgentAnimationProfile profile;

        [Header("Blending")]
        [Min(0f)]
        [Tooltip("Seconds to crossfade when an agent changes animation mode and its idle, move and rotate clips are all replaced.")]
        public float coreSetBlendSeconds = 0.25f;

        [Min(0f)]
        [Tooltip("Seconds to blend a layer in and out when a clip set has no fade of its own.")]
        public float actionBlendSeconds = 0.15f;

        [Min(0f)]
        [Tooltip("Seconds to crossfade between consecutive clips inside one sequence.")]
        public float clipCrossfadeSeconds = 0.1f;

        [Header("Locomotion")]
        [Min(1f)]
        [Tooltip("Turn rate, in degrees per second, at which the rotate clip reaches full weight.")]
        public float turnRateAtFullWeight = 90f;
    }
}
