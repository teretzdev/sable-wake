using BardTreeLtd.CivilAiSystem.Common;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviour.Utils;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Needs;
using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Interrupt;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public class NeedBehaviourApplicator : IBehaviourApplicator, IEventBranchHost
    {
        readonly INeedService needService;
        readonly IBehaviourData data;
        readonly IBehaviourProcessorService behaviourProcessorService;
        readonly EventBranchRunner eventBranch;
        static IBehaviourTreeRepository nodeGroupRepository;

        private static readonly int TOP_LEVEL_OF_TREE = 0;
        private static readonly int METHOD_LEVEL_OF_TREE = 1;

        public NeedBehaviourApplicator(
            IAgentService agent,
            IPosition position,
            IBuildingService house
        )
        {
            behaviourProcessorService = new BehaviourProcessorService(
                nodeGroupRepository, TOP_LEVEL_OF_TREE, METHOD_LEVEL_OF_TREE, position
            );
            eventBranch = new EventBranchRunner(behaviourProcessorService, METHOD_LEVEL_OF_TREE);
            var state = behaviourProcessorService.Setup(agent);
            data = new BehaviourData(house, state);
            needService = SetupNeedData();
        }

        #region Interrupt host

        public InterruptHost HostKind => InterruptHost.Need;

        EventBranchRunner IEventBranchHost.EventBranch => eventBranch;

        IBehaviourTreeData IEventBranchHost.EventBranchTree => data.GetBehaviourTreeData();

        #endregion

        public static void SetRepositoryRequirement(IBehaviourTreeRepository repository)
        {
            nodeGroupRepository = repository;
        }

        public void Manage(IAgentService agent, float currentTime)
        {
            eventBranch.TryEnter(data.GetBehaviourTreeData(), agent);
            behaviourProcessorService.Process(data.GetBehaviourTreeData(), agent);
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
                if (agent.GetOwnershipService().PickUp(newItem, new Common.POISystem.POISearch(currentAction.slotTypeRequired.NullableValue)))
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

            var method = (Method)data.GetBehaviourTreeData().GetNode(METHOD_LEVEL_OF_TREE);

            needService.GetActive().AddValue(method.affect);

            behaviourProcessorService.UpdateStateOnSuccess(data.GetBehaviourTreeData(), agent);
        }

        public void UpdateStateOnFail(IAgentService agent)
        {
            behaviourProcessorService.UpdateStateOnFail(data.GetBehaviourTreeData(), agent);
        }

        public void UpdateWeighting(IAgentService agent, float currentTime)
        {
            needService.Update();

            eventBranch.TickWeighting(agent);

            INeedData highest = needService.GetHighest();
            INeedData active = needService.GetActive();

            if (active == null)
            {
                // Set Need Node to active
                needService.SetActive(highest);
            }

            if (eventBranch.CandidateWeight is float interruptWeight)
            {
                float needWeight = highest != null ? highest.GetWeight() : 0f;
                agent.GetControllerService().UpsertCandidate(new ControllerCandidate(BehaviourType.Need, UnityEngine.Mathf.Max(interruptWeight, needWeight)));
                return;
            }

            if (active != null)
            {
                if (highest.GetWeight() > 0.15f)
                {
                    agent.GetControllerService().UpsertCandidate(new ControllerCandidate(BehaviourType.Need, highest.GetWeight()));
                }
            }
        }

        public BehaviourType GetBehaviourType()
        {
            return BehaviourType.Need;
        }

        public INeedService GetNeedService()
        {
            return needService;
        }

        private NeedService SetupNeedData()
        {
            List<NeedData> data = new List<NeedData>();

            var parentNodes = nodeGroupRepository.GetNodeList(nodeGroupRepository.GetTreeTypeOrdered()[0]).GetAll();

            foreach (Need node in parentNodes)
            {
                data.Add(new NeedData(node.name, node.range[1], node.weighting, node.range));
            }

            return new NeedService(data.ToArray());
        }
    }
}