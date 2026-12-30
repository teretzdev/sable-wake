using System.IO;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Module
{
    public static class CivilAIPaths
    {
        public const string ResourcesRoot = "CIVIL-AI-SYSTEM";
        public const string AssetRootFolderName = "CIVIL-AI-SYSTEM";
        public const string LegacyAssetRootFolderName = "CIVIL-AI-SYSTEM";

        public const string BehaviourTreeFolder = "BehaviourTree";
        public const string SpawnFolder = "Spawn";
        public const string SystemFolder = "System";
        public const string TriggerFolder = "Trigger";
        public const string ConditionFolder = "Condition";
        public const string ModuleSettingsAssetName = "ModuleSettings.asset";
        public const string LegacySettingsAssetName = "Settings.asset";
        public const string LegacyActionTypeCollectionRepository = "V3";
        public const string DefaultActionTypeCollectionRepository = SystemFolder + "/ActionType/V3";

        public static string CanonicalResourcesAssetPath => "Assets/BardTreeLtd/Resources/CIVIL-AI-SYSTEM";

        public static string LegacyResourcesAssetPath => "Assets/BardTreeLtd/CIVIL-AI-SYSTEM/Resources";

        public static string CanonicalResourcesAbsolutePath => Path.Combine(Application.dataPath, "BardTreeLtd", "Resources", AssetRootFolderName);

        public static string LegacyResourcesAbsolutePath => Path.Combine(Application.dataPath, "BardTreeLtd", LegacyAssetRootFolderName, "Resources");

        public static string ActiveResourcesAssetPath => Directory.Exists(CanonicalResourcesAbsolutePath)
            ? CanonicalResourcesAssetPath
            : LegacyResourcesAssetPath;

        public static string ActiveResourcesAbsolutePath => Directory.Exists(CanonicalResourcesAbsolutePath)
            ? CanonicalResourcesAbsolutePath
            : LegacyResourcesAbsolutePath;

        public static string GetResourcesPath(string relativePath = "")
        {
            return CombineResourcesPath(ResourcesRoot, relativePath);
        }

        public static string GetAssetPath(params string[] parts)
        {
            return CombineAssetPath(ActiveResourcesAssetPath, parts);
        }

        public static string GetCanonicalAssetPath(params string[] parts)
        {
            return CombineAssetPath(CanonicalResourcesAssetPath, parts);
        }

        public static string GetLegacyAssetPath(params string[] parts)
        {
            return CombineAssetPath(LegacyResourcesAssetPath, parts);
        }

        public static string GetAbsolutePath(params string[] parts)
        {
            return Path.Combine(new[] { ActiveResourcesAbsolutePath }.Concat(parts).ToArray());
        }

        public static string GetAbsolutePathFromResourcesPath(string resourcesPath)
        {
            if (string.IsNullOrWhiteSpace(resourcesPath))
            {
                return ActiveResourcesAbsolutePath;
            }

            var normalizedPath = resourcesPath.Replace('\\', '/');
            var relativePath = normalizedPath.StartsWith(ResourcesRoot + "/")
                ? normalizedPath.Substring(ResourcesRoot.Length + 1)
                : normalizedPath;

            return GetAbsolutePath(relativePath.Replace('/', Path.DirectorySeparatorChar));
        }

        public static string GetCanonicalAbsolutePath(params string[] parts)
        {
            return Path.Combine(new[] { CanonicalResourcesAbsolutePath }.Concat(parts).ToArray());
        }

        public static string GetLegacyAbsolutePath(params string[] parts)
        {
            return Path.Combine(new[] { LegacyResourcesAbsolutePath }.Concat(parts).ToArray());
        }

        public static string GetModuleSettingsResourcesPath()
        {
            return GetResourcesPath(SystemFolder + "/ModuleSettings");
        }

        public static string GetModuleSettingsAssetPath()
        {
            return GetAssetPath(SystemFolder, ModuleSettingsAssetName);
        }

        public static string GetLegacySettingsAssetPath()
        {
            return GetAssetPath(SystemFolder, LegacySettingsAssetName);
        }

        public static string GetTriggerConditionAssetDirectory()
        {
            return GetAssetPath(SystemFolder, TriggerFolder, ConditionFolder);
        }

        public static string GetTriggerConditionAbsoluteDirectory()
        {
            return GetAbsolutePath(SystemFolder, TriggerFolder, ConditionFolder);
        }

        private static string CombineResourcesPath(string root, string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return root;
            }

            return $"{root}/{relativePath.TrimStart('/')}";
        }

        private static string CombineAssetPath(string root, params string[] parts)
        {
            var path = root;

            foreach (var part in parts)
            {
                if (string.IsNullOrWhiteSpace(part))
                {
                    continue;
                }

                path = path.TrimEnd('/', '\\') + "/" + part.Trim('/').Replace('\\', '/');
            }

            return path;
        }
    }
}
