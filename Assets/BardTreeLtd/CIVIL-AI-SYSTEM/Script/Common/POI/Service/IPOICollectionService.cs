
namespace BardTreeLtd.CivilAiSystem.Common.POISystem
{
    public interface IPOICollectionService 
    {
        void Add(IPOIService service);

        bool Remove(IPOIService service);

        IPOIService[] GetAllPOIs(POISearch search = null);
    }
}