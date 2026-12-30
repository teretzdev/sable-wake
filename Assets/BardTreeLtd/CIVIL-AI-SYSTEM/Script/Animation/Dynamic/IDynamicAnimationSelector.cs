using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Animation.Dynamic
{
    public interface IDynamicAnimationSelector
    {
        public IDynamicAnimationSet[] GetCollections();

        public IDynamicAnimationSet GetSet(int index);

        public int CollectionLength();

        public List<AnimationClip> RandomSelection();

        public List<AnimationClip> OrderSelection();

        public List<AnimationClip> HandleMiddleClips(CLIP_SELECTION_MODE selectionMode);

        public List<AnimationClip> CreateMiddleClipSelection(CLIP_SELECTION_MODE selectionMode);

        public AnimationClip SelectClip(ANIMATION_CLIP_TYPE type, CLIP_SELECTION_MODE selectionMode);
    }
}