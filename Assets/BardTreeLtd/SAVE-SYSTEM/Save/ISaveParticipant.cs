using System;

namespace BardTreeLtd.SaveSystem
{
    public interface ISaveParticipant
    {
        string SaveKey { get; }
        int Version { get; }
        SaveRestorePhase RestorePhase { get; }
        Type StateType { get; }

        object CaptureState(ISaveContext context);
        void RestoreState(object state, ISaveContext context);
    }
}
