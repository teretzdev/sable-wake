using System;
using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Base.Unity
{
    [Serializable]
    public class NullableValueBool
    {
        [SerializeField] private bool value;
        [SerializeField] bool hasValue = false;

        public NullableValueBool(bool? value)
        {
            this.value = value.HasValue ? value.Value : false;
            this.hasValue = value.HasValue;
        }

        public NullableValueBool()
        {

        }

        public bool HasValue => hasValue;

        public bool? NullableValue => hasValue ? value : null;

        public bool Value => hasValue ? value : default;

        public bool? GetValueOrDefault()
        {
            if (hasValue)
                return null;

            return this.value;
        }

    }
}
