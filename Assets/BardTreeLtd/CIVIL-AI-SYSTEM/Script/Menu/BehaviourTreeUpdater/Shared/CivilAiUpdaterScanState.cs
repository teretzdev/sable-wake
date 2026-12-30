#if UNITY_EDITOR
using System;
using UnityEditor;

namespace BardTreeLtd.CivilAiSystem.Manager.BehaviourTreeUpdater
{
    /// <summary>
    /// The verdict a cached scan can hold. Unknown means nobody has looked yet, so the caller
    /// has to do the real work.
    /// </summary>
    public enum UpdaterScanVerdict
    {
        Unknown = 0,
        NoUpdateAvailable = 1,
        UpdateAvailable = 2,
    }

    /// <summary>
    /// What the caller should do about the scan, given everything already known.
    /// </summary>
    public enum UpdaterScanDecision
    {
        /// <summary>Nothing is cached - run the real scan and report the result back.</summary>
        Scan = 0,

        /// <summary>Already answered, or answering is pointless right now. Do not prompt.</summary>
        SkipNoUpdate = 1,

        /// <summary>Already answered - an update is waiting. Prompt without scanning.</summary>
        SkipUpdateAvailable = 2,
    }

    /// <summary>
    /// Decides whether the auto-updater actually needs to scan the project, and remembers the
    /// answer so it is not recomputed on every domain reload.
    ///
    /// Two layers, for two different lifetimes:
    ///
    /// - SessionState holds the verdict for the current editor session. It survives domain
    ///   reloads, so a compile or a trip through play mode no longer re-walks the project.
    /// - EditorUserSettings holds the version this project was last found clean at, which
    ///   survives closing the editor. A project already on the current version never scans.
    ///
    /// EditorUserSettings rather than EditorPrefs for the same reason as BardTreeWelcomeState:
    /// EditorPrefs is keyed per machine, so two projects holding different versions of the
    /// product would overwrite each other's answer. EditorUserSettings is per project and per
    /// user, and lands in UserSettings/ which is not committed.
    ///
    /// Both layers are cleared by CivilAiUpdaterScanInvalidator whenever a serialized asset is
    /// imported, so importing legacy content into an already-migrated project still gets noticed.
    ///
    /// Decide and IsInvalidatingPath are static and take their inputs as arguments so the rules
    /// can be tested without an editor, an asset, or a real settings store.
    /// </summary>
    public static class CivilAiUpdaterScanState
    {
        /// <summary>The version a fully migrated project is stamped with.</summary>
        public const string CurrentMigrationVersion = "0.13.0";

        const string KeyPrefix = "BardTreeLtd.CivilAi.Updater.";
        const string CleanAtVersionKey = KeyPrefix + "CleanAtVersion";
        const string SessionVerdictKey = KeyPrefix + "SessionVerdict";
        const string SessionPendingProcessorKey = KeyPrefix + "PendingProcessor";

        static readonly string[] InvalidatingExtensions =
        {
            ".prefab",
            ".unity",
            ".asset",
            ".controller",
            ".overrideController",
            ".playable",
        };

        /// <summary>
        /// The whole decision, as a pure function of its inputs.
        ///
        /// Batch mode is the important bail: CI drives Unity headless for tests and package
        /// exports, and neither a project sweep nor a window belongs there. Play mode is the
        /// other one - the migration refuses to run in play mode anyway, so scanning for it on
        /// the way in is pure cost.
        /// </summary>
        public static UpdaterScanDecision Decide(
            bool isBatchMode,
            bool isPlayMode,
            UpdaterScanVerdict sessionVerdict,
            string cleanAtVersion,
            string currentVersion)
        {
            if (isBatchMode)
                return UpdaterScanDecision.SkipNoUpdate;
            if (isPlayMode)
                return UpdaterScanDecision.SkipNoUpdate;

            if (sessionVerdict == UpdaterScanVerdict.NoUpdateAvailable)
                return UpdaterScanDecision.SkipNoUpdate;
            if (sessionVerdict == UpdaterScanVerdict.UpdateAvailable)
                return UpdaterScanDecision.SkipUpdateAvailable;

            if (!string.IsNullOrEmpty(currentVersion)
                && string.Equals(cleanAtVersion, currentVersion, StringComparison.Ordinal))
            {
                return UpdaterScanDecision.SkipNoUpdate;
            }

            return UpdaterScanDecision.Scan;
        }

        /// <summary>
        /// Whether importing this path could plausibly change the scan's answer. Anything Unity
        /// serializes as YAML can carry a legacy script reference; everything else cannot.
        /// </summary>
        public static bool IsInvalidatingPath(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath))
                return false;

            for (var i = 0; i < InvalidatingExtensions.Length; i++)
            {
                if (assetPath.EndsWith(InvalidatingExtensions[i], StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        public static UpdaterScanVerdict ReadSessionVerdict()
        {
            var stored = SessionState.GetInt(SessionVerdictKey, (int)UpdaterScanVerdict.Unknown);
            return Enum.IsDefined(typeof(UpdaterScanVerdict), stored)
                ? (UpdaterScanVerdict)stored
                : UpdaterScanVerdict.Unknown;
        }

        public static void WriteSessionVerdict(UpdaterScanVerdict verdict)
        {
            SessionState.SetInt(SessionVerdictKey, (int)verdict);
        }

        public static string ReadCleanAtVersion()
        {
            return EditorUserSettings.GetConfigValue(CleanAtVersionKey);
        }

        public static void MarkCleanAt(string version)
        {
            EditorUserSettings.SetConfigValue(CleanAtVersionKey, version ?? string.Empty);
        }

        /// <summary>
        /// Which processor the last scan found work for, so a pending update can be re-offered
        /// after a domain reload without repeating the scan that found it.
        /// </summary>
        public static string ReadPendingProcessorName()
        {
            return SessionState.GetString(SessionPendingProcessorKey, string.Empty);
        }

        /// <summary>
        /// Records the outcome of a real scan in both layers. A clean result is worth persisting
        /// past the session; a pending one is not, because the very next thing the user is
        /// expected to do is run the migration that changes it.
        /// </summary>
        public static void RecordScanResult(bool updateAvailable, string pendingProcessorName = null)
        {
            WriteSessionVerdict(updateAvailable
                ? UpdaterScanVerdict.UpdateAvailable
                : UpdaterScanVerdict.NoUpdateAvailable);

            SessionState.SetString(SessionPendingProcessorKey, pendingProcessorName ?? string.Empty);

            if (!updateAvailable)
                MarkCleanAt(CurrentMigrationVersion);
        }

        /// <summary>Forgets both layers, so the next check does the real work again.</summary>
        public static void Invalidate()
        {
            WriteSessionVerdict(UpdaterScanVerdict.Unknown);
            SessionState.SetString(SessionPendingProcessorKey, string.Empty);
            EditorUserSettings.SetConfigValue(CleanAtVersionKey, null);
        }
    }

    /// <summary>
    /// Drops the cached scan verdict when a serialized asset lands in the project, so a customer
    /// importing legacy content after migrating is still offered the upgrade.
    /// </summary>
    public class CivilAiUpdaterScanInvalidator : AssetPostprocessor
    {
        static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            if (ContainsInvalidatingPath(importedAssets) || ContainsInvalidatingPath(movedAssets))
                CivilAiUpdaterScanState.Invalidate();
        }

        static bool ContainsInvalidatingPath(string[] assetPaths)
        {
            if (assetPaths == null)
                return false;

            for (var i = 0; i < assetPaths.Length; i++)
            {
                if (CivilAiUpdaterScanState.IsInvalidatingPath(assetPaths[i]))
                    return true;
            }

            return false;
        }
    }
}
#endif
