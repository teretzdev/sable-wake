using BardTreeLtd.Shared.Pause;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent.Applicator
{
    public interface ILookApplicator : IPauseable
    {
        void Start(Vector3 lookAtPoint, bool ignorePause = false);

        void Stop();

        bool IsRunning();
    }
}