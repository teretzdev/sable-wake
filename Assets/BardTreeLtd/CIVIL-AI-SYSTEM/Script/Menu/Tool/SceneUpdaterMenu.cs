#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Manager.BehaviourTreeUpdater;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Menu
{
    public class SceneUpdaterMenu
    {

        [MenuItem("BardTreeLtd/Civil AI/Tool/Repair Scene For V0.13.0", false, 81)]
        static void RepairV0130()
        {
            var sceneUpdater = new V0130SceneUpdate();
            sceneUpdater.Process();
            Debug.Log("CIVIL-AI-SYSTEM V0.13.0 scene repair applied");
        }
    }
}
#endif
