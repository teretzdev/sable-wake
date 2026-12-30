using System;

namespace BardTreeLtd.Shared.Utils.Base
{
    [Serializable]
    public class ValueObject<T>
    {
        T value;

        public ValueObject(T value)
        {
            this.value = value; 
        }

        public T ValueOf()
        {
            return value;
        }

    }
}