using BardTreeLtd.CivilAiSystem.Animation;
using System.Collections;
using UnityEngine;
using BardTreeLtd.Shared.Utils.Base.Unity;
using BardTreeLtd.Shared.Pause;

namespace BardTreeLtd.CivilAiSystem.Agent.Applicator
{
    public class LookApplicator : ILookApplicator
    {
        IAgentService agent;
        EnumeratorService enumeratorService;
        IPauseService pauseService;

        public LookApplicator(IAgentService agentService)
        {
            agent = agentService;
        }

        public void Start(Vector3 lookAtPoint, bool ignorePause = false)
        {
            if (enumeratorService != null)
                enumeratorService.CleanUp();

            enumeratorService = EnumeratorService.Create(RotationSmoothing(lookAtPoint, ignorePause));
            enumeratorService.StartProcess();
        }

        public void RegisterPauseService(IPauseService pauseService)
        {
            this.pauseService = pauseService;
        }

        public void Stop()
        {
            if (enumeratorService != null)
                enumeratorService.CleanUp();

            enumeratorService = null;
        }

        

        public bool IsRunning()
        {
            if(enumeratorService == null)
                return false;

            return enumeratorService.IsRunning();
        }


        IEnumerator RotationSmoothing(Vector3 lookAt, bool ignorePause = false)
        {
            var direction = lookAt - agent.transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude <= Mathf.Epsilon)
            {
                Stop();
                yield break;
            }

            var targetRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            var animationService = agent.GetApplicatorService().GetAnimationService();
            var angle = Quaternion.Angle(agent.transform.rotation, targetRotation);

            if (angle > 1f)
            {
                var startRotation = agent.transform.rotation;
                var duration = Mathf.Clamp(angle / 360f, 0.1f, 0.6f);
                var elapsed = 0f;

                // Constant because the slerp below covers the whole turn at a fixed rate.
                var turnRate = Vector3.SignedAngle(agent.transform.forward, direction.normalized, Vector3.up) / duration;

                while (elapsed < duration)
                {
                    if (!ignorePause && pauseService?.IsPaused() == true)
                        yield return new WaitUntil(() => !pauseService.IsPaused());

                    elapsed += Time.deltaTime;
                    var t = Mathf.Clamp01(elapsed / duration);
                    agent.transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);
                    animationService.UpdateLocomotion(new LocomotionState(moving: false, turnRate: turnRate));

                    yield return null;
                }

                agent.transform.rotation = targetRotation;
            }

            animationService.UpdateLocomotion(new LocomotionState(turnRate: 0f));
            Stop();

            yield return null;
        }

    }
}
