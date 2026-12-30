using BardTreeLtd.CivilAiSystem.Module.Utils;
using UnityEditor;
using UnityEngine;


#if UNITY_EDITOR
namespace BardTreeLtd.CivilAiSystem.Manager.JobSystem
{
    public class PopupPrompt : EditorWindow
    {
        public static PopupPrompt OpenWindow()
        {
            var existingWindows = Resources.FindObjectsOfTypeAll<PopupPrompt>();
            for (var i = 0; i < existingWindows.Length; i++)
            {
                existingWindows[i].Close();
            }

            var window = CreateWindow<PopupPrompt>("CIVIL-AI-SYSTEM Update");
            window.minSize = new Vector2(420f, 260f);
            window.position = new Rect((Screen.currentResolution.width / 2f) - 210f, (Screen.currentResolution.height / 2f) - 130f, 420f, 260f);
            window.Show();
            window.Focus();
            return window;
        }


        // Start is called before the first frame update
        [MenuItem("BardTreeLtd/Civil AI/Tool/Auto Updater", false, 60)]
        static void Init()
        {
            // Opening this by hand is an explicit request to look again, so it scans rather than
            // reusing whatever the automatic check cached.
            PopupRunner.RescanNow();
            OpenWindow();
        }

        // Update is called once per frame
        void OnGUI()
        {
            var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
            var isPlayMode = EditorApplication.isPlayingOrWillChangePlaymode;

            EditorGUILayout.LabelField("Thank you for Updating your version of CIVIL-AI-SYSTEM", style);
            GUILayout.Space(5);
            if (EditorGUILayout.LinkButton("Help us improve and the product to grow by leaving us a review on the Asset Store"))
            {
                Application.OpenURL("https://assetstore.unity.com/packages/tools/ai/civil-ai-system-231069#reviews");
            }
            GUILayout.Space(5);
            EditorGUILayout.LabelField("With this update all required changes will be done with one click except if you have more than one scene.", style);
            EditorGUILayout.LabelField("If more than one scene needs updating please load the scene and use the auto scene updater (Tool -> Scene Updater).", style);
            EditorGUILayout.LabelField("Please take a backup of your project before continuing", style);

            if (isPlayMode)
                EditorGUILayout.HelpBox("Exit play mode before running the CIVIL-AI-SYSTEM updater.", MessageType.Warning);

            GUILayout.Space(5);
            if (PopupRunner.processorToRun != null)
            {
                EditorGUI.BeginDisabledGroup(isPlayMode);
                if (GUILayout.Button($"Update CIVIL-AI-SYSTEM to {PopupRunner.processorToRun.GetName()}"))
                {
                    if (PopupRunner.processorToRun.Process())
                    {
                        EditorUtility.DisplayDialog($"Updated to V{SettingsLoader.GetVersion()}", "CIVIL-AI-SYSTEM has been updated", "Close");
                        Close();
                    }
                }
                EditorGUI.EndDisabledGroup();
            }

            GUILayout.Space(5);
            if (EditorGUILayout.LinkButton("Want to see the Change log? Check it out on here"))
            {
                Application.OpenURL("https://bardtreelimited.com/changelog/log");
            }
        }
    }
}
#endif
