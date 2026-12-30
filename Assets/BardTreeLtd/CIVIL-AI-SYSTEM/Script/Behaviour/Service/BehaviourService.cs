using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviour.Utils;
using BardTreeLtd.CivilAiSystem.Common;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using System.Collections.Generic;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public class BehaviourService : IBehaviourService
    {
        Dictionary<BehaviourType, IBehaviourApplicator> controller = new Dictionary<BehaviourType, IBehaviourApplicator>();
        AIControllerQueue queue;

        BehaviourType currentController;
        BehaviourType previousController = BehaviourType.Null;
        bool activeControllerChanged;

        public BehaviourService(AIControllerQueue aIControllerQueue)
        {
            queue = aIControllerQueue;
        }

        public void AddController(IBehaviourApplicator candidate)
        {
            controller.Add(candidate.GetBehaviourType(), candidate);
        }

        /// <summary>The controller that last won arbitration, or null before any has.</summary>
        /// <remarks>
        /// currentController starts at BehaviourType.Null and stays there until Update picks a
        /// winner, and nothing is ever registered under Null -- so the indexer threw
        /// KeyNotFoundException for every agent between construction and its first arbitrated
        /// tick. Callers already read the result as "null means no active behaviour"; two of
        /// them caught the exception to get that. Returning null is what they were asking for.
        /// </remarks>
        public IBehaviourApplicator GetActiveController()
        {
            return controller.TryGetValue(currentController, out var active) ? active : null;
        }

        public IBehaviourApplicator GetController(BehaviourType behaviourType)
        {
            try
            {
                return controller[behaviourType];
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Whether the most recent Update switched to a different controller.</summary>
        /// <remarks>
        /// Recorded during Update rather than recomputed here. Comparing current against
        /// previous after the fact always said "no": Update's last act is to copy current into
        /// previous, so by the time anyone could ask, the two were equal by construction.
        /// </remarks>
        public bool ActiveControllerChanged()
        {
            return activeControllerChanged;
        }

        public void UpsertCandidate(ControllerCandidate candidate)
        {
            queue.UpsertCandidate(candidate);
        }

        public void RemoveCandidate(BehaviourType behaviourType)
        {
            queue.RemoveCandidate(behaviourType);
        }

        public AIControllerQueue GetControllerQueue() { return queue; }

        public bool UpdateWeighting(IAgentService agent, float time, BehaviourType behaviourType = BehaviourType.Null)
        {
            if(behaviourType != BehaviourType.Null)
            {
                // TryGetValue, not the indexer: asking for a behaviour this agent has no
                // controller for threw KeyNotFoundException, which made the "return false"
                // below unreachable -- the indexer never yields null, it throws first.
                if (!controller.TryGetValue(behaviourType, out var applicator) || applicator == null)
                    return false;

                applicator.UpdateWeighting(agent, time);
                return true;
            }

            if (controller.Count > 0)
            {
                foreach (IBehaviourApplicator candidate in controller.Values)
                {
                    candidate.UpdateWeighting(agent, time);
                }
            }

            return true;
        }

        public void Update(IAgentService agent, float time)
        {
            if (queue.HasCandidates())
            {
                BehaviourType behaviourType = queue.GetHighest();

                if (behaviourType != BehaviourType.Null)
                {
                    currentController = behaviourType;

                    activeControllerChanged = previousController != BehaviourType.Null
                        && previousController != currentController;

                    if (activeControllerChanged)
                    {
                        agent.Reset();
                    }

                    controller[currentController].Manage(agent, time);
                }
                else
                {
                    // Nothing outranked the starting weight, so send the agent home.
                    //
                    // Every step here was previously dereferenced blind, on the path that runs
                    // precisely when an agent is idle -- AgentService only arbitrates when
                    // HasAction() is false, and the action state is null exactly then. A
                    // homeless agent had no house to read either. There is nowhere to record a
                    // goal in either case, so there is nothing to do but leave the agent where
                    // it is rather than throw.
                    var processState = agent.GetActionProcessor()?.GetActionProcessState();
                    var home = agent.GetOwnershipService()?.GetBuilding(Civil.Building.BUILDING_TYPE.HOUSE);

                    if (processState != null && home != null)
                        processState.SetActionLocation(new ActionLocation(home.GetEntrance()));
                }

                previousController = currentController;
            }
        }
    }
}
