using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.ObjectRepository;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Region
{
    [Serializable]
    public class RegionService : DeferredObjectRepositoryRegistrationBehaviour<IRegionService>, IRegionService
    {
        [SerializeReference] IRegionData data;

        public void SetData(IRegionData data)
        {
            this.data = data;
        }

        protected override bool CanRegister()
        {
            return data != null;
        }

        protected override Guid GetRegistrationId()
        {
            return data.GetId();
        }

        protected override IRegionService GetRegistrationObject()
        {
            return this;
        }

        protected override IObjectRepositoryService<IRegionService> GetRepository()
        {
            return SettingsLoader.GetRegionRepositoryService<IRegionService>();
        }

        public bool IsWithinRegion(Vector3 point)
        {
            return data.IsWithin(point);
        }

        public IBuildingService[] GetBuildings()
        {
            return data.GetBuildings();
        }

        public Vector3 GetRegionCenter()
        {
            return gameObject.transform.position;
        }

        public List<Collider> GetColliders()
        {
            return data.GetColliders();
        }
    }
}
