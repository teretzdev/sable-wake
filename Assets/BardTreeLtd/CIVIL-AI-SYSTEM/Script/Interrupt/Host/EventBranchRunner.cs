using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.Shared.Utils.Base.Unity;

namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    public sealed class EventBranchRunner : IEventBranchScope
    {
        readonly IBehaviourProcessorService processor;
        readonly int branchLevel;

        InterruptRequest pending;
        InterruptRequest active;
        bool pendingAbandoned;
        IBehaviourNodeData[] snapshot;
        IInterruptReceiver receiver;

        public EventBranchRunner(IBehaviourProcessorService processor, int branchLevel)
        {
            this.processor = processor;
            this.branchLevel = branchLevel;
            processor.SetBranchScope(this);
        }

        public bool IsActive => active != null;

        public int BranchLevel => branchLevel;

        public bool IsHandling => pending != null || active != null;

        public float? CandidateWeight => (active ?? pending)?.Weight;

        public bool HasFlowFor(InterruptKind kind, IBehaviourTreeData tree)
        {
            return processor.FindEventBranch(kind, tree, branchLevel) != null;
        }

        public bool CanHandle(InterruptKind kind, IBehaviourTreeData tree)
        {
            return !IsHandling && HasFlowFor(kind, tree);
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

        public void TickWeighting(IAgentService agent)
        {
            if (pending == null || pendingAbandoned)
                return;

            var result = agent.GetActionProcessor().AbandonAction(pending.Tier);

            if (result == AbandonResult.Abandoned || result == AbandonResult.NoAction)
                pendingAbandoned = true;
            else
                End(pending, InterruptOutcome.AbandonRefused);
        }

        public bool TryEnter(IBehaviourTreeData tree, IAgentService agent)
        {
            if (pending == null || !pendingAbandoned || agent.GetActionProcessor().HasAction())
                return false;

            var head = processor.FindEventBranch(pending.Kind, tree, branchLevel);
            var branch = head != null ? processor.BuildBranch(head, branchLevel, agent) : null;

            if (branch == null || branch.Length == 0)
            {
                End(pending, InterruptOutcome.Failed);
                return false;
            }

            int levels = tree.GetIterators().Length;
            snapshot = new IBehaviourNodeData[levels - branchLevel];

            // Held by reference so each iterator keeps its position for the resume.
            for (int i = branchLevel; i < levels; i++)
                snapshot[i - branchLevel] = tree.GetEntry(i);

            for (int i = branchLevel; i < levels; i++)
            {
                int offset = i - branchLevel;
                tree.SetEntry(i, offset < branch.Length ? branch[offset] : null);
            }

            active = pending;
            pending = null;
            return true;
        }

        public void Cancel(IBehaviourTreeData tree, IAgentService agent)
        {
            if (active != null)
            {
                agent.GetActionProcessor()?.AbandonAction(AbandonTier.Firm);
                Exit(tree, InterruptOutcome.Cancelled);
            }
            else if (pending != null)
            {
                End(pending, InterruptOutcome.Cancelled);
            }
        }

        public void OnBranchExhausted(IBehaviourTreeData tree, IAgentService agent)
        {
            Exit(tree, InterruptOutcome.Completed);
        }

        public void OnBranchFailed(IBehaviourTreeData tree, IAgentService agent)
        {
            Exit(tree, InterruptOutcome.Failed);
        }

        void Exit(IBehaviourTreeData tree, InterruptOutcome outcome)
        {
            if (snapshot != null)
            {
                for (int i = 0; i < snapshot.Length; i++)
                    tree.SetEntry(branchLevel + i, snapshot[i]);

                snapshot = null;
            }

            var done = active;
            active = null;
            End(done, outcome);
        }

        void End(InterruptRequest request, InterruptOutcome outcome)
        {
            pending = null;
            pendingAbandoned = false;

            if (request != null && UnityObjectLifetime.IsLive(receiver))
                receiver.NotifyEnded(request, outcome);
        }
    }
}
