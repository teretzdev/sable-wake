#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.Manager.BehaviourTreeUpdater;
using UnityEditor;

namespace BardTreeLtd.CivilAiSystem.Manager.BehaviourTreeUpdater
{
    public class V0110Update : IUpdateProcessor
    {
        const string name = "V0.10.0 -> V0.11.0";

        NeedV0110Update needUpdater = new();
        WorkV0110Update workUpdater = new();

        public bool CanBeApplied()
        {
            return workUpdater.CanBeApplied() || needUpdater.CanBeApplied();
        }

        public string GetDescription()
        {
            return "Updates the process from V0.10.0 to V0.11.0";
        }

        public string GetName()
        {
            return name;
        }

        public bool Process()
        {
            workUpdater.Process();
            needUpdater.Process();

            EditorWindowHelper.GetGraphViewFlowchart().GetFlowchartWindow().Close();

            AssetDatabase.SaveAssets();
            return true;
        }
    }
}
#endif
