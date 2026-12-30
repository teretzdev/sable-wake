using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Interrupt;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public class BehaviourProcessorService : IBehaviourProcessorService
    {
        static IIteratorFactory iteratorFactory;

        private static readonly int MAX_TREE_DEPTH = 10; // NOTE: No hard limit on this, just to prevent endless loops
        private static readonly int IDLE_ACTION = 0;

        readonly IBehaviourTreeRepository data;
        readonly int topTreeLvl;
        readonly int repeatedTreeLvl;
        readonly IPosition position;

        IEventBranchScope branchScope;

        public void SetBranchScope(IEventBranchScope scope)
        {
            branchScope = scope;
        }

        // Levels below the floor are the interrupted behaviour; no iterator there may move while a flow runs.
        int Floor => branchScope?.IsActive == true ? branchScope.BranchLevel : topTreeLvl;

        bool BranchActive => branchScope?.IsActive == true;

        public static void Setup()
        {
            iteratorFactory = ModuleInitializer.GetService<IIteratorFactory>();
        }

        public static void SetIteratorFactory(IIteratorFactory candidate)
        {
            iteratorFactory = candidate;
        }

        public BehaviourProcessorService(IBehaviourTreeRepository data, int topTreeLvl, int repeatedLvl, IPosition position)
        {
            this.data = data;
            this.topTreeLvl = topTreeLvl;
            this.repeatedTreeLvl = repeatedLvl;
            this.position = position;
        }

        public IBehaviourTreeData Setup(IAgentService agent)
        {
            List<IBehaviourNodeData> nodeSetup = new List<IBehaviourNodeData>();

            var head = GetHead();

            var node = SetupNode(head, topTreeLvl, agent);
            nodeSetup.AddRange(PopulateBehaviourTreeFromNode(node, 1, agent));

            return new BehaviourTreeData(nodeSetup.ToArray());
        }

        public BaseNode FindEventBranch(InterruptKind kind, IBehaviourTreeData tree, int branchLevel)
        {
            var types = data?.GetTreeTypeOrdered();

            if (kind == null || tree == null || types == null || branchLevel <= 0 || branchLevel >= types.Length)
                return null;

            var parent = tree.GetNode(branchLevel - 1);

            if (parent?.nodeConnectionData == null)
                return null;

            // The parent's connections still list the event children; only its iterator omits them.
            foreach (var connection in parent.nodeConnectionData)
            {
                var child = TryGetNode(connection.GetGuid(), types[branchLevel]);

                if (child is IEventBranchNode eventNode && eventNode.GetEventKind() == kind)
                    return child;
            }

            return null;
        }

        public IBehaviourNodeData[] BuildBranch(BaseNode head, int headLevel, IAgentService agent)
        {
            if (head == null)
                return null;

            var node = SetupNode(head, headLevel, agent);
            var branch = PopulateBehaviourTreeFromNode(node, headLevel + 1, agent);

            return branch?.ToArray();
        }

        public void Process(IBehaviourTreeData behaviourTreeData, IAgentService agent) {
            var iterators = behaviourTreeData.GetIterators();

            if (data.GetTreeTypeOrdered().Length != iterators.Length)
            {
                agent.GetActionProcessor().SetAction(
                    new ActionCommand(
                       new Action(IDLE_ACTION),
                       true,
                       false,
                       AI_STATE.IDLE
                   )
                );
                ProcessEndedTree(behaviourTreeData, agent);
                if (data.GetTreeTypeOrdered().Length != iterators.Length)
                    return;
            }

            agent.GetActionProcessor().SetAction(
                new ActionCommand(
                    (Action)behaviourTreeData.GetNode(iterators.Length -1)
                )
            );
        }

        public void RollbackToLastLocation(IBehaviourTreeData behaviourTreeData, IAgentService agent)
        {
            if (agent.GetAgentState().GetActionProcess().GetAction().ActionType != IDLE_ACTION)
                return;

            var iterators = behaviourTreeData.GetIterators();
            int actionTreeLvl = iterators.Length - 1;

            for (int i = 0; i < iterators[actionTreeLvl].GetLength() - iterators[actionTreeLvl].Key(); i++)
            {
                iterators[actionTreeLvl].MoveBack(agent);
                var node = SetupNode(behaviourTreeData.GetNode(actionTreeLvl), actionTreeLvl, agent);

                var nodeData = (Action)data.GetNodeById(
                    node.GetNode().id, data.GetTreeTypeOrdered()[actionTreeLvl]
                );

                if (nodeData == null)
                    continue;

                if (nodeData.ActionType != IDLE_ACTION)
                    return;
            }

            iterators[iterators.Length - 1].MoveBack(agent);
        }

        public void UpdateStateOnSuccess(IBehaviourTreeData behaviourTreeData, IAgentService agent)
        {
            Iterator[] iterators = behaviourTreeData.GetIterators();

            for (int i = iterators.Length - 1; i >= 0; i--)
            {
                if (iterators[i] != null)
                {
                    var node = iterators[i].MoveNext(agent);

                    if (node == null)
                    {
                        ProcessEndedTree(behaviourTreeData, agent);
                        return;
                    }

                    int nodeLevel = i + 1;
                    ProcessNode(behaviourTreeData, nodeLevel, node.GetId(), agent);
                    return;
                }
            }

            // Find level of iterators we are down to
            int treeLevelSetup = FindLevelTreeSetup(behaviourTreeData);

            // The top of a tree that never got past its head has no iterator to restart --
            // reaching here at all means no level had one.
            if (treeLevelSetup == topTreeLvl && behaviourTreeData.GetIterator(topTreeLvl) != null)
                behaviourTreeData.GetIterator(topTreeLvl).Reset();

            PopulateBehaviourTree(treeLevelSetup, behaviourTreeData, agent);
        }

        public void UpdateStateOnFail(IBehaviourTreeData behaviourTreeData, IAgentService agent)
        {
            agent.Reset();

            Iterator[] iterators = behaviourTreeData.GetIterators();

            for(int i = iterators.Length - 1; i > repeatedTreeLvl; i--)
            {
                behaviourTreeData.SetEntry(i, null);
            }

            if (repeatedTreeLvl < Floor)
            {
                branchScope.OnBranchFailed(behaviourTreeData, agent);
                return;
            }

            var method = behaviourTreeData.GetIterator(repeatedTreeLvl).MoveNext(agent);

            if (method == null)
            {
                behaviourTreeData.SetEntry(repeatedTreeLvl + 1, null);

                if (repeatedTreeLvl - 1 < Floor)
                {
                    branchScope.OnBranchFailed(behaviourTreeData, agent);
                    return;
                }

                var duty = behaviourTreeData.GetIterator(repeatedTreeLvl - 1).MoveNext(agent);

                if (duty != null)
                {
                    behaviourTreeData.SetEntry(repeatedTreeLvl, null);
                }
                else if (BranchActive)
                {
                    branchScope.OnBranchFailed(behaviourTreeData, agent);
                    return;
                }
                else
                {
                    ProcessTopLvl(behaviourTreeData.GetIterator(topTreeLvl), agent);
                    for (int i = (topTreeLvl + 1); i < iterators.Length - 1; i++)
                    {
                        behaviourTreeData.SetEntry(i, null);
                    }
                }

                int treeLevelSetup = FindLevelTreeSetup(behaviourTreeData);
                PopulateBehaviourTree(treeLevelSetup, behaviourTreeData, agent);
            }
            else
            {
                ProcessNode(behaviourTreeData, repeatedTreeLvl + 1, method.GetId(), agent);
                PopulateBehaviourTree(repeatedTreeLvl, behaviourTreeData, agent);
            }
        }

        private BaseNode GetHead()
        {
            var types = data?.GetTreeTypeOrdered();

            if (types == null || types.Length == 0)
                return null;

            var resolution = JobRoleResolver.Resolve(
                data.GetNodeList(types[0]),
                position?.GetRoleId(),
                position?.GetRole() ?? -1);

            // In-memory only. Runtime never persists the healed id -- the editor writes it back
            // when the inspector next draws the position.
            if (resolution.Status == JobRoleStatus.HealedFromIndex)
                position?.SetRoleId(resolution.Id, resolution.Index);

            return resolution.Node;
        }

        private List<IBehaviourNodeData> PopulateBehaviourTreeFromNode(IBehaviourNodeData rootNode, int lvl, IAgentService agent)
        {
            List<IBehaviourNodeData> nodeSetup = new List<IBehaviourNodeData>() { rootNode };
            var node = rootNode;

            while (node != null)
            {
                if (lvl == MAX_TREE_DEPTH)
                    throw new System.ArgumentOutOfRangeException("BehaviourProcessorService has exceed max tree lvl");

                var parent = nodeSetup[nodeSetup.Count - 1].GetIterator();

                // A node declaring NODE_ITERATOR.NONE has no iterator and therefore no
                // children to descend into. The same guard existed below, but only after a
                // child had been built -- which left the node the walk STARTS from
                // dereferencing null, so a leaf head crashed instead of terminating.
                if (parent == null)
                    break;

                var treeLvlName = data.GetTreeTypeOrdered()[lvl];

                var childNodeId = parent.Current()?.GetId();

                if (childNodeId == null)
                    return null;

                var child = data.GetNodeById(childNodeId, treeLvlName);

                if (child == null)
                    throw new System.MissingFieldException($"Node {parent.Current().GetId()} could not be found in {treeLvlName} group");

                node = SetupNode(child, lvl, agent);
                nodeSetup.Add(node);

                if(node.GetIterator() == null)
                {
                    break;
                }

                if (node.GetIterator().Key() == -1)
                {
                    Debug.Log($"No valid child node can be found after from node {node.GetNode().id}");
                    break;
                }

                lvl++;
            }

            return nodeSetup;
        }

        private void PopulateBehaviourTree(int treeLevelSetup, IBehaviourTreeData behaviourTreeData, IAgentService agent)
        {
            Iterator[] iterators = behaviourTreeData.GetIterators();

            // Create Entry
            BehaviourNodeData behaviourNodeData = new BehaviourNodeData(
                behaviourTreeData.GetNode(treeLevelSetup),
                behaviourTreeData.GetIterator(treeLevelSetup)
            );
            var newTree = PopulateBehaviourTreeFromNode(behaviourNodeData, treeLevelSetup + 1, agent);

            if (newTree == null)
            {
                // Nothing could be resolved below this level, so clear it and rebuild from the
                // parent. The top level has no parent: stepping above it indexed the node array
                // with -1, so leave the root in place and stop there instead.
                if (treeLevelSetup <= topTreeLvl)
                    return;

                behaviourTreeData.SetEntry(treeLevelSetup, null);

                PopulateBehaviourTree(treeLevelSetup - 1, behaviourTreeData, agent);
                return;
            }

            // newTree[0] is the node the rebuild started from; entries below it are copied
            // into the levels beneath, bounded by the tree's depth. The previous bound
            // (iterators.Length - (treeLevelSetup - 2)) stopped one level short when
            // rebuilding from the repeated level, leaving the action slot null -- and the
            // next Process call then issued a command wrapping a null action.
            for (int i = treeLevelSetup + 1; i < System.Math.Min(treeLevelSetup + newTree.Count, iterators.Length); i++)
            {
                behaviourTreeData.SetEntry(i, newTree[i - treeLevelSetup]);
            }
        }

        private IBehaviourNodeData SetupNode(BaseNode entry, int level, IAgentService agent)
        {
            if (entry == null)
                throw new System.MissingFieldException("Behaviour node could not be resolved. Check that the behaviour repository is loaded and contains an entry for the agent role.");

            if (entry.iterator == NODE_ITERATOR.NONE)
                return new BehaviourNodeData(entry, null);

            if (iteratorFactory == null)
                throw new System.MissingMemberException("IteratorFactory is not registered for BehaviourProcessorService.");

            var iterator = iteratorFactory.CreateIterator(PositiveNumberAndZero.From((int)entry.iterator));
            iterator.AddCollection(BuildChildJoins(entry, level));
            iterator.MoveNext(agent);
            return new BehaviourNodeData(entry, iterator);
        }

        private INodeJoin[] BuildChildJoins(BaseNode entry, int level)
        {
            var connections = entry.nodeConnectionData ?? System.Array.Empty<Data.NodeConnection>();
            var types = data?.GetTreeTypeOrdered();
            string childType = types != null && level + 1 < types.Length ? types[level + 1] : null;

            var joins = new List<INodeJoin>(connections.Length);

            foreach (var connection in connections)
            {
                if (childType != null && TryGetNode(connection.GetGuid(), childType) is IEventBranchNode eventNode && eventNode.GetEventKind() != null)
                    continue;

                joins.Add(new NodeJoin(connection.GetRequirementData(), System.Guid.Parse(connection.GetGuid())));
            }

            return joins.ToArray();
        }

        private BaseNode TryGetNode(string id, string type)
        {
            try
            {
                return data.GetNodeById(id, type);
            }
            catch (KeyNotFoundException)
            {
                return null;
            }
        }

        private void ProcessNode(IBehaviourTreeData behaviourTreeData, int nodeLevel, string id, IAgentService agent)
        {
            var newNodeData = data.GetNodeById(id, data.GetTreeTypeOrdered()[nodeLevel]);
            var newNode = SetupNode(newNodeData, nodeLevel, agent);
            behaviourTreeData.SetEntry(nodeLevel, newNode);
        }

        private int FindLevelTreeSetup(IBehaviourTreeData behaviourTreeData)
        {
            Iterator[] iterators = behaviourTreeData.GetIterators();

            for (int i = 1; i < iterators.Length; i++)
            {
                if (iterators[i] == null)
                    return i - 1;
            }

            return iterators.Length - 1;
        }

        private void ProcessEndedTree(IBehaviourTreeData behaviourTreeData, IAgentService agent)
        {
            Iterator[] iterators = behaviourTreeData.GetIterators();

            for (int i = iterators.Length - 1; i > repeatedTreeLvl; i--)
            {
                iterators[i] = null;
                behaviourTreeData.SetEntry(i, null);
            };


            // The tree can be shallower than the repository has levels -- a head with no
            // iterator builds a single entry, which is exactly the tree Process detects and
            // sends here to be repaired -- so the walk starts at the deepest level that
            // exists. Starting at the repeated level indexed off the end of a short array.
            for(int i = System.Math.Min(repeatedTreeLvl - 1, iterators.Length - 1); i >= Floor; i--)
            {
                // A leaf level has no iterator to advance, so the parent above it is the
                // next candidate.
                if (iterators[i] == null)
                    continue;

                var node = iterators[i].MoveNext(agent);

                if(node != null)
                {
                    // The iterator that just advanced belongs to level i, so the rebuild starts
                    // there and writes the new child into the levels beneath it. Rebuilding from
                    // i - 1 recreated level i from its parent -- which reset the iterator we had
                    // just advanced, and at the top level indexed the node array with -1.
                    PopulateBehaviourTree(i, behaviourTreeData, agent);
                    return;
                }
            }

            if (BranchActive)
            {
                branchScope.OnBranchExhausted(behaviourTreeData, agent);
                return;
            }

            // No level held an iterator, so there is nothing to restart and nothing to
            // rebuild from. Leave the tree as it is rather than dereferencing the top level.
            if (topTreeLvl >= iterators.Length || iterators[topTreeLvl] == null)
                return;

            iterators[topTreeLvl].Reset();
            PopulateBehaviourTree(topTreeLvl, behaviourTreeData, agent);
        }

        private void ProcessTopLvl(Iterator iterator, IAgentService agent)
        {
            var result = iterator.MoveNext(agent);

            if(result == null)
                iterator.Reset();
        }
    }
}
