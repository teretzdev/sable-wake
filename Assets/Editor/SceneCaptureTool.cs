// Renders the active scenes to PNG files for graphics review (editor tooling only).
// Run headless with a GPU (do not pass -nographics):
//   NODE_OPTIONS= unity run . -- -executeMethod Breachline.EditorTools.SceneCaptureTool.CaptureAll -logFile Temp/capture.log
// Output: Temp/captures/*.png

using System.IO;
using Breachline.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class SceneCaptureTool
    {
        public const string OutDir = "Temp/captures";

        [MenuItem("Breachline/Capture Scene Screenshots")]
        public static void CaptureAll()
        {
            Directory.CreateDirectory(OutDir);
            Capture("Assets/Scenes/MainMenu.unity", "mainmenu.png", false, null, null);
            Capture("Assets/Scenes/Garage.unity", "garage.png", true, null, null);
            Capture("Assets/Scenes/Junkyard.unity", "junkyard.png", false, null, null);
            Capture("Assets/Scenes/Junkyard.unity", "junkyard-mid.png", false,
                new Vector3(26f, 9f, -13f), new Vector3(38f, 1.2f, 0f));
            Capture("Assets/Scenes/Junkyard.unity", "junkyard-deep.png", false,
                new Vector3(78f, 7f, -11f), new Vector3(98f, 1.6f, 0f));
            Debug.Log("[Breachline] CAPTURE DONE");
        }

        static void Capture(string scenePath, string file, bool withGarageUi, Vector3? camPos, Vector3? lookAt)
        {
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            if (withGarageUi)
            {
                // Build the runtime UI in edit mode so the capture shows the HUD too.
                GarageUI ui = Object.FindFirstObjectByType<GarageUI>();
                if (ui != null)
                {
                    ui.model = new Breachline.Garage.GarageModel();
                    ui.mechView = Object.FindFirstObjectByType<Breachline.Garage.IronholdMechView>();
                    ui.BuildUi();
                    ui.Refresh();
                    // Overlay canvases do not render to a RenderTexture; put the canvas in world space.
                    Canvas canvas = ui.GetComponentInChildren<Canvas>();
                    if (canvas != null)
                    {
                        canvas.renderMode = RenderMode.ScreenSpaceCamera;
                        canvas.worldCamera = Object.FindFirstObjectByType<Camera>();
                        canvas.planeDistance = 1f;
                    }
                }
            }
            Camera cam = Object.FindFirstObjectByType<Camera>();
            if (cam == null)
            {
                Debug.LogError("[Breachline] capture: no camera in " + scenePath);
                return;
            }
            Vector3 oldPos = cam.transform.position;
            Quaternion oldRot = cam.transform.rotation;
            if (camPos.HasValue && lookAt.HasValue)
            {
                cam.transform.position = camPos.Value;
                cam.transform.LookAt(lookAt.Value);
            }
            const int w = 1280;
            const int h = 720;
            RenderTexture rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            RenderTexture prev = RenderTexture.active;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            cam.targetTexture = null;
            cam.transform.position = oldPos;
            cam.transform.rotation = oldRot;
            string path = OutDir + "/" + file;
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);
            Debug.Log("[Breachline] CAPTURED " + path);
        }
    }
}
