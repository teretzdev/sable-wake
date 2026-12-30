#if UNITY_EDITOR
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities
{
    public class EditorInspectorInterface<T>
    {
        Dictionary<string, SerializedProperty> properties = new Dictionary<string, SerializedProperty>();
        SerializedObject target;
        T objClass;

        public EditorInspectorInterface(SerializedObject target, T objClass)
        {
            target.Update();

            this.target = target;
            this.objClass = objClass;
            properties = SetupFields();
        }

        public T GetObjClass()
        {
            return objClass;
        }

        public X GetValue<X>(string propertyName)
        {
            SerializedProperty serializedProperty = null;

            properties.TryGetValue(propertyName, out serializedProperty);

            if (serializedProperty == null)
                return default;

            switch (serializedProperty.propertyType)
            {
                case SerializedPropertyType.Integer:
                    return (X)(object)serializedProperty.intValue;
                case SerializedPropertyType.String:
                    return (X)(object)serializedProperty.stringValue;
                case SerializedPropertyType.Boolean:
                    return (X)(object)serializedProperty.boolValue;
                case SerializedPropertyType.Float:
                    return (X)(object)serializedProperty.floatValue;
                case SerializedPropertyType.ManagedReference:
                    return (X)serializedProperty.managedReferenceValue;
                case SerializedPropertyType.ObjectReference:
                    return (X)(object)serializedProperty.objectReferenceValue;
                default:
                    Debug.LogError($"{typeof(T).Name}.{propertyName} is a {serializedProperty.propertyType} property, which the inspector interface cannot read.");
                    return default;
            }
        }

        public bool UpdateProperty<Y>(string propertyName, Y value)
        {
            SerializedProperty serializedProperty = null;

            properties.TryGetValue(propertyName, out serializedProperty);

            if(serializedProperty == null)
                return false;

            // The snapshot is taken once at construction, so anything an inspector wrote
            // straight onto the target object since then is still absent from it. Without
            // this refresh the ApplyModifiedProperties below writes that stale snapshot
            // back and silently reverts those writes alongside applying this one.
            target.Update();

            switch (serializedProperty.propertyType)
            {
                case SerializedPropertyType.Integer:
                    serializedProperty.intValue = (int)(object)value;
                    break;
                case SerializedPropertyType.String:
                    serializedProperty.stringValue = (string)(object)value;
                    break;
                case SerializedPropertyType.Boolean:
                    serializedProperty.boolValue = (bool)(object)value;
                    break;
                case SerializedPropertyType.Float:
                    serializedProperty.floatValue = (float)(object)value;
                    break;
                case SerializedPropertyType.ManagedReference:
                    serializedProperty.managedReferenceValue = value;
                    break;
                case SerializedPropertyType.ObjectReference:
                    serializedProperty.objectReferenceValue = (object)value as Object;
                    break;
                default:
                    Debug.LogError($"{typeof(T).Name}.{propertyName} is a {serializedProperty.propertyType} property, which the inspector interface cannot write.");
                    return false;
            }


            target.ApplyModifiedProperties();
            return true;
        }

        Dictionary<string, SerializedProperty> SetupFields()
        {
            Dictionary<string, SerializedProperty> props = new();
            var fieldInfos = objClass.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

            foreach (var prop in fieldInfos)
            {
                var property = target.FindProperty(prop.Name);
                if (property != null)
                    props.Add(prop.Name, property);
            }

            return props;
        }

        /// <summary>
        /// Persists an edit a widget wrote straight onto the target object rather than through
        /// one of this interface's properties.
        /// </summary>
        /// <remarks>
        /// ApplyModifiedProperties only writes back properties this interface changed itself, so
        /// a widget that mutates a [SerializeReference] object in place leaves the target looking
        /// untouched. That edit then reaches disk only when something else happens to dirty the
        /// object, which is why one persists and the next one silently disappears.
        /// </remarks>
        public void MarkChanged()
        {
            target.ApplyModifiedProperties();
            EditorChangeRecorder.MarkChanged(target.targetObjects);
        }

        public void ApplyModifiedProperties()
        {
            target.ApplyModifiedProperties();
        }
    }
}

#endif
