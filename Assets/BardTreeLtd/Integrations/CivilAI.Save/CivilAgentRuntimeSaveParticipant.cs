using BardTreeLtd.CivilAiSystem;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.SaveSystem;
using BardTreeLtd.Shared.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using CivilAction = BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared.Action;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BardTreeLtd.Integrations.CivilAI.Save
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PersistentId))]
    public sealed class CivilAgentRuntimeSaveParticipant : SaveParticipantBehaviour<CivilAgentRuntimeSaveParticipant.CivilAgentRuntimeSaveState>
    {
        const string SaveKeyPrefix = "civil.agent-runtime:";

        PersistentId persistentId;
        IAgentService agentService;

        [SerializeField] CivilAgentRuntimeSaveState pendingRuntimeState;
        [SerializeField] bool hasPendingRuntimeRestore;

        public override string SaveKey => TryGetPersistentId(out var id)
            ? $"{SaveKeyPrefix}{id.Id}"
            : string.Empty;

        public override SaveRestorePhase RestorePhase => SaveRestorePhase.Resume;

        public override CivilAgentRuntimeSaveState CaptureTypedState(ISaveContext context)
        {
            var agent = GetAgentService();
            if (agent == null)
                return null;

            return new CivilAgentRuntimeSaveState
            {
                inventory = CaptureInventory(agent),
                action = CaptureAction(agent),
                route = CaptureRoute(agent),
                animation = CaptureAnimation(agent),
            };
        }

        public override void RestoreTypedState(CivilAgentRuntimeSaveState state, ISaveContext context)
        {
            if (state == null)
                return;

            if (!Application.isPlaying)
            {
                QueuePendingRuntimeState(state, true);
                return;
            }

            var agent = GetAgentService();
            if (!CanApplyRuntimeState(agent))
            {
                QueuePendingRuntimeState(state, false);
                return;
            }

            ApplyRuntimeState(agent, state);
        }

        void Awake()
        {
            TryApplyPendingRuntimeState();
        }

        void OnEnable()
        {
            TryApplyPendingRuntimeState();
        }

        void Start()
        {
            TryApplyPendingRuntimeState();
        }

        void Update()
        {
            TryApplyPendingRuntimeState();
        }

        void ApplyRuntimeState(IAgentService agent, CivilAgentRuntimeSaveState state)
        {
            if (state == null || !CanApplyRuntimeState(agent))
                return;

            RestoreInventory(agent, state.inventory);
            RestoreRoute(agent, state.route);
            if (CanApplySavedActionState(agent, state))
                RestoreAction(agent, state.action);
            RestoreAnimation(agent, state.animation);
        }

        void TryApplyPendingRuntimeState()
        {
            if (!Application.isPlaying || !hasPendingRuntimeRestore || pendingRuntimeState == null)
                return;

            var agent = GetAgentService();
            if (!CanApplySavedActionState(agent, pendingRuntimeState))
                return;

            ApplyRuntimeState(agent, pendingRuntimeState);
            pendingRuntimeState = null;
            hasPendingRuntimeRestore = false;
        }

        void QueuePendingRuntimeState(CivilAgentRuntimeSaveState state, bool markDirty)
        {
            pendingRuntimeState = CloneState(state);
            hasPendingRuntimeRestore = pendingRuntimeState != null;

            if (markDirty)
                MarkDirty();
        }

        static bool CanApplyRuntimeState(IAgentService agent)
        {
            agent?.TryRehydrateRuntimeServices();

            return agent != null
                && agent.GetAgentState() != null
                && agent.GetActionProcessor() != null
                && agent.GetApplicatorService() != null;
        }

        static bool CanApplySavedActionState(IAgentService agent, CivilAgentRuntimeSaveState state)
        {
            if (!CanApplyRuntimeState(agent))
                return false;

            if (state?.action == null)
                return true;

            return agent.HasRuntimeBehaviourControllers();
        }

        InventorySlotSaveState[] CaptureInventory(IAgentService agent)
        {
            var slots = GetSlots(agent);
            if (slots.Length == 0)
                return Array.Empty<InventorySlotSaveState>();

            var entries = new List<InventorySlotSaveState>(slots.Length);
            for (var i = 0; i < slots.Length; i++)
            {
                var slot = slots[i];
                if (slot == null || !slot.InUse())
                    continue;

                var carried = slot.GetCarriedObj();
                if (!TryGetPersistentId(carried, out var itemId))
                    continue;

                entries.Add(new InventorySlotSaveState
                {
                    slotPath = GetRelativePath(agent.transform, slot.transform),
                    slotType = slot.slotType,
                    stackTotal = slot.GetTotal(),
                    carriedItem = new CarriedItemReferenceSaveState
                    {
                        persistentId = itemId,
                        name = carried != null ? carried.name : null,
                    },
                });
            }

            return entries.ToArray();
        }

        AgentActionSaveState CaptureAction(IAgentService agent)
        {
            var processor = agent.GetActionProcessor();
            var processState = processor?.GetActionProcessState();
            var action = processState?.GetAction();
            if (action == null)
                return null;

            var location = BuildTargetSaveState(processState);
            var mutation = processor.GetMutationService();
            var endpoint = mutation?.CaptureSnapshot();

            return new AgentActionSaveState
            {
                actionId = action.id,
                actionType = action.ActionType,
                custom = processState.IsCustom(),
                updateEachLoop = action.UpdateEachLoop,
                customState = processor.GetCustomState().HasValue ? (int)processor.GetCustomState().Value : (int?)null,
                appliedMainActionLoop = processState.AppliedMainActionLoop(),
                lookAt = (int)action.LookAt,
                ownershipMode = (int)action.ownershipMode,
                mountRequirement = (int)action.mountRequirement,
                setItemInUse = action.SetItemInUse,
                setItemReserved = action.SetItemReserved,
                noResetItemOnEnd = action.NoResetItemOnEnd,
                consumeActiveItem = action.consumeActiveItem,
                slotTypeRequired = action.slotTypeRequired?.NullableValue,
                itemSearch = CaptureItemSearch(action.itemSearch),
                endpointPoiAction = action.endpointBehaviour?.poiAction ?? false,
                endpointActionId = action.endpointBehaviour?.actionId ?? 0,
                endpointLengthEnforcementMode = action.endpointBehaviour != null
                    ? (int)action.endpointBehaviour.lengthEnforcementMode
                    : (int?)null,
                endpointLengthAim = action.endpointBehaviour?.GetLengthAim()?.ToArray(),
                endpointWaitTime = action.endpointBehaviour?.GetWaitTime() ?? 0f,
                location = location,
                endpoint = endpoint == null ? null : new AgentEndpointSaveState
                {
                    processing = endpoint.processing,
                    appliedLookAt = endpoint.appliedLookAt,
                    appliedEndpointAnimation = endpoint.appliedEndpointAnimation,
                    hasLookTarget = endpoint.hasLookTarget,
                    lookTarget = endpoint.lookTarget,
                    elapsedTime = endpoint.elapsedTime,
                    isTimerDriven = endpoint.isTimerDriven,
                    isDynamicAnimationDriven = endpoint.isDynamicAnimationDriven,
                },
            };
        }

        AgentRouteSaveState CaptureRoute(IAgentService agent)
        {
            var route = agent.GetAgentState()?.GetRouteAction();
            if (route == null)
                return null;

            var nodes = route.GetNodes();
            if (nodes == null || nodes.Length == 0)
                return null;

            return new AgentRouteSaveState
            {
                nodes = nodes.ToArray(),
                currentNodeIndex = route.GetPositionIndex(),
            };
        }

        AgentAnimationSaveState CaptureAnimation(IAgentService agent)
        {
            var animationService = agent.GetApplicatorService()?.GetAnimationService();
            var snapshot = animationService?.CaptureSnapshot();
            if (snapshot == null)
                return null;

            return new AgentAnimationSaveState
            {
                moving = snapshot.moving,
                rotating = snapshot.rotating,
                layers = FromPlaybackLayers(snapshot.layers),
            };
        }

        static AnimationLayerSaveState[] FromPlaybackLayers(AnimationLayerPlaybackState[] layers)
        {
            if (layers == null)
                return Array.Empty<AnimationLayerSaveState>();

            var result = new AnimationLayerSaveState[layers.Length];

            for (var i = 0; i < layers.Length; i++)
            {
                if (layers[i] == null)
                    continue;

                result[i] = new AnimationLayerSaveState
                {
                    layerName = layers[i].layerName,
                    clipName = layers[i].clipName,
                    normalizedTime = layers[i].normalizedTime,
                    weight = layers[i].weight,
                    held = layers[i].held,
                };
            }

            return result;
        }

        void RestoreInventory(IAgentService agent, InventorySlotSaveState[] entries)
        {
            var slotMap = GetSlots(agent)
                .Where(slot => slot != null)
                .GroupBy(slot => GetRelativePath(agent.transform, slot.transform), StringComparer.Ordinal)
                .ToDictionary(
                    group => group.Key,
                    group => group.First(),
                    StringComparer.Ordinal);

            foreach (var slot in slotMap.Values)
                slot.ClearForRestore();

            foreach (var entry in entries ?? Array.Empty<InventorySlotSaveState>())
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.slotPath) || entry.carriedItem == null)
                    continue;

                if (!slotMap.TryGetValue(entry.slotPath, out var slot))
                    continue;

                var item = ResolvePersistentObject<Item>(entry.carriedItem.persistentId);
                if (item == null)
                    continue;

                slot.Restore(item, entry.stackTotal, new POISearch(entry.slotType));
            }
        }

        void RestoreRoute(IAgentService agent, AgentRouteSaveState routeState)
        {
            if (routeState?.nodes == null || routeState.nodes.Length == 0)
            {
                agent.GetAgentState()?.ClearRouteAction();
                return;
            }

            var route = new RouteAction(routeState.nodes.ToArray());
            route.SetPositionIndex(routeState.currentNodeIndex);
            agent.GetAgentState()?.SetRouteAction(route);

            var currentNode = route.GetCurrentNode();
            if (currentNode.HasValue)
                agent.GetActionProcessor()?.SetActionLocation(new ActionLocation(currentNode.Value));
        }

        void RestoreAction(IAgentService agent, AgentActionSaveState actionState)
        {
            if (actionState == null)
                return;

            var action = ResolveAction(agent, actionState);
            if (action == null)
                return;

            var location = ResolveActionLocation(actionState.location, action);

            var command = new ActionCommand(
                action,
                actionState.custom,
                actionState.updateEachLoop,
                actionState.customState.HasValue ? (AI_STATE)actionState.customState.Value : (AI_STATE?)null,
                location);

            var mutationSnapshot = actionState.endpoint == null
                ? null
                : new MutationRuntimeSnapshot
                {
                    processing = actionState.endpoint.processing,
                    appliedLookAt = actionState.endpoint.appliedLookAt,
                    appliedEndpointAnimation = actionState.endpoint.appliedEndpointAnimation,
                    hasLookTarget = actionState.endpoint.hasLookTarget,
                    lookTarget = actionState.endpoint.lookTarget,
                    elapsedTime = actionState.endpoint.elapsedTime,
                    isTimerDriven = actionState.endpoint.isTimerDriven,
                    isDynamicAnimationDriven = actionState.endpoint.isDynamicAnimationDriven,
                };

            agent.GetActionProcessor()?.RestoreAction(
                command,
                actionState.appliedMainActionLoop && !MountLostOnLoad(agent, action, location),
                mutationSnapshot,
                agent.GetApplicatorService());
        }

        static bool MountLostOnLoad(IAgentService agent, CivilAction action, IActionLocation location)
        {
            return agent.GetApplicatorService()?.GetMoveApplicator()?.HasMount() == false
                && new MountReconciler().IsPerformedMounted(action, location?.GetItem());
        }

        void RestoreAnimation(IAgentService agent, AgentAnimationSaveState animationState)
        {
            if (animationState == null)
                return;

            agent.GetApplicatorService()?.GetAnimationService()?.RestoreSnapshot(new AnimationPlaybackSnapshot
            {
                moving = animationState.moving,
                rotating = animationState.rotating,
                layers = ToPlaybackLayers(animationState.layers),
            });
        }

        static AnimationLayerPlaybackState[] ToPlaybackLayers(AnimationLayerSaveState[] layers)
        {
            if (layers == null)
                return Array.Empty<AnimationLayerPlaybackState>();

            var result = new AnimationLayerPlaybackState[layers.Length];

            for (var i = 0; i < layers.Length; i++)
            {
                if (layers[i] == null)
                    continue;

                result[i] = new AnimationLayerPlaybackState
                {
                    layerName = layers[i].layerName,
                    clipName = layers[i].clipName,
                    normalizedTime = layers[i].normalizedTime,
                    weight = layers[i].weight,
                    held = layers[i].held,
                };
            }

            return result;
        }

        SavedActionTargetState BuildTargetSaveState(IActionProcessState processState)
        {
            if (processState == null)
                return null;

            if (processState.HasGoalItem())
            {
                var item = processState.GetGoalItem();
                if (TryGetPersistentId(item, out var itemId))
                {
                    return new SavedActionTargetState
                    {
                        kind = SavedActionTargetKind.Item,
                        itemPersistentId = itemId,
                        worldPosition = item.transform.position,
                    };
                }
            }

            var goal = processState.GetGoalLocation();
            if (!goal.HasValue)
                return null;

            return new SavedActionTargetState
            {
                kind = SavedActionTargetKind.WorldPosition,
                worldPosition = goal.Value,
            };
        }

        IActionLocation ResolveActionLocation(SavedActionTargetState targetState, CivilAction action)
        {
            if (targetState == null)
                return null;

            if (targetState.kind == SavedActionTargetKind.Item && !string.IsNullOrWhiteSpace(targetState.itemPersistentId))
            {
                // Re-resolved from the restored action rather than from the saved position, so
                // a use spot edited since the save is picked up.
                var item = ResolvePersistentObject<Item>(targetState.itemPersistentId);
                if (item != null)
                    return new ActionLocation(item, action);
            }

            return new ActionLocation(targetState.worldPosition);
        }

        CivilAction ResolveAction(IAgentService agent, AgentActionSaveState actionState)
        {
            foreach (var behaviourTreeData in GetAvailableBehaviourTrees(agent.GetControllerService()))
            {
                var node = behaviourTreeData.GetNode(behaviourTreeData.GetNodes().Length - 1) as CivilAction;
                if (node != null && MatchesAction(node, actionState))
                    return node;
            }

            return agent.GetActionProcessor()?.GetAction() is CivilAction activeAction && MatchesAction(activeAction, actionState)
                ? activeAction
                : FindActionInConfiguredResources(actionState) ?? BuildFallbackAction(actionState);
        }

        static IEnumerable<IBehaviourTreeData> GetAvailableBehaviourTrees(IBehaviourService controllerService)
        {
            if (controllerService == null)
                yield break;

            var activeController = TryGetActiveController(controllerService);
            if (activeController?.GetState() != null)
                yield return activeController.GetState();

            var workController = controllerService.GetController(BardTreeLtd.CivilAiSystem.Behaviour.Utils.BehaviourType.Work);
            if (workController != null && workController != activeController && workController.GetState() != null)
                yield return workController.GetState();

            var needController = controllerService.GetController(BardTreeLtd.CivilAiSystem.Behaviour.Utils.BehaviourType.Need);
            if (needController != null && needController != activeController && needController.GetState() != null)
                yield return needController.GetState();

            var reactiveController = controllerService.GetController(BardTreeLtd.CivilAiSystem.Behaviour.Utils.BehaviourType.Reactive);
            if (reactiveController != null && reactiveController != activeController && reactiveController.GetState() != null)
                yield return reactiveController.GetState();
        }

        static bool MatchesAction(CivilAction action, AgentActionSaveState state)
        {
            return action != null
                && state != null
                && string.Equals(action.id, state.actionId, StringComparison.Ordinal)
                && action.ActionType == state.actionType;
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

        static CivilAction BuildFallbackAction(AgentActionSaveState state)
        {
            if (state == null)
                return null;

            var action = new CivilAction(
                state.actionId,
                state.actionType,
                (BardTreeLtd.CivilAiSystem.Civil.Ownership.OWNERSHIP)state.ownershipMode,
                null,
                (LOOKING_TYPES)state.lookAt,
                state.setItemInUse,
                state.setItemReserved,
                state.noResetItemOnEnd,
                new EndpointBehaviour(),
                BuildItemSearch(state.itemSearch))
            {
                consumeActiveItem = state.consumeActiveItem,
                UpdateEachLoop = state.updateEachLoop,
                mountRequirement = (BardTreeLtd.CivilAiSystem.Common.Mount.MOUNT_REQUIREMENT)state.mountRequirement,
                slotTypeRequired = new BardTreeLtd.Shared.Utils.Base.Unity.NullableValueInt(state.slotTypeRequired),
            };

            action.endpointBehaviour = BuildEndpointBehaviour(state);
            return action;
        }

        static EndpointBehaviour BuildEndpointBehaviour(AgentActionSaveState state)
        {
            if (state?.endpointLengthEnforcementMode == null)
                return new EndpointBehaviour();

            var endpoint = new EndpointBehaviour(
                (LENGTH_ENFORCEMENT_MODE)state.endpointLengthEnforcementMode.Value,
                state.endpointLengthAim?.ToArray(),
                null,
                state.endpointWaitTime);

            endpoint.poiAction = state.endpointPoiAction;
            endpoint.actionId = state.endpointActionId;
            return endpoint;
        }

        static CivilAction FindActionInConfiguredResources(AgentActionSaveState state)
        {
            if (state == null)
                return null;

            var settings = ModuleSettingsLoader.GetModuleSettings(ModuleIdentifier.CivilAI) as CivilAIModuleSettings;
            if (settings == null)
                return null;

            foreach (var list in LoadConfiguredActionLists(settings))
            {
                if (list == null)
                    continue;

                var match = list.nodes.Values.FirstOrDefault(candidate => MatchesAction(candidate, state));
                if (match != null)
                    return match;
            }

            return null;
        }

        static IEnumerable<ActionList> LoadConfiguredActionLists(CivilAIModuleSettings settings)
        {
            if (settings == null)
                yield break;

            var seenPaths = new HashSet<string>(StringComparer.Ordinal);
            foreach (var path in GetConfiguredActionListPaths(settings))
            {
                if (string.IsNullOrWhiteSpace(path) || !seenPaths.Add(path))
                    continue;

                var list = Resources.Load<ActionList>(path);
                if (list != null)
                    yield return list;
            }
        }

        static IEnumerable<string> GetConfiguredActionListPaths(CivilAIModuleSettings settings)
        {
            if (!string.IsNullOrWhiteSpace(settings.workBehaviourRepository))
                yield return $"{SettingsLoader.GetBehaviourTreeLocation()}/Work/{settings.workBehaviourRepository}/ActionList";

            if (!string.IsNullOrWhiteSpace(settings.needBehaviourRepository))
                yield return $"{SettingsLoader.GetBehaviourTreeLocation()}/Need/{settings.needBehaviourRepository}/ActionList";

            if (!string.IsNullOrWhiteSpace(settings.reactiveBehaviourRepository))
                yield return $"{SettingsLoader.GetBehaviourTreeLocation()}/Reactive/{settings.reactiveBehaviourRepository}/ActionList";
        }

        static ItemSearchSaveState CaptureItemSearch(ItemSearch search)
        {
            if (search == null)
                return null;

            return new ItemSearchSaveState
            {
                nameKey = search.NameKey?.NullableValue,
                typeKey = search.TypeKey?.NullableValue,
                sizeKey = search.SizeKey?.NullableValue,
                inUse = search.InUse?.NullableValue,
                reserved = search.Reserved?.NullableValue,
            };
        }

        static ItemSearch BuildItemSearch(ItemSearchSaveState state)
        {
            if (state == null)
                return new ItemSearch();

            return new ItemSearch(state.nameKey, state.typeKey, state.sizeKey, state.inUse, state.reserved);
        }

        Slot[] GetSlots(IAgentService agent)
        {
            return agent is Component component
                ? component.GetComponentsInChildren<Slot>(true)
                : Array.Empty<Slot>();
        }

        IAgentService GetAgentService()
        {
            if (agentService != null)
                return agentService;

            agentService = GetComponents<MonoBehaviour>().OfType<IAgentService>().FirstOrDefault();
            return agentService;
        }

        bool TryGetPersistentId(out PersistentId id)
        {
            id = persistentId != null ? persistentId : persistentId = GetComponent<PersistentId>();
            return id != null && id.HasValue;
        }

        static bool TryGetPersistentId(Component component, out string id)
        {
            id = null;
            if (component == null)
                return false;

            var persistentId = component.GetComponent<PersistentId>();
            if (persistentId == null || !persistentId.HasValue)
                return false;

            id = persistentId.Id;
            return true;
        }

        static string GetRelativePath(Transform root, Transform target)
        {
            if (root == null || target == null)
                return string.Empty;

            if (root == target)
                return string.Empty;

            var segments = new Stack<string>();
            var current = target;
            while (current != null && current != root)
            {
                segments.Push($"{current.GetSiblingIndex()}:{current.name}");
                current = current.parent;
            }

            return string.Join("/", segments.ToArray());
        }

        static T ResolvePersistentObject<T>(string persistentId) where T : class
        {
            return PersistentObjectRegistry.Shared.Resolve<T>(persistentId);
        }

        static CivilAgentRuntimeSaveState CloneState(CivilAgentRuntimeSaveState state)
        {
            if (state == null)
                return null;

            return new CivilAgentRuntimeSaveState
            {
                inventory = state.inventory?.Select(CloneInventorySlotState).ToArray(),
                action = CloneActionState(state.action),
                route = CloneRouteState(state.route),
                animation = CloneAnimationState(state.animation),
            };
        }

        static InventorySlotSaveState CloneInventorySlotState(InventorySlotSaveState state)
        {
            if (state == null)
                return null;

            return new InventorySlotSaveState
            {
                slotPath = state.slotPath,
                slotType = state.slotType,
                stackTotal = state.stackTotal,
                carriedItem = state.carriedItem == null
                    ? null
                    : new CarriedItemReferenceSaveState
                    {
                        persistentId = state.carriedItem.persistentId,
                        name = state.carriedItem.name,
                    },
            };
        }

        static AgentActionSaveState CloneActionState(AgentActionSaveState state)
        {
            if (state == null)
                return null;

            return new AgentActionSaveState
            {
                actionId = state.actionId,
                actionType = state.actionType,
                custom = state.custom,
                updateEachLoop = state.updateEachLoop,
                customState = state.customState,
                appliedMainActionLoop = state.appliedMainActionLoop,
                lookAt = state.lookAt,
                ownershipMode = state.ownershipMode,
                mountRequirement = state.mountRequirement,
                setItemInUse = state.setItemInUse,
                setItemReserved = state.setItemReserved,
                noResetItemOnEnd = state.noResetItemOnEnd,
                consumeActiveItem = state.consumeActiveItem,
                slotTypeRequired = state.slotTypeRequired,
                itemSearch = state.itemSearch == null
                    ? null
                    : new ItemSearchSaveState
                    {
                        nameKey = state.itemSearch.nameKey,
                        typeKey = state.itemSearch.typeKey,
                        sizeKey = state.itemSearch.sizeKey,
                        inUse = state.itemSearch.inUse,
                        reserved = state.itemSearch.reserved,
                    },
                endpointPoiAction = state.endpointPoiAction,
                endpointActionId = state.endpointActionId,
                endpointLengthEnforcementMode = state.endpointLengthEnforcementMode,
                endpointLengthAim = state.endpointLengthAim?.ToArray(),
                endpointWaitTime = state.endpointWaitTime,
                location = state.location == null
                    ? null
                    : new SavedActionTargetState
                    {
                        kind = state.location.kind,
                        worldPosition = state.location.worldPosition,
                        itemPersistentId = state.location.itemPersistentId,
                    },
                endpoint = state.endpoint == null
                    ? null
                    : new AgentEndpointSaveState
                    {
                        processing = state.endpoint.processing,
                        appliedLookAt = state.endpoint.appliedLookAt,
                        appliedEndpointAnimation = state.endpoint.appliedEndpointAnimation,
                        hasLookTarget = state.endpoint.hasLookTarget,
                        lookTarget = state.endpoint.lookTarget,
                        elapsedTime = state.endpoint.elapsedTime,
                        isTimerDriven = state.endpoint.isTimerDriven,
                        isDynamicAnimationDriven = state.endpoint.isDynamicAnimationDriven,
                    },
            };
        }

        static AgentRouteSaveState CloneRouteState(AgentRouteSaveState state)
        {
            if (state == null)
                return null;

            return new AgentRouteSaveState
            {
                nodes = state.nodes?.ToArray(),
                currentNodeIndex = state.currentNodeIndex,
            };
        }

        static AgentAnimationSaveState CloneAnimationState(AgentAnimationSaveState state)
        {
            if (state == null)
                return null;

            return new AgentAnimationSaveState
            {
                moving = state.moving,
                rotating = state.rotating,
                layers = CloneAnimationLayers(state.layers),
            };
        }

        static AnimationLayerSaveState[] CloneAnimationLayers(AnimationLayerSaveState[] layers)
        {
            if (layers == null)
                return null;

            var clone = new AnimationLayerSaveState[layers.Length];

            for (var i = 0; i < layers.Length; i++)
            {
                if (layers[i] == null)
                    continue;

                clone[i] = new AnimationLayerSaveState
                {
                    layerName = layers[i].layerName,
                    clipName = layers[i].clipName,
                    normalizedTime = layers[i].normalizedTime,
                    weight = layers[i].weight,
                    held = layers[i].held,
                };
            }

            return clone;
        }

        void MarkDirty()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                EditorUtility.SetDirty(this);
#endif
        }

        [Serializable]
        public sealed class CivilAgentRuntimeSaveState
        {
            public InventorySlotSaveState[] inventory;
            public AgentActionSaveState action;
            public AgentRouteSaveState route;
            public AgentAnimationSaveState animation;
        }

        [Serializable]
        public sealed class InventorySlotSaveState
        {
            public string slotPath;
            public int slotType;
            public int stackTotal;
            public CarriedItemReferenceSaveState carriedItem;
        }

        [Serializable]
        public sealed class CarriedItemReferenceSaveState
        {
            public string persistentId;
            public string name;
        }

        [Serializable]
        public sealed class AgentActionSaveState
        {
            public string actionId;
            public int actionType;
            public bool custom;
            public bool updateEachLoop;
            public int? customState;
            public bool appliedMainActionLoop;
            public int lookAt;
            public int ownershipMode;
            public int mountRequirement;
            public bool setItemInUse;
            public bool setItemReserved;
            public bool noResetItemOnEnd;
            public bool consumeActiveItem;
            public int? slotTypeRequired;
            public ItemSearchSaveState itemSearch;
            public bool endpointPoiAction;
            public int endpointActionId;
            public int? endpointLengthEnforcementMode;
            public float[] endpointLengthAim;
            public float endpointWaitTime;
            public SavedActionTargetState location;
            public AgentEndpointSaveState endpoint;
        }

        [Serializable]
        public sealed class ItemSearchSaveState
        {
            public int? nameKey;
            public int? typeKey;
            public int? sizeKey;
            public bool? inUse;
            public bool? reserved;
        }

        [Serializable]
        public sealed class SavedActionTargetState
        {
            public SavedActionTargetKind kind;
            public Vector3 worldPosition;
            public string itemPersistentId;
        }

        public enum SavedActionTargetKind
        {
            WorldPosition = 0,
            Item = 1,
        }

        [Serializable]
        public sealed class AgentEndpointSaveState
        {
            public bool processing;
            public bool appliedLookAt;
            public bool appliedEndpointAnimation;
            public bool hasLookTarget;
            public Vector3 lookTarget;
            public float elapsedTime;
            public bool isTimerDriven;
            public bool isDynamicAnimationDriven;
        }

        [Serializable]
        public sealed class AgentRouteSaveState
        {
            public Vector3[] nodes;
            public int currentNodeIndex;
        }

        [Serializable]
        public sealed class AgentAnimationSaveState
        {
            public bool moving;
            public float rotating;
            public AnimationLayerSaveState[] layers;

            // Kept so an older save still deserialises; never written.
            public int dynamic;
            public int layerIndex;
            public bool hasAnimatorState;
            public int animatorStateHash;
            public float normalizedTime;
        }

        [Serializable]
        public sealed class AnimationLayerSaveState
        {
            public string layerName;
            public string clipName;
            public float normalizedTime;
            public float weight;
            public bool held;
        }
    }
}
