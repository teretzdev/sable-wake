using System;
using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Base.Unity
{
    [Serializable]
    public class NullableValueInt
    {
        [SerializeField] private int value;
        [SerializeField] bool hasValue = false;
        public NullableValueInt(int? value)
        {

            this.value = value.HasValue ? value.Value : 0;
            this.hasValue = value.HasValue;
        }

        public NullableValueInt()
        {

        }

        public bool HasValue => hasValue;

        public int? NullableValue => hasValue ? value : null;

        public int Value => hasValue ? value : default;

        public int? GetValueOrDefault()
        {
            if (hasValue)
                return null;

            return this.value;
        }

    }
}
