#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.CivilAiSystem.Requirements.Conditions;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.Shared.Requirements;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Bark.Editor
{
    public static class BarkEditorAssets
    {
        public const string SystemFolder = "BarkSystem";
        public const string CollectionFolder = "Collection";
        public const string LineFolder = "Line";
        public const string GeneralSelectorAssetName = "General.asset";

        public static string GeneralSelectorAssetPath => SettingsLoader.GetAssetPath(SystemFolder, GeneralSelectorAssetName);

        public static BarkSelector LoadGeneralSelector()
        {
            return Resources.Load<BarkSelector>(SettingsLoader.GetResourcesAddress(GlobalBarkSource.SelectorResourcePath));
        }

        public static BarkSelector CreateGeneralSelector()
        {
            var existing = AssetDatabase.LoadAssetAtPath<BarkSelector>(GeneralSelectorAssetPath);
            if (existing != null)
                return existing;

            EnsureFolder(SettingsLoader.GetAssetPath(SystemFolder));
            var selector = ScriptableObject.CreateInstance<BarkSelector>();
            AssetDatabase.CreateAsset(selector, GeneralSelectorAssetPath);
            AssetDatabase.SaveAssets();
            return selector;
        }

        public static BarkCollection CreateCollection()
        {
            var folder = SettingsLoader.GetAssetPath(SystemFolder, CollectionFolder);
            EnsureFolder(folder);

            var collection = ScriptableObject.CreateInstance<BarkCollection>();
            AssetDatabase.CreateAsset(collection, folder + "/" + Guid.NewGuid() + ".asset");
            return collection;
        }

        public static BarkData CreateLine()
        {
            var folder = SettingsLoader.GetAssetPath(SystemFolder, LineFolder);
            EnsureFolder(folder);

            var line = ScriptableObject.CreateInstance<BarkData>();
            AssetDatabase.CreateAsset(line, folder + "/" + Guid.NewGuid() + ".asset");
            return line;
        }

        public static BarkCollection CreateCollectionForJob(string jobId, string jobName)
        {
            var selector = LoadGeneralSelector() ?? CreateGeneralSelector();
            var label = string.IsNullOrWhiteSpace(jobName) ? "Job" : jobName;

            var collection = CreateCollection();
            collection.collectionName = label;

            var requirement = CreateRequirement(label);
            requirement.AddCondition(CreateJobCondition(jobId, jobName, label));

            var requirements = collection.GetRequirementCollection();
            requirements.Add(requirement);

            selector.AddCollection(collection);

            EditorUtility.SetDirty(requirement);
            EditorUtility.SetDirty(requirements);
            EditorUtility.SetDirty(collection);
            EditorUtility.SetDirty(selector);
            AssetDatabase.SaveAssets();

            return collection;
        }

        public static List<BarkCollection> FindCollectionsForJob(string jobId)
        {
            var found = new List<BarkCollection>();
            var selector = LoadGeneralSelector();

            if (selector == null || string.IsNullOrWhiteSpace(jobId))
                return found;

            foreach (var collection in selector.GetCollections())
            {
                if (collection != null && TargetsJob(collection, jobId))
                    found.Add(collection);
            }

            return found;
        }

        // Not GetRequirementCollection, which creates and saves an asset as a side effect.
        static bool TargetsJob(BarkCollection collection, string jobId)
        {
            var requirements = collection.requirementCollection?.requirements;
            if (requirements == null)
                return false;

            foreach (var requirement in requirements)
            {
                var conditions = requirement?.conditions;
                if (conditions == null)
                    continue;

                foreach (var condition in conditions)
                {
                    if (condition is ConditionCivilAgentJobEquals job
                        && string.Equals(job.jobId, jobId, StringComparison.Ordinal))
                        return true;
                }
            }

            return false;
        }

        static Requirement CreateRequirement(string label)
        {
            var folder = SharedPaths.GetSharedResourceAssetPath(SharedPaths.RequirementFolder);
            EnsureFolder(folder);

            var requirement = ScriptableObject.CreateInstance<Requirement>();
            requirement.name = label;
            AssetDatabase.CreateAsset(requirement, UniquePath(folder, label));
            return requirement;
        }

        static ConditionCivilAgentJobEquals CreateJobCondition(string jobId, string jobName, string label)
        {
            var folder = SharedPaths.GetSharedResourceAssetPath(SharedPaths.ConditionsFolder);
            EnsureFolder(folder);

            var condition = ScriptableObject.CreateInstance<ConditionCivilAgentJobEquals>();
            condition.jobId = jobId;
            condition.jobName = jobName;
            condition.name = $"Job Equals - {label}";
            AssetDatabase.CreateAsset(condition, UniquePath(folder, condition.name));
            return condition;
        }

        static string UniquePath(string folder, string name)
        {
            return AssetDatabase.GenerateUniqueAssetPath($"{folder}/{Sanitise(name)}.asset");
        }

        static string Sanitise(string name)
        {
            foreach (var invalid in Path.GetInvalidFileNameChars())
                name = name.Replace(invalid, '_');

            return string.IsNullOrWhiteSpace(name) ? "Bark" : name;
        }

        public static void EnsureFolder(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath))
                return;

            var parts = assetPath.Replace('\\', '/').Split('/');
            if (parts.Length < 2)
                return;

            var current = parts[0];
            for (var i = 1; i < parts.Length; i++)
            {
                var next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
#endif
