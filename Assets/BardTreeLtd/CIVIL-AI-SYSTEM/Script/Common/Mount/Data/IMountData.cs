using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Mount
{
    public interface IMountData
    {
        Transform GetMountTransform();

        void SetMountTransform(Transform value);
    }
}
