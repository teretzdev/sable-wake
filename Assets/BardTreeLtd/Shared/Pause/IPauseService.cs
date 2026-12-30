using System;

namespace BardTreeLtd.Shared.Pause
{
    public interface IPauseService
    {
        bool IsPaused();

        bool SetPaused(bool value);

        float GetTimer();

        event Action<bool> OnPauseUpdate;
    }
}
