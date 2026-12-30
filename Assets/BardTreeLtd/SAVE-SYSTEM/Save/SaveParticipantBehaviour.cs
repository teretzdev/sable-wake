using System;
using UnityEngine;

namespace BardTreeLtd.SaveSystem
{
    public abstract class SaveParticipantBehaviour<TState> : MonoBehaviour, ISaveParticipant
        where TState : class
    {
        public abstract string SaveKey { get; }

        public virtual int Version => 1;

        public virtual SaveRestorePhase RestorePhase => SaveRestorePhase.CoreState;

        public Type StateType => typeof(TState);

        public object CaptureState(ISaveContext context)
        {
            return CaptureTypedState(context);
        }

        public void RestoreState(object state, ISaveContext context)
        {
            RestoreTypedState(state as TState, context);
        }

        public abstract TState CaptureTypedState(ISaveContext context);
        public abstract void RestoreTypedState(TState state, ISaveContext context);
    }
}
