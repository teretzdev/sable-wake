using System;
using UnityEngine;

namespace BardTreeLtd.SenseSystem
{
    [Serializable]
    public sealed class RaycastLineOfSight : ILineOfSightStrategy
    {
        public bool HasLineOfSight(Vector3 from, Vector3 to, LayerMask obstacleMask)
        {
            return !Physics.Linecast(from, to, obstacleMask);
        }
    }
}
