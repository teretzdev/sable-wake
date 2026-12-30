#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Examples.Editor
{
    /// <summary>
    /// Inspector for <see cref="ExampleBehaviourRepositoryOverride"/> that presents the
    /// work/need repositories as dropdowns discovered from the installed behaviour
    /// trees, so choosing one reads like picking a reference. Adding a new repository
    /// folder makes it appear here automatically.
    /// </summary>
    [CustomEditor(typeof(ExampleBehaviourRepositoryOverride))]
    public sealed class ExampleBehaviourRepositoryOverrideInspector : UnityEditor.Editor
    {
        const string GlobalOption = "(Global Module Settings)";

        SerializedProperty workProp;
        SerializedProperty needProp;
        SerializedProperty reactiveProp;

        void OnEnable()
        {
            workProp = serializedObject.FindProperty("workRepository");
            needProp = serializedObject.FindProperty("needRepository");
            reactiveProp = serializedObject.FindProperty("reactiveRepository");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.HelpBox(
                "The behaviour trees this example scene runs with. Applied at Play by " +
                "ExampleSceneBootstrap without changing global Module Settings. Choose " +
                "'(Global Module Settings)' to fall back to the project default.",
                MessageType.Info);

            DrawRepoDropdown("Work Repository", workProp, DiscoverRepositories("Work", "JobList"));
            DrawRepoDropdown("Need Repository", needProp, DiscoverRepositories("Need", "NeedList"));
            DrawRepoDropdown("Reactive Repository", reactiveProp, DiscoverRepositories("Reactive", "ReactionList"));

            serializedObject.ApplyModifiedProperties();
        }

        static void DrawRepoDropdown(string label, SerializedProperty prop, List<string> repos)
        {
            var options = new List<string> { GlobalOption };
            options.AddRange(repos);

            var current = prop.stringValue;
            var currentIndex = string.IsNullOrEmpty(current) ? 0 : options.IndexOf(current);
            if (currentIndex < 0)
            {
                // Value points at a repository that is not currently installed; keep it
                // visible (and selected) so it is not silently discarded.
                options.Add($"{current} (missing)");
                currentIndex = options.Count - 1;
            }

            var newIndex = EditorGUILayout.Popup(label, currentIndex, options.ToArray());
            if (newIndex == currentIndex)
                return;

            prop.stringValue = newIndex == 0 ? string.Empty : options[newIndex];
        }

        // Repositories are the immediate sub-folders of Resources/.../BehaviourTree/<category>,
        // identified by the presence of their list asset (JobList / NeedList).
        static List<string> DiscoverRepositories(string category, string listTypeName)
        {
            var marker = $"/BehaviourTree/{category}/";
            var repos = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var guid in AssetDatabase.FindAssets($"t:{listTypeName}"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid).Replace('\\', '/');
                var idx = path.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
                if (idx < 0)
                    continue;

                var rest = path.Substring(idx + marker.Length);
                var slash = rest.IndexOf('/');
                if (slash <= 0)
                    continue;

                repos.Add(rest.Substring(0, slash));
            }

            return repos.ToList();
        }
    }
}
#endif
