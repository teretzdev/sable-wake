using BardTreeLtd.Shared.Agent;

namespace BardTreeLtd.Shared.Requirements
{
    public interface IParticipantAwareCondition
    {
        bool IsMet(DialogueParticipants participants);
    }
}
