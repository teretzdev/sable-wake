using BardTreeLtd.SaveSystem;
using BardTreeLtd.Shared.Timing;
using System;
using UnityEngine;

namespace BardTreeLtd.Integrations.Shared.Save
{
    [DisallowMultipleComponent]
    public sealed class TimeSaveParticipant : SaveParticipantBehaviour<TimeSaveParticipant.TimeSaveState>
    {
        const string ParticipantSaveKey = "shared.time";

        public override string SaveKey => ParticipantSaveKey;

        public override TimeSaveState CaptureTypedState(ISaveContext context)
        {
            var timeService = context.GetService<ITimeService>();
            if (timeService == null)
            {
                Debug.LogWarning($"{nameof(TimeSaveParticipant)} could not resolve {nameof(ITimeService)}.", this);
                return null;
            }

            return new TimeSaveState
            {
                timeOfDay = timeService.GetTimeOfDay(),
                day = timeService.GetDay(),
            };
        }

        public override void RestoreTypedState(TimeSaveState state, ISaveContext context)
        {
            if (state == null)
                return;

            var timeService = context.GetService<ITimeService>();
            if (timeService == null)
            {
                Debug.LogWarning($"{nameof(TimeSaveParticipant)} could not resolve {nameof(ITimeService)} during restore.", this);
                return;
            }

            timeService.SetState(state.timeOfDay, state.day);
        }

        [Serializable]
        public sealed class TimeSaveState
        {
            public float timeOfDay;
            public int day;
        }
    }
}
