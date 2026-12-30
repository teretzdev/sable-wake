#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.CivilAiSystem.Module;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Manager.BehaviourTreeUpdater
{
    public class V0150Update : IUpdateProcessor
    {
        const string Name = "V0.14.0 -> V0.15.0";

        public bool CanBeApplied()
        {
            return GetSettings() != null && GetSettings().animation?.profile == null;
        }

        public string GetName()
        {
            return Name;
        }

        public string GetDescription()
        {
            return "Agents animate through a playable graph instead of an AnimatorController. "
                + "Creates the layer profile the graph is built from and lists any agent prefab "
                + "still pointing at a controller.";
        }

        public bool Process()
        {
            var settings = GetSettings();

            if (settings == null)
            {
                Debug.LogWarning("Could not load the Civil AI module settings, so no animation profile was created.");
                return false;
            }

            settings.animation ??= new AnimationModuleSettings();

            if (settings.animation.profile == null)
            {
                settings.animation.profile = CreateProfileBeside(settings);
                EditorUtility.SetDirty(settings);
            }

            settings.animation.coreSelector ??= FindFirstAsset<Animation.Core.CoreAnimationSelector>();

            ReportRemainingControllers();

            AssetDatabase.SaveAssets();
            return true;
        }

        static AgentAnimationProfile CreateProfileBeside(CivilAIModuleSettings settings)
        {
            var settingsPath = AssetDatabase.GetAssetPath(settings);
            var folder = string.IsNullOrEmpty(settingsPath)
                ? CivilAIPaths.CanonicalResourcesAssetPath
                : System.IO.Path.GetDirectoryName(settingsPath).Replace('\\', '/');

            var path = AssetDatabase.GenerateUniqueAssetPath(folder + "/AgentAnimationProfile.asset");
            var profile = AgentAnimationProfile.CreateDefault();

            AssetDatabase.CreateAsset(profile, path);
            Debug.Log("Created the agent animation profile at " + path + ".");
            return profile;
        }

        static void ReportRemainingControllers()
        {
            var carrying = new List<string>();

            foreach (var guid in AssetDatabase.FindAssets("t:Prefab"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

                if (prefab == null || prefab.GetComponentInChildren<Agent.AgentService>(true) == null)
                    continue;

                if (prefab.GetComponentsInChildren<Animator>(true).Any(animator => animator.runtimeAnimatorController != null))
                    carrying.Add(path);
            }

            if (carrying.Count == 0)
                return;

            Debug.Log(
                "These agent prefabs still name an AnimatorController. Nothing reads it now, so they work as they "
                + "are, but the reference can be cleared:\n  " + string.Join("\n  ", carrying));
        }

        static CivilAIModuleSettings GetSettings()
        {
            return Module.Utils.SettingsLoader.GetModuleSettings() as CivilAIModuleSettings;
        }

        static T FindFirstAsset<T>() where T : Object
        {
            var guid = AssetDatabase.FindAssets("t:" + typeof(T).Name).FirstOrDefault();
            return string.IsNullOrEmpty(guid) ? null : AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
        }
    }
}
#endif
