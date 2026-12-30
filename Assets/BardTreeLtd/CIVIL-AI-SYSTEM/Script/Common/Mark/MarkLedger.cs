using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Marks
{
    public sealed class MarkLedger
    {
        readonly object[] holders;

        public MarkLedger(int count)
        {
            holders = new object[Math.Max(0, count)];
        }

        public int Count => holders.Length;

        public int FreeCount
        {
            get
            {
                int free = 0;
                for (int i = 0; i < holders.Length; i++)
                    if (holders[i] == null)
                        free++;
                return free;
            }
        }

        public object HolderOf(int index)
        {
            return index >= 0 && index < holders.Length ? holders[index] : null;
        }

        public int IndexOf(object holder)
        {
            if (holder == null)
                return -1;

            for (int i = 0; i < holders.Length; i++)
                if (ReferenceEquals(holders[i], holder))
                    return i;

            return -1;
        }

        public bool TryReserve(int index, object holder)
        {
            if (holder == null || index < 0 || index >= holders.Length)
                return false;

            if (ReferenceEquals(holders[index], holder))
                return true;

            if (holders[index] != null || IndexOf(holder) >= 0)
                return false;

            holders[index] = holder;
            return true;
        }

        public bool TryReserveNearest(object holder, Vector3 from, Func<int, Vector3> positionOf, out int index)
        {
            index = IndexOf(holder);

            if (index >= 0)
                return true;

            if (holder == null)
                return false;

            float best = float.PositiveInfinity;

            for (int i = 0; i < holders.Length; i++)
            {
                if (holders[i] != null)
                    continue;

                float distance = (positionOf(i) - from).sqrMagnitude;

                if (distance < best)
                {
                    best = distance;
                    index = i;
                }
            }

            if (index < 0)
                return false;

            holders[index] = holder;
            return true;
        }

        public bool Release(object holder)
        {
            int index = IndexOf(holder);

            if (index < 0)
                return false;

            holders[index] = null;
            return true;
        }

        public void ReleaseAll()
        {
            Array.Clear(holders, 0, holders.Length);
        }
    }
}
