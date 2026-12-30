using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Mount
{
    public class MountData : IMountData
    {
        [SerializeField] Transform mount;

        public Transform GetMountTransform()
        {
            return mount;
        }

        public void SetMountTransform(Transform value)
        {
            mount = value;
        }
    }
}
