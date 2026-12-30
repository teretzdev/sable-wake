using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Common;
namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public interface IAgentPosition
    {
        /// <summary>
        /// Stable id for this slot, minted on first call when absent. Callers that hold a
        /// reference to a slot store this rather than its position in the list -- the list is
        /// reorderable and removal shifts every later index.
        /// </summary>
        string GetId();

        /// <summary>
        /// True when an id is already persisted. Lets an editor tell a fresh mint from a read
        /// and record the change, since <see cref="GetId"/> writes on first call.
        /// </summary>
        bool HasId();

        bool SetId(string value);

        bool SetSpace(int value);

        bool IsFilled();

        int Max();

        int SpaceLeft();

        int Filled();

        bool Set(IPosition positionData);

        IPosition Get();

        bool SetRequirements(IPositionRequirement requirements);

        bool HasAgent(IAgentService agent);

        bool Add(IAgentService agent, bool checkRequirements = true);

        bool Remove(IAgentService agent);
    }
}