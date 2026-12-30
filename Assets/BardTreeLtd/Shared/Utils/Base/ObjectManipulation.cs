#if UNITY_EDITOR
using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Base
{
    public class ObjectManipulation
    {
        public static void SaveScriptableObject(UnityEngine.Object entity)
        {
            EditorUtility.SetDirty(entity);
            AssetDatabase.SaveAssetIfDirty(entity);
        }

        public static void Destory(UnityEngine.Object entity)
        {
            if (Application.isPlaying)
                Component.Destroy(entity);
            else
                Component.DestroyImmediate(entity);
        }

        public static T CopyObject<T>(T input, string[] keepAsRef = null)
        {
            var type = input.GetType();
            var fields = type.GetFields(BindingFlags.Instance |
                       BindingFlags.Static |
                       BindingFlags.NonPublic |
                       BindingFlags.Public);

            T clonedObj;
            clonedObj = (T)Activator.CreateInstance(type);

            foreach (var field in fields)
            {
                object value = field.GetValue(input);
                if (value != null && value.GetType().IsClass && !value.GetType().FullName.StartsWith("System."))
                {
                    string propType = value.GetType().ToString();

                    // Check for Array
                    if (propType.Contains("[]") || propType.Contains("Curve"))
                    {
                        field.SetValue(clonedObj, value);
                        continue;
                    }
                    else if (propType.Contains("UnityEngine"))
                    {
                        if (value == null)
                        {
                            field.SetValue(clonedObj, null);
                            continue;
                        }
                        else
                        {
                            field.SetValue(clonedObj, value);
                            continue;
                        }
                    }

                    if(keepAsRef?.Contains(field.Name) == true)
                    {
                        field.SetValue(clonedObj, value);
                        continue;
                    }

                    field.SetValue(clonedObj, CopyObject(value, keepAsRef));
                }
                else
                {
                    field.SetValue(clonedObj, value);
                }
            }
            return clonedObj;
        }
    }
}
#endif