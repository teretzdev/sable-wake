using BardTreeLtd.Shared.Pause;

namespace BardTreeLtd.Shared.Timing
{
    public interface ITimerService : IPauseable
    {
        void Start();

        void Stop();

        float GetTime();

        void SetTime(float value);
    }
}
