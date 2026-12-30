using System.IO;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.Shared.Module
{
    public static class SharedPaths
    {
        public const string BardTreeLtdAssetRoot = "Assets/BardTreeLtd";
        public const string SharedModuleConfigDirectory = "Assets/BardTreeLtd/Shared/Module/Registry/Assets/ModuleConfigurations";

        public const string CanonicalResourcesAssetRoot = "Assets/BardTreeLtd/Resources";
        public const string LegacyResourcesAssetRoot = "Assets/Resources/BardTreeLtd";
        public const string SharedResourcesFolder = "Shared";
        public const string RequirementsFolder = "Requirements";
        public const string RequirementFolder = "Requirement";
        public const string ConditionsFolder = "Conditions";
        public const string ModulesFolder = "Modules";
        public const string CollectionFolder = "Collection";

        public static string CanonicalResourcesAbsoluteRoot => Path.Combine(Application.dataPath, "BardTreeLtd", "Resources");

        public static string LegacyResourcesAbsoluteRoot => Path.Combine(Application.dataPath, "Resources", "BardTreeLtd");

        public static string ActiveResourcesAssetRoot => Directory.Exists(CanonicalResourcesAbsoluteRoot)
            ? CanonicalResourcesAssetRoot
            : LegacyResourcesAssetRoot;

        public static string ActiveResourcesAbsoluteRoot => Directory.Exists(CanonicalResourcesAbsoluteRoot)
            ? CanonicalResourcesAbsoluteRoot
            : LegacyResourcesAbsoluteRoot;

        public static string GetActiveResourceAssetPath(params string[] parts)
        {
            return CombineAssetPath(ActiveResourcesAssetRoot, parts);
        }

        public static string GetActiveResourceAbsolutePath(params string[] parts)
        {
            return Path.Combine(new[] { ActiveResourcesAbsoluteRoot }.Concat(parts).ToArray());
        }

        public static string GetLegacyResourceAssetPath(params string[] parts)
        {
            return CombineAssetPath(LegacyResourcesAssetRoot, parts);
        }

        public static string GetLegacyResourceAbsolutePath(params string[] parts)
        {
            return Path.Combine(new[] { LegacyResourcesAbsoluteRoot }.Concat(parts).ToArray());
        }

        // Shared module resources live under the canonical root at Resources/Shared/...
        // (conditions, individual requirements, requirement collections, localisation).
        public static string GetSharedResourceAssetPath(params string[] parts)
        {
            return CombineAssetPath(GetActiveResourceAssetPath(SharedResourcesFolder), parts);
        }

        public static string GetSharedResourceAbsolutePath(params string[] parts)
        {
            return Path.Combine(new[] { GetActiveResourceAbsolutePath(SharedResourcesFolder) }.Concat(parts).ToArray());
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
