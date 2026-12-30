#if UNITY_EDITOR
using System;
using System.Collections.Generic;

namespace BardTreeLtd.CivilAiSystem.Manager.BehaviourTreeUpdater
{
    internal static class V0130SerializedRemap
    {
        static readonly KeyValuePair<string, string>[] ScriptGuidRemap =
        {
            new KeyValuePair<string, string>("1c0048a0364d26f499dd25727e8c11a5", "72003bc57d395af46b18d8c623390b8a"),
            new KeyValuePair<string, string>("56021d1f778b980449d2b9b37b4b4e09", "6683a21d13d0e3b4e979916b47a50353"),
            new KeyValuePair<string, string>("5d81c38be8d337e488883766872e6530", "0321acff1ae90b64d8c075f6b104d105"),
            new KeyValuePair<string, string>("7b318645052808942b2094e365d62935", "e50cba2ef0b5cf34c8528cf1bdabb1aa"),
            new KeyValuePair<string, string>("9275d47cd9feca1438664249e57f6312", "d094b085ced5548438efdf581875992b"),
        };

        static readonly KeyValuePair<string, string>[] ManagedReferenceRemap =
        {
            new KeyValuePair<string, string>("ns: AISystem.Civil.Building, asm: BardTreeLtd.CivilAI", "ns: BardTreeLtd.CivilAiSystem.Civil.Building, asm: BardTreeLtd.CivilAI"),
            new KeyValuePair<string, string>("ns: AISystem.Civil.Building.Zone, asm: BardTreeLtd.CivilAI", "ns: BardTreeLtd.CivilAiSystem.Civil.Building.Zone, asm: BardTreeLtd.CivilAI"),
            new KeyValuePair<string, string>("ns: AISystem.Common.Inventory, asm: BardTreeLtd.CivilAI", "ns: BardTreeLtd.CivilAiSystem.Common.Inventory, asm: BardTreeLtd.CivilAI"),
            new KeyValuePair<string, string>("ns: AISystem.Common.Actions, asm: BardTreeLtd.CivilAI", "ns: BardTreeLtd.CivilAiSystem.Common.Actions, asm: BardTreeLtd.CivilAI"),
            new KeyValuePair<string, string>("ns: AISystem.Common.Actions.Route, asm: BardTreeLtd.CivilAI", "ns: BardTreeLtd.CivilAiSystem.Common.Actions.Route, asm: BardTreeLtd.CivilAI"),
            new KeyValuePair<string, string>("ns: AISystem.Common.POISystem, asm: BardTreeLtd.CivilAI", "ns: BardTreeLtd.CivilAiSystem.Common.POISystem, asm: BardTreeLtd.CivilAI"),
            new KeyValuePair<string, string>("ns: AISystem.Agent, asm: BardTreeLtd.CivilAI", "ns: BardTreeLtd.CivilAiSystem.Agent, asm: BardTreeLtd.CivilAI"),
            new KeyValuePair<string, string>("ns: BardTreeLtd.Shared.Utils.Base.Unity, asm: BardTreeLtd.CivilAI", "ns: BardTreeLtd.Shared.Utils.Base.Unity, asm: BardTreeLtd.Shared"),
        };

        static readonly KeyValuePair<string, string>[] ManagedReferencePrefixRemap =
        {
            new KeyValuePair<string, string>("ns: AISystem.Common.Base.Unity.", "ns: BardTreeLtd.Shared.Utils.Base.Unity."),
            new KeyValuePair<string, string>("ns: AISystem.Common.Base.Unity, asm: BardTreeLtd.CivilAI", "ns: BardTreeLtd.Shared.Utils.Base.Unity, asm: BardTreeLtd.CivilAI"),
            new KeyValuePair<string, string>("ns: AISystem.Common.Base.", "ns: BardTreeLtd.Shared.Utils.Base."),
            new KeyValuePair<string, string>("ns: AISystem.Common.Base, asm: BardTreeLtd.CivilAI", "ns: BardTreeLtd.Shared.Utils.Base, asm: BardTreeLtd.CivilAI"),
            new KeyValuePair<string, string>("ns: AISystem.", "ns: BardTreeLtd.CivilAiSystem."),
        };

        static readonly KeyValuePair<string, string>[] ManagedReferenceTypeNamePrefixRemap =
        {
            new KeyValuePair<string, string>("BardTreeLtd.CivilAI AISystem.Common.Base.Unity.", "BardTreeLtd.CivilAI BardTreeLtd.Shared.Utils.Base.Unity."),
            new KeyValuePair<string, string>("BardTreeLtd.CivilAI AISystem.Common.Base.", "BardTreeLtd.CivilAI BardTreeLtd.Shared.Utils.Base."),
            new KeyValuePair<string, string>("BardTreeLtd.CivilAI AISystem.", "BardTreeLtd.CivilAI BardTreeLtd.CivilAiSystem."),
            new KeyValuePair<string, string>("BardTreeLtd.CivilAI BardTreeLtd.Shared.Utils.Base.Unity.", "BardTreeLtd.Shared BardTreeLtd.Shared.Utils.Base.Unity."),
        };

        static readonly KeyValuePair<string, string>[] ManagedReferenceAssemblyRemap =
        {
            new KeyValuePair<string, string>("BardTreeLtd.Shared.Utils.Base.Unity, asm: BardTreeLtd.CivilAI", "BardTreeLtd.Shared.Utils.Base.Unity, asm: BardTreeLtd.Shared"),
        };

        static readonly IEnumerable<KeyValuePair<string, string>>[] Passes =
        {
            ScriptGuidRemap,
            ManagedReferenceRemap,
            ManagedReferencePrefixRemap,
            ManagedReferenceTypeNamePrefixRemap,
            ManagedReferenceAssemblyRemap,
        };

        public static string Apply(string text)
        {
            var updated = text;

            foreach (var pass in Passes)
            {
                foreach (var pair in pass)
                    updated = updated.Replace(pair.Key, pair.Value);
            }

            return updated;
        }

        // Asked as "would Apply change this" so detection can never outlive the fix.
        public static bool NeedsRemap(string text)
        {
            return !string.Equals(Apply(text), text, StringComparison.Ordinal);
        }
    }
}
#endif
