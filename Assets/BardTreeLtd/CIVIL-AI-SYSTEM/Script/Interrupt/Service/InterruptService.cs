using System;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    public sealed class InterruptService : IInterruptService
    {
        readonly InterruptSettings settings;
        readonly InterruptTraceEntry[] ring;
        readonly TraceView view;
        int head;
        int count;
        int active;

        public InterruptService(InterruptSettings settings)
        {
            this.settings = settings ?? new InterruptSettings();
            ring = new InterruptTraceEntry[Math.Max(0, this.settings.debugRingBufferSize)];
            view = new TraceView(this);
        }

        public bool Enabled => settings.enabled;

        public InterruptSettings Settings => settings;

        public int ActiveCount => active;

        public IReadOnlyList<InterruptTraceEntry> RecentTrace => view;

        public bool TryAcquireCapacity()
        {
            if (settings.maxConcurrentInterrupts > 0 && active >= settings.maxConcurrentInterrupts)
                return false;

            active++;
            return true;
        }

        public void ReleaseCapacity()
        {
            if (active > 0)
                active--;
        }

        public void Trace(in InterruptTraceEntry entry)
        {
            if (settings.logInterrupts)
                Debug.Log($"Interrupt: {entry}");

            if (ring.Length == 0)
                return;

            ring[head] = entry;
            head = (head + 1) % ring.Length;

            if (count < ring.Length)
                count++;
        }

        sealed class TraceView : IReadOnlyList<InterruptTraceEntry>
        {
            readonly InterruptService owner;

            public TraceView(InterruptService owner) { this.owner = owner; }

            public int Count => owner.count;

            public InterruptTraceEntry this[int index]
            {
                get
                {
                    if (index < 0 || index >= owner.count)
                        throw new ArgumentOutOfRangeException(nameof(index));

                    int start = (owner.head - owner.count + owner.ring.Length) % owner.ring.Length;
                    return owner.ring[(start + index) % owner.ring.Length];
                }
            }

            public IEnumerator<InterruptTraceEntry> GetEnumerator()
            {
                for (int i = 0; i < Count; i++)
                    yield return this[i];
            }

            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() { return GetEnumerator(); }
        }
    }
}
