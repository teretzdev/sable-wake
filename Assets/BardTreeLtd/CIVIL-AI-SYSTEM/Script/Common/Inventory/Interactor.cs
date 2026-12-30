using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.ItemSystem
{
    [Serializable]
    public class Interactor : MonoBehaviour
    {
        [SerializeField] public GameObject Candidate;

        [SerializeField] public GameObject Spawn;
        [SerializeField] public bool OnActive;

        // Counter
        [field: SerializeField] public int Counter { get; private set; } = 0;

        [SerializeField] public int CountToTrigger;
        [SerializeField] public bool OnCount;

        // Set Active
        [SerializeField] public bool AllowSetActive;
        [SerializeField] public bool AllowSetActiveOnceAnAction;
        [SerializeField] public bool AllowSetActiveOnceAnActionOnTrue;

        // Spawning
        [SerializeField] public bool AllowSpawnItem;

        // Animation
        [SerializeField] public bool TriggerAnimation;

        private static readonly string noObjError = "No Candidate is setup meaning the interactor cannot function";

        public void Apply(bool value)
        {
            if (AllowSetActive)
            {
                SetActive(value);
            }

            if (AllowSpawnItem)
            {
                SpawnItem(value);
            }
        }

        public void SetActive(bool value)
        {
            if (Candidate)
            {
                if (AllowSetActiveOnceAnAction)
                {
                    if (AllowSetActiveOnceAnActionOnTrue == value)
                    {
                        if (OnCount)
                        {
                            Counter++;
                            if (Counter < CountToTrigger)
                                return;
                        }

                        Candidate.SetActive(!Candidate.activeSelf);
                        Counter = 0;
                    }
                }
                else
                {
                    if (OnCount)
                    {
                        Counter++;
                        if (Counter < CountToTrigger)
                            return;
                    }

                    Candidate.SetActive(value);
                    Counter = 0;
                }
            }
            else
            {
                Debug.LogWarning(noObjError, this);
            }
        }

        public void SpawnItem(bool value)
        {
            if (Candidate)
            {
                if (OnActive == value)
                {
                    if (OnCount)
                    {
                        Counter++;
                        if (Counter < CountToTrigger)
                            return;
                    }

                    GameObject obj = GameObject.Instantiate(Spawn);
                    obj.transform.position = Candidate.transform.position;
                    obj.transform.rotation = Candidate.transform.rotation;

                    Counter = 0;
                }
            }
            else
            {
                Debug.LogWarning(noObjError, this);
            }
        }
    }
}