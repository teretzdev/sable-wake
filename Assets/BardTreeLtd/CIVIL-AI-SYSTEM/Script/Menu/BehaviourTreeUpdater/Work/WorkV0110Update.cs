#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Manager.BehaviourTreeUpdater
{
    public class WorkV0110Update : IUpdateProcessor
    {
        const string name = "Work V0.10.0 -> V0.11.0";
        const string fileAddress = "BehaviourTree/Work";

        List<string> behaviourTreeToUpdate = new List<string>();

        public bool CanBeApplied()
        {
            var treesToUpdate = GetBehaviourTree();

            // Cleared first: CanBeApplied runs on every domain reload, and without this the
            // list keeps every tree it has ever seen.
            behaviourTreeToUpdate.Clear();

            foreach (var tree in treesToUpdate)
            {
                if (BehaviourTreeHelper.IsOlderVersion($"{fileAddress}/{tree}", "V0.11.0"))
                    behaviourTreeToUpdate.Add(tree);
            }

            return behaviourTreeToUpdate.Count > 0;
        }

        public string GetDescription()
        {
            return "Updates the Work process from V0.10.0 to V0.11.0";
        }

        public string GetName()
        {
            return name;
        }

        public bool Process()
        {
            bool anyFailed = false;

            // Find all versions of work
            var treesToUpdate = GetBehaviourTree();

            var flowchartWindow = EditorWindowHelper.GetGraphViewFlowchart();
            IFlowchartExporter flowchartExporter = new ExportNodesV2(new IOFileHelper());
            flowchartWindow.GetFlowchartWindow().SetFlowchartMode(FlowchartEditorMode.WORK);

            // Process entry
            foreach (var tree in treesToUpdate)
            {
                V0110ActionUpdater.ProcessActionsForTree(tree, fileAddress);

                if (!ProcessTree(tree, flowchartWindow, flowchartExporter))
                {
                    Debug.LogWarning($"{tree} has failed to process");
                }
            }

            return true;
        }

        private List<string> GetBehaviourTree()
        {
            List<string> nodeGroups = new List<string>();
            string fullPath = Path.Combine(SettingsLoader.GetResourceAbsolutePath(), fileAddress.Replace('/', Path.DirectorySeparatorChar));

            if (System.IO.Directory.Exists(fullPath))
            {
                string[] groups = System.IO.Directory.GetDirectories(fullPath);

                foreach (string group in groups)
                {
                    nodeGroups.Add(Path.GetFileName(group));
                }
            }

            return nodeGroups;
        }


        private bool ProcessTree(string treeName, IFlowchartEditorGraph flowchartWindow, IFlowchartExporter flowchartExporter)
        {
            flowchartWindow.GetFlowchartWindow().Close();
            var flowchartWindowNew = EditorWindowHelper.GetGraphViewFlowchart(FlowchartEditorMode.WORK);

            ImportNodesV2.Import(flowchartWindowNew, "Work", treeName);

            flowchartExporter.Export(flowchartWindowNew, "Work", treeName, false);
            BehaviourTreeHelper.UpdateBehaviourTreeVersion($"{fileAddress}/{treeName}", "V0.11.0");

            return true;
        }

    }
}
#endif
