using BardTreeLtd.DialogueSystem.Dialogue.Data.SpecificTypes.V1.Chat;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    // One staged verb on a Civil AI agent. `End` gets the cancel reason, or null when the stage arrived on its own.
    internal interface ICivilStage
    {
        string Description { get; }

        bool IsArrived();

        void Begin();

        void Tick()
        {
        }

        void End(DialogueBeatCancelReason? cancelReason);
    }
}
