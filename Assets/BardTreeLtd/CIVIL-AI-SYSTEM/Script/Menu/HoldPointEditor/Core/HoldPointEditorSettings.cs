#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    // Per project, unlike EditorPrefs; GlobalObjectId also reaches FBX sub-clips and scene objects.
    internal static class HoldPointEditorSettings
    {
        const string KEY_PREFIX = "BardTreeLtd.CivilAi.HoldPointEditor.";
        // The tool's name before it could edit hold points, so saved lists still load.
        const string OLD_KEY_PREFIX = "BardTreeLtd.CivilAi.PoseDebugger.";

        static string Read(string key)
        {
            return EditorUserSettings.GetConfigValue(KEY_PREFIX + key) ?? EditorUserSettings.GetConfigValue(OLD_KEY_PREFIX + key);
        }

        public static string GetString(string key, string fallback = "")
        {
            return Read(key) ?? fallback;
        }

        public static void SetString(string key, string value)
        {
            EditorUserSettings.SetConfigValue(KEY_PREFIX + key, value);
        }

        public static int GetInt(string key, int fallback)
        {
            return int.TryParse(Read(key), out var value) ? value : fallback;
        }

        public static bool GetBool(string key, bool fallback)
        {
            var value = Read(key);

            return string.IsNullOrEmpty(value) ? fallback : value == "1";
        }

        public static void SetBool(string key, bool value)
        {
            SetString(key, value ? "1" : "0");
        }

        public static T GetObject<T>(string key) where T : Object
        {
            return FromId(GetString(key)) as T;
        }

        public static void SetObject(string key, Object value)
        {
            SetString(key, ToId(value));
        }

        public static List<T> GetObjects<T>(string key) where T : Object
        {
            return GetString(key)
                .Split('\n')
                .Select(FromId)
                .OfType<T>()
                .ToList();
        }

        public static void SetObjects<T>(string key, IEnumerable<T> values) where T : Object
        {
            SetString(key, string.Join("\n", values.Where(value => value != null).Select(ToId)));
        }

        static string ToId(Object value)
        {
            return value == null ? "" : GlobalObjectId.GetGlobalObjectIdSlow(value).ToString();
        }

        static Object FromId(string id)
        {
            if (string.IsNullOrEmpty(id) || !GlobalObjectId.TryParse(id, out var globalId))
                return null;

            return GlobalObjectId.GlobalObjectIdentifierToObjectSlow(globalId);
        }
    }
}
#endif
