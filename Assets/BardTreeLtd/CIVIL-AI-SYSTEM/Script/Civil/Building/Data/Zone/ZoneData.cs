using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Building.Zone
{
    public class ZoneData : IZoneData
    {
        [SerializeField]Vector3 centre;

        public ZoneData(Vector3 centre)
        {
            this.centre = centre;
        }

        public Vector3 GetCentre()
        {
            return centre;
        }
    }
}