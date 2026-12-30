using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.POISystem
{
    [Serializable]
    public class POIService : IPOIService
    {
        [SerializeReference] IPOI data;

        public POIService(IPOI data) 
        { 
            this.data = data;
        }

        public Transform GetPosition()
        {
            return data.GetCentre();
        }

        public EndpointBehaviour GetEndpointBehaviour()
        {
            return data.GetEndpointBehaviour(); 
        }

        public int GetTypeValue()
        {
            return data.GetTypeValue();
        }

        public bool IsPerformedStanding()
        {
            return data.IsPerformedStanding();
        }

        public void SetPerformedStanding(bool value)
        {
            data.SetPerformedStanding(value);
        }

        public void SetPosition(Transform position)
        {
            if(position == null) 
                throw new ArgumentNullException("position");

            data.SetPosition(position);
        }

        public void SetType(int type)
        {
            if(type < 0)
                throw new ArgumentOutOfRangeException("type");

            data.SetType(type);
        }
    }
}