#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public class ExportNodesV2 : IFlowchartExporter
    {
        string fullFileAddress;
        string fileAddress;
        string currentCivilGroup;
        CultureInfo culture = CultureInfo.CreateSpecificCulture("en-GB");
        IFileHelper fileHelper;

        public ExportNodesV2(IFileHelper fileHelper)
        {
            this.fileHelper = fileHelper;
        }

        public bool Export(IFlowchartEditorGraph flowchart, string groupType, string civilGroup, bool exportLayout = true)
        {
            fileAddress = SettingsLoader.GetAssetPath(SettingsLoader.GetBehaviourTreeFolderName(), groupType, civilGroup) + "/";
            currentCivilGroup = civilGroup;

            CreateExportFolder(groupType, civilGroup);

            if(exportLayout)
                ExportLayout(flowchart);

            AssetDatabase.Refresh();

            flowchart.GetModeController().Export(flowchart, fileAddress);

            return true;
        }

        bool ExportLayout(IFlowchartEditorGraph flowchart)
        {
            List<string> fileData = new List<string>() {
                currentCivilGroup + System.Environment.NewLine,
                $"V{SettingsLoader.GetVersion()}" + System.Environment.NewLine
            };

            foreach (IFlowchartEditorNode node in flowchart.GetNodes())
            {
                fileData.Add(node.GetId().ToString() + ", " + node.Position.x.ToString(culture) + ", " + node.Position.y.ToString(culture) + System.Environment.NewLine);
            }

            fileHelper.CreateTextFile(fullFileAddress + "/nodes.aiflowchart", fileData.ToArray());

            return true;
        }

        public bool CreateExportFolder(string groupType, string civilGroup)
        {
            string inactivePath = SettingsLoader.GetAbsolutePath(SettingsLoader.GetBehaviourTreeFolderName(), groupType);
            fullFileAddress = SettingsLoader.GetAbsolutePath(SettingsLoader.GetBehaviourTreeFolderName(), groupType, civilGroup);

            if (!fileHelper.CheckIfDirectoryExists(inactivePath))
            {
                fileHelper.CreateDirectory(inactivePath);
            }

            if (!fileHelper.CheckIfDirectoryExists(fullFileAddress))
            {
                fileHelper.CreateDirectory(fullFileAddress);
            }

            return true;
        }

        public List<Behaviours.Data.NodeConnection> CreateNodeConnections(List<FlowchartConnection> flowchartConnections)
        {
            List<Behaviours.Data.NodeConnection> nodeConnections = new List<Behaviours.Data.NodeConnection>();

            foreach(var connection in flowchartConnections)
            {
                var requirementCollection = connection.GetRequirementCollection();

                nodeConnections.Add(new Behaviours.Data.NodeConnection(connection.GetEntryID(), requirementCollection));

                if (requirementCollection != null)
                    requirementCollection.Save();
            }

            return nodeConnections;
        }
    }
}

#endif
