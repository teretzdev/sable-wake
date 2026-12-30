using BardTreeLtd.Shared.Timing;
using BardTreeLtd.CivilAiSystem.Common.Timing;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Animation.Dynamic
{
    public class DynamicAnimationSelector : IDynamicAnimationSelector
    {
        IDynamicAnimationSet[] collections;
        TimeRange timeRange;
        Selector.Random randomSelector;
        Selector.Order orderSelector;

        public DynamicAnimationSelector(IDynamicAnimationSet[] collections, bool rigidSets, TimeRange timeRange = null)
        {
            this.collections = collections;
            randomSelector = new Selector.Random(this, rigidSets);
            orderSelector = new Selector.Order(this, rigidSets);
            this.timeRange = timeRange;
        }

        public IDynamicAnimationSet[] GetCollections() {  return collections; }

        public IDynamicAnimationSet GetSet(int index) { return collections[index];}

        public int CollectionLength() { return  collections.Length; }

        public List<AnimationClip> RandomSelection()
        {
            List<AnimationClip> animationSet =  randomSelector.Select();
            
            return animationSet;
        }

        public List<AnimationClip> OrderSelection()
        {
            List<AnimationClip> animationSet = orderSelector.Select();

            return animationSet;
        }

        public List<AnimationClip> HandleMiddleClips(CLIP_SELECTION_MODE selectionMode)
        {
            List<AnimationClip> result = new List<AnimationClip>();

            if (timeRange == null)
            {
                var middle = SelectClip(ANIMATION_CLIP_TYPE.MIDDLE, selectionMode);

                // Only when there is one. SelectClip answers null for a group whose sets
                // declare no middle -- a one-shot authored as a single start clip, say -- and
                // adding that null put a hole in the clip array that every caller walking it
                // for a length then dereferenced.
                if (middle != null)
                    result.Add(middle);
            }
            else if (timeRange.GetRemaining() > 0f)
            {
                result = CreateMiddleClipSelection(selectionMode);
            }

            return result;
        }

        public List<AnimationClip> CreateMiddleClipSelection(CLIP_SELECTION_MODE selectionMode)
        {
            List<AnimationClip> result = new List<AnimationClip>();

            // Reached from RigidSetSelection whether or not a length was asked for, and there
            // is no window to fill without one -- so this is the same "one middle clip" the
            // free path takes.
            if (timeRange == null)
            {
                var single = SelectClip(ANIMATION_CLIP_TYPE.MIDDLE, selectionMode);

                if (single != null)
                    result.Add(single);

                return result;
            }

            AnimationClip closestCandidate = null;

            while (timeRange.GetRemaining() > 0)
            {
                closestCandidate = FindClosestClipInLength(closestCandidate, collections.Length, selectionMode);

                // Nothing to place, or nothing that shortens the window: either way the loop
                // can never end on its own. It used to spin here forever -- a hung editor
                // rather than a bad animation -- for a group with no middle clip, and for one
                // whose middle clip is zero length.
                if (closestCandidate == null || closestCandidate.length <= 0f)
                    break;

                result.Add(closestCandidate);
                timeRange.MinusRemaining(closestCandidate.length);
                closestCandidate = null;
            }

            return result;
        }

        AnimationClip FindClosestClipInLength(AnimationClip closestCandidate, int maxRuns, CLIP_SELECTION_MODE selectionMode)
        {
            for (int i = 0; i < maxRuns; i++)
            {
                AnimationClip candidate = SelectClip(ANIMATION_CLIP_TYPE.MIDDLE, selectionMode);

                if (closestCandidate == null)
                {
                    closestCandidate = candidate;
                }
                else
                {
                    float candidateTimeLeft = timeRange.GetRemaining() - candidate.length;
                    float closestCandidateTimeLeft = timeRange.GetRemaining() - closestCandidate.length;

                    candidateTimeLeft = candidateTimeLeft > 0 ? candidateTimeLeft : -candidateTimeLeft;
                    closestCandidateTimeLeft = closestCandidateTimeLeft > 0 ? closestCandidateTimeLeft : -closestCandidateTimeLeft;

                    if (candidateTimeLeft < closestCandidateTimeLeft)
                    {
                        closestCandidate = candidate;
                    }
                }
            }

            return closestCandidate;
        }

        public AnimationClip SelectClip(ANIMATION_CLIP_TYPE type, CLIP_SELECTION_MODE selectionMode)
        {
            List<IDynamicAnimationSet> tempList = collections.ToList();
            AnimationClip clip = null;
            AnimationClip closestClip = null;
            float closestClipOffBy = 0f;

            while (clip == null)
            {
                int selection = 0;
                switch (selectionMode)
                {
                    case CLIP_SELECTION_MODE.ORDER:
                        selection = 0;
                        break;
                    case CLIP_SELECTION_MODE.RANDOM:
                        selection = Random.Range(0, tempList.Count);
                        break;
                }

                IDynamicAnimationSet set = collections[selection];
                AnimationClip candidate = set.GetClip(type);

                if(candidate)
                {
                    if (timeRange == null)
                        return candidate;

                    if (timeRange.LengthTimeFits(candidate.length))
                    {
                        clip = candidate;
                        timeRange.MinusRemaining(candidate.length);
                    }
                    else
                    {
                        float timeOffBy = Mathf.Abs(timeRange.GetRemaining() - candidate.length);
                        if (closestClip == null || timeOffBy < closestClipOffBy)
                        {
                            closestClip = candidate;
                            closestClipOffBy = timeOffBy;
                        }
                        
                    }
                }

                tempList.RemoveAt(selection);

                if (tempList.Count == 0)
                {
                    if(closestClip)
                    {
                        clip = closestClip;
                    }
                    break;
                }
            }

            return clip;
        }

    }
}
