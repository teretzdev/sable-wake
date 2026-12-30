using System;

namespace BardTreeLtd.Shared.Utils.Base
{
    [Serializable]
    public class PositiveNumberAndZero : ValueObject<int>
    {
        private PositiveNumberAndZero(int value) : base(value) { }


        public static PositiveNumberAndZero From(int value)
        {
            if (value < 0)
                throw new System.Exception($"Value {value} was not positive");

            return new PositiveNumberAndZero(value);
        }
        
    }
}