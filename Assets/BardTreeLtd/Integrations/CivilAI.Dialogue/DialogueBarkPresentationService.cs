using System;
using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.Bark;
using BardTreeLtd.DialogueSystem.UI.Runtime;
using BardTreeLtd.Shared.Module;
using UnityEngine;
using DialogueSettings = BardTreeLtd.DialogueSystem.Settings.ModuleSettings;
using IAgentService = BardTreeLtd.CivilAiSystem.Agent.IAgentService;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    public sealed class DialogueBarkPresentationService : IBarkPresentationService
    {
        readonly Func<IOverheadDialogueTextService> overheadText;
        readonly Func<float> clock;
        readonly Dictionary<Transform, float> hideAt = new Dictionary<Transform, float>();
        readonly List<Transform> due = new List<Transform>();

        public DialogueBarkPresentationService(Func<IOverheadDialogueTextService> overheadText, Func<float> clock = null)
        {
            this.overheadText = overheadText;
            this.clock = clock ?? (() => Time.time);
        }

        public void Present(IAgentService agent, string text, float duration)
        {
            var anchor = agent?.transform;
            if (anchor == null)
                return;

            var service = overheadText?.Invoke();
            if (service == null)
                return;

            service.ShowText(anchor, text);

            // The dialogue typewriter keeps its own pace; the bark's duration alone would cut long lines off mid-reveal.
            var visibleFor = Mathf.Max(duration, RevealDuration(text));

            if (visibleFor > 0f)
                hideAt[anchor] = clock() + visibleFor;
            else
                hideAt.Remove(anchor);
        }

        public void Cancel(IAgentService agent)
        {
            var anchor = agent?.transform;
            if (anchor == null)
                return;

            hideAt.Remove(anchor);
            overheadText?.Invoke()?.Hide(anchor);
        }

        public void CancelAll()
        {
            hideAt.Clear();
            overheadText?.Invoke()?.HideAll();
        }

        public void Tick()
        {
            if (hideAt.Count == 0)
                return;

            var now = clock();
            due.Clear();

            foreach (var entry in hideAt)
            {
                if (entry.Value <= now || entry.Key == null)
                    due.Add(entry.Key);
            }

            for (var i = 0; i < due.Count; i++)
            {
                hideAt.Remove(due[i]);

                if (due[i] != null)
                    overheadText?.Invoke()?.Hide(due[i]);
            }
        }

        static float RevealDuration(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0f;

            var typewriter = (ModuleSettingsLoader.GetModuleSettings(ModuleIdentifier.Dialogue) as DialogueSettings)
                ?.GetUiSettings()?.Typewriter;

            if (typewriter == null || !typewriter.Enabled || !typewriter.ApplyToOverheadText)
                return 0f;

            return text.Length / Mathf.Max(1f, typewriter.CharactersPerSecond);
        }
    }
}
