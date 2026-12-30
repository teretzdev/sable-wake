#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent.Inspector.Gizmo
{
    public static class ActionGizmos 
    {
        private static CivilAIModuleSettings moduleSettings;
        private static ActionTypeCollection actionTypeCollection;

        public static void Display(IAgentActionProcessor agentActionProcessor, Transform transform)
        {
            var action = agentActionProcessor?.GetActionProcessState()?.GetAction();

            if (action != null)
            {
                Vector3 text_position = transform.position;
                text_position.x += 0.6f;
                text_position.y += 1.5f;
                Vector3 sceneCamera = GetCameraPosition();

                float distanceBetweenCameraAndObj = Vector3.Distance(text_position, sceneCamera);

                var moduleSettings = GetModuleSettings();
                var result = GetActionTypeCollection().GetActionTypeName()[action.ActionType];

                Handles.Label(text_position, "Id: " + action.id);
                text_position.y -= (0.1f * (distanceBetweenCameraAndObj / 5));
                Handles.Label(text_position, "Action: " + result);
                text_position.y -= (0.1f * (distanceBetweenCameraAndObj / 5));
                Handles.Label(text_position, "Weight: " + action.globalWeighting.ToString());
            }
        }

        private static Vector3 GetCameraPosition()
        {
            if (SceneView.lastActiveSceneView != null)
                return SceneView.lastActiveSceneView.camera.transform.position;

            return Camera.main.transform.position;
        }

        private static CivilAIModuleSettings GetModuleSettings()
        {
            if(moduleSettings == null)
                moduleSettings = Resources.Load<CivilAIModuleSettings>(SettingsLoader.GetModuleSettingsLocation());

            return moduleSettings;
        }

        private static ActionTypeCollection GetActionTypeCollection()
        {
            GetModuleSettings();

            actionTypeCollection = (ActionTypeCollection)Resources.Load(moduleSettings.GetActionTypeCollectionRepository());

            return actionTypeCollection;
        }
    }
}
#endif
