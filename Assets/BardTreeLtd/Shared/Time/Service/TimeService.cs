using BardTreeLtd.Shared.Timing;
using BardTreeLtd.Shared.Utils.Base.Unity;
using System.Collections;
using UnityEngine;

namespace BardTreeLtd.Shared.Timing
{
    public class TimeService : ITimeService
    {
        /// <summary>Time of day a world opens at when nothing has configured one.</summary>
        /// <remarks>
        /// Matches CivilAIModuleSettings' own default, so a module that fails to supply a start
        /// time gets the same 08:00 opening as one that does rather than a second, different
        /// answer. Modules configure this through SetState -- CivilAIModuleRegistrar passes
        /// startTime and startDay straight from its settings before calling Start.
        /// </remarks>
        public const float DefaultStartTime = 800f;

        public const int DefaultStartDay = 0;

        float worldTimeInDay = 2400;
        float currentTime = 0;
        int day = 0;
        bool hasState;

        private EnumeratorService enumeratorService;

        public void Start()
        {
            if (!hasState)
            {
                // TODO: synchronize currentTime/day with the timer service once the canonical
                // timer contract exposes the required start state. Until then the module's
                // configured start (via SetState) is the only source, and this is the fallback
                // for when nothing supplied one.
                //
                // This used to seed 2400, which is the END of a day, not the start of one: the
                // first tick pushed it past the day length and a fresh world rolled straight
                // into day 1 at time zero.
                currentTime = DefaultStartTime;
                day = DefaultStartDay;

                hasState = true;
            }

            if (enumeratorService != null)
                enumeratorService.CleanUp();

            enumeratorService = EnumeratorService.Create(Process());
            enumeratorService.StartProcess();
        }

        public void Stop() 
        { 
            if (enumeratorService != null)
                enumeratorService.CleanUp();
        }

        IEnumerator Process()
        {
            while (true)
            {
                currentTime += Time.deltaTime;

                if (currentTime > worldTimeInDay)
                {
                    day++;
                    currentTime = 0;
                }

                yield return null;
            }
        }

        public float GetTimeOfDay()
        {
            return currentTime;
        }

        public int GetDay()
        {
            return day;
        }

        public void SetState(float timeOfDay, int restoredDay)
        {
            currentTime = Mathf.Clamp(timeOfDay, 0, worldTimeInDay);
            day = Mathf.Max(0, restoredDay);
            hasState = true;
        }

    }
}
