using UnityEngine;

namespace BardTreeLtd.SenseSystem.Debug
{
    public enum SenseDebugShape
    {
        Sphere,
        Cone
    }

    public interface ISenseDebugInfo
    {
        SenseDebugShape Shape { get; }
        float DebugRange { get; }
        float DebugHalfAngle { get; }
        Color DebugColor { get; }
    }
}
