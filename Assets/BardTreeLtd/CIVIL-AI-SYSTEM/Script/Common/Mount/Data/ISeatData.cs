using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Mount
{
    public interface ISeatData
    {
        bool IsControlSeat();

        bool SetupApplicator(GameObject seatService);

        IApplicatorService GetApplicatorService();

        IAgentService InUse();

        Transform GetDismountLocation(bool fallBackToMountFromLocation = true);

        Transform GetMountFromLocation();

        void SetDismountLocation(Transform transform);

        void SetMountFromLocation(Transform transform);

        void SetAgent(IAgentService agent);

        float GetDistanceTolerance();

        void SetDistanceTolerance(float distanceTolerance);

        bool HasApplicator();

        void SetHasApplicator(bool value);

        /// <summary>The agent that has claimed this seat and is on its way, if any.</summary>
        /// <remarks>
        /// Held separately from the seated agent so a seat is off the market from the moment
        /// it is chosen -- otherwise every agent walking towards a bench picks the same free
        /// seat and they race for it on arrival.
        /// </remarks>
        IAgentService ReservedBy();

        void SetReservedBy(IAgentService agent);

        /// <summary>How the agent travels between mount location and seat during a transition.</summary>
        MOUNT_TRANSITION_STYLE GetTransitionStyle();

        void SetTransitionStyle(MOUNT_TRANSITION_STYLE value);

        /// <summary>Seconds of the clip to hold still for before the blend starts moving.</summary>
        float GetTransitionLeadIn();

        void SetTransitionLeadIn(float value);

        /// <summary>Animation played at the mount location before the agent takes the seat.</summary>
        EndpointBehaviour GetMountBehaviour();

        void SetMountBehaviour(EndpointBehaviour value);

        /// <summary>Animation played from the seat before the agent is put back on its feet.</summary>
        EndpointBehaviour GetDismountBehaviour();

        void SetDismountBehaviour(EndpointBehaviour value);

        /// <summary>
        /// Whether the current mount or dismount animation has been handed to the agent yet.
        /// </summary>
        /// <remarks>
        /// A seat is claimed by one agent at a time and the two transitions cannot overlap,
        /// so a single flag covers both. Cleared whenever the claim changes.
        /// </remarks>
        bool TransitionStarted();

        void SetTransitionStarted(bool value);
    }
}
