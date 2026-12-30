using System.Collections.Generic;
using UnityEngine;


namespace BardTreeLtd.CivilAiSystem.Animation.Core
{
    [System.Serializable]
    public class CoreAnimationSet : ICoreAnimationSet
    {
        [SerializeField] public AnimationClip idle;
        [SerializeField] public AnimationClip move;
        [SerializeField] public AnimationClip rotate;
        [Tooltip("Swapped in for Move while something runs the agent, such as a staged dialogue run. Left empty, a run plays Move.")]
        [SerializeField] public AnimationClip run;

        public CoreAnimationSet()
        {
            idle = null;
            move = null;
            rotate = null;
            run = null;
        }

        public CoreAnimationSet(AnimationClip idle, AnimationClip move, AnimationClip rotate)
        {
            this.idle = idle;
            this.move = move;
            this.rotate = rotate;
        }

        public AnimationClip[] GetSet()
        {
            List<AnimationClip> set = new List<AnimationClip>();

            if (idle)
                set.Add(idle);

            if (move)
                set.Add(move);

            return set.ToArray();
        }

        public AnimationClip GetClip(ANIMATION_CLIP_TYPE clipType)
        {
            AnimationClip clip = null;

            switch (clipType)
            {
                case ANIMATION_CLIP_TYPE.IDLE:
                    if (HasIdle())
                        clip = idle;
                    break;
                case ANIMATION_CLIP_TYPE.MOVE:
                    if (HasMove())
                        clip = move;
                    break;
                case ANIMATION_CLIP_TYPE.ROTATE:
                    if (HasRotate())
                        clip = rotate;
                    break;
                case ANIMATION_CLIP_TYPE.RUN:
                    if (run)
                        clip = run;
                    break;
            }

            return clip;
        }

        public bool HasIdle()
        {
            return idle;
        }

        public bool HasMove()
        {
            return move;
        }

        public bool HasRotate()
        {
            return rotate;
        }

        public void SetClip(AnimationClip clip, ANIMATION_CLIP_TYPE clipType)
        {
            switch (clipType)
            {
                case ANIMATION_CLIP_TYPE.IDLE:
                    this.idle = clip; break;
                case ANIMATION_CLIP_TYPE.MOVE:
                    this.move = clip; break;
                case ANIMATION_CLIP_TYPE.ROTATE:
                    this.rotate = clip; break;
                case ANIMATION_CLIP_TYPE.RUN:
                    this.run = clip; break;
            }
        }
    }
}