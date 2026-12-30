using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.Shared.Utils.Base.Unity;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.Shared.Timing;
using BardTreeLtd.Shared.Pause;
using System.Collections;
using UnityEngine;
using System.Linq;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public class DynamicAnimationService : IDynamicService
    {
        IAnimationPlaybackDriver driver;
        ITimerService timerService;
        EnumeratorService enumeratorService;
        IPauseService pauseService;

        AnimationLayerHandle layer = AnimationLayerHandle.None;
        float? secondsLeftOnAnimation;

        public DynamicAnimationService(IPauseService pauseService)
        {
            this.pauseService = pauseService;
        }

        public bool Setup(IAnimationPlaybackDriver driver)
        {
            this.driver = driver;
            return driver != null;
        }

        public void Run(AnimationClip[] clips, LENGTH_ENFORCEMENT_MODE enforcement = LENGTH_ENFORCEMENT_MODE.FREE, bool ignorePause = false, bool holdLastPose = false)
        {
            Run(clips, null, enforcement, ignorePause, holdLastPose);
        }

        public void Run(AnimationClip[] clips, string layerName, LENGTH_ENFORCEMENT_MODE enforcement = LENGTH_ENFORCEMENT_MODE.FREE, bool ignorePause = false, bool holdLastPose = false)
        {
            if (driver == null)
                return;

            if (enumeratorService != null)
                enumeratorService.CleanUp();

            timerService = new TimerService();

            if (pauseService != null)
                timerService.RegisterPauseService(pauseService);

            layer = driver.ResolveLayer(layerName);

            enumeratorService = EnumeratorService.Create(AnimationSetUpdate(clips, enforcement, ignorePause, holdLastPose));
            enumeratorService.StartProcess();
            timerService.Start();
        }

        public void RegisterPauseService(IPauseService pauseService)
        {
            this.pauseService = pauseService;
            pauseService.OnPauseUpdate += OnPause;
        }

        IEnumerator AnimationSetUpdate(AnimationClip[] clips, LENGTH_ENFORCEMENT_MODE enforcement, bool ignorePause, bool holdLastPose)
        {
            var total = clips.Sum(entry => entry.length);
            var elapsed = 0f;

            foreach (AnimationClip clip in clips)
            {
                if (!ignorePause && pauseService?.IsPaused() == true)
                    yield return new WaitUntil(() => !pauseService.IsPaused());

                driver.Play(layer, clip, 0f);

                secondsLeftOnAnimation = total - elapsed;
                elapsed += clip.length;

                yield return new WaitForSeconds(clip.length);
            }

            switch (enforcement)
            {
                case LENGTH_ENFORCEMENT_MODE.LOOP:
                    yield return AnimationSetUpdate(clips, enforcement, ignorePause, holdLastPose);
                    break;
            }

            // Releasing here made an agent blend back towards standing between sitting down and
            // its seated idle.
            if (holdLastPose)
                driver.Hold(layer);
            else
                driver.Release(layer, 0f);

            secondsLeftOnAnimation = null;
            Stop();
            yield return null;
        }

        public bool IsRunning()
        {
            return enumeratorService != null && enumeratorService.IsRunning();
        }

        public void Stop()
        {
            if (enumeratorService != null)
                enumeratorService.CleanUp();

            enumeratorService = null;

            if (timerService != null)
            {
                timerService.Stop();
                timerService = null;
            }
        }

        public void Cancel()
        {
            Stop();
            driver?.Release(layer, 0f);
            secondsLeftOnAnimation = null;
        }

        public float? CurrentTimeLeft()
        {
            return secondsLeftOnAnimation;
        }

        public float GetCurrentTime()
        {
            return timerService == null ? 0f : timerService.GetTime();
        }

        void OnPause(bool value)
        {
            driver?.SetPaused(value);
        }
    }
}
