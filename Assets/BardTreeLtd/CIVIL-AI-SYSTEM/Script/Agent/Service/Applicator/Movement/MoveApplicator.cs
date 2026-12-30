using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.CivilAiSystem.Common.Objects;
using BardTreeLtd.Shared.Pause;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent.Applicator
{
    public class MoveApplicator : IMoveApplicator
    {
        IAgentService agent;
        [SerializeReference] INavMeshAgent navAgent;
        [SerializeReference] IMountInteractionService mountInteractionService;
        float? setUpSpeed;

        public MoveApplicator(IAgentService agent)
        {
            this.agent = agent;
            navAgent = SettingsLoader.LoadNavMeshAgent(agent.gameObject);
        }

        public MoveApplicator(GameObject agent)
        {
            navAgent = SettingsLoader.LoadNavMeshAgent(agent);
            navAgent.Disable();
        }

        public bool Stop()
        {
            if (agent != null)
            {
                var animationService = agent.GetApplicatorService().GetAnimationService();
                animationService.UpdateLocomotion(new LocomotionState(moving: false, turnRate: 0f));
            }

            navAgent.SetStopped(true);

            return true;
        }

        public bool MoveTo(Vector3 position)
        {
            navAgent.SetStopped(false);

            if (agent != null)
            {
                var animationService = agent.GetApplicatorService().GetAnimationService();
                animationService.UpdateLocomotion(new LocomotionState(!navAgent.IsStopped(), turnRate: 0f));
            }

            if (mountInteractionService == null)
            {
                navAgent.SetDestination(position);
                return true;
            }

            mountInteractionService.MoveTo(position);
            return true;
        }

        public bool DoesCurrentNavAgentGoalMatch(Vector3 goal)
        {
            return goal == navAgent.GetGoal();
        }

        public bool Teleport(Vector3 position)
        {
            navAgent.Warp(position);
            return true;
        }

        public bool HasMount()
        {
            return mountInteractionService != null;
        }

        public bool IsMoving()
        {
            if (mountInteractionService != null)
                return false;

            return !navAgent.IsStopped();
        }

        public void RegisterMountInteractionService(IMountInteractionService mountInteractionService)
        {
            this.mountInteractionService = mountInteractionService;
        }

        public void DeregisterMountInteractionService()
        {
            this.mountInteractionService = null;
        }

        public IMountInteractionService GetMountInteractionService() { return mountInteractionService; }

        public void RegisterPauseService(IPauseService pauseService)
        {
            pauseService.OnPauseUpdate += ProcessPause;
        }

        private void ProcessPause(bool value)
        {
            if (value)
            {
                Stop();
                return;
            }

            if (agent == null)
                return;

            var goal = agent.GetAgentState()?.GetActionProcess()?.GetGoalLocation();

            if (!goal.HasValue)
                return;

            if (mountInteractionService != null)
            {
                mountInteractionService.MoveTo(goal.Value);
                return;
            }

            navAgent.SetStopped(false);
            MoveTo(goal.Value);
        }

        public void EnableNavAgent()
        {
            navAgent.Enable();
        }

        public void DisableNavAgent()
        {
            navAgent.Disable();
        }

        public float GetRemainingDistance()
        {
            if(mountInteractionService != null)
                return mountInteractionService.GetRemainingDistance();

            return navAgent.RemainingDistance();
        }

        public float GetNormalizedSpeed()
        {
            if (mountInteractionService != null)
                return 0f;

            // A stopped agent is not walking, whatever residual velocity the nav agent still
            // reports. This read the raw velocity, so an agent whose transform was being
            // driven by something other than navigation -- a seat blending it into a chair --
            // reported itself as moving, the locomotion blend played a walk underneath the
            // transition, and the feet slid.
            if (navAgent.IsStopped())
                return 0f;

            float maxSpeed = navAgent.GetSpeed();
            if (maxSpeed <= 0f)
                return 0f;

            return Mathf.Clamp01(navAgent.GetVelocity().magnitude / maxSpeed);
        }

        public bool IsNavigationStopped()
        {
            if (mountInteractionService != null)
                return true;

            return navAgent.IsStopped();
        }

        public float GetStoppingDistance()
        {
            return navAgent.GetStoppingDistance();
        }

        public void SetSpeedOverride(float? metresPerSecond)
        {
            if (metresPerSecond.HasValue)
            {
                setUpSpeed ??= navAgent.GetSpeed();
                navAgent.SetSpeed(metresPerSecond.Value);
                return;
            }

            if (!setUpSpeed.HasValue)
                return;

            navAgent.SetSpeed(setUpSpeed.Value);
            setUpSpeed = null;
        }
    }
}
