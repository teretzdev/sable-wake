using BardTreeLtd.CivilAiSystem.Civil.Building;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Region
{
    public interface IRegionData
    {
        System.Guid GetId();

        bool IsWithin(Vector3 position);

        bool IsWithin(GameObject gameObject);

        IBuildingService[] GetBuildings();

        List<Collider> GetColliders();
    }
}
