using BardTreeLtd.CivilAiSystem.Manager.BehaviourTreeUpdater;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
namespace BardTreeLtd.CivilAiSystem.Manager.JobSystem
{
    [InitializeOnLoad]
    public class PopupRunner : MonoBehaviour
    {
        static PopupPrompt window;
        static List<IUpdateProcessor> updateProcessors = new List<IUpdateProcessor>()
            {
                new V0110Update(),
                new V0130Update(),
                new V0150Update(),
            };
        public static IUpdateProcessor processorToRun;


        // Start is called before the first frame update
        static PopupRunner()
        {
            EditorApplication.delayCall += () =>
            {
                if (ShouldRunPopup())
                {
                    window = PopupPrompt.OpenWindow();
                }
             };
        }

        /// <summary>
        /// Asks the guard before doing anything expensive. This runs on every domain reload, so
        /// the common case - a project that is already up to date - must not touch the project.
        /// </summary>
        static bool ShouldRunPopup()
        {
            var decision = CivilAiUpdaterScanState.Decide(
                Application.isBatchMode,
                EditorApplication.isPlayingOrWillChangePlaymode,
                CivilAiUpdaterScanState.ReadSessionVerdict(),
                CivilAiUpdaterScanState.ReadCleanAtVersion(),
                CivilAiUpdaterScanState.CurrentMigrationVersion);

            switch (decision)
            {
                case UpdaterScanDecision.SkipNoUpdate:
                    return false;

                case UpdaterScanDecision.SkipUpdateAvailable:
                    // A scan earlier in this session already found the work. Re-offer it by name
                    // rather than repeating the scan; only fall back if the name no longer matches.
                    if (TryResolveProcessorByName(CivilAiUpdaterScanState.ReadPendingProcessorName()))
                        return true;
                    goto default;

                default:
                    var updateAvailable = ScanForProcessorToRun();
                    CivilAiUpdaterScanState.RecordScanResult(
                        updateAvailable,
                        updateAvailable ? processorToRun.GetName() : null);
                    return updateAvailable;
            }
        }

        /// <summary>
        /// Forces a fresh scan, ignoring anything cached, and reports whether work was found.
        ///
        /// The automatic path deliberately answers from cache, so opening the updater by hand
        /// has to be the way to say "look again" - otherwise a project that once came back clean
        /// could never be re-checked without an asset import.
        /// </summary>
        public static bool RescanNow()
        {
            CivilAiUpdaterScanState.Invalidate();
            processorToRun = null;

            var updateAvailable = ScanForProcessorToRun();
            CivilAiUpdaterScanState.RecordScanResult(
                updateAvailable,
                updateAvailable ? processorToRun.GetName() : null);

            return updateAvailable;
        }

        static bool TryResolveProcessorByName(string processorName)
        {
            if (string.IsNullOrEmpty(processorName))
                return false;

            for (int i = 0; i < updateProcessors.Count; i++)
            {
                if (updateProcessors[i].GetName() == processorName)
                {
                    processorToRun = updateProcessors[i];
                    return true;
                }
            }

            return false;
        }

        static bool ScanForProcessorToRun()
        {
            for (int i = 0; i < updateProcessors.Count; i++)
            {
                if (updateProcessors[i].CanBeApplied())
                {
                    processorToRun = updateProcessors[i];
                    return true;
                }
            }

            return false;
        }
    }
}

#endif
