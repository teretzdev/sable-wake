using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Mount
{
    public class SeatData : ISeatData
    {
        IAgentService agent;
        IAgentService reservedBy;
        bool transitionStarted;
        ApplicatorService applicatorService;
        [SerializeReference] Transform dismountLocation;
        [SerializeReference] Transform mountFromLocation;
        [SerializeField] float distanceTolerance;
        [SerializeField] bool hasApplicator;
        // Authored per seat rather than per item: a cart's driver climbs up differently from
        // its passengers, and both share one Action POI.
        [SerializeField] MOUNT_TRANSITION_STYLE transitionStyle = MOUNT_TRANSITION_STYLE.BLEND;
        // Defaults to the crossfade the shipped agent controller uses into its Dynamic states.
        [SerializeField] float transitionLeadIn = 0.25f;
        // Holds by default: a mount transition always ends in a pose the agent then keeps,
        // and the seated animation that follows takes the slot over.
        [SerializeField] EndpointBehaviour mountBehaviour = new EndpointBehaviour { holdLastPose = true };
        [SerializeField] EndpointBehaviour dismountBehaviour = new EndpointBehaviour();

        public SeatData(bool hasApplicatorService, Transform dismountLocation)
        {
            this.hasApplicator = hasApplicatorService;
            this.dismountLocation = dismountLocation;
        }

        public IApplicatorService GetApplicatorService()
        {
            return applicatorService;
        }

        public Transform GetDismountLocation(bool fallBackToMountFromLocation = true)
        {
            if(fallBackToMountFromLocation == false)
                return dismountLocation;

            return dismountLocation == null ? mountFromLocation : dismountLocation;
        }

        public Transform GetMountFromLocation()
        {
            return mountFromLocation;
        }

        public IAgentService InUse()
        {
            return agent;
        }

        public bool IsControlSeat()
        {
            return applicatorService != null;
        }

        public void SetDismountLocation(Transform transform)
        {
            dismountLocation = transform;
        }

        public void SetAgent(IAgentService agent)
        {
            this.agent = agent;
        }

        public float GetDistanceTolerance()
        {
            return distanceTolerance;
        }

        public void SetDistanceTolerance(float distanceTolerance)
        {
            this.distanceTolerance = distanceTolerance;
        }

        public void SetMountFromLocation(Transform transform)
        {
            mountFromLocation = transform;
        }

        public bool HasApplicator()
        {
            return hasApplicator;
        }

        public void SetHasApplicator(bool value)
        {
            hasApplicator = value;
        }

        public IAgentService ReservedBy()
        {
            return reservedBy;
        }

        public void SetReservedBy(IAgentService agent)
        {
            reservedBy = agent;
        }

        public float GetTransitionLeadIn()
        {
            return transitionLeadIn;
        }

        public void SetTransitionLeadIn(float value)
        {
            transitionLeadIn = Mathf.Max(0f, value);
        }

        public MOUNT_TRANSITION_STYLE GetTransitionStyle()
        {
            return transitionStyle;
        }

        public void SetTransitionStyle(MOUNT_TRANSITION_STYLE value)
        {
            transitionStyle = value;
        }

        public EndpointBehaviour GetMountBehaviour()
        {
            return mountBehaviour ??= new EndpointBehaviour();
        }

        public void SetMountBehaviour(EndpointBehaviour value)
        {
            mountBehaviour = value ?? new EndpointBehaviour();
        }

        public EndpointBehaviour GetDismountBehaviour()
        {
            return dismountBehaviour ??= new EndpointBehaviour();
        }

        public void SetDismountBehaviour(EndpointBehaviour value)
        {
            dismountBehaviour = value ?? new EndpointBehaviour();
        }

        public bool TransitionStarted()
        {
            return transitionStarted;
        }

        public void SetTransitionStarted(bool value)
        {
            transitionStarted = value;
        }

        public bool SetupApplicator(GameObject mount)
        {
            applicatorService = new ApplicatorService(
                null,
                new MoveApplicator(mount),
                null
            );

            return true;
        }
    }
}
