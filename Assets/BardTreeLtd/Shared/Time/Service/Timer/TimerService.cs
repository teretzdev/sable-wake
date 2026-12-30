using BardTreeLtd.Shared.Pause;
using BardTreeLtd.Shared.Utils.Base.Unity;
using System.Collections;
using UnityEngine;

namespace BardTreeLtd.Shared.Timing
{
    public class TimerService : ITimerService
    {
        float time;
        private EnumeratorService enumeratorService;
        IPauseService pauseService;

        public TimerService()
        {
            time = 0;
        }

        public void Start()
        {
            if (enumeratorService != null)
                enumeratorService.CleanUp();

            enumeratorService = EnumeratorService.Create(TimerLoop());
            enumeratorService.StartProcess();
        }

        public void Stop()
        {
            if (enumeratorService != null)
                enumeratorService.CleanUp();

            enumeratorService = null;
        }

        public float GetTime()
        {
            return time;
        }

        public void SetTime(float value)
        {
            time = Mathf.Max(0f, value);
        }


        IEnumerator TimerLoop()
        {
            while (true)
            {
                if (pauseService?.IsPaused() == true)
                    yield return new WaitUntil(() => !pauseService.IsPaused());

                time += Time.deltaTime;
                yield return null;
            };
        }

        public void RegisterPauseService(IPauseService pauseService)
        {
            this.pauseService = pauseService;
        }
    }
}
