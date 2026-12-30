using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.ItemSystem;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public interface IMountReconciler
    {
        bool? Reconcile(Action action, IAgentService agent);

        bool RequiresDismount(Action action, IAgentService agent);

        bool RequiresMount(Action action, Item item);

        bool IsPerformedMounted(Action action, Item goalItem);

        bool CanStayMountedFor(Action action, IAgentService agent);

        bool? Dismount(IAgentService agent, bool playTransition = true);

        void ReleaseSeatReservation(IAgentService agent, Item mountItem);

        Item GetMountedItem(IAgentService agent);

        bool IsMountedOn(IAgentService agent, Item item);
    }
}
