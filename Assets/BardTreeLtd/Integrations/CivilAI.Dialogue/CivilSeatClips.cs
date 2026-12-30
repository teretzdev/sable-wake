using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using UnityEngine;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    // A seat's transition: Civil endpoint clips when the seat authors them, else one staging clip.
    internal readonly struct CivilSeatClips
    {
        public static readonly CivilSeatClips None = new CivilSeatClips(System.Array.Empty<AnimationClip>(), null, 0f, 0f);

        CivilSeatClips(AnimationClip[] clips, string layerName, float seconds, float leadInSeconds)
        {
            Clips = clips;
            LayerName = layerName;
            Seconds = seconds;
            LeadInSeconds = leadInSeconds;
        }

        public AnimationClip[] Clips { get; }

        // Null plays on the agent's default dynamic layer.
        public string LayerName { get; }

        public float Seconds { get; }

        // The animator crossfades into the clip, so the slide starts this late.
        public float LeadInSeconds { get; }

        public bool IsEmpty => Clips == null || Clips.Length == 0;

        public static CivilSeatClips From(EndpointBehaviour behaviour, AnimationClip fallback, float leadInSeconds)
        {
            if (behaviour != null && behaviour.HasEndpointBehaviour())
            {
                var clips = behaviour.GetAnimations();
                if (clips.Length > 0)
                    return new CivilSeatClips(clips, behaviour.GetAnimationLayer(), behaviour.GetWaitTime(), leadInSeconds);
            }

            return From(fallback);
        }

        public static CivilSeatClips From(AnimationClip clip)
        {
            return clip != null ? new CivilSeatClips(new[] { clip }, null, clip.length, 0f) : None;
        }

        public void Play(IDynamicService dynamicService, bool holdLastPose)
        {
            if (IsEmpty || dynamicService == null)
                return;

            if (string.IsNullOrEmpty(LayerName))
                dynamicService.Run(Clips, LENGTH_ENFORCEMENT_MODE.FREE, ignorePause: true, holdLastPose: holdLastPose);
            else
                dynamicService.Run(Clips, LayerName, LENGTH_ENFORCEMENT_MODE.FREE, ignorePause: true, holdLastPose: holdLastPose);
        }

        // With no clip the slide still takes `fallbackSeconds`, so the agent never pops onto the seat.
        public float Duration(float fallbackSeconds)
        {
            return IsEmpty || Seconds <= 0f ? fallbackSeconds : Seconds;
        }

        public float Progress(float elapsed, float fallbackSeconds)
        {
            if (IsEmpty || Seconds <= 0f)
                return fallbackSeconds > 0f ? Mathf.Clamp01(elapsed / fallbackSeconds) : 1f;

            if (Seconds <= LeadInSeconds)
                return Mathf.Clamp01(elapsed / Seconds);

            return Mathf.Clamp01((elapsed - LeadInSeconds) / (Seconds - LeadInSeconds));
        }
    }
}
