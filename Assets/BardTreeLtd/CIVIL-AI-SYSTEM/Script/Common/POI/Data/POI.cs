using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.POISystem
{
    public class POI : IPOI
    {
        [SerializeReference] Transform centre;
        [SerializeField] int type;
        // Built up front rather than left null. Unity's serializer hands back a constructed
        // instance once a POI has been through a save and reload, but a row just added with
        // the item inspector's "+" has not -- and the Action POI endpoint editor reads
        // dynamicAnimationGroup off this the moment that row is selected.
        [SerializeField] EndpointBehaviour endpointBehaviour = new EndpointBehaviour();
        [SerializeField] bool performedStanding;

        public Transform GetCentre()
        {
            return centre;
        }

        public int GetTypeValue()
        {
            return type;
        }

        public void SetPosition(Transform position)
        {
            centre = position;
        }

        public void SetType(int type)
        {
            this.type = type;
        }

        public EndpointBehaviour GetEndpointBehaviour()
        {
            return endpointBehaviour;
        }

        public bool IsPerformedStanding()
        {
            return performedStanding;
        }

        public void SetPerformedStanding(bool value)
        {
            performedStanding = value;
        }
    }
}
