using System;

namespace BardTreeLtd.CivilAiSystem.Animation
{
    public sealed class AnimationDebugState
    {
        public LocomotionWeights weights;
        public string coreGroupName;
        public LayerReadout[] layers = Array.Empty<LayerReadout>();

        public sealed class LayerReadout
        {
            public string name;
            public string maskName;
            public bool additive;
            public float weight;
            public string clipName;
            public float normalizedTime;
            public bool held;
        }
    }
}
