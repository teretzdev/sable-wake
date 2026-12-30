using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BardTreeLtd.SaveSystem
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PersistentId))]
    public sealed class TransformSaveParticipant : SaveParticipantBehaviour<TransformSaveParticipant.TransformSaveState>
    {
        const string SaveKeyPrefix = "transform:";

        PersistentId persistentId;

        public override SaveRestorePhase RestorePhase => SaveRestorePhase.References;

        public override string SaveKey => TryGetPersistentId(out var id)
            ? $"{SaveKeyPrefix}{id.Id}"
            : string.Empty;

        public override TransformSaveState CaptureTypedState(ISaveContext context)
        {
            var hasParent = transform.parent != null;
            var parentPersistentId = hasParent
                ? transform.parent.GetComponent<PersistentId>()
                : null;

            var hasSavableParent = hasParent && parentPersistentId != null && parentPersistentId.HasValue;

            return new TransformSaveState
            {
                hasParent = hasParent,
                parentPersistentId = hasSavableParent ? parentPersistentId.Id : null,
                parentScenePath = hasParent && !hasSavableParent ? BuildScenePath(transform.parent) : null,
                localPosition = transform.localPosition,
                localRotation = transform.localRotation,
                localScale = transform.localScale,
                isActive = gameObject.activeSelf,
            };
        }

        public override void RestoreTypedState(TransformSaveState state, ISaveContext context)
        {
            if (state == null)
                return;

            var parent = ResolveParent(state, context, gameObject.scene);
            if (state.hasParent && parent == null)
            {
                Debug.LogWarning(
                    $"{nameof(TransformSaveParticipant)} on '{name}' could not resolve parent '{DescribeParent(state)}'.",
                    this);
            }

            RestoreParent(parent, state);
            transform.localPosition = state.localPosition;
            transform.localRotation = state.localRotation;
            transform.localScale = state.localScale;
            gameObject.SetActive(state.isActive);
        }

        void RestoreParent(Transform parent, TransformSaveState state)
        {
            if (transform.parent == parent)
                return;

            if (!CanApplyParentRestoreInCurrentMode(transform, parent))
            {
                LogSkippedEditorReparent(parent, state);
                return;
            }

            transform.SetParent(parent, false);
        }

        static Transform ResolveParent(TransformSaveState state, ISaveContext context, Scene scene)
        {
            if (state == null || !state.hasParent)
                return null;

            if (!string.IsNullOrWhiteSpace(state.parentPersistentId))
            {
                var resolvedParent = context.Resolve<Transform>(state.parentPersistentId);
                if (resolvedParent != null)
                    return resolvedParent;
            }

            return ResolveScenePath(state.parentScenePath, scene);
        }

        static string BuildScenePath(Transform target)
        {
            if (target == null)
                return null;

            var pathSegments = new List<int>();
            var current = target;
            while (current != null)
            {
                pathSegments.Add(current.GetSiblingIndex());
                current = current.parent;
            }

            pathSegments.Reverse();
            return string.Join("/", pathSegments);
        }

        static Transform ResolveScenePath(string scenePath, Scene scene)
        {
            if (string.IsNullOrWhiteSpace(scenePath) || !scene.IsValid())
                return null;

            var segments = scenePath.Split('/');
            if (segments.Length == 0 || !TryParseSegment(segments[0], out var rootIndex))
                return null;

            var rootObjects = scene.GetRootGameObjects();
            if (rootIndex < 0 || rootIndex >= rootObjects.Length)
                return null;

            var current = rootObjects[rootIndex].transform;
            for (var i = 1; i < segments.Length; i++)
            {
                if (!TryParseSegment(segments[i], out var childIndex))
                    return null;

                if (childIndex < 0 || childIndex >= current.childCount)
                    return null;

                current = current.GetChild(childIndex);
            }

            return current;
        }

        static bool TryParseSegment(string value, out int index)
        {
            return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out index);
        }

        static string DescribeParent(TransformSaveState state)
        {
            if (state == null)
                return "unknown";

            if (!string.IsNullOrWhiteSpace(state.parentPersistentId))
                return state.parentPersistentId;

            if (!string.IsNullOrWhiteSpace(state.parentScenePath))
                return $"scene path {state.parentScenePath}";

            return "unknown";
        }

        static string DescribeTransform(Transform target)
        {
            return target == null ? "scene root" : target.name;
        }

        static bool CanApplyParentRestoreInCurrentMode(Transform target, Transform parent)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying && IsUnsafeEditorPrefabReparent(target, parent))
                return false;
#endif

            return true;
        }

#if UNITY_EDITOR
        static bool IsUnsafeEditorPrefabReparent(Transform target, Transform parent)
        {
            if (target == null || !PrefabUtility.IsPartOfPrefabInstance(target.gameObject))
                return false;

            var currentRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(target.gameObject);
            var restoredRoot = parent != null
                ? PrefabUtility.GetOutermostPrefabInstanceRoot(parent.gameObject)
                : null;

            return currentRoot != restoredRoot;
        }
#endif

        void LogSkippedEditorReparent(Transform parent, TransformSaveState state)
        {
#if UNITY_EDITOR
            if (Application.isPlaying || !ShouldWarnOnSkippedEditorReparent())
                return;

            Debug.LogWarning(
                $"{nameof(TransformSaveParticipant)} on '{name}' skipped editor parent restore to '{DescribeTransform(parent)}' ({DescribeParent(state)}) because changing prefab-instance hierarchy is unsafe in edit mode.",
                this);
#endif
        }

        static bool ShouldWarnOnSkippedEditorReparent()
        {
            return true;
        }

        bool TryGetPersistentId(out PersistentId id)
        {
            id = persistentId != null ? persistentId : persistentId = GetComponent<PersistentId>();
            if (id != null && id.HasValue)
                return true;

            Debug.LogWarning($"{nameof(TransformSaveParticipant)} on '{name}' requires a valid {nameof(PersistentId)}.", this);
            return false;
        }

        [Serializable]
        public sealed class TransformSaveState
        {
            public bool hasParent;
            public string parentPersistentId;
            public string parentScenePath;
            public Vector3 localPosition;
            public Quaternion localRotation;
            public Vector3 localScale = Vector3.one;
            public bool isActive = true;
        }
    }
}
