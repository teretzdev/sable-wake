using BardTreeLtd.CivilAiSystem.Animation.Dynamic;
#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor;
#endif
using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Endpoint
{
    [System.Serializable]
    public class EndpointBehaviour
    {
        public bool poiAction;
        public int actionId;

        // Run Length
        public LENGTH_ENFORCEMENT_MODE lengthEnforcementMode;
        [SerializeField] float[] lengthAim = null;

        // Animations
        public DynamicAnimationGroup dynamicAnimationGroup;

        /// <summary>Leaves the last clip's pose showing instead of returning to locomotion.</summary>
        /// <remarks>
        /// For a sequence that ends somewhere the agent stays -- sitting down, lying down --
        /// where dropping back to the base state means blending part way to standing and then
        /// back again as soon as the next sequence starts. Whatever plays next takes the slot
        /// over; nothing else clears it, so only set this where something is going to.
        /// </remarks>
        public bool holdLastPose;
#if UNITY_EDITOR
        // AnimationGroup is an editor-only UI factory, so this field cannot exist in a
        // player. It is not [Serializable] either, so nothing is serialized through it --
        // only the V0110 migration path reads it, and that is editor-only too.
        [Obsolete] public AnimationGroup animationGroup;
#endif

        // Mutations
        // public LOOKING_TYPES LookAt;

        // Runtime Cache
        float waitTime;

        public EndpointBehaviour()
        {
            dynamicAnimationGroup ??= new DynamicAnimationGroup();
        }

        public EndpointBehaviour(LENGTH_ENFORCEMENT_MODE lengthEnforcementMode, 
            float[] lengthAim, IDynamicAnimationGroup animationGroup, float waitTime)
        {
            this.lengthEnforcementMode = lengthEnforcementMode;
            this.lengthAim = lengthAim;
            this.dynamicAnimationGroup = (DynamicAnimationGroup)animationGroup;
            this.waitTime = waitTime;
        }

        public void ClearSetLengthAim()
        {
            lengthAim = new float[0];
        }

        public void SetLengthAim(float min, float? max = null)
        {
            if(max != null)
            {
                lengthAim = new float[2];
                lengthAim[1] = max.Value;
            }
            else
            {
                lengthAim = new float[1];
            }

            lengthAim[0] = min;
        }

        public float[] GetLengthAim()
        {
            return lengthAim;
        }

        public bool HasForcedLength()
        {
            return (lengthAim != null && lengthAim.Length != 0);
        }

        public void SetWaitTime(AnimationClip[] clips = null)
        {
            if(clips == null || clips.Length == 0)
            {
                // lengthAim stays null until SetLengthAim is called, and a FREE endpoint
                // never calls it. Dereferencing it here threw on every action whose endpoint
                // declared neither a forced length nor any animation -- which is the default
                // endpoint, reached through GetAnimations on each mutation tick.
                switch(lengthAim?.Length ?? 0)
                {
                    case 2:
                        this.waitTime = UnityEngine.Random.Range(lengthAim[0], lengthAim[1]);
                        break;
                    case 1:
                        this.waitTime = lengthAim[0];
                        break;
                }

                return;
            }

            float waitTime = 0f;

            foreach (AnimationClip clip in clips)
            {
                // Skipped rather than trusted: a hole in the array is an authoring gap, and
                // throwing here takes down the whole action tick rather than costing the
                // endpoint a few frames of wait.
                if (clip == null)
                    continue;

                waitTime += clip.length;
            }

            this.waitTime = waitTime;
        }


        public string GetAnimationLayer()
        {
            return dynamicAnimationGroup?.GetLayer();
        }

        public float GetWaitTime()
        {
            return waitTime;
        }

        public LENGTH_ENFORCEMENT_MODE GetLengthEnforcementMode()
        {
            if (lengthAim == null)
                return LENGTH_ENFORCEMENT_MODE.FREE;

            switch (lengthAim.Length)
            {
                case 0:
                    return LENGTH_ENFORCEMENT_MODE.FREE;
                case 1:
                    return LENGTH_ENFORCEMENT_MODE.POINT;
                case 2:
                    return LENGTH_ENFORCEMENT_MODE.RANGE;
            }

            return LENGTH_ENFORCEMENT_MODE.FREE;
        }

        public AnimationClip[] GetAnimations()
        {
            AnimationClip[] result = dynamicAnimationGroup.GetAnimations(lengthEnforcementMode, lengthAim);

            SetWaitTime(result);

            return result;
        }

        public bool HasAnimations()
        {
            // Guarded on dynamicAnimationGroup, the group actually queried. This tested the
            // obsolete animationGroup field, which nothing ever assigns -- so it was always
            // null and this always returned false regardless of the animations present.
            if (dynamicAnimationGroup != null)
            {
                return dynamicAnimationGroup.HasAnimations();
            }

            return false;
        }

        public bool HasEndpointBehaviour()
        {
            switch(lengthEnforcementMode)
            { 
                case LENGTH_ENFORCEMENT_MODE.FREE:
                    if(HasAnimations())
                        return true;
                    break;
                case LENGTH_ENFORCEMENT_MODE.POINT:
                case LENGTH_ENFORCEMENT_MODE.RANGE:
                    return true;
            }

            return false;
        }
    }
}
