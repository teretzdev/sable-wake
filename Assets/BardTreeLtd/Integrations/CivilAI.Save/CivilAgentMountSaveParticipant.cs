using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using BardTreeLtd.SaveSystem;
using System;
using UnityEngine;

namespace BardTreeLtd.Integrations.CivilAI.Save
{
    // PostRestore, so the seat has the last word on where a sitter sits: it lands after
    // TransformSaveParticipant, whose saved parent path cannot be trusted for a seat.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PersistentId))]
    public sealed class CivilAgentMountSaveParticipant : SaveParticipantBehaviour<CivilAgentMountSaveParticipant.MountSaveState>
    {
        const string SaveKeyPrefix = "civil-agent-mount:";

        PersistentId persistentId;

        public override SaveRestorePhase RestorePhase => SaveRestorePhase.PostRestore;

        public override string SaveKey => TryGetPersistentId(out var id)
            ? SaveKeyPrefix + id.Id
            : string.Empty;

        public override MountSaveState CaptureTypedState(ISaveContext context)
        {
            var seat = GetMountedSeat();

            if (seat == null)
                return null;

            var seatId = GetPersistentId(seat.gameObject);

            if (string.IsNullOrEmpty(seatId))
            {
                Debug.LogWarning(
                    $"'{name}' is mounted on '{seat.gameObject.name}', which has no PersistentId, so the mount "
                    + "cannot be saved. Seats get one from CivilAISaveSetupUtility once they have run Start.",
                    this);
                return null;
            }

            return new MountSaveState { seatPersistentId = seatId };
        }

        public override void RestoreTypedState(MountSaveState state, ISaveContext context)
        {
            if (string.IsNullOrWhiteSpace(state?.seatPersistentId))
                return;

            var agent = GetComponent<IAgentService>();

            if (agent == null)
                return;

            var seat = context.Resolve<ISeatService>(state.seatPersistentId);

            if (seat == null)
            {
                Debug.LogWarning(
                    $"'{name}' was saved sitting in seat '{state.seatPersistentId}', which is not in the scene. "
                    + "The agent is left standing.",
                    this);
                return;
            }

            if (GetMountedSeat() == seat)
                return;

            if (seat.InUse())
            {
                Debug.LogWarning(
                    $"'{name}' was saved sitting in '{seat.gameObject.name}', but something else is in it now. "
                    + "The agent is left standing.",
                    this);
                return;
            }

            seat.Use(agent);
        }

        ISeatService GetMountedSeat()
        {
            return GetComponent<IAgentService>()
                ?.GetApplicatorService()
                ?.GetMoveApplicator()
                ?.GetMountInteractionService()
                ?.GetSeatService();
        }

        static string GetPersistentId(GameObject target)
        {
            var id = target != null ? target.GetComponent<PersistentId>() : null;
            return id != null && id.HasValue ? id.Id : null;
        }

        bool TryGetPersistentId(out PersistentId id)
        {
            id = persistentId != null ? persistentId : persistentId = GetComponent<PersistentId>();
            return id != null && id.HasValue;
        }

        [Serializable]
        public sealed class MountSaveState
        {
            public string seatPersistentId;
        }
    }
}
