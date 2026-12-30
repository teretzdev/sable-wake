#if CAS_AGENTNAV_EXISTS

using UnityEngine;
using ProjectDawn.Navigation.Hybrid;
using ProjectDawn.Navigation;

namespace BardTreeLtd.CivilAiSystem.Common.Objects
{
    public class AgentNavigationAgent : INavMeshAgent
    {
        AgentAuthoring agent;
        AgentCylinderShapeAuthoring agentCylinderShape;
        AgentAvoidAuthoring agentAvoidAuthoring;
        AgentNavMeshAuthoring agentNavigationPathing;

        bool isPaused = false;

        public void Setup(GameObject npc, float speed, float speedOffset, float angularSpeed, float acceleration, float stoppingDistance)
        {
            agent = npc.GetComponent<AgentAuthoring>() != null 
                ? npc.GetComponent<AgentAuthoring>() 
                : npc.AddComponent<AgentAuthoring>();

            agentCylinderShape = npc.GetComponent<AgentCylinderShapeAuthoring>() != null
                ? npc.GetComponent<AgentCylinderShapeAuthoring>()
                : npc.AddComponent<AgentCylinderShapeAuthoring>();

            agentAvoidAuthoring = npc.GetComponent<AgentAvoidAuthoring>() != null
                ? npc.GetComponent<AgentAvoidAuthoring>()
                : npc.AddComponent<AgentAvoidAuthoring>();

            agentNavigationPathing = npc.GetComponent<AgentNavMeshAuthoring>() != null
                ? npc.GetComponent<AgentNavMeshAuthoring>()
                : npc.AddComponent<AgentNavMeshAuthoring>();

            AgentLocomotion agentSteering = new AgentLocomotion();
            new AgentCollider();

            agentSteering.Speed = speed + speedOffset;
            agentSteering.AngularSpeed = angularSpeed;
            agentSteering.Acceleration = acceleration;
            agentSteering.StoppingDistance = stoppingDistance;
            agentSteering.AutoBreaking = true;

            agent.EntityLocomotion = agentSteering;
        }

        public float RemainingDistance()
        {
            return agent.EntityBody.RemainingDistance;
        }

        public void AvoidancePriority(int value)
        {
            // This is not supported/needed
        }

        public void Warp(Vector3 position)
        {
            agent.SetDestination(position);
            agent.transform.position = position;   
        }

        public void SetDestination(Vector3 position)
        {
            isPaused = false;
            agent.SetDestination(position);
            return;
        }

        public Vector3[] GetPathNodes()
        {
            return new Vector3[0];
        }

        public bool IsStopped()
        {
            return agent.EntityBody.IsStopped;
        }

        public void SetStopped(bool value)
        {
            if(value)
            {
                agent.EntityBody.Stop();
            }
            else
            {
                if (isPaused != value)
                {
                    Debug.Log("IsStopped Trigger new destination");
                    agent.SetDestination(agent.EntityBody.Destination);
                }
            }

            if(isPaused != value)
            {
                isPaused = value;
            }
        }

        public bool HasPath()
        {
            return !(agent.EntityBody.IsStopped 
                && (agentNavigationPathing.EntityPath.State == NavMeshPathState.FinishedFullPath
                || agentNavigationPathing.EntityPath.State == NavMeshPathState.FinishedPartialPath));
        }

        public Vector3 GetGoal()
        {
            return agent.EntityBody.Destination;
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
            return agent.EntityBody.Velocity;
        }

        public float GetSpeed()
        {
            return agent.EntityLocomotion.Speed;
        }

        public float GetStoppingDistance()
        {
            return agent.EntityLocomotion.StoppingDistance;
        }
    }
}
#endif