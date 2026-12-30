using System.Collections.Generic;
using BardTreeLtd.DialogueSystem.Dialogue.Data.SpecificTypes.V1.Chat;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    // Stages run back to back under one budget. A cancel ends the rest too, so jumping to the end lands the last one.
    internal sealed class CivilStageSequence : ICivilStage
    {
        readonly List<ICivilStage> stages = new List<ICivilStage>();
        int current;
        bool begun;

        public CivilStageSequence(params ICivilStage[] parts)
        {
            foreach (var part in parts)
            {
                if (part != null)
                    stages.Add(part);
            }
        }

        public string Description => current < stages.Count ? stages[current].Description : string.Empty;

        public void Begin()
        {
            begun = true;
            current = 0;
            if (stages.Count > 0)
                stages[0].Begin();
        }

        public void Tick()
        {
            if (current < stages.Count)
                stages[current].Tick();
        }

        public bool IsArrived()
        {
            if (!begun)
                return stages.Count == 0;

            while (current < stages.Count && stages[current].IsArrived())
            {
                stages[current].End(null);
                current++;

                if (current < stages.Count)
                    stages[current].Begin();
            }

            return current >= stages.Count;
        }

        public void End(DialogueBeatCancelReason? cancelReason)
        {
            if (!cancelReason.HasValue)
                return;

            for (var i = current; i < stages.Count; i++)
                stages[i].End(cancelReason);

            current = stages.Count;
        }
    }
}
