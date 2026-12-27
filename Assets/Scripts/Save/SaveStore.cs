// Save file store (T14, planning/SaveSystem.md).
// Path: Application.persistentDataPath/save.json. Write on every change. Load on boot.
// A bad file, or a file with a missing or unknown saveVersion, starts a new save.

using System;
using System.IO;
using Breachline.Rules;
using UnityEngine;

namespace Breachline.Save
{
    public static class SaveStore
    {
        public const string FileName = "save.json";

        /// <summary>Full path of the save file.</summary>
        public static string FullPath
        {
            get { return Path.Combine(Application.persistentDataPath, FileName); }
        }

        public static bool FileExists
        {
            get { return File.Exists(FullPath); }
        }

        /// <summary>Load the save. A missing or bad file starts a new save.</summary>
        public static SaveData Load()
        {
            try
            {
                if (!File.Exists(FullPath)) return SaveRules.NewGame();
                string raw = File.ReadAllText(FullPath);
                return SaveRules.LoadOrNew(raw);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Breachline] Save load failed: " + e.Message);
                return SaveRules.NewGame();
            }
        }

        /// <summary>Write the save with saveVersion 1. Called on every change.</summary>
        public static bool Save(SaveData state)
        {
            if (state == null) return false;
            try
            {
                string json = SaveRules.Create(state, DateTime.UtcNow.ToString("o"));
                string dir = Path.GetDirectoryName(FullPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(FullPath, json);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Breachline] Save write failed: " + e.Message);
                return false;
            }
        }

        /// <summary>Remove the save file (used by tests).</summary>
        public static void Delete()
        {
            try
            {
                if (File.Exists(FullPath)) File.Delete(FullPath);
            }
            catch (Exception) { }
        }
    }
}
