using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    [CreateAssetMenu(fileName = "Bark", menuName = "BardTreeLtd/Civil AI/Bark/Bark", order = 0)]
    public class BarkData : ScriptableObject
    {
        [TextArea(1, 3)]
        public string text;

        public AudioClip audioClip;

        [Tooltip("An agent will not say this exact line again within this many seconds.")]
        [Min(0f)] public float minimumRepeatSeconds = 20f;

        [SerializeField] string id;

        public BarkData()
        {
            id = Guid.NewGuid().ToString();
        }

        public string GetLineId()
        {
            if (string.IsNullOrEmpty(id))
                id = Guid.NewGuid().ToString();

            return id;
        }

        public bool HasText()
        {
            return !string.IsNullOrWhiteSpace(text);
        }

        public bool HasAudio()
        {
            return audioClip != null;
        }

        public bool HasContent()
        {
            return HasText() || HasAudio();
        }
    }
}
