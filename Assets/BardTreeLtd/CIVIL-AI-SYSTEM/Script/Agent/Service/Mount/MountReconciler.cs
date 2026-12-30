using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Civil.Ownership;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.Shared.Utils.Base.Unity;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public class MountReconciler : IMountReconciler
    {
        const string Mounts = "Mount";
        static readonly string[] StaysMounted = { "Idle", "Dismount", "Await for Mount to be Filled" };
        static readonly string[] Locates = { "Locate", "Locate Random", "Locate in Zone 1", "Locate in Zone 2" };

        readonly IActionTypeCollection actionTypes;

        public MountReconciler()
        {
        }

        public MountReconciler(IActionTypeCollection actionTypes)
        {
            this.actionTypes = actionTypes;
        }

        public static IEnumerable<string> FindMissingActionTypes(IActionTypeCollection actionTypes)
        {
            return StaysMounted.Concat(Locates).Append(Mounts)
                .Where(name => actionTypes == null || !actionTypes.TryGetActionTypeId(name, out _));
        }

        public bool? Reconcile(Action action, IAgentService agent)
        {
            if (!RequiresDismount(action, agent))
                return true;

            if (Dismount(agent) == null)
                return null;

            return true;
        }

        public bool RequiresDismount(Action action, IAgentService agent)
        {
            if (action == null || !agent.GetApplicatorService().GetMoveApplicator().HasMount())
                return false;

            switch (action.mountRequirement)
            {
                case MOUNT_REQUIREMENT.KEEP:
                    return false;
                case MOUNT_REQUIREMENT.UNMOUNTED:
                    return true;
            }

            if (IsAnyOf(action.ActionType, StaysMounted) || CanStayMountedFor(action, agent))
                return false;

            if (Is(action.ActionType, Mounts))
                return true;

            var seat = MountedSeat(agent);

            return seat == null || !seat.IsControlSeat();
        }

        public bool RequiresMount(Action action, Item item)
        {
            if (action == null || item == null || action.mountRequirement == MOUNT_REQUIREMENT.UNMOUNTED)
                return false;

            var endpoint = action.endpointBehaviour;

            if (endpoint == null || !endpoint.poiAction || item.GetComponent<IMountService>() == null)
                return false;

            var poi = item.GetActionPOICollectionService()?.GetAllPOIs(new POISearch(endpoint.actionId)).FirstOrDefault();

            return poi != null && !poi.IsPerformedStanding();
        }

        public bool IsPerformedMounted(Action action, Item goalItem)
        {
            return action != null && (Is(action.ActionType, Mounts) || RequiresMount(action, goalItem));
        }

        public bool CanStayMountedFor(Action action, IAgentService agent)
        {
            var item = GetMountedItem(agent);

            if (action == null || item == null)
                return false;

            var locatesASeat = IsAnyOf(action.ActionType, Locates) && RequiresMount(action, item);

            if (!locatesASeat && !Is(action.ActionType, Mounts))
                return false;

            return IsCompatible(action, agent, item);
        }

        public bool? Dismount(IAgentService agent, bool playTransition = true)
        {
            var moveApplicator = agent.GetApplicatorService().GetMoveApplicator();

            if (!moveApplicator.HasMount())
                return true;

            var interaction = moveApplicator.GetMountInteractionService();
            var seat = interaction.GetSeatService();

            if (!UnityObjectLifetime.IsLive(seat))
            {
                moveApplicator.DeregisterMountInteractionService();
                agent.transform.SetParent(interaction.GetPreviousParentOfAgent());
                moveApplicator.EnableNavAgent();
                ReleaseSeatedPose(agent);
                return true;
            }

            if (playTransition && seat.PlayDismountTransition(agent) == null)
                return null;

            var stopped = seat.Stop(agent);

            ReleaseSeatedPose(agent);
            return stopped;
        }

        // A mount holds its last pose, and nothing else lets go of it when the seat plays no dismount clip.
        static void ReleaseSeatedPose(IAgentService agent)
        {
            agent.GetApplicatorService().GetAnimationService()?.GetDynamicService()?.Cancel();
        }

        public void ReleaseSeatReservation(IAgentService agent, Item mountItem)
        {
            if (mountItem == null)
                return;

            mountItem.GetComponent<IMountService>()?.GetSeatFor(agent)?.ReleaseReservation(agent);
        }

        public Item GetMountedItem(IAgentService agent)
        {
            var seat = MountedSeat(agent);

            if (seat == null)
                return null;

            var mount = seat.transform.GetComponentInParent<IMountService>();

            return mount?.gameObject.GetComponent<Item>();
        }

        public bool IsMountedOn(IAgentService agent, Item item)
        {
            return item != null && ReferenceEquals(GetMountedItem(agent), item);
        }

        bool IsAnyOf(int actionType, string[] names)
        {
            return names.Any(name => Is(actionType, name));
        }

        bool Is(int actionType, string name)
        {
            var types = actionTypes ?? ModuleInitializer.GetService<IActionTypeCollection>();

            return types != null && types.TryGetActionTypeId(name, out var id) && id == actionType;
        }

        static ISeatService MountedSeat(IAgentService agent)
        {
            var seat = agent.GetApplicatorService().GetMoveApplicator().GetMountInteractionService()?.GetSeatService();

            return UnityObjectLifetime.IsLive(seat) ? seat : null;
        }

        static bool IsCompatible(Action action, IAgentService agent, Item item)
        {
            var search = WithoutAvailabilityFlags(action.itemSearch);

            if (!search.MetsSearch(item))
                return false;

            switch (action.ownershipMode)
            {
                case OWNERSHIP.ALL:
                case OWNERSHIP.LOCAL:
                    return true;
                default:
                    return agent.GetOwnershipService().AccessItem(action.ownershipMode, search)?.Contains(item) == true;
            }
        }

        static ItemSearch WithoutAvailabilityFlags(ItemSearch search)
        {
            if (search == null)
                return new ItemSearch();

            return new ItemSearch(search.NameKey.NullableValue, search.TypeKey.NullableValue, search.SizeKey.NullableValue);
        }
    }
}
