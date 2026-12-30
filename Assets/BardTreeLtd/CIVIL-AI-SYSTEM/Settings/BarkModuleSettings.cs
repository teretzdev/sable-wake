using System;
using UnityEngine;
using UnityEngine.Audio;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    [Serializable]
    public sealed class BarkModuleSettings
    {
        [Header("Scheduling")]
        public bool enabled = true;

        [Tooltip("Seconds between bark evaluations of the nearest band.")]
        [Min(0.1f)] public float tickRate = 3f;

        [Tooltip("Fraction of the tick rate to randomise by, so a crowd does not bark in lockstep.")]
        [Range(0f, 0.9f)] public float tickJitter = 0.25f;

        [Tooltip("Agents in this distance band and beyond never bark. 1 = only the nearest band.")]
        [Min(1)] public int barkUpToBand = 2;

        [Tooltip("Multiplied into every collection's probability. 0 silences tick-driven barks without disabling explicit ones.")]
        [Range(0f, 1f)] public float probabilityScale = 1f;

        [Tooltip("Minimum seconds between any two barks from the same agent.")]
        [Min(0f)] public float agentCooldownSeconds = 15f;

        [Tooltip("Seconds an agent stays quiet after a conversation it took part in ends.")]
        [Min(0f)] public float postConversationHushSeconds = 5f;

        [Header("Audio")]
        [Tooltip("At most this many bark clips play at once; barks beyond the budget still show text.")]
        [Min(0)] public int maxConcurrentAudio = 4;

        [Tooltip("Distance at which a bark becomes inaudible (AudioSource max distance).")]
        [Min(1f)] public float audibleDistance = 20f;

        public AudioMixerGroup audioMixerGroup;

        [Tooltip("Each agent plays its barks at a stable pitch within 1 +/- this. 0 gives every agent the same voice.")]
        [Range(0f, 0.5f)] public float pitchVariation = 0.08f;

        [Header("Text")]
        public bool showText = true;
        public Vector3 textHeadOffset = new Vector3(0f, 2f, 0f);

        [Tooltip("Wrap width, in world units.")]
        [Min(0.1f)] public float textMaxWidth = 4f;

        public int textFontSize = 36;
        public Color textColor = Color.white;
        public bool showBackground = true;
        public Color backgroundColor = new Color(0f, 0f, 0f, 0.5f);
        public Vector2 backgroundPadding = new Vector2(0.15f, 0.08f);
        [Min(0f)] public float fadeDuration = 0.2f;

        [Header("Pacing")]
        [Tooltip("Reading speed used to size how long text stays up.")]
        [Min(1f)] public float charactersPerSecond = 18f;

        [Tooltip("Text never stays up for less than this, however short the line.")]
        [Min(0f)] public float minimumHoldSeconds = 1f;

        [Tooltip("Text never stays up for longer than this, however long the line.")]
        [Min(0f)] public float maximumHoldSeconds = 4f;
    }
}
