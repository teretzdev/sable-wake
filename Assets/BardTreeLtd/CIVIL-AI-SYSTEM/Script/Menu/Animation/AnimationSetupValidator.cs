#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.CivilAiSystem.Animation.Core;
using CORE_CLIP = BardTreeLtd.CivilAiSystem.Animation.Core.ANIMATION_CLIP_TYPE;
using BardTreeLtd.CivilAiSystem.Animation.Dynamic;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.Animation
{
    public static class AnimationSetupValidator
    {
        [MenuItem("BardTreeLtd/Civil AI/Validate Animation Setup", false, 2)]
        public static void Validate()
        {
            var issues = new List<string>();
            var settings = Module.Utils.SettingsLoader.GetModuleSettings() as CivilAIModuleSettings;
            var profile = settings?.animation?.profile;

            if (settings == null)
                issues.Add("Could not load the Civil AI module settings.");
            else if (profile == null)
                issues.Add("No animation profile is set, so agents play locomotion only and endpoint clips have nowhere to go.");

            CheckProfile(profile, issues);
            CheckCoreSets(settings?.animation?.coreSelector, issues);
            CheckAuthoredLayers(profile, issues);
            CheckAgentPrefabs(issues);

            Report(issues);
        }

        static void CheckProfile(AgentAnimationProfile profile, List<string> issues)
        {
            if (profile == null)
                return;

            if (profile.LayerCount == 0)
                issues.Add($"Profile '{profile.name}' defines no layers.");

            var seen = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);

            for (var i = 0; i < profile.LayerCount; i++)
            {
                var layer = profile.GetLayer(i);

                if (layer == null || string.IsNullOrWhiteSpace(layer.name))
                {
                    issues.Add($"Profile '{profile.name}' layer {i + 1} has no name, so nothing can select it.");
                    continue;
                }

                if (!seen.Add(layer.name))
                    issues.Add($"Profile '{profile.name}' has more than one layer named '{layer.name}'; the first wins.");

                if (layer.additive && layer.mask == null)
                {
                    issues.Add(
                        $"Profile '{profile.name}' layer '{layer.name}' is additive with no mask, which adds a whole-body "
                        + "pose on top of locomotion. Additive wants clips authored as offsets and usually a mask.");
                }
            }
        }

        static void CheckCoreSets(CoreAnimationSelector selector, List<string> issues)
        {
            if (selector == null)
            {
                issues.Add("No core animation selector is set, so agents have no idle, move or rotate clips.");
                return;
            }

            foreach (var group in selector.GetCollections())
            {
                if (group == null)
                    continue;

                var set = group.GetAnimationSet();

                if (set == null)
                    continue;

                CheckLooping(set.GetClip(CORE_CLIP.IDLE), group.modeName, "idle", issues);
                CheckLooping(set.GetClip(CORE_CLIP.MOVE), group.modeName, "move", issues);

                if (set.GetClip(CORE_CLIP.IDLE) == null)
                    issues.Add($"Core group '{group.modeName}' has no idle clip, so the agent has nothing to stand in.");
            }
        }

        static void CheckLooping(AnimationClip clip, string groupName, string slot, List<string> issues)
        {
            if (clip == null || clip.isLooping)
                return;

            issues.Add(
                $"Core group '{groupName}' {slot} clip '{clip.name}' is not set to loop. A playable honours the clip's "
                + "own loop setting where a controller state looped it regardless -- tick Loop Time on the clip.");
        }

        static void CheckAuthoredLayers(AgentAnimationProfile profile, List<string> issues)
        {
            foreach (var guid in AssetDatabase.FindAssets("t:ScriptableObject"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);

                foreach (var group in CollectDynamicGroups(AssetDatabase.LoadAllAssetsAtPath(path)))
                {
                    var layer = group.GetLayer();

                    if (string.IsNullOrEmpty(layer))
                        continue;

                    if (profile == null || profile.IndexOf(layer) < 0)
                        issues.Add($"{path} names animation layer '{layer}', which the profile does not define.");
                }
            }
        }

        static IEnumerable<DynamicAnimationGroup> CollectDynamicGroups(Object[] assets)
        {
            foreach (var asset in assets)
            {
                if (asset == null)
                    continue;

                foreach (var field in asset.GetType()
                    .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance))
                {
                    if (field.FieldType == typeof(EndpointBehaviour) && field.GetValue(asset) is EndpointBehaviour behaviour
                        && behaviour.dynamicAnimationGroup != null)
                    {
                        yield return behaviour.dynamicAnimationGroup;
                    }

                    if (field.FieldType == typeof(DynamicAnimationGroup) && field.GetValue(asset) is DynamicAnimationGroup group)
                        yield return group;
                }
            }
        }

        static void CheckAgentPrefabs(List<string> issues)
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Prefab"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

                if (prefab == null || prefab.GetComponentInChildren<Agent.AgentService>(true) == null)
                    continue;

                var animators = prefab.GetComponentsInChildren<Animator>(true);

                if (animators.Length == 0)
                {
                    issues.Add($"{path} is an agent with no Animator, so there is nothing for the graph to drive.");
                    continue;
                }

                if (animators.Any(animator => animator.runtimeAnimatorController != null))
                    issues.Add($"{path} still names an AnimatorController. Nothing reads it now; the reference can be cleared.");

                if (animators.All(animator => animator.avatar == null))
                {
                    issues.Add(
                        $"{path} has no Animator with an avatar. The graph binds to the first Animator it finds instead, "
                        + "which is arbitrary when there is more than one.");
                }
            }
        }

        static void Report(List<string> issues)
        {
            if (issues.Count == 0)
            {
                Debug.Log("Animation setup looks right: profile, core sets, authored layers and agent prefabs all check out.");
                return;
            }

            Debug.LogWarning(
                $"Animation setup found {issues.Count} thing(s) to look at:\n  " + string.Join("\n  ", issues));
        }
    }
}
#endif
