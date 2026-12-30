#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BardTreeLtd.CivilAiSystem.Manager.BehaviourTreeUpdater
{
    public static class BehaviourTreeHelper 
    {
        public static List<string> GetBehaviourTree(string fileAddress)
        {
            List<string> nodeGroups = new List<string>();
            string fullPath = Path.Combine(SettingsLoader.GetResourceAbsolutePath(), fileAddress.Replace('/', Path.DirectorySeparatorChar));

            if (!System.IO.Directory.Exists(fullPath))
                return nodeGroups;

            string[] groups = System.IO.Directory.GetDirectories(fullPath);

            foreach (string group in groups)
            {
                nodeGroups.Add(Path.GetFileName(group));
            }

            return nodeGroups;
        }

        public static string GetBehaviourTreeVersion(string fileAddress)
        {
            string fullPath = Path.Combine(SettingsLoader.GetResourceAbsolutePath(), fileAddress.Replace('/', Path.DirectorySeparatorChar), "nodes.aiflowchart");
            string fileData = System.IO.File.ReadAllText(fullPath);

            List<string> lines = new List<string>(fileData.Split("\n"[0]));
            return lines[1];
        }

        public static void UpdateBehaviourTreeVersion(string fileAddress, string version)
        {
            string fullPath = Path.Combine(SettingsLoader.GetResourceAbsolutePath(), fileAddress.Replace('/', Path.DirectorySeparatorChar), "nodes.aiflowchart");

            string[] lines = File.ReadAllLines(fullPath);
            lines[1] = $"{version}";
            File.WriteAllLines(fullPath, lines);
        }

        public static bool IsOlderVersionThanCurrent(string version, string maxVersion = null)
        {
            string currentVersion = maxVersion == null ? SettingsLoader.GetVersion() : maxVersion;

            string[] currentVersionValues = VersionBreakdown(currentVersion);
            string[] itemVersion = VersionBreakdown(version);

            int count = Math.Min(currentVersionValues.Length, itemVersion.Length);
            for (int i = 0; i < count; i++)
            {
                if (!int.TryParse(currentVersionValues[i].Trim(), out int current) ||
                    !int.TryParse(itemVersion[i].Trim(), out int item))
                    return false;

                if (current > item) return true;
                if (current < item) return false;
            }

            return false;
        }

        public static bool IsOlderVersion(string fileAddress, string maxVersion = null)
        {
            try
            {
                var version = GetBehaviourTreeVersion(fileAddress);
                return IsOlderVersionThanCurrent(version, maxVersion);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string[] VersionBreakdown(string version)
        {
            if (!version.Contains(","))
            {
                string cleaned = version.Replace("V", "").Replace("\r", "");
                return cleaned.Split(".");
            }

            return new string[] {
                "8", "0", "0"
            };
        }
    }
}
#endif
