using BardTreeLtd.CivilAiSystem.ItemSystem;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public interface IInteractionService
    {
        void SetObject(Item item);
        bool SetInUse(bool value);
        bool SetReserved(bool value);

        bool Reset();

        void SetGoalItemReserved(IAgentState agentState, Item candidate, bool? changeReserved = true);

        void SetGoalItemInUse(bool value, Item candidate = null);
    }
}