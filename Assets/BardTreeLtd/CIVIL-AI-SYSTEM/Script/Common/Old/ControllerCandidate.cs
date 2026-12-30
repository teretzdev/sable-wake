using BardTreeLtd.CivilAiSystem.Behaviour.Utils;
using BardTreeLtd.CivilAiSystem.Common;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common
{
    [System.Serializable]
    public class ControllerCandidate
    {
        [SerializeField] float weight;
        [SerializeField] BehaviourType behaviourType;

        public ControllerCandidate(BehaviourType controller, float weight)
        {
            this.weight = weight;
            this.behaviourType = controller;
        }

        public float GetWeight()
        {
            return weight;
        }

        public BehaviourType GetController()
        {
            return behaviourType;
        }

    }
}