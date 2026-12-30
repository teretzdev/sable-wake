using UnityEngine;


namespace BardTreeLtd.CivilAiSystem.Animation.Dynamic
{
    public interface IDynamicAnimationSet
    {
        public AnimationClip[] GetSet();

        public AnimationClip GetClip(ANIMATION_CLIP_TYPE clipType);

        public void SetClip(AnimationClip clip, ANIMATION_CLIP_TYPE clipType);

        public bool HasStartAndEnd();

        public bool HasStart();

        public bool HasMiddle();

        public bool HasEnd();

        public bool HasAny();
    }
}