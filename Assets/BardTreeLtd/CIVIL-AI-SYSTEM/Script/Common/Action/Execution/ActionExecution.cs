using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Civil.Ownership;
using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace BardTreeLtd.CivilAiSystem.Common.Actions
{
    public class ActionExecution : IActionExecution
    {
        readonly IMountReconciler mountReconciler;

        public ActionExecution() : this(new MountReconciler())
        {
        }

        public ActionExecution(IMountReconciler mountReconciler)
        {
            this.mountReconciler = mountReconciler;
        }

        public bool? Perform(int id, ILocateSevice locateSevice, IGoalValidation goalValidation, IAgentService agent)
        {
            bool? result = null;

            switch (id)
            {
                case 0:
                    result = Idle(agent);
                    break;
                case 1:
                    result = PickUp(locateSevice, goalValidation, agent);
                    break;
                case 2:
                    result = DropOff(agent);
                    break;
                case 3:
                    result = Mount(locateSevice, goalValidation, agent);
                    break;
                case 4:
                    result = Dismount(locateSevice, agent);
                    break;
                case 5:
                    result = Locate(locateSevice, goalValidation, agent);
                    break;
                case 6:
                    result = LocateRandom(locateSevice, goalValidation, agent);
                    break;
                case 7:
                    result = GetWorkplaceRoute(locateSevice, agent, false);
                    break;
                case 8:
                    result = GetWorkplaceRoute(locateSevice, agent, true);
                    break;
                case 9:
                    result = LocateItemInZone(locateSevice, goalValidation, agent, 0, 25f);
                    break;
                case 10:
                    result = LocateItemInZone(locateSevice, goalValidation, agent, 1, 25f);
                    break;
                case 11:
                    result = RandomPointWithinZone(locateSevice, agent, 0, 10f);
                    break;
                case 12:
                    result = RandomPointWithinZone(locateSevice, agent, 1, 10f);
                    break;
                case 13:
                    result = AwaitForMountFilled(agent);
                    break;
                case 14:
                    result = LocateEntrance(agent);
                    break;
                case 15:
                    result = GoToInterruptTarget(agent);
                    break;
                default:
                    Debug.LogWarning($"ActionExecution: no execution is mapped for action type {id}; failing the action.", agent.gameObject);
                    result = false;
                    break;
            }

            return result;
        }

        bool? Idle(IAgentService agent)
        {
            agent.GetApplicatorService().GetMoveApplicator().Stop();
            return true;
        }

        #region Mounts

        /// <summary>
        /// Walks the agent to its seat's own mount location, plays the seat's mount animation
        /// there, and only then puts it in the seat.
        /// </summary>
        /// <remarks>
        /// The destination is the seat's approach point rather than the item's Action POI: one
        /// POI is shared by every seat on a bench or cart, so routing through it sent the whole
        /// crew to one spot and left them measuring their distance against a seat somewhere
        /// else. The seat is reserved as soon as it is picked, so two agents walking to the
        /// same mount do not arrive expecting the same seat.
        /// </remarks>
        bool? Mount(ILocateSevice locateSevice, IGoalValidation goalValidation, IAgentService agent)
        {
            var currentAction = agent.GetAgentState().GetActionProcess().GetAction();

            if (agent.GetOwnershipService().HasItem(OWNERSHIP.SELF, currentAction.GetItemSearch()))
            {
                return true;
            }

            Item item = ResolveMountItem(
                locateSevice, agent, currentAction.GetItemSearch(), currentAction.ownershipMode);

            if (item == null)
                return false;

            return MountOn(agent, item);
        }

        bool? MountOn(IAgentService agent, Item item)
        {
            IMountService mountService = item.GetComponent<IMountService>();

            if (mountService == null)
            {
                Debug.LogWarning($"Mount action matched {item.name}, which carries no MountService", item);
                return false;
            }

            ISeatService seatService = mountService.ReserveSeatFor(agent);

            if (seatService == null)
                return false;

            // ReserveSeatFor hands back a seat this agent already occupies, so this is the
            // "mounted on an earlier tick" case rather than someone else's seat.
            if (seatService.InUse())
            {
                if (!agent.GetAgentState().GetActionProcess().HasGoalItem())
                    agent.GetActionProcessor().SetActionLocation(new ActionLocation(item, seatService.GetApproachPosition()));

                return true;
            }

            var moveApplicator = agent.GetApplicatorService().GetMoveApplicator();

            if (moveApplicator.HasMount() && mountReconciler.Dismount(agent) == null)
                return null;

            var approach = seatService.GetApproachPosition();

            agent.GetActionProcessor().SetActionLocation(new ActionLocation(item, approach));

            // The transition carries the agent away from the approach point it was measured against.
            if (!seatService.IsTransitioning(agent) && !HasReachedSeat(agent, seatService, approach))
                return null;

            // Only while it is still moving. Stop writes an animation state carrying an
            // explicit Dynamic of 0, so calling it on every tick of the mount reset the
            // animator's Dynamic parameter under the transition clip and nothing was seen.
            if (moveApplicator.IsMoving())
                moveApplicator.Stop();

            if (seatService.PlayMountTransition(agent) == null)
                return null;

            return seatService.Use(agent);
        }

        /// <summary>
        /// The goal item when it still matches the action's search, otherwise the nearest
        /// candidate, which is recorded as the goal for the ticks that follow.
        /// </summary>
        Item ResolveMountItem(
            ILocateSevice locateSevice,
            IAgentService agent,
            ItemSearch search,
            OWNERSHIP ownershipMode)
        {
            var mountedItem = mountReconciler.GetMountedItem(agent);

            if (mountedItem != null)
                return mountedItem;

            var goalItem = agent.GetAgentState().GetActionProcess().GetGoalItem();

            if (goalItem != null && (search == null || search.MetsSearch(goalItem)))
                return goalItem;

            float closest_distance = 0;
            Item item = null;

            List<Item> items = locateSevice.GetItems(agent, true, ownershipMode, search);

            foreach (Item candidate in items)
            {
                if (HasNoSeatFor(agent, candidate))
                    continue;

                float current_distance = Vector3.Distance(agent.transform.position, candidate.transform.position);

                if (closest_distance == 0 || current_distance < closest_distance)
                {
                    closest_distance = current_distance;
                    item = candidate;
                }
            }

            return item;
        }

        /// <summary>
        /// Whether the agent is close enough to its seat to start mounting.
        /// </summary>
        /// <remarks>
        /// The seat's authored tolerance where it declares one, otherwise the ordinary arrival
        /// check. A seat left at the default zero would never be reachable on its own terms --
        /// the test is a strict "nearer than" -- and that reads as an agent standing beside its
        /// chair forever rather than as an unset field.
        /// </remarks>
        static bool HasReachedSeat(IAgentService agent, ISeatService seatService, Vector3 approach)
        {
            if (seatService.GetDistanceTolerance() > 0f)
                return seatService.WithinDistanceTolerance(agent);

            return HasArrivedAtDestination(agent, approach);
        }

        Item SeatedGoal(IAgentService agent, Civil.Objects.V3.Shared.Action action)
        {
            if (mountReconciler.CanStayMountedFor(action, agent))
                return mountReconciler.GetMountedItem(agent);

            var goalItem = agent.GetAgentState().GetActionProcess().GetGoalItem();

            return mountReconciler.RequiresMount(action, goalItem) ? goalItem : null;
        }

        bool IsSeatedButFull(IAgentService agent, Civil.Objects.V3.Shared.Action action, Item candidate)
        {
            return mountReconciler.RequiresMount(action, candidate) && HasNoSeatFor(agent, candidate);
        }

        static bool HasNoSeatFor(IAgentService agent, Item candidate)
        {
            var mount = candidate.GetComponent<IMountService>();

            return mount != null && !mount.GetSeats().Any(seat => seat != null && seat.IsAvailableTo(agent));
        }

        /// <summary>
        /// Plays the seat's dismount animation before handing the agent back to the navmesh.
        /// </summary>
        bool? Dismount(ILocateSevice locateSevice, IAgentService agent)
        {
            return mountReconciler.Dismount(agent);
        }

        #endregion

        #region Locating

        bool? Locate(ILocateSevice locateSevice, IGoalValidation goalValidation, IAgentService agent)
        {
            float closest_distance = 0;
            Item item = null;
            var currentAction = agent.GetAgentState().GetActionProcess().GetAction();

            if (EquipItemIfCarried(agent, currentAction.GetItemSearch(), new POISearch(currentAction.slotTypeRequired.NullableValue)))
                return true;

            var seatedGoal = SeatedGoal(agent, currentAction);

            if (seatedGoal != null)
                return MountOn(agent, seatedGoal);

            var waypoint = goalValidation.HasValidGoal(
                agent.GetAgentState().GetActionProcess().GetGoalItem(),
                currentAction.GetItemSearch(),
                UseSpot.ActionId(currentAction)
            );

            if (!waypoint.HasValue)
            {
                List<Item> items = locateSevice.GetItems(agent, true, currentAction.ownershipMode, currentAction.GetItemSearch());

                foreach (Item candidate in items)
                {
                    if (IsSeatedButFull(agent, currentAction, candidate))
                        continue;

                    float current_distance = Vector3.Distance(agent.transform.position, candidate.transform.position);

                    if (closest_distance == 0 || current_distance < closest_distance)
                    {
                        closest_distance = current_distance;
                        item = candidate;
                    }
                }
            }

            if (item == null && !waypoint.HasValue)
                return false;

            if (mountReconciler.RequiresMount(currentAction, item))
                return MountOn(agent, item);

            if (item != null)
                agent.GetActionProcessor().SetActionLocation(new ActionLocation(item, currentAction));

            if (waypoint.HasValue)
            {
                if (HasArrivedAtDestination(agent, waypoint.Value))
                {
                    return true;
                }
            }

            return null;
        }

        bool? LocateRandom(ILocateSevice locateSevice, IGoalValidation goalValidation, IAgentService agent)
        {
            Vector3? waypoint = null;
            Item item = null;
            var currentAction = agent.GetAgentState().GetActionProcess().GetAction();

            if (EquipItemIfCarried(agent, currentAction.GetItemSearch(), new POISearch(currentAction.slotTypeRequired.NullableValue)))
                return true;

            var seatedGoal = SeatedGoal(agent, currentAction);

            if (seatedGoal != null)
                return MountOn(agent, seatedGoal);

            waypoint = goalValidation.HasValidGoal(
                agent.GetAgentState().GetActionProcess().GetGoalItem(),
                currentAction.GetItemSearch(),
                UseSpot.ActionId(currentAction)
            );

            if (!waypoint.HasValue)
            {
                List<Item> items = locateSevice.GetItems(agent, true, currentAction.ownershipMode, currentAction.GetItemSearch())
                    .Where(candidate => !IsSeatedButFull(agent, currentAction, candidate))
                    .ToList();

                if (items.Count > 0)
                {
                    item = items[Random.Range(0, items.Count)];
                    waypoint = UseSpot.Resolve(item, UseSpot.ActionId(currentAction)).position;
                }
            }

            if (item == null && !waypoint.HasValue)
                return false;

            if (mountReconciler.RequiresMount(currentAction, item))
                return MountOn(agent, item);

            if (item != null)
                agent.GetActionProcessor().SetActionLocation(new ActionLocation(item, currentAction));

            if (waypoint.HasValue)
            {
                if (HasArrivedAtDestination(agent, waypoint.Value))
                {
                    return true;
                }
            }

            return null;
        }

        #endregion

        #region Moving Items

        bool? PickUp(ILocateSevice locateSevice, IGoalValidation goalValidation, IAgentService agent)
        {
            float closest_distance = 0;
            Item item = null;
            Vector3? waypoint = null;
            var currentAction = agent.GetAgentState().GetActionProcess().GetAction();


            if (EquipItemIfCarried(agent, currentAction.GetItemSearch(), new POISearch(currentAction.slotTypeRequired.NullableValue)))
                return true;


            if (agent.GetOwnershipService().HasItem(OWNERSHIP.SELF, currentAction.GetItemSearch()))
            {
                return true;
            }
            waypoint = goalValidation.HasValidGoal(
                agent.GetAgentState().GetActionProcess().GetGoalItem(),
                currentAction.GetItemSearch(),
                UseSpot.ActionId(currentAction)
            );

            if (!waypoint.HasValue)
            {
                List<Item> items = locateSevice.GetLocaLItems(agent.transform.position, 5f, true, currentAction.GetItemSearch());

                foreach (Item candidate in items)
                {
                    // Add in check for item
                    if (currentAction.itemSearch.NameKey.HasValue)
                    {
                        if (currentAction.itemSearch.NameKey.Value != candidate.GetNameKey())
                        {
                            continue;
                        }
                    }

                    float current_distance = Vector3.Distance(agent.transform.position, candidate.transform.position);

                    if (closest_distance == 0 || current_distance < closest_distance)
                    {
                        closest_distance = current_distance;
                        waypoint = candidate.transform.position;
                        item = candidate;
                    }
                }
            }

            if (item != null)
            {
                agent.GetActionProcessor().SetActionLocation(new ActionLocation(item, currentAction));

                // Measured against the use spot, which is what the agent was sent to -- an
                // item whose spot stands off from its centre would otherwise never be reached.
                var reach = UseSpot.Resolve(item, UseSpot.ActionId(currentAction)).position;

                if (Vector3.Distance(agent.transform.position, reach) < 5f)
                {
                    return agent.GetOwnershipService().PickUp(item.gameObject, new POISystem.POISearch(currentAction.slotTypeRequired.NullableValue));
                }
                return null;
            }

            return false;
        }

        bool? DropOff(IAgentService agent)
        {
            var currentAction = agent.GetAgentState().GetActionProcess().GetAction();
            if (agent.GetOwnershipService().HasItem(OWNERSHIP.SELF, currentAction.GetItemSearch()))
            {
                EquipItemIfCarried(agent, currentAction.GetItemSearch(), new POISearch(currentAction.slotTypeRequired.NullableValue));
                return agent.GetOwnershipService().Drop(currentAction.itemSearch.NameKey.Value);
            }

            return false;
        }

        #endregion

        #region Workplace

        bool? GetWorkplaceRoute(ILocateSevice locateSevice, IAgentService agent, bool reverse)
        {
            IRouteAction route = agent.GetAgentState().GetRouteAction();

            if (route == null)
            {
                route = RouteActionFactory.Clone<RouteAction>(
                    (RouteAction)agent
                        .GetOwnershipService()
                        .GetBuilding(Civil.Building.BUILDING_TYPE.WORKPLACE)
                        .GetRoute(PositiveNumberAndZero.From(0))?
                        .First(),
                    reverse
                );

                Vector3 goal = route.GetCurrentNode().Value;

                agent.GetActionProcessor().SetActionLocation(new ActionLocation(goal));
                agent.GetAgentState().SetRouteAction(route);
            }

            if (route != null)
            {
                Vector3 goal = route.GetCurrentNode().Value;

                if (HasArrivedAtDestination(agent, goal))
                {
                    var nextNode = route.GetNextNode().HasValue;

                    if (!nextNode)
                    {
                        agent.GetAgentState().ClearRouteAction();
                        return true;
                    }
                    else
                    {
                        agent.GetActionProcessor().SetActionLocation(new ActionLocation(route.GetCurrentNode().Value));
                    }
                }

                return null;
            }

            return false;
        }

        /// <summary>
        /// Zones are authored per workplace, so a tree that asks for a zone its workplace
        /// never declared is an authoring gap rather than a runtime fault. Warn and let the
        /// action fail - throwing here escapes the orchestrator coroutine and stops every
        /// agent, not just this one.
        /// </summary>
        static Civil.Building.Zone.IZoneData ResolveWorkplaceZone(IAgentService agent, int zone)
        {
            var workplace = agent.GetOwnershipService()?.GetBuilding(BUILDING_TYPE.WORKPLACE);
            var zones = workplace?.GetZoneService()?.GetZones();

            if (zones != null && zone >= 0 && zone < zones.Length && zones[zone] != null)
                return zones[zone];

            Debug.LogWarning(
                $"Workplace {(workplace != null ? workplace.name : "(none)")} declares no zone {zone}; "
                + $"the zone action on {agent.name} cannot run.",
                agent.gameObject);
            return null;
        }

        bool? LocateItemInZone(ILocateSevice locateSevice, IGoalValidation goalValidation, IAgentService agent, int zone, float size)
        {
            float closest_distance = 0;
            Vector3? waypoint = null;
            Item item = null;
            var currentAction = agent.GetAgentState().GetActionProcess().GetAction();

            var seatedGoal = SeatedGoal(agent, currentAction);

            if (seatedGoal != null)
                return MountOn(agent, seatedGoal);

            waypoint = goalValidation.HasValidGoal(
                agent.GetAgentState().GetActionProcess().GetGoalItem(),
                currentAction.GetItemSearch(),
                UseSpot.ActionId(currentAction)
            );

            if (!waypoint.HasValue)
            {
                var zoneEntry = ResolveWorkplaceZone(agent, zone);
                if (zoneEntry == null)
                    return false;

                List<Item> items = locateSevice.GetLocaLItems(
                    zoneEntry.GetCentre(),
                    size,
                    true,
                    currentAction.GetItemSearch()
                );

                foreach (Item candidate in items)
                {
                    if (currentAction.itemSearch.NameKey.Value != candidate.GetNameKey())
                    {
                        continue;
                    }

                    if (IsSeatedButFull(agent, currentAction, candidate))
                        continue;

                    float current_distance = Vector3.Distance(agent.transform.position, candidate.transform.position);

                    if (closest_distance == 0 || current_distance < closest_distance)
                    {
                        closest_distance = current_distance;
                        waypoint = candidate.transform.position;
                        item = candidate;
                    }
                }
            }

            if (waypoint == null && !waypoint.HasValue)
                return false;

            if (mountReconciler.RequiresMount(currentAction, item))
                return MountOn(agent, item);

            if (item != null)
            {
                agent.GetActionProcessor().SetActionLocation(new ActionLocation(item, currentAction));
                waypoint = UseSpot.Resolve(item, UseSpot.ActionId(currentAction)).position;
            }

            if (waypoint.HasValue)
            {
                if (HasArrivedAtDestination(agent, waypoint.Value))
                {
                    return true;
                }
            }

            return null;
        }

        bool? RandomPointWithinZone(ILocateSevice locateSevice, IAgentService agent, int zone, float size)
        {
            Vector3? waypoint = null;
            NavMeshHit navMeshHit;

            IAgentState agentState = agent.GetAgentState();

            if (agentState.HasGoal())
            {
                waypoint = agentState.GetActionProcess().GetGoalLocation();
            }
            else
            {
                var zoneEntry = ResolveWorkplaceZone(agent, zone);
                if (zoneEntry == null)
                    return false;

                do
                {
                    Vector3 zoneLocation = zoneEntry.GetCentre();

                    Vector3 randomPoint = zoneLocation + Random.insideUnitSphere * size;

                    if (NavMesh.SamplePosition(randomPoint, out navMeshHit, 1.0f, NavMesh.AllAreas))
                    {
                        waypoint = navMeshHit.position;
                    }

                } while (!waypoint.HasValue);
            }

            if (waypoint.HasValue)
            {
                agent.GetActionProcessor().SetActionLocation(new ActionLocation(waypoint.Value));

                if (HasArrivedAtDestination(agent, waypoint.Value))
                {
                    return true;
                }

                return null;
            }

            return false;
        }

        #endregion

        #region Waiting

        bool? AwaitForMountFilled(IAgentService agent)
        {
            var mountInteractionService = agent.GetApplicatorService().GetMoveApplicator().GetMountInteractionService();

            if (mountInteractionService == null)
                return false;

            return mountInteractionService.GetSeatService().GetMountService().HasSpace() == true ? true : null;
        }

        #endregion

        bool? LocateEntrance(IAgentService agent)
        {
            Vector3? waypoint = null;

            if (agent.GetAgentState().HasGoal())
            {
                waypoint = agent.GetAgentState().GetActionProcess().GetGoalLocation();
            }
            else
            {
                var currentAction = agent.GetAgentState().GetActionProcess().GetAction();

                if (currentAction.ownershipMode == Civil.Ownership.OWNERSHIP.ALL)
                {
                    // No active controller means arbitration has not run yet, so there is no
                    // behaviour to read an ownership target from. Leaving waypoint null falls
                    // through to the "return false" below, which is the existing answer for
                    // "this action has no entrance to walk to".
                    IBehaviourApplicator controller = agent.GetControllerService()?.GetActiveController();

                    switch (controller?.GetBehaviourType())
                    {
                        case Behaviour.Utils.BehaviourType.Work:
                            waypoint = agent.GetOwnershipService().GetBuilding(Civil.Building.BUILDING_TYPE.WORKPLACE).GetEntrance();
                            break;
                        case Behaviour.Utils.BehaviourType.Need:
                            waypoint = agent.GetOwnershipService().GetBuilding(Civil.Building.BUILDING_TYPE.HOUSE).GetEntrance();
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    switch (currentAction.ownershipMode)
                    {
                        case Civil.Ownership.OWNERSHIP.WORK:
                            waypoint = agent.GetOwnershipService().GetBuilding(Civil.Building.BUILDING_TYPE.WORKPLACE).GetEntrance();
                            break;
                        case Civil.Ownership.OWNERSHIP.HOME:
                            waypoint = agent.GetOwnershipService().GetBuilding(Civil.Building.BUILDING_TYPE.HOUSE).GetEntrance();
                            break;
                    }
                }
            }

            if (waypoint.HasValue)
            {
                var prcoesser = agent.GetActionProcessor();
                
                if(!prcoesser.GetActionProcessState().GetGoalLocation().HasValue)
                    prcoesser.SetActionLocation(new ActionLocation(waypoint.Value));

                if (HasArrivedAtDestination(agent, waypoint.Value))
                {
                    return true;
                }

                return null;
            }

            return false;
        }

        bool? GoToInterruptTarget(IAgentService agent)
        {
            var receiver = agent.gameObject.GetComponent<Interrupt.AgentInterruptReceiver>();

            return Interrupt.InterruptTravel.Step(agent, receiver?.ActiveTarget, goal => HasArrivedAtDestination(agent, goal));
        }

        internal static bool HasArrivedAtDestination(IAgentService agent, Vector3 destination)
        {
            float stoppingDistance = agent.GetApplicatorService().GetMoveApplicator().GetStoppingDistance();
            float threshold = Mathf.Max(stoppingDistance + 0.1f, 0.5f);
            return Vector3.Distance(agent.transform.position, destination) <= threshold;
        }

        private bool EquipItemIfCarried(IAgentService agent, ItemSearch itemSeach, POISearch requiredSlotSearch = null)
        {
            if (agent.GetOwnershipService().HasItem(OWNERSHIP.SELF, itemSeach))
            {
                agent.GetOwnershipService().Equip(itemSeach, requiredSlotSearch);
                return true;
            }

            return false;
        }
    }
}
