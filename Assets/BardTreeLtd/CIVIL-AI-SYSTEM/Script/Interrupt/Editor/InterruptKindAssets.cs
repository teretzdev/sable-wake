#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Interrupt.Editor
{
    public static class InterruptKindAssets
    {
        const string FOLDER_PREF = "BardTreeLtd.CivilAI.InterruptKindFolder";
        const string FALLBACK_FOLDER = "Assets";

        public static string DefaultFolder()
        {
            string remembered = EditorPrefs.GetString(FOLDER_PREF, string.Empty);

            if (AssetDatabase.IsValidFolder(remembered))
                return remembered;

            foreach (string guid in AssetDatabase.FindAssets($"t:{nameof(InterruptKind)}"))
            {
                string folder = Path.GetDirectoryName(AssetDatabase.GUIDToAssetPath(guid))?.Replace('\\', '/');

                if (folder != null && folder.StartsWith(FALLBACK_FOLDER) && AssetDatabase.IsValidFolder(folder))
                    return folder;
            }

            return FALLBACK_FOLDER;
        }

        public static bool TryCreate(InterruptKind draft, string folder, string name, out string error)
        {
            name = name?.Trim();

            if (string.IsNullOrEmpty(name))
            {
                error = "Give the kind a name.";
                return false;
            }

            if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                error = "The name has a character a file name cannot hold.";
                return false;
            }

            if (!AssetDatabase.IsValidFolder(folder))
            {
                error = $"'{folder}' is not a folder in this project.";
                return false;
            }

            string path = $"{folder}/{name}.asset";

            if (AssetDatabase.LoadMainAssetAtPath(path) != null)
            {
                error = $"'{path}' already exists.";
                return false;
            }

            draft.hideFlags = HideFlags.None;
            AssetDatabase.CreateAsset(draft, path);
            AssetDatabase.SaveAssets();
            EditorPrefs.SetString(FOLDER_PREF, folder);

            error = null;
            return true;
        }

        public static bool TryMakeProjectFolder(string absolute, out string folder)
        {
            folder = null;

            if (string.IsNullOrEmpty(absolute))
                return false;

            string root = Application.dataPath.Replace('\\', '/');
            absolute = absolute.Replace('\\', '/');

            if (absolute != root && !absolute.StartsWith(root + "/"))
                return false;

            folder = FALLBACK_FOLDER + absolute.Substring(root.Length);
            return true;
        }
    }
}
#endif
