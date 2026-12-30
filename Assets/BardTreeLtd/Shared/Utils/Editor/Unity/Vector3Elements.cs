#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Utils.Editor.Unity
{
    public class Vector3Elements 
    {
        public static Vector3Field CreateVector3(
            Vector3 value,
            bool canEdit,
            EventCallback<ChangeEvent<Vector3>> onValueChanged = null,
            string label = null,
            string tooltip = null
        )
        {

            Vector3Field element = new Vector3Field()
            {
                value = value,
                label = label,
                tooltip = tooltip
            };

            if (onValueChanged != null)
            {
                element.RegisterValueChangedCallback(onValueChanged);
            }

            return element;
        }
    }
}
#endif
