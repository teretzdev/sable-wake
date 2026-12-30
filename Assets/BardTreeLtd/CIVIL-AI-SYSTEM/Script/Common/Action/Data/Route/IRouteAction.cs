using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Actions.Route
{
    public interface IRouteAction
    {
        Vector3? GetNextNode();

        Vector3? GetCurrentNode();

        Vector3[] GetNodes();

        int GetPositionIndex();

        void SetPositionIndex(int index);

        void Reset();

        void Reverse();

    }
}
