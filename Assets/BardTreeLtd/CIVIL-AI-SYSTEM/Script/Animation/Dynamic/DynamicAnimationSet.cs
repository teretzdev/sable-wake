using System.Collections.Generic;
using UnityEngine;


namespace BardTreeLtd.CivilAiSystem.Animation.Dynamic
{
    [System.Serializable]
    public class DynamicAnimationSet : IDynamicAnimationSet
    {
        [SerializeField] public AnimationClip start;
        [SerializeField] public AnimationClip middle;
        [SerializeField] public AnimationClip end;

        public DynamicAnimationSet()
        {
        }

        public DynamicAnimationSet(AnimationClip start, AnimationClip middle, AnimationClip end)
        {
            this.start = start;
            this.middle = middle;
            this.end = end;
        }

        public AnimationClip[] GetSet()
        {
            List<AnimationClip> set = new List<AnimationClip>();

            if (start)
                set.Add(start);

            if (middle)
                set.Add(middle);

            if (end)
                set.Add(end);

            return set.ToArray();
        }

        public AnimationClip GetClip(ANIMATION_CLIP_TYPE clipType)
        {
            AnimationClip clip = null;

            switch (clipType)
            {
                case ANIMATION_CLIP_TYPE.START:
                    if (HasStart())
                        clip = start;
                    break;
                case ANIMATION_CLIP_TYPE.MIDDLE:
                    if (HasMiddle())
                        clip = middle;
                    break;
                case ANIMATION_CLIP_TYPE.END:
                    if (HasEnd())
                        clip = end;
                    break;
            }

            return clip;
        }

        public void SetClip(AnimationClip clip, ANIMATION_CLIP_TYPE clipType)
        {
            switch (clipType)
            {
                case ANIMATION_CLIP_TYPE.START:
                    this.start = clip; break;
                case ANIMATION_CLIP_TYPE.MIDDLE:
                    this.middle = clip; break;
                case ANIMATION_CLIP_TYPE.END:
                    this.end = clip; break;
            }
        }

        public bool HasStartAndEnd()
        {
            return start && end;
        }

        public bool HasStart()
        {
            return start;
        }

        public bool HasMiddle()
        {
            return middle;
        }

        public bool HasEnd()
        {
            return end;
        }

        public bool HasAny()
        {
            if (start)
                return true;

            if(middle)
                return true;

            if(end)
                return true;

            return false;
        }
    }
}