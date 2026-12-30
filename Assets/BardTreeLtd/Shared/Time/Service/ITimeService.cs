using System;

namespace BardTreeLtd.Shared.Timing
{
    public interface ITimeService
    {
        void Start();
        void Stop();
        float GetTimeOfDay();
        int GetDay();
        void SetState(float timeOfDay, int day);
    }
}
