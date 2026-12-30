using System;

namespace BardTreeLtd.Shared.Pause
{
    public class PauseService : IPauseService
    {
        bool isPaused;
        float timer;

        public event Action<bool> OnPauseUpdate;

        public PauseService()
        {
        }

        public bool IsPaused()
        {
            return isPaused;
        }

        public bool SetPaused(bool value)
        {
            isPaused = value;
            
            if (OnPauseUpdate != null)
                OnPauseUpdate(value);

            return true;
        }

        public float GetTimer()
        {
            return timer;
        }
    }
}
