using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Base.Unity
{
    // An interface reference loses Unity's overloaded ==, so a destroyed component still reads as non-null.
    public static class UnityObjectLifetime
    {
        public static bool IsLive(object candidate)
        {
            return candidate is Object unityObject ? unityObject != null : candidate != null;
        }

        public static Transform TransformOf(IMonoBehaviour candidate)
        {
            return IsLive(candidate) ? candidate.transform : null;
        }

        public static Transform SceneTransformOf(Object candidate)
        {
            switch (candidate)
            {
                case Component component when component != null:
                    return component.transform;
                case GameObject gameObject when gameObject != null:
                    return gameObject.transform;
                default:
                    return null;
            }
        }

        // Destroy is refused outside Play Mode, where only DestroyImmediate removes anything.
        public static void DestroyAnywhere(Object target)
        {
            if (target == null)
                return;

            if (Application.isPlaying)
                Object.Destroy(target);
            else
                Object.DestroyImmediate(target);
        }
    }
}
