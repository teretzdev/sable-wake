using BardTreeLtd.CivilAiSystem.Common.Save;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Mount
{
    public class SeatService : MonoBehaviour, ISeatService
    {
        [SerializeReference] ISeatData data;

        // Runtime only, for the duration of one transition. Held as a Transform rather than an
        // IAgentService so the Unity null check below actually works on a destroyed agent.
        Transform blendTransform;
        Animation.IDynamicService blendClock;
        TRANSITION_TARGET blendTarget;
        Vector3 blendStartPosition;
        Quaternion blendStartRotation;
        float blendDuration;
        float blendLeadIn;
        bool turnStarted;
        float blendProgress;

        /// <summary>Which end of the seat a transition is travelling towards.</summary>
        enum TRANSITION_TARGET
        {
            SEAT,
            DISMOUNT
        }

        /// <summary>
        /// Carries the agent between its mount location and the seat while the clip plays.
        /// </summary>
        /// <remarks>
        /// Per frame, not per action tick: agents are ticked from a coroutine on a tick rate
        /// with per-band intervals, so driving this from PlayTransition would step rather than
        /// slide. Progress comes from the animation's own clock, which is registered with the
        /// pause service -- a local timer would slide on while the clip was frozen.
        /// </remarks>
        public void Update()
        {
            if (blendTransform == null || blendClock == null || blendDuration <= 0f)
                return;

            // Never backwards. The animation clock is reset to zero the moment the clip
            // finishes, and the blend is only torn down on the next agent tick -- which can be
            // a good while later -- so reading it straight put the agent back where the clip
            // started and left it there until the seat claimed it.
            blendProgress = Mathf.Max(blendProgress, Progress(blendClock.GetCurrentTime()));

            // Position only. These clips bake their root rotation into the pose -- the
            // character turns within the animation and the root is meant to stay put -- so
            // driving the transform round as well applied the turn twice and left a
            // correction to snap through at the end. The heading is settled before the clip
            // starts instead, by TurnTowards.
            blendTransform.position = Vector3.Lerp(blendStartPosition, TargetPosition(), blendProgress);
        }

        /// <summary>How far through the travel the agent should be at <paramref name="elapsed"/>.</summary>
        /// <remarks>
        /// The lead-in comes off the front. The clock starts when the clip is handed to the
        /// animator, but the animator crossfades into it -- a fixed quarter second on the
        /// shipped agent controller -- so without this the agent starts sliding towards the
        /// seat before it has visibly begun to move, and lands in it early.
        /// </remarks>
        float Progress(float elapsed)
        {
            if (blendDuration <= blendLeadIn)
                return Mathf.Clamp01(elapsed / blendDuration);

            return Mathf.Clamp01((elapsed - blendLeadIn) / (blendDuration - blendLeadIn));
        }

        Vector3 TargetPosition()
        {
            // Read live rather than captured, so a passenger boarding a cart that is still
            // rolling is carried towards where the seat is now.
            if (blendTarget == TRANSITION_TARGET.DISMOUNT)
            {
                var dismount = data?.GetDismountLocation();

                return dismount != null ? dismount.position : transform.position;
            }

            return transform.position;
        }

        Quaternion TargetRotation()
        {
            return TargetRotation(blendTarget);
        }

        Quaternion TargetRotation(TRANSITION_TARGET target)
        {
            if (target == TRANSITION_TARGET.DISMOUNT)
            {
                var dismount = data?.GetDismountLocation();

                return dismount != null ? dismount.rotation : transform.rotation;
            }

            return transform.rotation;
        }

        /// <summary>
        /// Starts driving the agent towards <paramref name="target"/> for the clip's duration.
        /// </summary>
        /// <remarks>
        /// The one place the transition style is acted on. SNAP simply declines to drive, and
        /// the placement each transition already ends with does the rest; a future ROOT_MOTION
        /// would decline here too and let the animator move the agent instead.
        /// </remarks>
        void BeginBlend(IAgentService agent, Animation.IDynamicService clock, float duration, TRANSITION_TARGET target)
        {
            var placedFirst = PlacesBeforeMounting() && target == TRANSITION_TARGET.SEAT;

            if ((data.GetTransitionStyle() != MOUNT_TRANSITION_STYLE.BLEND && !placedFirst) || duration <= 0f)
                return;

            blendTransform = agent.transform;
            blendClock = clock;
            blendDuration = duration;
            blendLeadIn = Mathf.Max(0f, data.GetTransitionLeadIn());
            blendTarget = target;
            // From wherever the agent actually stands, not from the mount location it was
            // walking to -- it stops within the seat's tolerance, and starting anywhere else
            // would pop before the clip had played a frame.
            blendProgress = 0f;
            blendStartPosition = agent.transform.position;
            blendStartRotation = agent.transform.rotation;

            if (placedFirst)
                PlaceInSeat(agent);
        }

        bool PlacesBeforeMounting()
        {
            return data.GetTransitionStyle() == MOUNT_TRANSITION_STYLE.SNAP_FIRST;
        }

        // The nav agent goes off first: a seat is off the mesh, and a live one drags the agent back to the floor.
        // Starting the travel already complete is what keeps the agent on a seat that moves while the clip plays.
        void PlaceInSeat(IAgentService agent)
        {
            agent.GetApplicatorService().GetMoveApplicator()?.DisableNavAgent();
            agent.transform.SetPositionAndRotation(transform.position, transform.rotation);
            blendProgress = 1f;
        }

        void AbandonTransition(IAgentService agent)
        {
            if (!data.TransitionStarted())
                return;

            var placed = PlacesBeforeMounting() && blendTransform != null;

            EndBlend();

            if (placed)
                agent.GetApplicatorService()?.GetMoveApplicator()?.EnableNavAgent();
        }

        /// <summary>
        /// Turns the agent onto <paramref name="heading"/>, null until it is there.
        /// </summary>
        /// <remarks>
        /// Through the agent's own look applicator rather than by hand, so the turn runs at
        /// the speed everything else in the system turns at and drives the Rotating parameter
        /// the animator blends a turn on. It has to finish before the clip starts, mind: it
        /// writes an animation state carrying an explicit Dynamic of 0, which would clear
        /// whatever clip was playing.
        /// </remarks>
        bool? TurnTowards(IAgentService agent, Quaternion heading)
        {
            var look = agent.GetApplicatorService()?.GetLookApplicator();

            if (look == null)
                return true;

            if (!turnStarted)
            {
                turnStarted = true;
                look.Start(LookTarget.Facing(agent.transform.position, heading * Vector3.forward));
                return null;
            }

            if (look.IsRunning())
                return null;

            turnStarted = false;
            return true;
        }

        void EndBlend()
        {
            blendProgress = 0f;
            blendTransform = null;
            blendClock = null;
            blendDuration = 0f;
        }


        public void Start()
        {
            // A seat saves nothing itself; the agent sitting in it names it by PersistentId.
            CivilAISaveSetupBridge.EnsureSaveSetup(this);

            // No implicit "the first child is the dismount slot" any more. The seat inspector
            // writes both locations explicitly, and taking GetChild(0) instead claimed
            // whichever child happened to come first -- usually the mount location, which is
            // what an undeclared dismount falls back to anyway, and sometimes a child that was
            // never a slot at all. Leaving the field null is what lets that fallback run.

            // Outside any child-count guard: whether a seat drives its mount has nothing to do
            // with whether it has a dismount slot, and skipping this left a control seat with
            // no applicator and IsControlSeat answering false for the rest of the run.
            if (data.HasApplicator())
            {
                var mountService = transform.GetComponentInParent<IMountService>();

                if (mountService != null)
                    data.SetupApplicator(mountService.GetMount().gameObject);
            }
        }

        public void Setup(ISeatData data)
        {
            this.data = data;
        }

        public bool InUse()
        {
            return data.InUse() != null;
        }

        public bool WithinDistanceTolerance(IAgentService agent)
        {
            return (
                Vector3.Distance(FromLocation(), agent.transform.position)
            < data.GetDistanceTolerance());
        }

        public bool IsAvailableTo(IAgentService agent)
        {
            var seated = data.InUse();

            if (seated != null)
                return ReferenceEquals(seated, agent);

            var holder = data.ReservedBy();

            return holder == null || ReferenceEquals(holder, agent);
        }

        public bool Reserve(IAgentService agent)
        {
            if (agent == null || !IsAvailableTo(agent))
                return false;

            if (!ReferenceEquals(data.ReservedBy(), agent))
            {
                data.SetReservedBy(agent);
                // A fresh claim starts with no transition in flight, whatever the last holder
                // left behind when its action failed part way through.
                data.SetTransitionStarted(false);
            }

            return true;
        }

        public void ReleaseReservation(IAgentService agent)
        {
            if (!ReferenceEquals(data.ReservedBy(), agent))
                return;

            AbandonTransition(agent);
            data.SetReservedBy(null);
            data.SetTransitionStarted(false);
        }

        public IAgentService ReservedBy()
        {
            return data?.ReservedBy();
        }

        public Vector3 GetApproachPosition()
        {
            return FromLocation();
        }

        public float GetTransitionLeadIn()
        {
            return data?.GetTransitionLeadIn() ?? 0f;
        }

        public void SetTransitionLeadIn(float value)
        {
            data?.SetTransitionLeadIn(value);
        }

        public MOUNT_TRANSITION_STYLE GetTransitionStyle()
        {
            return data?.GetTransitionStyle() ?? MOUNT_TRANSITION_STYLE.BLEND;
        }

        public void SetTransitionStyle(MOUNT_TRANSITION_STYLE value)
        {
            data?.SetTransitionStyle(value);
        }

        public Quaternion GetApproachRotation()
        {
            var from = data?.GetMountFromLocation();

            return from != null ? from.rotation : transform.rotation;
        }

        public EndpointBehaviour GetMountBehaviour()
        {
            return data?.GetMountBehaviour();
        }

        public EndpointBehaviour GetDismountBehaviour()
        {
            return data?.GetDismountBehaviour();
        }

        public bool? PlayMountTransition(IAgentService agent)
        {
            if (agent != null && data != null && !data.TransitionStarted() && !PlacesBeforeMounting() && TurnTowards(agent, transform.rotation) == null)
                return null;

            return PlayTransition(agent, data?.GetMountBehaviour(), TRANSITION_TARGET.SEAT);
        }

        public bool IsTransitioning(IAgentService agent)
        {
            return data != null
                && data.TransitionStarted()
                && (ReferenceEquals(data.ReservedBy(), agent) || ReferenceEquals(data.InUse(), agent));
        }

        public bool? PlayDismountTransition(IAgentService agent)
        {
            // No turn first, unlike mounting. The agent is parented to the seat by now, so
            // turning it spins the seated character in its chair -- and the dismount heading
            // is a quarter turn off the seat's on anything approached from the side. Stop
            // settles the heading once the agent is standing and off the seat again.
            return PlayTransition(agent, data?.GetDismountBehaviour(), TRANSITION_TARGET.DISMOUNT);
        }

        /// <summary>
        /// Null while the clips are playing, true when there is nothing left to wait for.
        /// </summary>
        /// <remarks>
        /// Returns true rather than null whenever there is nothing to play, so a seat that
        /// authors no transition costs a tick rather than stalling the action forever.
        /// </remarks>
        bool? PlayTransition(IAgentService agent, EndpointBehaviour behaviour, TRANSITION_TARGET target)
        {
            if (agent == null || data == null || behaviour == null || !behaviour.HasEndpointBehaviour())
                return true;

            var dynamicService = agent.GetApplicatorService()?.GetAnimationService()?.GetDynamicService();

            if (dynamicService == null)
                return true;

            if (!data.TransitionStarted())
            {
                var clips = behaviour.GetAnimations();

                if (clips.Length == 0)
                    return true;

                data.SetTransitionStarted(true);
                // Mounting always holds its last pose, whatever the behaviour's flag says: it
                // ends sitting in something, and the seated animation that follows takes the
                // slot over. Not left to the flag because a seat authored before that field
                // existed deserialises it as false -- the default on the field only ever
                // applies to a seat built fresh, never to one loaded from a scene.
                var hold = target == TRANSITION_TARGET.SEAT || behaviour.holdLastPose;

                dynamicService.Run(clips, behaviour.GetAnimationLayer(), behaviour.lengthEnforcementMode, false, hold);
                // GetAnimations has just summed the clip lengths into the wait time, so this
                // is the window the blend has to cover.
                BeginBlend(agent, dynamicService, behaviour.GetWaitTime(), target);
                return null;
            }

            if (dynamicService.IsRunning())
                return null;

            EndBlend();
            data.SetTransitionStarted(false);
            return true;
        }

        public bool? Use(IAgentService agent)
        {
            if(data.InUse() != null)
                return false;

            IMoveApplicator agentMoveApplicator = agent.GetApplicatorService().GetMoveApplicator();

            var seatApplicator = data.GetApplicatorService();

            // Registered first, because its constructor switches the agent's nav mesh agent
            // off. Placing the agent before that went through NavMeshAgent.Warp on a live
            // agent, and a seat is off the mesh -- up on a chair -- so Unity re-associated it
            // with the nearest mesh point it could find and dragged the agent to the floor,
            // undoing a blend that had just set it down perfectly.
            agentMoveApplicator.RegisterMountInteractionService(
                new MountInteractionService(
                    agent,
                    this,
                    // Null for a seat that does not drive its mount -- a chair has no
                    // applicator, and this used to throw rather than seat the agent.
                    seatApplicator?.GetMoveApplicator()
                    )
                );
            agent.transform.SetParent(transform);
            // Zeroed against the seat rather than teleported to its world pose: no nav mesh is
            // involved, and holding it locally keeps a sitter on a cart in place and facing
            // forward as the cart moves under it.
            agent.transform.localPosition = Vector3.zero;
            agent.transform.localRotation = Quaternion.identity;
            data.SetAgent(agent);
            // The claim has been made good; holding it as well would leave the seat reserved
            // by an agent that is already sitting in it.
            data.SetReservedBy(null);
            data.SetTransitionStarted(false);
            data.GetApplicatorService()?.GetMoveApplicator()?.EnableNavAgent();

            return true;
        }

        public bool? Stop(IAgentService agent)
        {
            var moveApplicator = agent.GetApplicatorService().GetMoveApplicator();
            var mountInteractionService =  moveApplicator.GetMountInteractionService();

            moveApplicator.DeregisterMountInteractionService();

            data.SetAgent(null);
            data.SetReservedBy(null);
            data.SetTransitionStarted(false);

            // Guarded: an agent whose mount was torn down under it -- a reload, or a failed
            // action that already deregistered -- has no interaction service to read a parent
            // back off, and unparenting to the scene root is the right resting state anyway.
            agent.transform.SetParent(mountInteractionService?.GetPreviousParentOfAgent());

            // Falls back to the mount location when the seat declares no dismount one: getting
            // out where you got in is the sane default, and it is a point already known to be
            // reachable. Null only when the seat names neither, and then the agent is left
            // standing where the seat is rather than teleported nowhere.
            var dismount = data.GetDismountLocation();

            if (dismount != null)
            {
                // Moved on the transform, before the nav agent comes back. Teleport goes
                // through NavMeshAgent.Warp, which the wrapper refuses while the agent is
                // disabled or off the mesh -- both true of an agent sitting on a chair. So the
                // teleport did nothing, the nav agent was switched on still up in the seat,
                // and Unity dropped it onto the nearest mesh point it could find, which reads
                // as the agent being shoved out backwards.
                //
                // Position only. Taking the dismount point's heading as well snapped the
                // agent round at the exact frame the stand-up finished -- the clip bakes its
                // rotation into the pose, so the transform is still on the seat's heading
                // while the character already looks like it has turned. Nothing needs the
                // heading set here: navigation turns the agent along its path as soon as the
                // next action moves it.
                agent.transform.position = dismount.position;
            }

            moveApplicator.EnableNavAgent();

            // Warped as well as moved: the transform is already right, and this is what
            // reconciles the agent's own idea of where it is now that it can answer again.
            if (dismount != null)
                moveApplicator.Teleport(dismount.position);

            data.GetApplicatorService()?.GetMoveApplicator()?.DisableNavAgent();

            return true;
        }

        public bool IsControlSeat()
        {
            if(data == null)
                return false;

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                return data.HasApplicator();
            }
#endif

            return data.IsControlSeat();
        }

        public float GetDistanceTolerance()
        {
            if(data == null)
                return 0f;

            return data.GetDistanceTolerance();
        }

        public void SetDistanceTolerance(float value)
        {
            data.SetDistanceTolerance(value);
        }

        public Transform GetMountFromLocation()
        {
            return data?.GetMountFromLocation();
        }

        public Transform GetDismountLocation(bool fallBackToMountFromLocation = true)
        {
            return data?.GetDismountLocation(fallBackToMountFromLocation);
        }

        public void SetMountFromLocation(Transform transform)
        {
            data?.SetMountFromLocation(transform);
        }

        public void SetDismountLocation(Transform transform)
        {
            data?.SetDismountLocation(transform);
        }

        Vector3 FromLocation()
        {
            return data?.GetMountFromLocation() == null ? transform.position : data.GetMountFromLocation().position;
        }

        public void SetHasApplicator(bool value)
        {
            data?.SetHasApplicator(value);
        }

        public bool HasApplicator()
        {
            if(data == null)
                return false;

            return data.HasApplicator();
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(transform.position, 0.2f);

            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(FromLocation(), data.GetDistanceTolerance());

            if (data.GetMountFromLocation() != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(data.GetMountFromLocation().position, 0.2f);
            }

            if (data.GetDismountLocation() != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawSphere(data.GetDismountLocation().position, 0.2f);
            }
        }

        public IMountService GetMountService()
        {
            var mount = transform.GetComponentInParent<IMountService>();

            if (mount == null)
                throw new System.InvalidProgramException("Seat is missing a mount which is required");

            return mount;
        }
    }
}
