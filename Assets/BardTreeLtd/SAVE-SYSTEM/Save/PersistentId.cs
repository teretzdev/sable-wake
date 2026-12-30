using System;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BardTreeLtd.SaveSystem
{
    [DisallowMultipleComponent]
    public sealed class PersistentId : MonoBehaviour, IPersistentObject
    {
        [SerializeField] string persistentId;
        string registeredId;

        public string Id => persistentId;

        string IPersistentObject.PersistentId => persistentId;

        public bool HasValue => !string.IsNullOrWhiteSpace(persistentId);

        public bool TrySetPersistentId(string value)
        {
            value = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            if (string.IsNullOrWhiteSpace(value))
                return false;

            if (string.Equals(persistentId, value, StringComparison.Ordinal))
                return true;

            if (!string.IsNullOrWhiteSpace(persistentId) && Application.isPlaying)
            {
                Debug.LogWarning($"PersistentId on '{name}' is already assigned and cannot be changed without clearing the component.", this);
                return false;
            }

            Unregister();
            persistentId = value;
            Register();
            MarkDirty();
            return true;
        }

        public void ClearPersistentId()
        {
            Unregister();
            persistentId = null;
            registeredId = null;
            MarkDirty();
        }

        void Reset()
        {
            EnsurePersistentId();
        }

        void OnEnable()
        {
            Register();
        }

        void OnDisable()
        {
            Unregister();
        }

        void OnValidate()
        {
            EnsurePersistentId();
            Register();
        }

        void EnsurePersistentId()
        {
            if (!string.IsNullOrWhiteSpace(persistentId))
                return;

#if UNITY_EDITOR
            if (Application.isPlaying)
                return;

            persistentId = GUID.Generate().ToString();
            MarkDirty();
#endif
        }

        void Register()
        {
            if (string.IsNullOrWhiteSpace(persistentId))
            {
                Unregister();
                return;
            }

            if (!string.IsNullOrWhiteSpace(registeredId) && !string.Equals(registeredId, persistentId, StringComparison.Ordinal))
                PersistentObjectRegistry.Shared.Unregister(this, registeredId);

            PersistentObjectRegistry.Shared.Register(this);
            registeredId = persistentId;
        }

        void Unregister()
        {
            if (string.IsNullOrWhiteSpace(registeredId))
                return;

            PersistentObjectRegistry.Shared.Unregister(this, registeredId);
            registeredId = null;
        }

        void MarkDirty()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                EditorUtility.SetDirty(this);
#endif
        }
    }
}
