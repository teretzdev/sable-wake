using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.POISystem
{
    public interface IPOIService 
    {
        int GetTypeValue();

        Transform GetPosition();

        EndpointBehaviour GetEndpointBehaviour();

        void SetPosition(Transform position);

        void SetType(int type);

        bool IsPerformedStanding() => false;

        void SetPerformedStanding(bool value) { }
    }
}