using BardTreeLtd.CivilAiSystem.Agent;

namespace BardTreeLtd.CivilAiSystem.Civil.Iterators
{
    public interface Iterator 
    {
        public abstract int Key();

        public abstract INodeJoin Current();

        public abstract INodeJoin MoveBack(IAgentService databoard);

        public abstract INodeJoin MoveNext(IAgentService databoard);

        public abstract void AddCollection(INodeJoin[] nodesList);

        public abstract bool HasNext();

        public abstract void Reset();

        public abstract int GetLength();

        public abstract Iterator Create();
    }

}
