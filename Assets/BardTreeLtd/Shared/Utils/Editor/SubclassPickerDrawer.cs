#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Editor
{
    [CustomPropertyDrawer(typeof(SubclassPickerAttribute))]
    internal sealed class SubclassPickerDrawer : PropertyDrawer
    {
        const string NoneLabel = "None";

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.ManagedReference)
            {
                EditorGUI.PropertyField(position, property, label, true);
                return;
            }

            var types = ConcreteTypes(fieldInfo.FieldType);
            var current = property.managedReferenceValue?.GetType();

            var labels = new GUIContent[types.Count + 1];
            labels[0] = new GUIContent(NoneLabel);
            var selected = 0;

            for (var i = 0; i < types.Count; i++)
            {
                labels[i + 1] = new GUIContent(ObjectNames.NicifyVariableName(types[i].Name));
                if (types[i] == current)
                    selected = i + 1;
            }

            var popupRect = new Rect(position.x + EditorGUIUtility.labelWidth, position.y,
                position.width - EditorGUIUtility.labelWidth, EditorGUIUtility.singleLineHeight);

            EditorGUI.BeginChangeCheck();
            var chosen = EditorGUI.Popup(popupRect, selected, labels);
            if (EditorGUI.EndChangeCheck() && chosen != selected)
            {
                property.managedReferenceValue = chosen == 0 ? null : Activator.CreateInstance(types[chosen - 1]);
                property.serializedObject.ApplyModifiedProperties();
            }

            EditorGUI.PropertyField(position, property, label, true);
        }

        static List<Type> ConcreteTypes(Type baseType)
        {
            var result = new List<Type>();

            foreach (var type in TypeCache.GetTypesDerivedFrom(baseType))
            {
                if (!type.IsAbstract && !type.IsGenericType && type.GetConstructor(Type.EmptyTypes) != null)
                    result.Add(type);
            }

            result.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
            return result;
        }
    }
}
#endif
