using System;
using BardTreeLtd.Shared.Agent;

namespace BardTreeLtd.Shared.Module
{
    public interface IDialogueEventingService
    {
        event Action<DialogueConversationEvent> ConversationStarted;
        event Action<DialogueConversationEvent> ConversationEnded;
        event Action<DialogueNodeEvent> NodeEntered;
        event Action<DialogueBeatEvent> BeatDisplayed;
        event Action<DialogueOptionEvent> OptionSelected;

        void RaiseConversationStarted(DialogueConversationEvent evt);
        void RaiseConversationEnded(DialogueConversationEvent evt);
        void RaiseNodeEntered(DialogueNodeEvent evt);
        void RaiseBeatDisplayed(DialogueBeatEvent evt);
        void RaiseOptionSelected(DialogueOptionEvent evt);
    }
}
