using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.Shared.Timing;
using BardTreeLtd.CivilAiSystem.Common.Timing;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Animation.Dynamic
{
    [System.Serializable]
    public class DynamicAnimationGroup : IDynamicAnimationGroup
    {
        [SerializeField] public CLIP_SELECTION_MODE clipSelectionMode;
        [SerializeField] public bool rigidSets;
        [SerializeField] public DynamicAnimationSet[] collections;

        [Tooltip("Layer from the animation profile these clips play on. Empty takes the profile's first layer.")]
        [SerializeField] public string layer = string.Empty;

        public DynamicAnimationGroup() 
        {
            collections ??= new DynamicAnimationSet[0];
        }

        public DynamicAnimationGroup(CLIP_SELECTION_MODE clipSelectionMode, bool rigidSets, IDynamicAnimationSet[] collections)
        {
            this.clipSelectionMode = clipSelectionMode;
            this.rigidSets = rigidSets;
            this.collections = (DynamicAnimationSet[])collections;
        }

        public DynamicAnimationGroup(IDynamicAnimationSet set)
        {
            collections = new DynamicAnimationSet[1];
            collections[0] = (DynamicAnimationSet)set;
        }

        public void SetClipSelectionMode(CLIP_SELECTION_MODE newValue)
        {
            clipSelectionMode = newValue;
        }

        public CLIP_SELECTION_MODE GetClipSelectionMode()
        {
            return clipSelectionMode;
        }

        public string GetLayer()
        {
            return layer;
        }

        public void SetLayer(string value)
        {
            layer = value;
        }

        public void AddAnimationSet(IDynamicAnimationSet animationSet)
        {
            if (collections == null)
            {
                collections = new DynamicAnimationSet[1];
                collections[0] = (DynamicAnimationSet)animationSet;
                return;
            }

            collections = collections.Append((DynamicAnimationSet)animationSet).ToArray();
        }

        public void AddAnimationSet(AnimationClip start, AnimationClip middle, AnimationClip end)
        {
            IDynamicAnimationSet set = new DynamicAnimationSet(start, middle, end);
            AddAnimationSet(set);
        }

        public void RemoveAnimationSet(int? index = null)
        {
            List<DynamicAnimationSet> tempAnimationSet = collections.ToList();

            if (index != null)
            {
                if (index < collections.Length && index > -1)
                {
                    tempAnimationSet.RemoveAt(index.Value);
                }
            }
            else
            {
                tempAnimationSet.RemoveAt(collections.Length - 1);
            }

            collections = (DynamicAnimationSet[])tempAnimationSet.ToArray();
        }

        public void UpdateAnimationSet(int index, AnimationClip clip, ANIMATION_CLIP_TYPE type)
        {
            // Length == index is already out of range; the guard used < and let the last
            // index + 1 through to the indexer.
            if (index >= collections.Length || index < 0)
            {
                return;
            }

            switch(type)
            {
                case ANIMATION_CLIP_TYPE.START:
                    collections[index].SetClip(clip, ANIMATION_CLIP_TYPE.START);
                    break;
                case ANIMATION_CLIP_TYPE.MIDDLE:
                    collections[index].SetClip(clip, ANIMATION_CLIP_TYPE.MIDDLE);
                    break;
                case ANIMATION_CLIP_TYPE.END:
                    collections[index].SetClip(clip, ANIMATION_CLIP_TYPE.END);
                    break;
            }
            
        }

        public bool HasAnimations()
        {
            if (collections.Length == 0)
                return false;

            if(collections.Length == 1)
            {
                return collections[0].HasAny();
            }

            return true;
        }

        public IDynamicAnimationSet GetAnimationSet(int i)
        {
            // Same off-by-one as UpdateAnimationSet: asking for index Length threw out of
            // the indexer instead of returning the null this guard exists to return.
            if(i >= collections.Length || i < 0)
            {
                return null;
            }

            return collections[i];
        }

        public List<IDynamicAnimationSet> GetAnimationSet()
        {
            return new List<IDynamicAnimationSet>(collections);
        }

        public bool HasRigidSets()
        {
            return rigidSets;
        }

        public void SetRigidSets(bool value)
        {
            rigidSets = value;
        }

        public AnimationClip[] GetAnimations(LENGTH_ENFORCEMENT_MODE lengthEnforcementMode, float[] lengthAim = null)
        {
            List<AnimationClip> animationSet = new();

            TimeRange timeRange = null;

            if(lengthAim != null && lengthAim.Length > 0)
            {
                timeRange = new TimeRange(lengthAim);
            }
            IDynamicAnimationSelector animationSelector = new DynamicAnimationSelector(collections, rigidSets, timeRange);

            switch (clipSelectionMode)
            {
                case CLIP_SELECTION_MODE.ORDER:
                    animationSet = animationSelector.OrderSelection();
                    break;
                case CLIP_SELECTION_MODE.RANDOM:
                    animationSet = animationSelector.RandomSelection();
                    break;
            }

            return animationSet.ToArray();
        }


    }
}
