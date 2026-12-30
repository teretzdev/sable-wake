using UnityEngine;
using UnityEngine.AI;

namespace BardTreeLtd.CivilAiSystem.Common.Objects
{
    public class UnityNavMeshAgent : INavMeshAgent
    {
        static readonly Vector3[] EmptyPathNodes = new Vector3[0];
        NavMeshAgent agent;

        public void Setup(GameObject npc, float speed, float speedOffset, float angularSpeed, float acceleration, float stoppingDistance)
        {
            agent = npc.GetComponent<NavMeshAgent>() != null ? npc.GetComponent<NavMeshAgent>() : npc.AddComponent<NavMeshAgent>();
            agent.speed = speed + speedOffset;
            agent.angularSpeed = angularSpeed;
            agent.acceleration = acceleration;
            agent.stoppingDistance = stoppingDistance;
        }

        public float RemainingDistance()
        {
            if (!CanQueryAgent())
                return 0f;

            return agent.remainingDistance;
        }

        public void AvoidancePriority(int value)
        {
            if (agent == null)
                return;

            agent.avoidancePriority = value;
        }

        /// <summary>
        /// Places the agent at <paramref name="position"/>, on or off the mesh.
        /// </summary>
        /// <remarks>
        /// Deliberately not behind CanUseNavMeshAgent. Warp is the call that puts an agent
        /// somewhere and re-associates it with the mesh, so requiring isOnNavMesh first made
        /// every teleport of an agent that was already off it -- one sitting on a chair, most
        /// obviously -- a silent no-op, and the agent was then dropped onto whatever mesh
        /// point happened to be nearest when its component came back.
        ///
        /// The other INavMeshAgent implementations both place the agent unconditionally; this
        /// one was the outlier.
        /// </remarks>
        public void Warp(Vector3 position)
        {
            if (agent == null)
                return;

            if (agent.enabled && agent.isActiveAndEnabled)
            {
                agent.Warp(position);
                return;
            }

            // A disabled component cannot be warped at all, and Unity logs if you try. Moving
            // the transform keeps the placement rather than losing it outright, so the agent
            // is in the right place whenever it is switched back on.
            agent.transform.position = position;
        }

        public void SetDestination(Vector3 position)
        {
            if (!CanUseNavMeshAgent())
                return;

            agent.destination = position;
            return;
        }

        public Vector3[] GetPathNodes()
        {
            if (!CanQueryAgent())
                return EmptyPathNodes;

            return agent.path.corners;
        }

        public bool IsStopped()
        {
            if (!CanQueryAgent())
                return true;

            return agent.isStopped;
        }

        public void SetStopped(bool value)
        {
            if (!CanUseNavMeshAgent())
                return;

            agent.isStopped = value;
        }

        public bool HasPath()
        {
            if (!CanQueryAgent())
                return false;

            return agent.hasPath;
        }

        public Vector3 GetGoal()
        {
            if (!CanQueryAgent())
                return agent != null ? agent.transform.position : Vector3.zero;

            return agent.destination;
        }

        public void Enable()
        {
            if (agent == null)
                return;

            agent.enabled = true;
        }

        public void Disable()
        {
            if (agent == null)
                return;

            agent.enabled = false;
        }

        public Vector3 GetVelocity()
        {
            if (!CanQueryAgent())
                return Vector3.zero;

            return agent.velocity;
        }

        public float GetSpeed()
        {
            return agent != null ? agent.speed : 0f;
        }

        public void SetSpeed(float speed)
        {
            if (agent != null)
                agent.speed = speed;
        }

        public float GetStoppingDistance()
        {
            return agent != null ? agent.stoppingDistance : 0f;
        }

        bool CanQueryAgent()
        {
            return agent != null && agent.enabled && agent.isActiveAndEnabled && agent.isOnNavMesh;
        }

        bool CanUseNavMeshAgent()
        {
            return agent != null && agent.enabled && agent.isActiveAndEnabled && agent.isOnNavMesh;
        }
    }
}
