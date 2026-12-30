#if UNITY_EDITOR
using System;
using BardTreeLtd.CivilAiSystem.Module;

namespace BardTreeLtd.CivilAiSystem.Manager.BehaviourTreeUpdater
{
    internal static class V0130SettingsMarkers
    {
        public const string MigratedVersion = "0.13.0";

        const string VersionKey = "version";
        const string NavModeKey = "navMode";
        const string ActionTypeCollectionRepositoryKey = "actionTypeCollectionRepository";
        const string LegacyVersionMarker = "version: 0.12.";
        const string LegacySettingsScriptMarker = "guid: 7b318645052808942b2094e365d62935";
        const string LegacyResourceLocationMarker = "resourceFileLocation:";

        static readonly string[] LineBreaks = { "\r\n", "\n" };

        public static bool ContainsLegacySettingsMarker(string text)
        {
            return text.Contains(LegacyVersionMarker)
                || text.Contains(LegacySettingsScriptMarker)
                || text.Contains(LegacyResourceLocationMarker);
        }

        // A file with no version line cannot be stamped, so it is not reported as needing one.
        public static bool NeedsLegacyVersionStamp(string text)
        {
            var version = ReadScalarValue(text, VersionKey);

            return ContainsLegacySettingsMarker(text)
                && version != null
                && !string.Equals(version, MigratedVersion, StringComparison.Ordinal);
        }

        public static string StampMigratedVersion(string text)
        {
            var lines = text.Split(LineBreaks, StringSplitOptions.None);
            for (var i = 0; i < lines.Length; i++)
            {
                var trimmed = lines[i].TrimStart();
                if (trimmed.StartsWith(VersionKey + ":", StringComparison.Ordinal))
                {
                    var prefixLength = lines[i].Length - trimmed.Length;
                    lines[i] = lines[i].Substring(0, prefixLength) + VersionKey + ": " + MigratedVersion;
                    break;
                }
            }

            return string.Join("\n", lines);
        }

        public static bool NeedsModuleSettingsUpgrade(string text)
        {
            return IsLegacyActionTypeCollectionRepository(ReadScalarValue(text, ActionTypeCollectionRepositoryKey))
                || !text.Contains(NavModeKey + ":");
        }

        public static string NormalizeActionTypeCollectionPath(string repository)
        {
            return IsLegacyActionTypeCollectionRepository(repository)
                ? CivilAIPaths.DefaultActionTypeCollectionRepository
                : repository;
        }

        public static string ReadScalarValue(string text, string key)
        {
            var lines = text.Split(LineBreaks, StringSplitOptions.None);
            foreach (var line in lines)
            {
                var trimmed = line.TrimStart();
                if (trimmed.StartsWith(key + ":", StringComparison.Ordinal))
                    return trimmed.Substring(key.Length + 1).Trim();
            }

            return null;
        }

        static bool IsLegacyActionTypeCollectionRepository(string repository)
        {
            return string.Equals(repository, CivilAIPaths.LegacyActionTypeCollectionRepository, StringComparison.Ordinal);
        }
    }
}
#endif
