using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using BardTreeLtd.DialogueSystem.Staging;
using UnityEngine;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    // A real Civil seat: the agent is handed to it, so its schedule sees it seated and dismounts it later.
    internal sealed class CivilSeatServiceAnchor : CivilSeatAnchor
    {
        readonly ISeatService seat;

        public CivilSeatServiceAnchor(ISeatService seat, StagingSeat staged, StagingAnimationSet animations)
            : this(seat, staged.Animations(animations), new Pose(seat.GetApproachPosition(), seat.GetApproachRotation()))
        {
        }

        CivilSeatServiceAnchor(ISeatService seat, StagingAnimationSet clips, Pose approach)
            : base(new Pose(seat.transform.position, seat.transform.rotation), approach, StandPositionOf(seat, approach),
                CivilSeatClips.From(seat.GetMountBehaviour(), clips.Sit, seat.GetTransitionLeadIn()),
                CivilSeatClips.From(seat.GetDismountBehaviour(), clips.Stand, seat.GetTransitionLeadIn()), clips.Seated)
        {
            this.seat = seat;
        }

        public override bool TryOccupy(IAgentService agent)
        {
            if (!seat.IsAvailableTo(agent))
                return false;

            if (seat.InUse())
                return true;

            return seat.Reserve(agent) && seat.Use(agent) == true;
        }

        // Once seated the agent is parented with its NavMeshAgent off, so the transform is free to move.
        public override void Hold(IAgentService agent, Vector3 position, Quaternion rotation)
        {
            agent.transform.SetPositionAndRotation(position, rotation);
        }

        public override void Leave(IAgentService agent)
        {
            seat.Stop(agent);
        }

        static Vector3 StandPositionOf(ISeatService seat, Pose approach)
        {
            var dismount = seat.GetDismountLocation();
            return dismount != null ? dismount.position : approach.position;
        }
    }
}
