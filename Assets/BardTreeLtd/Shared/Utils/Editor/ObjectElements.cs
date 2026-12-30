#if UNITY_EDITOR
using System;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public class ObjectElements
    {
        public static ObjectField CreateObjectField(UnityEngine.Object value, Type type, string label, EventCallback<ChangeEvent<UnityEngine.Object>> onValueChanged = null, bool allowSceneObjects = false, string tooltip = null, bool changable = true)
        {
            ObjectField objectFieldMenu = new ObjectField()
            {
                label = label,
                objectType = type,
                value = value,
                allowSceneObjects = allowSceneObjects,
                tooltip = tooltip,
            };

            objectFieldMenu.SetEnabled(changable);

            if (onValueChanged != null)
            {
                objectFieldMenu.RegisterValueChangedCallback<UnityEngine.Object>(onValueChanged);
            }

            return objectFieldMenu;
        }

        public static CurveField CreateCurveField(string label, AnimationCurve curve, Color colour, Rect scale, EventCallback<ChangeEvent<AnimationCurve>> onValueChanged = null)
        {
            CurveField curveField = new CurveField()
            {
                label = label,
                value = curve,
                ranges = scale
            };

            return curveField;
        }
    }
}

#endif