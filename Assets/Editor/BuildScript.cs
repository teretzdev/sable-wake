// Build entry points for Sable-Wake (WebGL dev build for the browser preview and T40).
// Run: NODE_OPTIONS= unity build --target WebGL \
//        --execute-method Breachline.EditorTools.BuildScript.BuildWebGL .
// The Garage screen is the first scene so the preview opens on it. Main (starter) is second.

using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class BuildScript
    {
        public const string WebGLDir = "Builds/WebGL";

        // Uncompressed WebGL build. A plain local static server can serve it.
        // Release compression (Brotli or gzip) is chosen in T40.
        public static void BuildWebGL()
        {
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = false;

            var opts = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Garage.unity", "Assets/Scenes/Main.unity" },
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
