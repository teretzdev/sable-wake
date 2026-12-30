using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Base.Unity
{
    public interface IMonoBehaviour : IObject
    {
        GameObject gameObject { get; }

        Transform transform { get; }
    }
}
