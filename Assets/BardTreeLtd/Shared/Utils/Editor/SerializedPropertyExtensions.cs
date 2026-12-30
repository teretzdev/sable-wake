#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public static class SerializedPropertyExtensions
    {
        public static void WriteArray<T>(this SerializedProperty array, IReadOnlyList<T> values, Action<SerializedProperty, T> write)
        {
            array.arraySize = values.Count;

            for (var i = 0; i < values.Count; i++)
                write(array.GetArrayElementAtIndex(i), values[i]);
        }
    }
}
#endif
