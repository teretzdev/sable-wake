using System;
using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Base.Unity
{
    [Serializable]
    public class NullableValueFloat
    {
        [SerializeField] private float value;
        [SerializeField] bool hasValue = false;
        public NullableValueFloat(float? value)
        {

            this.value = value.HasValue ? value.Value : 0;
            this.hasValue = value.HasValue;
        }

        public NullableValueFloat(float value)
        {

            this.value = value;
            this.hasValue = true;
        }

        public NullableValueFloat()
        {

        }

        public bool HasValue => hasValue;

        public float? NullableValue => hasValue ? value : null;

        public float Value => hasValue ? value : default;

        public float? GetValueOrDefault()
        {
            if (hasValue)
                return null;

            return this.value;
        }

    }
}
