using System;

namespace BardTreeLtd.CivilAiSystem.Animation
{
    [Serializable]
    public sealed class AnimationPlaybackSnapshot
    {
        public bool moving;
        public float rotating;
        public AnimationLayerPlaybackState[] layers = Array.Empty<AnimationLayerPlaybackState>();

        // Read so an older save still deserialises; never written.
        [Obsolete("Superseded by layers.")] public int dynamic;
        [Obsolete("Superseded by layers.")] public int layerIndex;
        [Obsolete("Superseded by layers.")] public bool hasAnimatorState;
        [Obsolete("Superseded by layers.")] public int animatorStateHash;
        [Obsolete("Superseded by layers.")] public float normalizedTime;
    }

    [Serializable]
    public sealed class AnimationLayerPlaybackState
    {
        public string layerName;
        public string clipName;
        public float normalizedTime;
        public float weight;
        public bool held;
    }
}
