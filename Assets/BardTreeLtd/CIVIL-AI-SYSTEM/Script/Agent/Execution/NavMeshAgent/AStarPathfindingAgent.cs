#if CAS_ASTAR_EXISTS

using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Objects
{
    public class AStarPathfindingAgent : INavMeshAgent, IExactDestinationNavMeshAgent
    {
        Pathfinding.AIPath agent;

        // Held on the wrapper as well as on the component so the preference survives being set
        // before Setup has run -- the AIPath does not exist until then.
        bool continueToExactDestination = true;
        bool authoredEnableRotation = true;

        public void Setup(GameObject npc, float speed, float speedOffset, float angularSpeed, float acceleration, float stoppingDistance)
        {
            agent = npc.GetOrAddComponent<Pathfinding.AIPath>();
            agent.maxSpeed = speed + speedOffset;
            agent.rotationSpeed = angularSpeed;
            agent.maxAcceleration = acceleration;
            agent.slowdownDistance = stoppingDistance;
            agent.endReachedDistance = stoppingDistance;
            authoredEnableRotation = agent.enableRotation;
            ApplyContinueToExactDestination();
        }

        /// <summary>
        /// Chooses what AIPath does once it reaches the end of its path.
        /// </summary>
        /// <remarks>
        /// AIPath paths to the point on the graph nearest the destination and, in its default
        /// Stop mode, ends movement there. Any gap between that node and the requested goal --
        /// off-graph goals, a coarse graph, a goal between nodes -- is a gap the agent never
        /// closes, while the arrival check measures the real distance to the goal. Continuing
        /// to the exact destination closes it.
        /// </remarks>
        public void SetContinueToExactDestination(bool value)
        {
            continueToExactDestination = value;
            ApplyContinueToExactDestination();
        }

        void ApplyContinueToExactDestination()
        {
            if (agent == null)
                return;

            agent.whenCloseToDestination = continueToExactDestination
                ? Pathfinding.CloseToDestinationMode.ContinueToExactDestination
                : Pathfinding.CloseToDestinationMode.Stop;
        }

        public float RemainingDistance()
        {
            return agent.remainingDistance;
        }

        public void AvoidancePriority(int value)
        {
            // This is not supported/needed
        }

        public void Warp(Vector3 position)
        {
            agent.Teleport(position);
        }

        public void SetDestination(Vector3 position)
        {
            agent.destination = position;
            return;
        }

        public Vector3[] GetPathNodes()
        {
            return new Vector3[0];
        }

        public float GetRemainingDistance()
        {
            return agent.remainingDistance;
        }

        public bool IsStopped()
        {
            return agent.isStopped;
        }

        public void SetStopped(bool value)
        {
            agent.isStopped = value;
            // A stopped AIPath still turns towards its decaying velocity, undoing any facing applied after the stop.
            agent.enableRotation = !value && authoredEnableRotation;
        }

        public bool HasPath()
        {
            return agent.hasPath;
        }

        public Vector3 GetGoal()
        {
            return agent.destination;
        }

        public void Enable()
        {
            agent.enabled = true;
        }

        public void Disable()
        {
            agent.enabled = false;
        }

        public Vector3 GetVelocity()
        {
            return agent.velocity;
        }

        public float GetSpeed()
        {
            return agent.maxSpeed;
        }

        public void SetSpeed(float speed)
        {
            agent.maxSpeed = speed;
        }

        public float GetStoppingDistance()
        {
            return agent.endReachedDistance;
        }
    }
}
#endif