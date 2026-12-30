using System;

namespace BardTreeLtd.CivilAiSystem.Animation
{
    public readonly struct AnimationLayerHandle : IEquatable<AnimationLayerHandle>
    {
        public static readonly AnimationLayerHandle None = new AnimationLayerHandle(-1);

        readonly int index;

        public AnimationLayerHandle(int index)
        {
            this.index = index;
        }

        public int Index => index;

        public bool IsValid => index >= 0;

        public bool Equals(AnimationLayerHandle other)
        {
            return index == other.index;
        }

        public override bool Equals(object obj)
        {
            return obj is AnimationLayerHandle other && Equals(other);
        }

        public override int GetHashCode()
        {
            return index;
        }
    }
}
