using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.Shared.Utils.Base;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public class IteratorFactory : IIteratorFactory
    {
        readonly Iterator[] iterators;

        public IteratorFactory(Iterator[] iterators)
        {
            this.iterators = iterators;
        }

        public Iterator CreateIterator(PositiveNumberAndZero value)
        {
            if (value.ValueOf() > iterators.Length)
                throw new System.Exception("Value" + value.ToString() + " didn't have an iterator assigned to it");


            return iterators[value.ValueOf()].Create();
        }
    }
}
