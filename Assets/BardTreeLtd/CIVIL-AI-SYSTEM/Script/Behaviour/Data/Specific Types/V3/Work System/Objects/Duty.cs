using System;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Interrupt;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3
{
    [System.Serializable]
    public class Duty : BaseNode, IEventBranchNode
    {
        public string name;
        public string desc;
        public float weighting;

        public InterruptKind eventKind;

        public InterruptKind GetEventKind()
        {
            return eventKind;
        }

        public Duty()
        {
            id = Guid.NewGuid().ToString();
            name = "New Duty";
            desc = "";
            iterator = NODE_ITERATOR.IN_ORDER;
        }

        public Duty(Guid entry_id)
        {
            id = entry_id.ToString();
        }

    }
}