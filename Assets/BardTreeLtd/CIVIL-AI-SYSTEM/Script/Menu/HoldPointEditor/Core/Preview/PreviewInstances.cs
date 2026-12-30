#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal static class PreviewInstances
    {
        public static void Prepare(GameObject instance)
        {
            foreach (var transform in instance.GetComponentsInChildren<Transform>(true))
                transform.gameObject.hideFlags = HideFlags.HideAndDontSave;

            foreach (var rigidbody in instance.GetComponentsInChildren<Rigidbody>(true))
                rigidbody.isKinematic = true;

            foreach (var animator in instance.GetComponentsInChildren<Animator>(true))
            {
                // Nothing in the preview scene counts as seeing the agent, so culling would stop the pose being written.
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                animator.applyRootMotion = false;
            }

            foreach (var skinned in instance.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                // Stale bounds from the bind pose can put a posed mesh off camera.
                skinned.updateWhenOffscreen = true;

                // Otherwise skinning updates per editor frame, and multi-mesh characters fall out of step.
                skinned.forceMatrixRecalculationPerRender = true;
            }

            ApplyStartReparenting(instance);
        }

        // Replays Start-time re-parenting such as Tales Factory's ObjectRig, matched by field name as that script is out of reach.
        static void ApplyStartReparenting(GameObject instance)
        {
            foreach (var behaviour in instance.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (behaviour == null)
                    continue;

                using var serialized = new SerializedObject(behaviour);
                var child = serialized.FindProperty("childObj");
                var parent = serialized.FindProperty("parentObj");

                if (child == null || parent == null
                    || child.propertyType != SerializedPropertyType.ObjectReference
                    || parent.propertyType != SerializedPropertyType.ObjectReference)
                    continue;

                if (child.objectReferenceValue is GameObject childObject && parent.objectReferenceValue is GameObject parentObject)
                    childObject.transform.SetParent(parentObject.transform, true);
            }
        }
    }
}
#endif
