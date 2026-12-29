// Written by OhMyGame's Unity plugin for `omg unity export`: builds WebGL into the folder the preview plays.
// Safe to delete; the export writes it again.
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace OhMyGame.WebBuild
{
    public static class Builder
    {
        public static void Run()
        {
            var args = Environment.GetCommandLineArgs();
            var at = Array.IndexOf(args, "-ohmygameOutput");
            var output = at >= 0 && at + 1 < args.Length ? args[at + 1] : ".ohmygame/build/web";
            var scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
            if (scenes.Length == 0)
                scenes = AssetDatabase.FindAssets("t:Scene", new[] { "Assets" }).Select(AssetDatabase.GUIDToAssetPath).Take(1).ToArray();
            if (scenes.Length == 0)
            {
                Debug.LogError("OHMYGAME: the project has no scene to build");
                EditorApplication.Exit(2);
                return;
            }
            // The preview serves plain files, so no Brotli or gzip; the project's own setting comes back after.
            var compression = PlayerSettings.WebGL.compressionFormat;
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            BuildReport report;
            try
            {
                report = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = scenes, locationPathName = output, target = BuildTarget.WebGL, options = BuildOptions.None });
            }
            finally
            {
                PlayerSettings.WebGL.compressionFormat = compression;
            }
            var summary = report.summary;
            Debug.Log($"OHMYGAME: {summary.result} with {string.Join(", ", scenes)}, {summary.totalErrors} errors");
            EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
