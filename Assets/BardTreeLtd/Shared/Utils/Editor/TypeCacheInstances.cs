#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public static class TypeCacheInstances
    {
        public static IReadOnlyList<T> Create<T>() where T : class
        {
            return TypeCache.GetTypesDerivedFrom<T>()
                .Where(IsCreatable)
                .OrderBy(type => type.FullName, StringComparer.Ordinal)
                .Select(type => (T)Activator.CreateInstance(type, true))
                .ToArray();
        }

        public static bool IsCreatable(Type type)
        {
            return type != null && !type.IsAbstract && !type.IsInterface && !type.ContainsGenericParameters
                && type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                    null, Type.EmptyTypes, null) != null;
        }
    }
}
#endif
