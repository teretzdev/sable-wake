using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.Shared.Utils.Base.Unity;
using BardTreeLtd.CivilAiSystem.Common.ObjectRepository;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Region
{
    public interface IRegionService : IMonoBehaviour
    {
        void SetData(IRegionData data);

        bool IsWithinRegion(Vector3 point);

        IBuildingService[] GetBuildings();

        Vector3 GetRegionCenter(); // TODO: Make vector type system setting

        List<Collider> GetColliders();

        static void SetObjectRepositoryService<IRegionService>(IObjectRepositoryService<IRegionService> service)
        {
            SettingsLoader.SetRegionObjectRepositoryService(service);
        }
    }
}
