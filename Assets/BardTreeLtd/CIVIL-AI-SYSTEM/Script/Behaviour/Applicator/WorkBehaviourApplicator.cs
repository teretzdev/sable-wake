using BardTreeLtd.CivilAiSystem.Common;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviour.Utils;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Interrupt;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public class WorkBehaviourApplicator : IBehaviourApplicator, IEventBranchHost
    {
        readonly IBehaviourData data;
        readonly IBehaviourProcessorService behaviourProcessorService;
        readonly EventBranchRunner eventBranch;
        static IBehaviourTreeRepository nodeGroupRepository;
        bool atWork = false; // TODO: Create custom applicator state system

        private static readonly int TOP_LEVEL_OF_TREE = 0;
        private static readonly int DUTY_LEVEL_OF_TREE = 1;
        private static readonly int METHOD_LEVEL_OF_TREE = 2;

        public WorkBehaviourApplicator(
            IAgentService agent,
            IPosition position,
            IBuildingService workplace
        )
        {
            behaviourProcessorService = new BehaviourProcessorService(
                nodeGroupRepository, TOP_LEVEL_OF_TREE, METHOD_LEVEL_OF_TREE, position
            );
            eventBranch = new EventBranchRunner(behaviourProcessorService, DUTY_LEVEL_OF_TREE);
            var state = behaviourProcessorService.Setup(agent);
            data = new BehaviourData(workplace, state);
        }

        #region Interrupt host

        public InterruptHost HostKind => InterruptHost.Work;

        EventBranchRunner IEventBranchHost.EventBranch => eventBranch;

        IBehaviourTreeData IEventBranchHost.EventBranchTree => data.GetBehaviourTreeData();

        bool IEventBranchHost.AcceptsEvents => atWork;

        #endregion

        public static void SetRepositoryRequirement(IBehaviourTreeRepository repository)
        {
            nodeGroupRepository = repository;
        }

        public void Manage(IAgentService agent, float currentTime)
        {
            UpdateWeighting(agent, currentTime);

            if (CheckInTime(currentTime, agent))
            {
                if (!atWork)
                {
                    if (Vector3.Distance(
                        agent.transform.position,
                        agent.GetOwnershipService().GetBuilding(BUILDING_TYPE.WORKPLACE).GetEntrance()
                    ) > 0.5f)
                    {
                        HeadToWorkplace(agent);
                        return;
                    }
                    else
                    {
                        atWork = true;
                        return;
                    }
                }

                eventBranch.TryEnter(data.GetBehaviourTreeData(), agent);

                behaviourProcessorService.Process(data.GetBehaviourTreeData(), agent);
                return;

            }

            LeaveWork(agent);
        }

        public bool ApplyItemCreated(IAgentService agent)
        {
            var currentAction = agent.GetActionProcessor().GetAction();

            if(currentAction.consumeActiveItem)
            {
                if (!agent.GetOwnershipService().Consume(currentAction.itemSearch.NameKey.Value))
                    return false;
            }

            if (currentAction.itemOutput != null)
            {
                GameObject newItem = GameObject.Instantiate(currentAction.itemOutput);
                if(agent.GetOwnershipService().PickUp(newItem, new Common.POISystem.POISearch(currentAction.slotTypeRequired.NullableValue)))
                    return true;
                else
                {
                    GameObject.Destroy(newItem);
                    return false;
                }
            }

            return true;
        }
        

        public IBehaviourTreeData GetState()
        {
            return data.GetBehaviourTreeData();
        }

        public void ResetState(IAgentService agent)
        {
            data.GetBehaviourTreeData().Reset();
            behaviourProcessorService.Setup(agent);
        }

        public void UpdateStateOnSuccess(IAgentService agent)
        {
            if (!ApplyItemCreated(agent))
            {
                behaviourProcessorService.UpdateStateOnFail(data.GetBehaviourTreeData(), agent);
                return;
            }

            behaviourProcessorService.UpdateStateOnSuccess(data.GetBehaviourTreeData(), agent);
        }

        public void UpdateStateOnFail(IAgentService agent)
        {
            behaviourProcessorService.UpdateStateOnFail(data.GetBehaviourTreeData(), agent);
        }

        public void UpdateWeighting(IAgentService agent, float currentTime)
        {
            bool workTime = CheckInTime(currentTime, agent);

            if (workTime)
            {
                if (!NeedToCheckIn())
                {
                    atWork = true;
                }

                eventBranch.TickWeighting(agent);

                float weight = Mathf.Max(0.7f, eventBranch.CandidateWeight ?? 0f);

                if (atWork)
                {
                    agent.GetControllerService().UpsertCandidate(new ControllerCandidate(BehaviourType.Work, weight));
                }
                else
                {
                    if (agent.GetAgentState().GetStatus() != AI_STATE.GOING_TO_WORK)
                    {
                        agent.GetControllerService().UpsertCandidate(new ControllerCandidate(BehaviourType.Work, weight));
                    }
                }
            }
            else
            {
                if (atWork)
                {
                    eventBranch.Cancel(data.GetBehaviourTreeData(), agent);
                    agent.Reset();
                    ResetState(agent);
                    agent.GetControllerService().UpsertCandidate(new ControllerCandidate(BehaviourType.Work, 0.3f));
                    atWork = false;
                }
            }
        }

        public BehaviourType GetBehaviourType()
        {
            return BehaviourType.Work;
        }

        private bool CheckInTime(float currentTime, IAgentService agent)
        {
            var relationship = data.GetBuildingService().GetAgentRelationship(agent);

            TimeWindow timeWindow = relationship.GetLocalTime()?.IsEnabled() == true ? relationship.GetLocalTime() : null;

            if(timeWindow == null)
            {
                Job job = (Job)data.GetBehaviourTreeData().GetNode(TOP_LEVEL_OF_TREE);
                timeWindow = new TimeWindow((int)job.startTime, (int)job.endTime);
            }

            return timeWindow.IsWithinTimeWindow(currentTime);

        }

        private bool NeedToCheckIn()
        {
            Job job = (Job)data.GetBehaviourTreeData().GetNode(TOP_LEVEL_OF_TREE);
            return job.checkIn;
        }

        private void HeadToWorkplace(IAgentService agent)
        {
            agent.GetActionProcessor().SetAction(
                new ActionCommand(
                    new Civil.Objects.V3.Shared.Action(
                        System.Guid.NewGuid().ToString(),
                        14, // TODO: DYNAMIC READ IT
                        Civil.Ownership.OWNERSHIP.ALL,
                        null,
                        LOOKING_TYPES.NONE,
                        false,
                        false,
                        false,
                        new EndpointBehaviour(),
                        new ItemSearch()
                    ),
                   true,
                   false,
                   AI_STATE.GOING_TO_WORK,
                   new ActionLocation(agent
                       .GetOwnershipService()
                       .GetBuilding(BUILDING_TYPE.WORKPLACE)
                       .GetEntrance()
                   )
               )
          );
        }

        private void LeaveWork(IAgentService agent)
        {
            // Need system off do this else
            agent.GetActionProcessor().SetAction(
                new ActionCommand(
                    new Civil.Objects.V3.Shared.Action(
                        System.Guid.NewGuid().ToString(),
                        14, // TODO: DYNAMIC READ IT
                        Civil.Ownership.OWNERSHIP.ALL,
                        null,
                        LOOKING_TYPES.NONE,
                        false,
                        false,
                        false,
                        new EndpointBehaviour(),
                        new ItemSearch()
                    ),
                    true,
                    false,
                    null,
                    new ActionLocation(agent
                        .GetOwnershipService()
                        .GetBuilding(BUILDING_TYPE.HOUSE)
                        .GetEntrance()
                    )
                )
           );
        }
    }
}
