using BardTreeLtd.CivilAiSystem.ItemSystem;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public class InteractionService : IInteractionService
    {
        Item currentGoalObj = null;
        public void SetObject(Item item)
        {
            currentGoalObj = item;
        }

        public bool SetInUse(bool value)
        {
            if (currentGoalObj == null)
                return false;

            currentGoalObj.SetInUse(value);
            return true;
        }

        public bool SetReserved(bool value)
        {
            if (currentGoalObj == null)
                return false;

            currentGoalObj.SetReserved(value);
            return true;
        }


        public bool Reset()
        {
            if (currentGoalObj == null)
                return false;

            currentGoalObj.SetInUse(false);
            currentGoalObj.SetReserved(false);

            return true;
        }


        public void SetGoalItemReserved(IAgentState agentState, Item candidate, bool? changeReserved = true)
        {
            if (candidate != null)
            {
                currentGoalObj = candidate;
            }

            if (currentGoalObj != null) // Need to add !pickUpProcess to statement
            {
                if ((changeReserved.HasValue && changeReserved.Value)
                || (!changeReserved.HasValue && currentGoalObj.IsReserved()))
                {
                    currentGoalObj.SetReserved(!currentGoalObj.IsReserved());
                }

                return;
            }

            currentGoalObj = candidate;
        }

        public void SetGoalItemInUse(bool value, Item candidate = null)
        {
            if (candidate != null)
            {
                currentGoalObj = candidate;
            }

            if (currentGoalObj != null)
            {
                currentGoalObj.SetInUse(value);
            }
        }
    }
}
