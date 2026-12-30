using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    [CreateAssetMenu(fileName = "InterruptKind", menuName = "BardTreeLtd/Civil AI/Interrupt/Interrupt Kind", order = 1)]
    public sealed class InterruptKind : ScriptableObject
    {
        [SerializeField] string displayName;

        [SerializeField, Tooltip("How forcefully this kind may cut short what the agent is doing.")]
        AbandonTier defaultTier = AbandonTier.Polite;

        [SerializeField, Range(0f, 1f), Tooltip(
            "Weight the interrupt competes with at arbitration. Work is 0.7 on shift and 0.3 off; " +
            "a need's weight follows its curve. Ties go to whichever candidate was registered first, " +
            "which is Work -- so exactly 0.7 never beats an agent at work.")]
        float defaultWeight = 0.75f;

        [SerializeField, Min(0f), Tooltip("Seconds before the same agent will accept this kind again. 0 = no cooldown.")]
        float agentCooldownSeconds = 30f;

        [SerializeField, Min(0f), Tooltip("Seconds before the same agent will accept this kind from the same source again. 0 = no extra cooldown.")]
        float sourceCooldownSeconds = 0f;

        public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;

        public AbandonTier DefaultTier => defaultTier;

        public float DefaultWeight => defaultWeight;

        public float AgentCooldownSeconds => agentCooldownSeconds;

        public float SourceCooldownSeconds => sourceCooldownSeconds;
    }
}
