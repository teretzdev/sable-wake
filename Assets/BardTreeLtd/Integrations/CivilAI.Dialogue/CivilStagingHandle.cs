using System.Collections;
using BardTreeLtd.DialogueSystem.Debugging;
using BardTreeLtd.DialogueSystem.Dialogue.Data.SpecificTypes.V1.Chat;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    // A cancelled first stage still ends the follow-up, so jumping to the end of a move also takes its facing.
    internal sealed class CivilStagingHandle : IDialogueBeatHandle
    {
        const float MinimumTimeoutSeconds = 0.01f;

        ICivilStage stage;
        ICivilStage followUp;
        float timeoutSeconds;
        readonly float followUpSeconds;

        EnumeratorService enumerator;

        CivilStagingHandle(ICivilStage stage, float timeoutSeconds, ICivilStage followUp, float followUpSeconds)
        {
            this.stage = stage;
            this.timeoutSeconds = Mathf.Max(MinimumTimeoutSeconds, timeoutSeconds);
            this.followUp = followUp;
            this.followUpSeconds = followUpSeconds;
        }

        public bool IsComplete { get; private set; }

        public static IDialogueBeatHandle Run(ICivilStage stage, float timeoutSeconds, ICivilStage followUp = null, float followUpSeconds = 0f)
        {
            var handle = new CivilStagingHandle(stage, timeoutSeconds, followUp, followUpSeconds);
            if (!handle.TryAdvance())
                return CompletedDialogueBeatHandle.Instance;

            handle.enumerator = EnumeratorService.Create(handle.Poll());
            handle.enumerator.StartProcess();
            return handle;
        }

        public void Cancel(DialogueBeatCancelReason reason)
        {
            if (IsComplete)
                return;

            Finish(reason);
        }

        // False once nothing is left to wait on.
        bool TryAdvance()
        {
            while (stage != null && stage.IsArrived())
                Next();

            if (stage == null)
                return false;

            stage.Begin();
            return true;
        }

        // Unscaled, because the world-pause policy sets timeScale to 0 during a conversation.
        IEnumerator Poll()
        {
            var elapsed = 0f;

            while (elapsed < timeoutSeconds)
            {
                if (stage.IsArrived())
                {
                    stage.End(null);
                    Next();
                    elapsed = 0f;

                    if (!TryAdvance())
                    {
                        Complete();
                        yield break;
                    }
                }

                stage.Tick();

                yield return null;
                elapsed += Time.unscaledDeltaTime;
            }

            DialogueDebugLogger.WarnChat($"Staging gave up after {timeoutSeconds:0.##}s: {stage.Description}.");
            Finish(DialogueBeatCancelReason.TimedOut);
        }

        void Next()
        {
            stage = followUp;
            followUp = null;
            timeoutSeconds = Mathf.Max(MinimumTimeoutSeconds, followUpSeconds);
        }

        void Finish(DialogueBeatCancelReason reason)
        {
            stage?.End(reason);
            followUp?.End(reason);
            Complete();
        }

        void Complete()
        {
            IsComplete = true;
            stage = null;
            followUp = null;

            var running = enumerator;
            enumerator = null;
            running?.CleanUp();
        }
    }
}
