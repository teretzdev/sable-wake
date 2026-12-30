#if UNITY_EDITOR
using System;
using UnityEditor;

namespace BardTreeLtd.CivilAiSystem.Manager.BehaviourTreeUpdater
{
    public class V0130SceneUpdate
    {
        public bool Process()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                throw new InvalidOperationException("CIVIL-AI-SYSTEM scene repair cannot run during play mode.");
            }

            V0130Update.RunSceneRepair();
            return true;
        }
    }
}
#endif
