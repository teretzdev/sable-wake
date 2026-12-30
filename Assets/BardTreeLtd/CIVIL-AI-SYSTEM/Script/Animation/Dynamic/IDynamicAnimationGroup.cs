using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Animation.Dynamic
{
    public interface IDynamicAnimationGroup
    {
        public void SetClipSelectionMode(CLIP_SELECTION_MODE newValue);

        public string GetLayer();

        public void SetLayer(string value);

        public CLIP_SELECTION_MODE GetClipSelectionMode();

        public void AddAnimationSet(IDynamicAnimationSet animationSet);

        public void AddAnimationSet(AnimationClip start, AnimationClip middle, AnimationClip end);

        public void RemoveAnimationSet(int? index = null);

        public void UpdateAnimationSet(int index, AnimationClip clip, ANIMATION_CLIP_TYPE type);

        public bool HasAnimations();

        public bool HasRigidSets();

        public void SetRigidSets(bool value);

        public IDynamicAnimationSet GetAnimationSet(int i);

        public List<IDynamicAnimationSet> GetAnimationSet();

        public AnimationClip[] GetAnimations(LENGTH_ENFORCEMENT_MODE lengthEnforcementMode, float[] lengthAim = null);
    }
}