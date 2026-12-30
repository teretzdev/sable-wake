using System;
using System.Collections.Generic;

namespace BardTreeLtd.Shared.Module
{
    public static class ModuleIdentifier
    {
        public const string Shared = "BardTreeLtd.Shared";
        public const string Save = "BardTreeLtd.Save";
        public const string CivilAI = "BardTreeLtd.CivilAI";
        public const string Dialogue = "BardTreeLtd.Dialogue";
        public const string Sense = "BardTreeLtd.Sense";
        public const string CivilAIDialogueIntegration = "BardTreeLtd.Integration.CivilAI.Dialogue";
        public const string DialogueCivilAIIntegration = "BardTreeLtd.Integration.Dialogue.CivilAI";
        public const string DialogueTimeline = "BardTreeLtd.Dialogue.Timeline";

        private static readonly Dictionary<string, string> Aliases = new(StringComparer.OrdinalIgnoreCase)
        {
            { Shared, Shared },
            { "Shared", Shared },
            { "bardtre.shared", Shared },
            { Save, Save },
            { "Save", Save },
            { "bardtre.save", Save },
            { CivilAI, CivilAI },
            { "Civil-AI", CivilAI },
            { "bardtre.civil-ai", CivilAI },
            { Dialogue, Dialogue },
            { "Dialogue", Dialogue },
            { "BardTreeLtd.DialogueSystem", Dialogue },
            { "bardtre.dialogue", Dialogue },
            { Sense, Sense },
            { "Sense", Sense },
            { "bardtre.sense", Sense },
            { CivilAIDialogueIntegration, CivilAIDialogueIntegration },
            { "bardtre.integration.civil-ai-dialogue", CivilAIDialogueIntegration },
            { DialogueCivilAIIntegration, DialogueCivilAIIntegration },
            { "bardtre.integration.dialogue-civil-ai", DialogueCivilAIIntegration },
            { DialogueTimeline, DialogueTimeline },
            { "bardtre.dialogue.timeline", DialogueTimeline },
        };

        public static string Normalize(string moduleId)
        {
            if (string.IsNullOrWhiteSpace(moduleId))
            {
                return moduleId;
            }

            return Aliases.TryGetValue(moduleId, out var normalized) ? normalized : moduleId;
        }

        public static bool AreEquivalent(string left, string right)
        {
            return string.Equals(Normalize(left), Normalize(right), StringComparison.OrdinalIgnoreCase);
        }
    }
}
