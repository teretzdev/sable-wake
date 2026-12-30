using System;
using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Base
{
    [Serializable]
    public class EntityObject<T>
    {
        [SerializeField] T id;

        public EntityObject(T id)
        {
            this.id = id;
        }

        public T GetId()
        {
            return id;
        }
    }
}
