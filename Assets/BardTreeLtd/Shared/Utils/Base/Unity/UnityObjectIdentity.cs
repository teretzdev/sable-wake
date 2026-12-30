using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Base.Unity
{
    public static class UnityObjectIdentity
    {
        public const string Missing = "none";

        public static string KeyOf(Object unityObject)
        {
            if (unityObject == null)
                return Missing;

            // GetInstanceID is an error from Unity 6.5 and GetEntityId only exists from 6.2.
#if UNITY_6000_2_OR_NEWER
            return $"{unityObject.GetEntityId()}";
#else
            return $"{unityObject.GetInstanceID()}";
#endif
        }
    }
}
