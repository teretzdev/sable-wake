#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

namespace LLMController.Junkyard
{
    public static class JunkyardSceneChainSetup
    {
        // Chain order: Junkyard -> Garage -> Raid
        static readonly string[] ChainScenes = {
            "Assets/Scenes/Junkyard.unity",
            "Assets/Scenes/Garage.unity",
            "Assets/Scenes/Raid.unity",
        };

        [MenuItem("Junkyard/Print Build Chain")]
        public static void PrintBuildChain()
        {
            var settings = EditorBuildSettings.scenes;
            Debug.Log($"[JunkyardSceneChain] Build settings has {settings.Length} scenes:");
            foreach (var s in settings)
            {
                Debug.Log($"  enabled={s.enabled} path={s.path}");
            }

            Debug.Log("[JunkyardSceneChain] Expected chain:");
            foreach (var p in ChainScenes)
            {
                Debug.Log($"  -> {p}");
            }
        }
    }
}
#endif