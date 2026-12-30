using System.Collections.Generic;
using UnityEngine;


namespace BardTreeLtd.CivilAiSystem.Animation.Core
{
    public interface ICoreAnimationSet
    {

        public AnimationClip[] GetSet();

        public AnimationClip GetClip(ANIMATION_CLIP_TYPE clipType);

        public void SetClip(AnimationClip clip, ANIMATION_CLIP_TYPE clipType);

        public bool HasIdle();

        public bool HasMove();

        public bool HasRotate();
    }
}