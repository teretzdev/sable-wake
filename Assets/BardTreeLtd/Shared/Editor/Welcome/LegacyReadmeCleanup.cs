#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.Shared.Editor.Welcome
{
    /// <summary>
    /// Removes the Readme assets this window replaces.
    ///
    /// Importing a .unitypackage never deletes anything, so a customer upgrading in place
    /// keeps the old TutorialInfo folder - and its ReadmeEditor is [InitializeOnLoad] and
    /// force-selects the Readme asset on every project open, which would fight this window
    /// forever. Deleting it is therefore part of the upgrade, not housekeeping.
    ///
    /// Only Bard Tree Ltd paths are ever touched. The URP template readme at
    /// Assets/TutorialInfo belongs to the customer's project, not to us.
    /// </summary>
    public static class LegacyReadmeCleanup
    {
        public static readonly string[] LegacyPaths =
        {
            "Assets/BardTreeLtd/CIVIL-AI-SYSTEM/Readme.asset",
            "Assets/BardTreeLtd/CIVIL-AI-SYSTEM/TutorialInfo",
        };

        public static List<string> FindLeftovers()
        {
            var found = new List<string>();

            foreach (var path in LegacyPaths)
            {
                if (AssetDatabase.IsValidFolder(path) || AssetDatabase.LoadMainAssetAtPath(path) != null)
                    found.Add(path);
            }

            return found;
        }

        [MenuItem("BardTreeLtd/Help/Remove Legacy Readme Files", false, 122)]
        public static void RemoveWithPrompt()
        {
            var leftovers = FindLeftovers();
            if (leftovers.Count == 0)
            {
                EditorUtility.DisplayDialog(
                    "Nothing to remove",
                    "No legacy Bard Tree Ltd readme files were found in this project.",
                    "Close");
                return;
            }

            var message = "These files are left over from the old readme and have been replaced by "
                          + "the Bard Tree Ltd welcome window:\n\n"
                          + string.Join("\n", leftovers)
                          + "\n\nDelete them?";

            if (!EditorUtility.DisplayDialog("Remove legacy readme files", message, "Delete", "Cancel"))
                return;

            Remove(leftovers);
        }

        public static void Remove(IEnumerable<string> paths)
        {
            var failed = new List<string>();

            foreach (var path in paths)
            {
                if (!AssetDatabase.DeleteAsset(path))
                    failed.Add(path);
            }

            AssetDatabase.Refresh();

            if (failed.Count > 0)
                Debug.LogWarning("[BardTreeLtd] Could not delete: " + string.Join(", ", failed));
        }

        [MenuItem("BardTreeLtd/Help/Remove Legacy Readme Files", true)]
        static bool ValidateRemove() => FindLeftovers().Count > 0;
    }
}
#endif
