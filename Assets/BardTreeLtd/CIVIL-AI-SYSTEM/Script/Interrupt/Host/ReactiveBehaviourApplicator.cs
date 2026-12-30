using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviour.Utils;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Common;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    public sealed class ReactiveBehaviourApplicator : IBehaviourApplicator, IInterruptHost, IEventBranchScope
    {
        const int TopLevelOfTree = 0;
        const int StepLevelOfTree = 1;

        static IReactiveTreeRepository repository;

        readonly ReactionPosition position;
        readonly IBehaviourProcessorService processor;

        IBehaviourTreeData tree;
        InterruptRequest pending;
        InterruptRequest active;
        bool pendingAbandoned;
        IInterruptReceiver receiver;

        public static void SetRepositoryRequirement(IReactiveTreeRepository candidate)
        {
            repository = candidate;
        }

        public static bool IsAvailable => repository != null;

        public ReactiveBehaviourApplicator(IAgentService agent)
        {
            position = new ReactionPosition();
            processor = new BehaviourProcessorService(repository, TopLevelOfTree, StepLevelOfTree, position);
            processor.SetBranchScope(this);
        }

        internal ReactiveBehaviourApplicator(IBehaviourProcessorService processor, ReactionPosition position)
        {
            this.position = position;
            this.processor = processor;
            processor.SetBranchScope(this);
        }

        internal ReactionPosition Position => position;

        public BehaviourType GetBehaviourType() { return BehaviourType.Reactive; }

        public IBehaviourTreeData GetState() { return tree; }

        public InterruptHost HostKind => InterruptHost.Reactive;

        public bool IsHandling => pending != null || active != null;

        public bool IsActive => active != null;

        public int BranchLevel => TopLevelOfTree;

        public bool HasFlowFor(InterruptKind kind)
        {
            return repository != null && repository.TryFindReaction(kind, out _);
        }

        public bool CanHandle(InterruptKind kind, IAgentService agent)
        {
            return !IsHandling && HasFlowFor(kind);
        }

        public bool Accept(InterruptRequest request, IInterruptReceiver receiver)
        {
            if (IsHandling || request == null)
                return false;

            pending = request;
            pendingAbandoned = false;
            this.receiver = receiver;
            return true;
        }

        public void Cancel(IAgentService agent)
        {
            if (active != null)
                agent.GetActionProcessor()?.AbandonAction(AbandonTier.Firm);

            Finish(InterruptOutcome.Cancelled);
        }

        public void UpdateWeighting(IAgentService agent, float currentTime)
        {
            if (pending != null && !pendingAbandoned)
            {
                // Weighting runs before the same tick's process, so abandoning here lets that tick arbitrate.
                var result = agent.GetActionProcessor().AbandonAction(pending.Tier);

                if (result == AbandonResult.Abandoned || result == AbandonResult.NoAction)
                    pendingAbandoned = true;
                else
                    Finish(InterruptOutcome.AbandonRefused);
            }

            if (IsHandling)
                agent.GetControllerService().UpsertCandidate(new ControllerCandidate(BehaviourType.Reactive, (active ?? pending).Weight));
        }

        public void Manage(IAgentService agent, float currentTime)
        {
            if (pending != null && pendingAbandoned && !agent.GetActionProcessor().HasAction())
            {
                if (!TryEnter(agent))
                    return;
            }

            if (tree != null)
                processor.Process(tree, agent);
        }

        public void UpdateStateOnSuccess(IAgentService agent)
        {
            if (tree == null)
                return;

            if (!ApplyItemCreated(agent))
            {
                processor.UpdateStateOnFail(tree, agent);
                return;
            }

            processor.UpdateStateOnSuccess(tree, agent);
        }

        public void UpdateStateOnFail(IAgentService agent)
        {
            if (tree != null)
                processor.UpdateStateOnFail(tree, agent);
        }

        public bool ApplyItemCreated(IAgentService agent)
        {
            var currentAction = agent.GetActionProcessor().GetAction();

            if (currentAction == null)
                return true;

            if (currentAction.consumeActiveItem)
            {
                if (!agent.GetOwnershipService().Consume(currentAction.itemSearch.NameKey.Value))
                    return false;
            }

            if (currentAction.itemOutput != null)
            {
                GameObject newItem = GameObject.Instantiate(currentAction.itemOutput);

                if (agent.GetOwnershipService().PickUp(newItem, new Common.POISystem.POISearch(currentAction.slotTypeRequired.NullableValue)))
                    return true;

                GameObject.Destroy(newItem);
                return false;
            }

            return true;
        }

        public void ResetState(IAgentService agent)
        {
            Finish(InterruptOutcome.Cancelled);
        }

        public void OnBranchExhausted(IBehaviourTreeData tree, IAgentService agent)
        {
            Finish(InterruptOutcome.Completed);
        }

        public void OnBranchFailed(IBehaviourTreeData tree, IAgentService agent)
        {
            Finish(InterruptOutcome.Failed);
        }

        bool TryEnter(IAgentService agent)
        {
            if (repository == null || !repository.TryFindReaction(pending.Kind, out var reactionId))
            {
                Finish(InterruptOutcome.Failed);
                return false;
            }

            position.ReactionId = reactionId;

            try
            {
                tree = processor.Setup(agent);
            }
            catch (System.SystemException exception)
            {
                Debug.LogWarning($"Reactive: could not build the reaction for '{pending.Kind.name}': {exception.Message}");
                Finish(InterruptOutcome.Failed);
                return false;
            }

            active = pending;
            pending = null;
            return true;
        }

        void Finish(InterruptOutcome outcome)
        {
            var done = active ?? pending;
            active = null;
            pending = null;
            tree = null;

            if (done == null || !UnityObjectLifetime.IsLive(receiver))
                return;

            if (UnityObjectLifetime.IsLive(receiver.Agent))
                receiver.Agent.GetControllerService()?.RemoveCandidate(BehaviourType.Reactive);

            receiver.NotifyEnded(done, outcome);
        }
    }
}
