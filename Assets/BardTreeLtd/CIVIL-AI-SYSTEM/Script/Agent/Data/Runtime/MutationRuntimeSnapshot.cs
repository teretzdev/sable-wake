using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    [Serializable]
    public sealed class MutationRuntimeSnapshot
    {
        public bool processing;
        public bool appliedLookAt;
        public bool appliedEndpointAnimation;
        public bool hasLookTarget;
        public Vector3 lookTarget;
        public float elapsedTime;
        public bool isTimerDriven;
        public bool isDynamicAnimationDriven;
    }
}
