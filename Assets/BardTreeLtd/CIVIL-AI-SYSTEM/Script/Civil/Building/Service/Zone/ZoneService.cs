using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Building.Zone
{
    public class ZoneService : IZoneService
    {
        [SerializeReference] List<IZoneData> zones = new List<IZoneData>();

        public ZoneService(IZoneData[] zones = null)
        {
            this.zones = new List<IZoneData>();

            if (zones != null)
                this.zones.AddRange(zones);
        }

        public IZoneData GetZone(int id)
        {
            if (id < 0 || id >= zones.Count)
                throw new System.IndexOutOfRangeException($"{id} is out of range for zone");

            return zones[id];
        }

        public IZoneData[] GetZones()
        {
            return zones.ToArray();
        }

        public void AddZone(IZoneData zone)
        {
            zones.Add(zone);
        }

        public void SetZone(IZoneData zone, int id)
        {
            if (id < 0 || id >= zones.Count)
                throw new System.IndexOutOfRangeException($"{id} is out of range for zone");

            zones[id] = zone;
        }

        public bool RemoveZone(IZoneData entry)
        {
            return zones.Remove(entry);
        }

    }
}
