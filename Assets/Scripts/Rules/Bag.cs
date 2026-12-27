// Slot bag: 8 base slots (planning/Mechanics_and_Parts.md, planning/Junkyard.md). Plain C#.

using System;

namespace Breachline.Rules
{
    public class Bag
    {
        public const int BaseSlots = 8;

        public int capacity;
        public int used;

        public Bag() : this(BaseSlots) { }

        public Bag(int capacity)
        {
            this.capacity = capacity < 0 ? 0 : capacity;
            used = 0;
        }

        public int Free => capacity - used;

        public bool HasRoom(int slots) => slots >= 0 && used + slots <= capacity;

        public bool Add(int slots)
        {
            if (slots < 0 || !HasRoom(slots)) return false;
            used += slots;
            return true;
        }

        public bool Remove(int slots)
        {
            if (slots < 0 || slots > used) return false;
            used -= slots;
            return true;
        }

        public void Clear()
        {
            used = 0;
        }
    }
}
