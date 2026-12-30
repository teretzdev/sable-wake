using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Animation.Dynamic.Selector
{
    public class Random : IDynamicSelector
    {
        protected IDynamicAnimationSelector animationSelector;
        protected bool rigidSets;

        public Random(IDynamicAnimationSelector animationSelector, bool rigidSets)
        {
            this.animationSelector = animationSelector;
            this.rigidSets = rigidSets;
        }

        public List<AnimationClip> Select()
        {
            if(animationSelector.CollectionLength() == 0)
            {
                return new List<AnimationClip>();
            }

            if(rigidSets)
            {
                return RigidSetSelection();
            }
                
            return FreeSetSelection();
        }

        List<AnimationClip> RigidSetSelection()
        {
            int randomSelection = UnityEngine.Random.Range(0, animationSelector.CollectionLength() - 1);
            IDynamicAnimationSet set = animationSelector.GetSet(randomSelection);
            List<AnimationClip> clips = new List<AnimationClip>();

            if (set.HasStart())
                clips.Add(set.GetClip(ANIMATION_CLIP_TYPE.START));

            if (set.HasMiddle())
                clips.AddRange(animationSelector.CreateMiddleClipSelection(CLIP_SELECTION_MODE.RANDOM).AsEnumerable());

            if (set.HasEnd())
                clips.Add(set.GetClip(ANIMATION_CLIP_TYPE.END));

            return clips;
        }

        List<AnimationClip> FreeSetSelection()
        {
            List<AnimationClip> animationSet = new List<AnimationClip>();

            AnimationClip start = animationSelector.SelectClip(ANIMATION_CLIP_TYPE.START, CLIP_SELECTION_MODE.RANDOM);
            List<AnimationClip> middle = new List<AnimationClip>();
            AnimationClip end = animationSelector.SelectClip(ANIMATION_CLIP_TYPE.END, CLIP_SELECTION_MODE.RANDOM);

            if (start != null)
            {
                animationSet.Add(start);
            }

            middle = animationSelector.HandleMiddleClips(CLIP_SELECTION_MODE.RANDOM);

            foreach (AnimationClip clip in middle)
            {
                animationSet.Add(clip);
            }

            if (end != null)
            {
                animationSet.Add(end);
            }

            return animationSet;
        }
    }
}