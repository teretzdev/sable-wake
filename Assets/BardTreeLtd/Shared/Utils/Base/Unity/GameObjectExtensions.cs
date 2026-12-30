using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Base.Unity
{
    public static class GameObjectExtensions
    {
        // In the editor a missing built-in component is a placeholder that ?? treats as present.
        public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
        {
            return gameObject.TryGetComponent(out T component) ? component : gameObject.AddComponent<T>();
        }
    }
}
