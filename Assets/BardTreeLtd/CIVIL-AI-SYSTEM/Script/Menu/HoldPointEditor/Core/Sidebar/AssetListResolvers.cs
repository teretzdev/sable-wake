#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal static class AssetListResolvers
    {
        public static IEnumerable<AnimationClip> Clips(Object dropped)
        {
            if (dropped is AnimationClip clip)
                return IsUsable(clip) ? new[] { clip } : Array.Empty<AnimationClip>();

            var path = AssetDatabase.GetAssetPath(dropped);

            if (string.IsNullOrEmpty(path))
                return Array.Empty<AnimationClip>();

            var paths = AssetDatabase.IsValidFolder(path)
                ? AssetDatabase.FindAssets("t:AnimationClip", new[] { path }).Select(AssetDatabase.GUIDToAssetPath).Distinct()
                : new[] { path };

            return paths
                .SelectMany(AssetDatabase.LoadAllAssetsAtPath)
                .OfType<AnimationClip>()
                .Where(IsUsable)
                .Distinct();
        }

        static bool IsUsable(AnimationClip clip)
        {
            return clip != null && !clip.legacy && !clip.name.StartsWith("__preview__", StringComparison.Ordinal);
        }

        public static IEnumerable<TComponent> Components<TComponent>(Object dropped) where TComponent : Component
        {
            switch (dropped)
            {
                case TComponent component:
                    return new[] { component };
                case GameObject gameObject:
                    return gameObject.TryGetComponent<TComponent>(out var found) ? new[] { found } : Array.Empty<TComponent>();
            }

            var path = AssetDatabase.GetAssetPath(dropped);

            if (string.IsNullOrEmpty(path) || !AssetDatabase.IsValidFolder(path))
                return Array.Empty<TComponent>();

            return AssetDatabase.FindAssets("t:Prefab", new[] { path })
                .Select(guid => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(prefab => prefab != null && prefab.TryGetComponent<TComponent>(out _))
                .Select(prefab => prefab.GetComponent<TComponent>());
        }
    }
}
#endif
