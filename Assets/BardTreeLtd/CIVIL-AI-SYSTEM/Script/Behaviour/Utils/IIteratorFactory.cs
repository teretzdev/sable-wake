using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.Shared.Utils.Base;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public interface IIteratorFactory
    {
        Iterator CreateIterator(PositiveNumberAndZero value);
    }
}