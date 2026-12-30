#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Population;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BardTreeLtd.Integrations.CivilAI.Save.Editor
{
    [InitializeOnLoad]
    public static class CivilAISaveAutoSetupEditor
    {
        static bool applyQueued;
        static bool isApplying;

        static CivilAISaveAutoSetupEditor()
        {
            QueueApply();
            EditorApplication.hierarchyChanged += QueueApply;
        }

        [MenuItem("BardTreeLtd/Save/Repair Civil AI Save Setup")]
        public static void ApplyToOpenScenes()
        {
            if (Application.isPlaying || isApplying)
                return;

            isApplying = true;
            try
            {
                var changed = false;
                changed |= ApplyAll(Object.FindObjectsByType<BuildingService>(FindObjectsInactive.Include, FindObjectsSortMode.None));
                changed |= ApplyAll(Object.FindObjectsByType<AgentService>(FindObjectsInactive.Include, FindObjectsSortMode.None));
                changed |= ApplyAll(Object.FindObjectsByType<BespokeAgent>(FindObjectsInactive.Include, FindObjectsSortMode.None));
                changed |= ApplyAll(Object.FindObjectsByType<PopulationRegionService>(FindObjectsInactive.Include, FindObjectsSortMode.None));
                changed |= ApplyAll(Object.FindObjectsByType<Item>(FindObjectsInactive.Include, FindObjectsSortMode.None));

                if (changed)
                {
                    for (var i = 0; i < SceneManager.sceneCount; i++)
                    {
                        var scene = SceneManager.GetSceneAt(i);
                        if (scene.IsValid() && scene.isLoaded)
                            EditorSceneManager.MarkSceneDirty(scene);
                    }
                }
            }
            finally
            {
                isApplying = false;
            }
        }

        static void QueueApply()
        {
            if (applyQueued)
                return;

            applyQueued = true;
            EditorApplication.delayCall += RunQueuedApply;
        }

        static void RunQueuedApply()
        {
            applyQueued = false;
            ApplyToOpenScenes();
        }

        static bool ApplyAll(Component[] components)
        {
            var changed = false;

            for (var i = 0; i < components.Length; i++)
            {
                var component = components[i];
                if (component == null || !component.gameObject.scene.IsValid())
                    continue;

                changed |= CivilAISaveSetupUtility.EnsureSaveSetup(component);
            }

            return changed;
        }
    }
}
#endif
