using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Mount
{
    public interface ISeatService : IMonoBehaviour
    {
        void Setup(ISeatData data);

        bool InUse();

        bool? Use(IAgentService agent);

        bool? Stop(IAgentService agent);

        bool IsControlSeat();

        bool WithinDistanceTolerance(IAgentService agent);

        float GetDistanceTolerance();

        void SetDistanceTolerance(float value);

        Transform GetMountFromLocation();

        Transform GetDismountLocation(bool fallBackToMountFromLocation = true);

        void SetMountFromLocation(Transform transform);

        void SetDismountLocation(Transform transform);

        void SetHasApplicator(bool value);

        bool HasApplicator();

        IMountService GetMountService();

        /// <summary>Whether <paramref name="agent"/> could take this seat right now.</summary>
        /// <remarks>True for a seat this agent already holds, so re-asking is idempotent.</remarks>
        bool IsAvailableTo(IAgentService agent);

        /// <summary>Claims the seat for <paramref name="agent"/>; false if someone else holds it.</summary>
        bool Reserve(IAgentService agent);

        /// <summary>Gives the claim up, but only if <paramref name="agent"/> is the one holding it.</summary>
        void ReleaseReservation(IAgentService agent);

        IAgentService ReservedBy();

        /// <summary>The point an agent walks to before mounting.</summary>
        /// <remarks>The mount location where one is authored, otherwise the seat itself.</remarks>
        Vector3 GetApproachPosition();

        /// <summary>The heading an agent takes to mount from.</summary>
        /// <remarks>
        /// The mount location's rotation where one is authored, otherwise the seat's. Read
        /// off the same transform as the approach point, so turning the mount location in the
        /// scene sets both where the agent stands and which way it is facing when it does.
        /// </remarks>
        Quaternion GetApproachRotation();

        /// <summary>
        /// Runs the mount animation. Null while it is still playing, true once the agent may
        /// take the seat; true immediately when the seat authors no mount animation.
        /// </summary>
        bool? PlayMountTransition(IAgentService agent);

        /// <summary>Runs the dismount animation, on the same contract as the mount one.</summary>
        bool? PlayDismountTransition(IAgentService agent);

        bool IsTransitioning(IAgentService agent) => false;

        /// <summary>Seconds of the clip to hold still for before the blend starts moving.</summary>
        float GetTransitionLeadIn();

        void SetTransitionLeadIn(float value);

        /// <summary>How the agent travels between mount location and seat during a transition.</summary>
        MOUNT_TRANSITION_STYLE GetTransitionStyle();

        void SetTransitionStyle(MOUNT_TRANSITION_STYLE value);

        EndpointBehaviour GetMountBehaviour();

        EndpointBehaviour GetDismountBehaviour();
    }
}
