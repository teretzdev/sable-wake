namespace BardTreeLtd.CivilAiSystem.Civil.Building.Zone
{
    public interface IZoneService
    {
        IZoneData GetZone(int id);

        IZoneData[] GetZones();

        void AddZone(IZoneData zone);

        void SetZone(IZoneData zone, int id);

        bool RemoveZone(IZoneData zone);

    }
}
