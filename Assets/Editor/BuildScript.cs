// Build entry points for Sable-Wake (WebGL dev build for the browser preview and T40).
// Run: NODE_OPTIONS= unity build --target WebGL \
//        --execute-method Breachline.EditorTools.BuildScript.BuildWebGL .
// The scene list comes from Build Settings (EditorBuildSettings.scenes), which
// UIMainMenuBuilder.RegisterScenes sets to MoveenSquad first, then MainMenu, Garage, Junkyard and Raid. The
// build and UISelfTest read the same list, so a missing menu scene fails the test, not the player.

using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class BuildScript
    {
        public const string WebGLDir = "Builds/WebGL";

        /// <summary>Enabled scenes in Build Settings, in build order. Empty when no scene is listed.</summary>
        public static string[] WebGLScenePaths()
        {
            var paths = new List<string>();
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            for (int i = 0; i < scenes.Length; i++)
                if (scenes[i] != null && scenes[i].enabled && !string.IsNullOrEmpty(scenes[i].path))
                    paths.Add(scenes[i].path);
            return paths.ToArray();
        }

        /// <summary>True when Build Settings holds an enabled scene with this file name (no folder, no .unity).</summary>
        public static bool HasSceneNamed(string[] scenePaths, string sceneName)
        {
            if (scenePaths == null || string.IsNullOrEmpty(sceneName)) return false;
            for (int i = 0; i < scenePaths.Length; i++)
                if (System.IO.Path.GetFileNameWithoutExtension(scenePaths[i]) == sceneName) return true;
            return false;
        }

        // Uncompressed WebGL build. A plain local static server can serve it.
        // Release compression (Brotli or gzip) is chosen in T40.
        public static void BuildWebGL()
        {
            string[] scenes = WebGLScenePaths();
            if (scenes.Length == 0)
            {
                Debug.LogError("[Breachline] WebGL build FAILED: Build Settings has no enabled scenes");
                EditorApplication.Exit(1);
                return;
            }

            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = false;

            var opts = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = WebGLDir,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(opts);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError("[Breachline] WebGL build FAILED: " + report.summary.result
                    + " errors=" + report.summary.totalErrors);
                EditorApplication.Exit(1);
                return;
            }
            Debug.Log("[Breachline] WebGL BUILD OK " + WebGLDir + " bytes=" + report.summary.totalSize);
        }
    }
}
