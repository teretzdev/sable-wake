using UnityEngine;

namespace BardTreeLtd.SenseSystem
{
    public interface ILineOfSightStrategy
    {
        bool HasLineOfSight(Vector3 from, Vector3 to, LayerMask obstacleMask);
    }
}
