using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.POISystem
{
    public interface IPOI
    {
        Transform GetCentre();

        EndpointBehaviour GetEndpointBehaviour();

        int GetTypeValue();

        void SetPosition(Transform position);

        void SetType(int type);

        bool IsPerformedStanding() => false;

        void SetPerformedStanding(bool value) { }
    }
}