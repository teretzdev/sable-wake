using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem.Common.Region;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Population
{
    [System.Serializable]
    public class RegionData : EntityObject<string>, IRegionData
    {
        [SerializeField] List<Collider> colliders;

        public RegionData(List<Collider> colliders) : base(System.Guid.NewGuid().ToString())
        {
            this.colliders = colliders != null ? colliders : new List<Collider>();
        }

        public new System.Guid GetId()
        {
            return System.Guid.Parse(base.GetId());
        }

        public IBuildingService[] GetBuildings()
        {
            List<IBuildingService> buildings = new List<IBuildingService>();

            List<Collider> candidates = new List<Collider>();

            foreach (Collider collider in this.colliders)
            {
                switch (collider)
                {
                    case BoxCollider:
                        // bounds.center, not transform.position: a collider offset from its
                        // own object (the example regions raise theirs to sit on the ground)
                        // was queried at the object's origin, so the box swept the wrong volume.
                        candidates.AddRange(Physics.OverlapBox(collider.bounds.center, collider.bounds.extents));
                        break;
                    case SphereCollider:
                        // TODO: Add in needed collider types
                        break;
                
                }
            }

            if (candidates.Count == 0)
                return new IBuildingService[0];

            foreach (Collider collider in candidates)
            {
                var buildingService = collider.gameObject.GetComponent<IBuildingService>();

                if(buildingService != null)
                    buildings.Add(buildingService);
            }

            return buildings.ToArray();
        }

        public bool IsWithin(Vector3 position)
        {
            foreach (var collider in colliders)
            {
                if(collider.bounds.Contains(position))
                    return true;
            }

            return false;
        }

        public bool IsWithin(GameObject candidate)
        {
            Collider[] candidateColliders = candidate.GetComponentsInChildren<Collider>();

            foreach (var candidateCollider in candidateColliders)
            {
                foreach (var collider in colliders)
                {
                    if (collider.bounds.Intersects(candidateCollider.bounds))
                        return true;
                }
            }

            return false;
        }

        public List<Collider> GetColliders()
        {
            return colliders;
        }
    }
}
