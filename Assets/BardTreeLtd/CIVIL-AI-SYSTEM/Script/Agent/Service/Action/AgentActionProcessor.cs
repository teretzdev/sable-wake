
using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.CivilAiSystem.Animation.Core;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.Interrupt;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.Shared.Timing;
using BardTreeLtd.CivilAiSystem;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public class AgentActionProcessor : IAgentActionProcessor
    {
        readonly IAgentService agent;
        readonly IActionService actionService;
        readonly ILookingService lookingService;
        readonly IMountReconciler mountReconciler;

        IActionProcessState state;
        IInteractionService interactionService;
        IMutationService mutatorService;
        ITimerService timerService;

        /// <summary>The destination last handed to the move applicator, if any.</summary>
        Vector3? issuedGoalLocation;

        AI_STATE? customState;
        bool mountReconciled;

        public AgentActionProcessor(
            IAgentService agentService,
            IActionService actionService,
            ILookingService lookingService
        ) : this(agentService, actionService, lookingService, new MountReconciler())
        {
        }

        public AgentActionProcessor(
            IAgentService agentService,
            IActionService actionService,
            ILookingService lookingService,
            IMountReconciler mountReconciler
        )
        {
            agent = agentService;
            this.actionService = actionService;
            this.lookingService = lookingService;
            this.mountReconciler = mountReconciler;
        }

        public bool SetAction(IActionCommand command)
        {
            // TODO: HANDLE IF ONE IS CURRENTLY IN PROCESS
            state = new ActionProcessState(command);
            issuedGoalLocation = null;
            mutatorService = null;
            mountReconciled = false;

            if (state.HasGoalItem())
            {
                interactionService = new InteractionService();
                interactionService.SetObject(state.GetGoalItem());
            }

            customState = command.GetCustomState();

            timerService = new TimerService();
            timerService.Start();

            return true;
        }

        public bool SetActionLocation(IActionLocation actionLocation = null)
        {
            if(!HasAction())
                return false;

            if(actionLocation != null && actionLocation.IsObject())
            {
                interactionService = new InteractionService();
                interactionService.SetObject(actionLocation.GetItem());

                if (state.GetAction().SetItemReserved)
                    interactionService?.SetReserved(true);
            }

            state.SetActionLocation(actionLocation);

            return true;
        }

        public bool RestoreAction(IActionCommand command, bool appliedMainActionLoop, MutationRuntimeSnapshot endpointSnapshot, IApplicatorService applicatorService = null)
        {
            if (command == null || !SetAction(command))
                return false;

            if (appliedMainActionLoop)
            {
                state.SetMainActionLoop(true);

                MoveToGoal(applicatorService ?? agent.GetApplicatorService());
            }

            if (endpointSnapshot == null)
                return true;

            SetupEndpointBehaviour(applicatorService ?? agent.GetApplicatorService());

            if (mutatorService == null)
                return true;

            mutatorService.RestoreSnapshot(endpointSnapshot, applicatorService ?? agent.GetApplicatorService());
            return true;
        }

        public IActionProcessState GetActionProcessState() { return state; }

        public Action GetAction()
        {
            return state?.GetAction();
        }

        public bool HasAction()
        {
            return state != null && state.GetAction() != null;
        }

        public bool OnActionFinish(
                bool successful,
                IBehaviourService controllerService,
                ITimeService timeService
            )
        {
            var activeController = TryGetActiveController(controllerService);

            if (state.HasGoalItem())
            {
                if (!state.GetAction().NoResetItemOnEnd && !state.IsPickUpProcess())
                {
                    interactionService?.SetReserved(false);
                }

                if (state.GetAction().SetItemInUse)
                {
                    interactionService?.SetInUse(false);
                }
            }

            timerService.Stop();

            if (!successful)
                mountReconciler.ReleaseSeatReservation(agent, state.GetGoalItem());

            if (successful)
            {
                if (state.IsCustom())
                {
                    state = null;
                    customState = null;
                    return true;
                }
            }
            else
            {
                if (!state.IsCustom())
                {
                    // itemSearch is null for any action that does not look for an item, so the
                    // diagnostic used to throw NullReferenceException -- on the failure path,
                    // where something has already gone wrong and the log is the only clue.
                    var itemSearch = state.GetAction().itemSearch;

                    Debug.Log("Action failed - "
                        + $"{state.GetAction().id}/"
                        + state.GetAction().ActionType + "/"
                        + (itemSearch?.NameKey != null ? itemSearch.NameKey.Value : "NA") + "/"
                        + (itemSearch?.TypeKey != null ? itemSearch.TypeKey.Value : "NA"), agent.transform);

                    activeController?.UpdateStateOnFail(agent);
                    agent.GetApplicatorService().GetMoveApplicator().Stop();
                    ApplyAnimationService(agent.GetApplicatorService());
                    state = null;
                    customState = null;
                    return false;
                }
            }

            activeController?.UpdateStateOnSuccess(agent);
            agent.GetApplicatorService().GetMoveApplicator().Stop();
            ApplyAnimationService(agent.GetApplicatorService());
            state = null;
            customState = null;
            return true;
        }

        public AbandonResult AbandonAction(AbandonTier tier)
        {
            var applicatorService = agent.GetApplicatorService();
            var moveApplicator = applicatorService?.GetMoveApplicator();
            bool mounted = moveApplicator?.HasMount() == true;

            var result = AbandonGate.Evaluate(tier, state, mounted);

            if (result != AbandonResult.Abandoned)
                return result;

            var action = state.GetAction();

            if (state.HasGoalItem())
            {
                if (tier == AbandonTier.Urgent || (!action.NoResetItemOnEnd && !state.IsPickUpProcess()))
                    interactionService?.SetReserved(false);

                if (action.SetItemInUse && state.AppliedEndpointBehaviour() == true)
                    interactionService?.SetInUse(false);
            }

            timerService?.Stop();
            timerService = null;

            bool holdPose = action.endpointBehaviour?.holdLastPose == true;
            bool endpointRunning = mutatorService != null;

            if (endpointRunning)
            {
                applicatorService?.GetLookApplicator()?.Stop();
                mutatorService = null;
            }

            if (tier == AbandonTier.Urgent)
            {
                if (mounted)
                    mountReconciler.Dismount(agent, playTransition: false);
                else
                    mountReconciler.ReleaseSeatReservation(agent, state.GetGoalItem());

                agent.GetAgentState()?.ClearRouteAction();
            }

            moveApplicator?.Stop();

            // Stop alone leaves the clip on its layer; a dismount without its transition leaves the seated pose held.
            if ((endpointRunning && !holdPose) || (mounted && tier == AbandonTier.Urgent))
                applicatorService?.GetAnimationService()?.GetDynamicService()?.Cancel();
            else if (endpointRunning)
                applicatorService?.GetAnimationService()?.GetDynamicService()?.Stop();

            // The controller is not told, so the tree stays on the node it was on.
            issuedGoalLocation = null;
            customState = null;
            interactionService = null;
            state = null;

            return AbandonResult.Abandoned;
        }

        public bool? Update(IApplicatorService applicatorService)
        {
            if (!state.AppliedMainActionLoop())
            {
                if (!mountReconciled)
                {
                    if (mountReconciler.Reconcile(state.GetAction(), agent) == null)
                        return null;

                    mountReconciled = true;
                }

                var result = actionService.PerformAction(state.GetAction().ActionType, agent);

                if (result == false)
                    return false;

                state.SetMainActionLoop(result);

                MoveToGoal(applicatorService);
            }

            if (!state.AppliedMainActionLoop())
                return null;

            if (state.AppliedEndpointBehaviour() == null)
                SetupEndpointBehaviour(applicatorService);

            if (mutatorService == null)
            {
                interactionService?.Reset();
                return true;
            }

            if (mutatorService.IsProcessing(applicatorService))
                return null;

            var mutationResult = mutatorService.HasCompleted(applicatorService);

            if (mutationResult)
            {
                interactionService?.Reset();
                return true;
            }


            return mutationResult;

        }

        public bool Reset()
        {
            if (state != null)
                mountReconciler.ReleaseSeatReservation(agent, state.GetGoalItem());

            if(interactionService != null)
            {
                interactionService.SetInUse(false);
                interactionService.SetReserved(false);
            }
            
            return true;
        }

        public AI_STATE? GetCustomState()
        {
            return customState;
        }

        public IMutationService GetMutationService()
        {
            return mutatorService;
        }

        /// <summary>
        /// Sends the agent to its goal, but only when that goal has changed since last time.
        /// </summary>
        /// <remarks>
        /// This runs on every tick an action reports "still working", and MoveApplicator.MoveTo
        /// writes an animation state carrying an explicit Dynamic of 0 -- so re-issuing an
        /// unchanged destination reset the animator's Dynamic parameter each tick and cancelled
        /// any animation the action was playing inside its own loop, as the mount transition
        /// does. It also cleared the stopped flag, so an action that had deliberately halted
        /// the agent found it walking again a tick later.
        /// </remarks>
        private void MoveToGoal(IApplicatorService applicatorService)
        {
            var goal = state.GetGoalLocation();

            if (!goal.HasValue || issuedGoalLocation == goal)
                return;

            if (mountReconciler.IsMountedOn(agent, state.GetGoalItem()))
                return;

            applicatorService?.GetMoveApplicator()?.MoveTo(goal.Value);
            issuedGoalLocation = goal;
        }

        private void ApplyAnimationService(IApplicatorService applicatorService)
        {
            applicatorService.GetAnimationService().UpdateLocomotion(new LocomotionState(moving: false));
            ModuleInitializer.GetService<IAnimationSelectorService>()?.CheckToUpdate(agent);
        }

        private void SetupEndpointBehaviour(IApplicatorService applicatorService)
        {
            if (state.GetAction().SetItemInUse)
                interactionService?.SetInUse(true);

            SetupMutatorService(applicatorService);

            if (mutatorService != null)
                mutatorService.Start(agent.GetApplicatorService());

            state.SetAppliedEndpointBehaviourCompleted(true);
        }

        private void SetupMutatorService(IApplicatorService applicatorService)
        {
            // endpointBehaviour is null for any action that declares none -- reading poiAction
            // off it threw for every such action that had reached a goal item, which is the
            // ordinary case for an action that only wants to turn the agent.
            var endpointBehaviour = state.GetAction().endpointBehaviour;

            if (state.HasGoalItem() && endpointBehaviour != null && endpointBehaviour.poiAction)
            {
                SetupMutatorServiceForPOIAction(applicatorService);
                return;
            }
            else
            {
                SetupMutatorServiceForAction(applicatorService);
                return;
            }
        }

        private void SetupMutatorServiceForPOIAction(IApplicatorService applicatorService)
        {
            Vector3? lookAt = null;
            var item = state.GetGoalItem();

            var itemPOIActions = item.GetActionPOICollectionService().GetAllPOIs();
            // FirstOrDefault, not First: an item that declares no matching Action POI is an
            // authoring mistake, and it belongs in the warning below rather than thrown out
            // of the action tick - First on an empty collection took the whole agent down.
            var endpointBehaviour = itemPOIActions.FirstOrDefault(
                entry => entry.GetTypeValue() == state.GetAction().endpointBehaviour.actionId
            )?.GetEndpointBehaviour();

            if(endpointBehaviour == null)
            {
                Debug.LogWarning($"Item does not contain POI Action {state.GetAction().endpointBehaviour.actionId}", item);
                return;
            }


            switch (state.GetAction().LookAt)
            {
                case LOOKING_TYPES.FACE_CLOSEST_ITEM:
                    lookAt = lookingService.FaceClosestItem(agent);
                    break;
                case LOOKING_TYPES.FACE_CLOSEST_OWNED_ITEM:
                    lookAt = lookingService.FaceClosestOwnedItem(agent);
                    break;
                case LOOKING_TYPES.FACE_SAME_AS_GOAL_ITEM:
                    lookAt = lookingService.FaceSameAsSelectedItem(agent);
                    break;
                case LOOKING_TYPES.FACE_SAME_AS_CLOSEST_ITEM:
                    lookAt = lookingService.FaceSameAsClosestItem(agent);
                    break;
                case LOOKING_TYPES.FACE_USE_SPOT_FORWARD:
                    lookAt = UseSpotFacing();
                    break;
                case LOOKING_TYPES.FACE_INTERRUPT_TARGET:
                    lookAt = InterruptTargetFacing();
                    break;
            }

            // Asked of the POI's endpoint behaviour, which is the one handed to the mutation
            // service below. This used to ask the action's, and a POI action's own endpoint
            // carries nothing but poiAction and actionId -- so it answered false, no mutation
            // service was built, and the agent walked to the spot and finished on arrival
            // without playing anything the POI authored. Only an action that also declared a
            // LookAt got its POI behaviour, and then only by accident.
            bool hasEndpointBehaviour = endpointBehaviour.HasEndpointBehaviour();

            if (lookAt.HasValue || hasEndpointBehaviour)
                mutatorService = new MutationService(lookAt, applicatorService.GetAnimationService(), endpointBehaviour);
        }

        private void SetupMutatorServiceForAction(IApplicatorService applicatorService)
        {
            Vector3? lookAt = null;

            switch (state.GetAction().LookAt)
            {
                case LOOKING_TYPES.FACE_CLOSEST_ITEM:
                    lookAt = lookingService.FaceClosestItem(agent);
                    break;
                case LOOKING_TYPES.FACE_CLOSEST_OWNED_ITEM:
                    lookAt = lookingService.FaceClosestOwnedItem(agent);
                    break;
                case LOOKING_TYPES.FACE_SAME_AS_GOAL_ITEM:
                    lookAt = lookingService.FaceSameAsSelectedItem(agent);
                    break;
                case LOOKING_TYPES.FACE_SAME_AS_CLOSEST_ITEM:
                    lookAt = lookingService.FaceSameAsClosestItem(agent);
                    break;
                case LOOKING_TYPES.FACE_USE_SPOT_FORWARD:
                    lookAt = UseSpotFacing();
                    break;
                case LOOKING_TYPES.FACE_INTERRUPT_TARGET:
                    lookAt = InterruptTargetFacing();
                    break;
            }

            bool hasEndpointBehaviour = state.GetAction().endpointBehaviour != null
                && state.GetAction().endpointBehaviour.HasEndpointBehaviour();

            if (lookAt.HasValue || hasEndpointBehaviour)
                mutatorService = new MutationService(lookAt, applicatorService.GetAnimationService(), state.GetAction().endpointBehaviour);
        }

        /// <summary>
        /// A point ahead of the use spot, so the agent ends up facing the way the spot faces.
        /// </summary>
        /// <remarks>
        /// Projected with <see cref="LookTarget.Facing"/>, as the FACE_SAME_AS_* options are,
        /// since LookApplicator takes a point to turn towards rather than a rotation. Resolve falls back to the
        /// item transform when nothing declares a spot, so this degrades to the item's own
        /// forward -- the same answer FACE_SAME_AS_GOAL_ITEM would give.
        /// </remarks>
        private Vector3? UseSpotFacing()
        {
            if (!state.HasGoalItem())
                return null;

            var spot = UseSpot.Resolve(state.GetGoalItem(), UseSpot.ActionId(state.GetAction()));

            return LookTarget.Facing(spot.position, spot.forward);
        }

        private Vector3? InterruptTargetFacing()
        {
            var target = agent.gameObject.GetComponent<AgentInterruptReceiver>()?.ActiveTarget;

            if (target == null || !target.TryGetStandPoint(agent, out var point, out var facing) || !facing.HasValue)
                return null;

            return LookTarget.Facing(point, facing.Value);
        }

        static IBehaviourApplicator TryGetActiveController(IBehaviourService controllerService)
        {
            if (controllerService == null)
                return null;

            try
            {
                return controllerService.GetActiveController();
            }
            catch (KeyNotFoundException)
            {
                return null;
            }
        }
    }
}
