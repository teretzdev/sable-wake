using BardTreeLtd.CivilAiSystem.Agent;
using UnityEngine;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    // What a Civil agent sits on: a real Civil seat, or a plain mark standing in for one.
    internal abstract class CivilSeatAnchor
    {
        protected CivilSeatAnchor(Pose seat, Pose approach, Vector3 standPosition, CivilSeatClips sitClips,
            CivilSeatClips standClips, AnimationClip seatedLoop)
        {
            Seat = seat;
            Approach = approach;
            StandPosition = standPosition;
            SitClips = sitClips;
            StandClips = standClips;
            SeatedLoop = seatedLoop;
        }

        public Pose Seat { get; }

        public Pose Approach { get; }

        public Vector3 StandPosition { get; }

        public CivilSeatClips SitClips { get; }

        public CivilSeatClips StandClips { get; }

        // Looped once seated; null keeps the last pose of the sit.
        public AnimationClip SeatedLoop { get; }

        // False when someone else holds the seat.
        public abstract bool TryOccupy(IAgentService agent);

        public abstract void Hold(IAgentService agent, Vector3 position, Quaternion rotation);

        public abstract void Leave(IAgentService agent);
    }
}
