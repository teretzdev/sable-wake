using System.Collections.Generic;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.Common;
using BardTreeLtd.CivilAiSystem.Behaviour.Utils;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    [System.Serializable]
    public class AIControllerQueue
    {
        [SerializeField]List<ControllerCandidate> candidates = new List<ControllerCandidate>();

        public void AddCandidate(ControllerCandidate candidate)
        {
            candidates.Add(candidate);
        }

        public List<ControllerCandidate> GetAll()
        {
            return candidates;
        }

        public void RemoveCandidate(BehaviourType controllerId)
        {
            // Backwards, because removing during a forward walk shifts the tail down and skips
            // the element that slides into the freed index.
            for(int i = candidates.Count - 1; i >= 0; i--)
            {
                if (candidates[i].GetController() == controllerId)
                {
                    candidates.RemoveAt(i);
                }
            }
        }

        public void UpsertCandidate(ControllerCandidate candidate)
        {
            if (candidates.Count > 0)
            {
                for (int i = 0; i < candidates.Count; i++)
                {
                    var entry = candidates[i];

                    if (entry.GetController() == candidate.GetController())
                    {
                        candidates[i] = candidate;
                        return;
                    }
                }
            }

            candidates.Add(candidate);
        }

        public void Reset()
        {
            candidates = new List<ControllerCandidate>();
        }

        public bool HasCandidates()
        {
            return candidates.Count > 0;
        }

        public BehaviourType GetHighest()
        {
            float highest = -100;
            BehaviourType controllerId = BehaviourType.Null;

            foreach(var candidte in candidates)
            {
                if(highest < candidte.GetWeight())
                {
                    highest = candidte.GetWeight();
                    controllerId = candidte.GetController();
                }
            }

            return controllerId;
        }
    }
}