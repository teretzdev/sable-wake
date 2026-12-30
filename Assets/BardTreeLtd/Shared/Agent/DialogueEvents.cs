namespace BardTreeLtd.Shared.Agent
{
    public readonly struct DialogueConversationEvent
    {
        public DialogueConversationEvent(DialogueParticipants participants)
        {
            Participants = participants;
        }

        public DialogueParticipants Participants { get; }
    }

    public readonly struct DialogueNodeEvent
    {
        public DialogueNodeEvent(DialogueParticipants participants, string nodeId, bool isEndNode)
        {
            Participants = participants;
            NodeId = nodeId;
            IsEndNode = isEndNode;
        }

        public DialogueParticipants Participants { get; }
        public string NodeId { get; }
        public bool IsEndNode { get; }
    }

    public readonly struct DialogueBeatEvent
    {
        public DialogueBeatEvent(IAgentService speaker, string nodeId, int beatIndex)
        {
            Speaker = speaker;
            NodeId = nodeId;
            BeatIndex = beatIndex;
        }

        public IAgentService Speaker { get; }
        public string NodeId { get; }
        public int BeatIndex { get; }
    }

    public readonly struct DialogueOptionEvent
    {
        public DialogueOptionEvent(DialogueParticipants participants, string fromNodeId, string selectedEntryId)
        {
            Participants = participants;
            FromNodeId = fromNodeId;
            SelectedEntryId = selectedEntryId;
        }

        public DialogueParticipants Participants { get; }
        public string FromNodeId { get; }
        public string SelectedEntryId { get; }
    }
}
