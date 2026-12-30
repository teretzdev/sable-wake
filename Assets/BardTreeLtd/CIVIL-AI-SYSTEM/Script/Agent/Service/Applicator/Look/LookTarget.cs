using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent.Applicator
{
    /// <summary>
    /// Turns a heading into the point an <see cref="ILookApplicator"/> turns towards.
    /// </summary>
    public static class LookTarget
    {
        /// <summary>
        /// How far ahead the point sits. Far enough that where the agent stopped, inside its
        /// arrival threshold, barely changes the heading it ends up with.
        /// </summary>
        public const float FacingReach = 100f;

        /// <summary>
        /// A point that faces the agent the way <paramref name="forward"/> points from <paramref name="origin"/>.
        /// </summary>
        public static Vector3 Facing(Vector3 origin, Vector3 forward)
        {
            return origin + (forward.normalized * FacingReach);
        }
    }
}