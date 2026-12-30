#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold
{
    internal sealed class HoldPointSaveResult
    {
        public bool Undoable;

        // Must be saved again if an undo reaches it.
        public GameObject AssetEditedInPlace;

        public readonly List<string> Warnings = new List<string>();
    }

    // Adding or removing objects in a prefab asset needs its loaded contents, which Undo cannot reverse.
    internal sealed class HoldPointEditTarget : IDisposable
    {
        readonly Transform sourceRoot;
        readonly string undoName;
        readonly bool contents;
        readonly int undoGroup;
        PrefabUtility.EditPrefabContentsScope scope;

        public HoldPointEditTarget(GameObject source, bool restructure, string undoName)
        {
            this.undoName = undoName;

            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName(undoName);
            undoGroup = Undo.GetCurrentGroup();

            if (!EditorUtility.IsPersistent(source))
            {
                sourceRoot = source.transform;
                Root = source.transform;
                return;
            }

            var assetRoot = source.transform.root;
            sourceRoot = assetRoot;

            if (restructure)
            {
                scope = new PrefabUtility.EditPrefabContentsScope(AssetDatabase.GetAssetPath(assetRoot));
                Root = scope.prefabContentsRoot.transform;
                contents = true;
            }
            else
            {
                Root = assetRoot;
                AssetEditedInPlace = assetRoot.gameObject;
            }
        }

        public Transform Root { get; }

        public bool Undoable => !contents;

        public GameObject AssetEditedInPlace { get; }

        public HoldPointSaveResult NewResult()
        {
            return new HoldPointSaveResult { Undoable = Undoable, AssetEditedInPlace = AssetEditedInPlace };
        }

        public Transform Map(Transform source)
        {
            if (source == null)
                return null;

            return contents ? HierarchyPath.Map(sourceRoot, source, Root) : source;
        }

        public T Map<T>(T source) where T : Component
        {
            if (source == null || !contents)
                return source;

            var mapped = Map(source.transform);

            if (mapped == null)
                return null;

            var index = Array.IndexOf(source.GetComponents<T>(), source);
            var candidates = mapped.GetComponents<T>();

            return index >= 0 && index < candidates.Length ? candidates[index] : null;
        }

        public void Record(Object target)
        {
            if (!contents)
                Undo.RecordObject(target, undoName);
        }

        public GameObject CreateChild(Transform parent, string name, Vector3 localPosition, Quaternion localRotation)
        {
            var created = new GameObject(name);

            if (contents)
            {
                created.transform.SetParent(parent, false);
            }
            else
            {
                Undo.RegisterCreatedObjectUndo(created, undoName);
                Undo.SetTransformParent(created.transform, parent, false, undoName);
            }

            created.transform.SetLocalPositionAndRotation(localPosition, localRotation);
            return created;
        }

        public T AddComponent<T>(GameObject target) where T : Component
        {
            return contents ? target.AddComponent<T>() : Undo.AddComponent<T>(target);
        }

        public void Destroy(Object target)
        {
            if (contents)
                Object.DestroyImmediate(target);
            else
                Undo.DestroyObjectImmediate(target);
        }

        public void SetParent(Transform transform, Transform parent)
        {
            if (contents)
                transform.SetParent(parent, false);
            else
                Undo.SetTransformParent(transform, parent, false, undoName);
        }

        public void Apply(SerializedObject serialized)
        {
            if (contents)
                serialized.ApplyModifiedPropertiesWithoutUndo();
            else
                serialized.ApplyModifiedProperties();
        }

        public void Dispose()
        {
            if (contents)
                scope.Dispose();
            else if (AssetEditedInPlace != null)
                PrefabUtility.SavePrefabAsset(AssetEditedInPlace);
            else if (sourceRoot != null && sourceRoot.gameObject.scene.IsValid())
                EditorSceneManager.MarkSceneDirty(sourceRoot.gameObject.scene);

            Undo.CollapseUndoOperations(undoGroup);
        }
    }
}
#endif
