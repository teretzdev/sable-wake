using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Orchestrator
{
    public interface IRenderGrouping
    {
        List<List<T>> GroupByDistance<T>(List<T> list, Vector3 mainCameraPosition, float[] range);

        int FindGroupId(Vector3 position, Vector3 mainCameraPosition, float[] range);
    }
}