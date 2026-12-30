#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using BardTreeLtd.CivilAiSystem.EditorSystem;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Settings.Editor
{
    public sealed partial class CivilAISettingsDrawer
    {
        string[] civilJobGroups = System.Array.Empty<string>();
        string[] civilNeedGroups = System.Array.Empty<string>();
        string[] civilReactiveGroups = System.Array.Empty<string>();
        int selectedJobGroup;
        int selectedNeedGroup;
        int selectedReactiveGroup;

        void DrawBehaviourTreesSection()
        {
            EditorGUILayout.LabelField("Behaviour Trees", EditorStyles.boldLabel);

            if (workBehaviourRepositoryProperty == null || needBehaviourRepositoryProperty == null)
            {
                EditorGUILayout.HelpBox("Behaviour tree settings are unavailable on this asset.", MessageType.Warning);
                return;
            }

            if (civilJobGroups.Length > 0)
            {
                selectedJobGroup = Mathf.Clamp(selectedJobGroup, 0, civilJobGroups.Length - 1);
                var changedWork = EditorGUILayout.Popup(
                    new GUIContent("Work", "The work behaviour tree repository used by agents."),
                    selectedJobGroup, civilJobGroups);

                if (changedWork != selectedJobGroup)
                {
                    selectedJobGroup = changedWork;
                    workBehaviourRepositoryProperty.stringValue = civilJobGroups[changedWork];
                }
            }
            else
            {
                EditorGUILayout.PropertyField(workBehaviourRepositoryProperty,
                    new GUIContent("Work", "No work behaviour tree folders found."));
            }

            if (civilNeedGroups.Length > 0)
            {
                selectedNeedGroup = Mathf.Clamp(selectedNeedGroup, 0, civilNeedGroups.Length - 1);
                var changedNeed = EditorGUILayout.Popup(
                    new GUIContent("Need", "The need behaviour tree repository used by agents."),
                    selectedNeedGroup, civilNeedGroups);

                if (changedNeed != selectedNeedGroup)
                {
                    selectedNeedGroup = changedNeed;
                    needBehaviourRepositoryProperty.stringValue = civilNeedGroups[changedNeed];
                }
            }
            else
            {
                EditorGUILayout.PropertyField(needBehaviourRepositoryProperty,
                    new GUIContent("Need", "No need behaviour tree folders found."));
            }

            if (reactiveBehaviourRepositoryProperty != null)
            {
                var reactiveOptions = new string[civilReactiveGroups.Length + 1];
                reactiveOptions[0] = "None";
                civilReactiveGroups.CopyTo(reactiveOptions, 1);

                selectedReactiveGroup = Mathf.Clamp(selectedReactiveGroup, 0, reactiveOptions.Length - 1);
                var changedReactive = EditorGUILayout.Popup(
                    new GUIContent("Reactive", "The reactive behaviour tree agents run interrupt reactions from. None disables the reactive controller."),
                    selectedReactiveGroup, reactiveOptions);

                if (changedReactive != selectedReactiveGroup)
                {
                    selectedReactiveGroup = changedReactive;
                    reactiveBehaviourRepositoryProperty.stringValue = changedReactive == 0 ? string.Empty : civilReactiveGroups[changedReactive - 1];
                }
            }

            EditorGUILayout.PropertyField(actionTypeCollectionRepositoryProperty,
                new GUIContent("Action Type Collection", "Path to the action type collection repository."));

            if (GUILayout.Button("Refresh", GUILayout.Width(80)))
                RefreshBehaviourTreeOptions();
        }

        #region Behaviour Tree Helpers

        void RefreshBehaviourTreeOptions()
        {
            civilJobGroups = CreateNodeGroups("Work");
            civilNeedGroups = CreateNodeGroups("Need");
            civilReactiveGroups = CreateNodeGroups("Reactive");

            if (workBehaviourRepositoryProperty != null)
                selectedJobGroup = FindIndex(workBehaviourRepositoryProperty.stringValue, civilJobGroups);

            if (needBehaviourRepositoryProperty != null)
                selectedNeedGroup = FindIndex(needBehaviourRepositoryProperty.stringValue, civilNeedGroups);

            if (reactiveBehaviourRepositoryProperty != null)
            {
                int found = System.Array.IndexOf(civilReactiveGroups, reactiveBehaviourRepositoryProperty.stringValue);
                selectedReactiveGroup = found < 0 ? 0 : found + 1;
            }
        }

        static string[] CreateNodeGroups(string file)
        {
            var nodeGroups = new List<string>();
            string fullPath = SettingsLoader.GetAbsolutePath(SettingsLoader.GetBehaviourTreeFolderName(), file);

            if (!Directory.Exists(fullPath))
                return nodeGroups.ToArray();

            string[] groups = Directory.GetDirectories(fullPath);

            foreach (string group in groups)
                nodeGroups.Add(Path.GetFileName(group));

            return nodeGroups.ToArray();
        }

        static int FindIndex(string candidate, string[] list)
        {
            for (int i = 0; i < list.Length; i++)
            {
                if (candidate == list[i]) return i;
            }
            return 0;
        }

        #endregion
    }
}
#endif
