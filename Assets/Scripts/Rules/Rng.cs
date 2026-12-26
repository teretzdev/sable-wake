// Deterministic random helper for rule tables. Plain C#, no UnityEngine types.

using System;
using System.Collections.Generic;

namespace Breachline.Rules
{
    public class Rng
    {
        uint state;

        public Rng(int seed)
        {
            state = (uint)seed;
            if (state == 0) state = 0x9E3779B9u;
        }

        public uint NextUInt()
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            return state;
        }

        /// <summary>Uniform value in [0, 1).</summary>
        public double Next01()
        {
            return (NextUInt() & 0xFFFFFFu) / 16777216.0;
        }

        /// <summary>Uniform integer in [min, max). Returns min when max &lt;= min.</summary>
        public int Range(int min, int max)
        {
            if (max <= min) return min;
            return min + (int)(Next01() * (max - min));
        }

        public bool Chance(double chance)
        {
            if (chance <= 0) return false;
            if (chance >= 1) return true;
            return Next01() < chance;
        }

        public T Pick<T>(IList<T> items)
        {
            if (items == null || items.Count == 0) throw new ArgumentException("Pick needs items");
            return items[Range(0, items.Count)];
        }

        /// <summary>Pick an index from a weight table. Returns -1 for an empty table.</summary>
        public int Weighted(double[] weights)
        {
            if (weights == null || weights.Length == 0) return -1;
            double total = 0;
            for (int i = 0; i < weights.Length; i++) total += weights[i] > 0 ? weights[i] : 0;
            if (total <= 0) return -1;
            double roll = Next01() * total;
            double acc = 0;
            for (int i = 0; i < weights.Length; i++)
            {
                acc += weights[i] > 0 ? weights[i] : 0;
                if (roll < acc) return i;
            }
            return weights.Length - 1;
        }
    }
}
