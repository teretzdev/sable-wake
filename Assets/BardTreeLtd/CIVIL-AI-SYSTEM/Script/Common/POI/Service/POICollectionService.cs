
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.POISystem
{
    [Serializable]
    public class POICollectionService : IPOICollectionService
    {
        [SerializeReference] List<IPOIService> services = new List<IPOIService>();

        public void Add(IPOIService service)
        {
            if (services == null)
                services = new List<IPOIService>();

            services.Add(service);
        }

        public bool Remove(IPOIService service)
        {
            if(service == null || services == null)
                return false;

            return services.Remove(service);
        }

        public IPOIService[] GetAllPOIs(POISearch search = null)
        {
            if (services == null)
                return Array.Empty<IPOIService>();

            // A search without a type means "every POI"; a search *with* one always filters.
            // Type 0 used to be lumped in with the untyped case, but 0 is a real key -- the
            // Dominant Hand Handle -- so asking for it returned the whole collection and
            // callers took whichever POI happened to be authored first.
            if(search != null && search.type.HasValue)
                return services.Where(
                        (service) => service.GetTypeValue() == search.type.Value
                    ).ToArray();

            return services.ToArray();
        }
    }
}
