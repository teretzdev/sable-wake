using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem
{
    [Serializable]
    public class RequirementData
    {
    }

    [Serializable]
    [Obsolete("Replaced by RequirementBuildingStateStrategy, kept for conversion")]
    public class RequirementAction : RequirementData
    {
        public AnimationClip customAnimation;
        public float waitTime;

        public RequirementAction(AnimationClip newCustomAnimation, float newWaitTime)
        {
            customAnimation = newCustomAnimation;
            waitTime = newWaitTime;
        }
    }
}
