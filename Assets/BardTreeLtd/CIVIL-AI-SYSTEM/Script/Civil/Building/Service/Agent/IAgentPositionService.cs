using BardTreeLtd.CivilAiSystem.Agent;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public interface IAgentPositionService
    {
        bool IsFilled();

        int Filled();

        int Max();

        int SpaceLeft();

        bool Add(IAgentPosition[] positionData);

        bool Remove(IAgentPosition[] position);

        IAgentPosition[] Get();

        IAgentPosition Get(int value);

        /// <summary>Position of the slot carrying <paramref name="slotId"/>, or -1 when absent.</summary>
        int IndexOf(string slotId);

        /// <summary>
        /// Finds a slot by its id, falling back to <paramref name="legacyIndex"/> only when no id
        /// was stored. A stored id that matches nothing returns null rather than the index -- the
        /// slot really is gone, and substituting a neighbour is the bug ids exist to prevent.
        /// </summary>
        IAgentPosition Resolve(string slotId, int legacyIndex, out int resolvedIndex);

        IAgentPosition Get(IAgentService agent);

        bool HasAgent(IAgentService agent);
    }
}