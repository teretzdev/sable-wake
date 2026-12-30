#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Animation;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Settings.Editor
{
    public sealed partial class CivilAISettingsDrawer
    {
        void DrawAnimationSection()
        {
            EditorGUILayout.LabelField("Animation", EditorStyles.boldLabel);

            if (animationProperty == null)
            {
                EditorGUILayout.HelpBox("Animation settings are unavailable on this asset.", MessageType.Warning);
                return;
            }

            EditorGUILayout.HelpBox(
                "Agents animate through a playable graph: a locomotion blend at the bottom, then one layer "
                + "per entry in the profile. A layer with an avatar mask drives only the bones in the mask, "
                + "so an agent can carry something while its legs keep walking.",
                MessageType.None);

            AnimationField("coreSelector", "Core Selector", "Ordered core animation groups. The first whose requirements the agent meets supplies its idle, move and rotate clips.");

            var profile = animationProperty.FindPropertyRelative("profile");
            EditorGUILayout.PropertyField(profile, new GUIContent("Layer Profile", "Layer stack every agent's graph is built from."));

            if (profile != null && profile.objectReferenceValue == null)
            {
                EditorGUILayout.HelpBox(
                    "Without a profile, agents play locomotion only -- endpoint and mount animations have nowhere to go.",
                    MessageType.Warning);

                if (GUILayout.Button("Create Default Profile"))
                    CreateDefaultAnimationProfile(profile);
            }
            else
            {
                DrawProfileLayerSummary(profile?.objectReferenceValue as AgentAnimationProfile);
            }

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Blending", EditorStyles.miniLabel);
            AnimationField("coreSetBlendSeconds", "Core Set Blend", "Seconds to crossfade when an agent changes animation mode and all three locomotion clips are replaced.");
            AnimationField("actionBlendSeconds", "Layer Blend", "Seconds to blend a layer in and out when a clip set has no fade of its own.");
            AnimationField("clipCrossfadeSeconds", "Clip Crossfade", "Seconds to crossfade between consecutive clips inside one sequence.");

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Locomotion", EditorStyles.miniLabel);
            AnimationField("turnRateAtFullWeight", "Turn Rate At Full Weight", "Turn rate, in degrees per second, at which the rotate clip reaches full weight.");
        }

        static void DrawProfileLayerSummary(AgentAnimationProfile profile)
        {
            if (profile == null || profile.LayerCount == 0)
                return;

            using (new EditorGUI.IndentLevelScope())
            {
                for (var i = 0; i < profile.LayerCount; i++)
                {
                    var layer = profile.GetLayer(i);
                    if (layer == null)
                        continue;

                    var mask = layer.mask != null ? layer.mask.name : "whole body";
                    var mode = layer.additive ? "additive" : "override";
                    EditorGUILayout.LabelField($"{i + 1}. {layer.name}", $"{mask}, {mode}");
                }
            }
        }

        void CreateDefaultAnimationProfile(SerializedProperty profile)
        {
            var path = EditorUtility.SaveFilePanelInProject(
                "Create Animation Profile", "AgentAnimationProfile", "asset",
                "Where should the layer profile live?");

            if (string.IsNullOrEmpty(path))
                return;

            var created = AgentAnimationProfile.CreateDefault();
            AssetDatabase.CreateAsset(created, path);
            AssetDatabase.SaveAssets();

            profile.objectReferenceValue = created;
        }

        void AnimationField(string relativeName, string label, string tooltip = null)
        {
            var property = animationProperty.FindPropertyRelative(relativeName);
            if (property == null)
                return;

            EditorGUILayout.PropertyField(property, new GUIContent(label, tooltip));
        }
    }
}
#endif
