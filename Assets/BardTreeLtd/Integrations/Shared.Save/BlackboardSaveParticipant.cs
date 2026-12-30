using BardTreeLtd.SaveSystem;
using BardTreeLtd.Shared.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.Integrations.Shared.Save
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PersistentId))]
    public sealed class BlackboardSaveParticipant : SaveParticipantBehaviour<BlackboardSaveParticipant.BlackboardSaveState>
    {
        const string SaveKeyPrefix = "blackboard:";

        PersistentId persistentId;
        IAgentService agentService;

        public override string SaveKey => TryGetPersistentId(out var id)
            ? $"{SaveKeyPrefix}{id.Id}"
            : string.Empty;

        public override BlackboardSaveState CaptureTypedState(ISaveContext context)
        {
            var targetAgentService = GetAgentService();
            var blackboard = targetAgentService?.GetBlackboardService();
            if (blackboard == null)
            {
                Debug.LogWarning($"{nameof(BlackboardSaveParticipant)} on '{name}' could not find an {nameof(IAgentService)} blackboard.", this);
                return null;
            }

            var scopes = BlackboardScopeCatalog.GetScopes(context.GetService<IBlackboardScopeRegistry>());
            var snapshots = new List<BlackboardValueSnapshot>();

            for (var i = 0; i < scopes.Length; i++)
            {
                var scopedSnapshots = blackboard.GetSnapshot(scopes[i]);
                if (scopedSnapshots == null || scopedSnapshots.Length == 0)
                    continue;

                snapshots.AddRange(scopedSnapshots.Where(entry => entry != null));
            }

            return new BlackboardSaveState
            {
                snapshots = snapshots
                    .OrderBy(entry => (int)entry.scope)
                    .ThenBy(entry => entry.key, StringComparer.Ordinal)
                    .ToArray(),
            };
        }

        public override void RestoreTypedState(BlackboardSaveState state, ISaveContext context)
        {
            var targetAgentService = GetAgentService();
            var blackboard = targetAgentService?.GetBlackboardService();
            if (blackboard == null || state == null)
                return;

            var scopes = BlackboardScopeCatalog.GetScopes(context.GetService<IBlackboardScopeRegistry>());
            for (var i = 0; i < scopes.Length; i++)
                blackboard.ClearScope(scopes[i]);

            var snapshots = state.snapshots ?? Array.Empty<BlackboardValueSnapshot>();
            for (var i = 0; i < snapshots.Length; i++)
                ApplySnapshot(blackboard, snapshots[i]);
        }

        IAgentService GetAgentService()
        {
            if (agentService != null)
                return agentService;

            agentService = GetComponents<MonoBehaviour>().OfType<IAgentService>().FirstOrDefault();
            return agentService;
        }

        bool TryGetPersistentId(out PersistentId id)
        {
            id = persistentId != null ? persistentId : persistentId = GetComponent<PersistentId>();
            if (id != null && id.HasValue)
                return true;

            Debug.LogWarning($"{nameof(BlackboardSaveParticipant)} on '{name}' requires a valid {nameof(PersistentId)}.", this);
            return false;
        }

        static void ApplySnapshot(IBlackboardService blackboard, BlackboardValueSnapshot snapshot)
        {
            if (blackboard == null || snapshot == null || string.IsNullOrWhiteSpace(snapshot.key))
                return;

            switch (snapshot.valueType)
            {
                case BlackboardValueType.Bool:
                    blackboard.SetBool(snapshot.scope, snapshot.key, snapshot.boolValue);
                    return;
                case BlackboardValueType.Int:
                    blackboard.SetInt(snapshot.scope, snapshot.key, snapshot.intValue);
                    return;
                case BlackboardValueType.Float:
                    blackboard.SetFloat(snapshot.scope, snapshot.key, snapshot.floatValue);
                    return;
                case BlackboardValueType.String:
                    blackboard.SetString(snapshot.scope, snapshot.key, snapshot.stringValue);
                    return;
            }
        }

        [Serializable]
        public sealed class BlackboardSaveState
        {
            public BlackboardValueSnapshot[] snapshots = Array.Empty<BlackboardValueSnapshot>();
        }
    }
}
