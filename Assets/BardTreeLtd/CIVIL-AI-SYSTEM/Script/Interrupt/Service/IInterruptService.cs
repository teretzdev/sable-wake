using System.Collections.Generic;

namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    public readonly struct InterruptTraceEntry
    {
        public InterruptTraceEntry(float time, string sourceId, string agentId, string kind, string result)
        {
            Time = time;
            SourceId = sourceId;
            AgentId = agentId;
            Kind = kind;
            Result = result;
        }

        public float Time { get; }

        public string SourceId { get; }

        public string AgentId { get; }

        public string Kind { get; }

        public string Result { get; }

        public override string ToString()
        {
            return $"[{Time:0.00}] {SourceId} -> {AgentId} ({Kind}): {Result}";
        }
    }

    public interface IInterruptService
    {
        bool Enabled { get; }

        InterruptSettings Settings { get; }

        int ActiveCount { get; }

        bool TryAcquireCapacity();

        void ReleaseCapacity();

        void Trace(in InterruptTraceEntry entry);

        IReadOnlyList<InterruptTraceEntry> RecentTrace { get; }
    }
}
