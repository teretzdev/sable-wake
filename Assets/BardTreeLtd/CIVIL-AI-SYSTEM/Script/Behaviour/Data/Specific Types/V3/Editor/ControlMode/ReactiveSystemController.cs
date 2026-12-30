#if UNITY_EDITOR

using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes;
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes.Reactive;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Reactive;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Reactive.Serializer;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared.Serializer;
using BardTreeLtd.Shared.Utils.Editor.Flowchart;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public class ReactiveSystemController : Controller
    {
        IFlowchartExporter nodeExporter = new ExportNodesV2(new IOFileHelper());

        public ReactiveSystemController(IFlowchartExporter flowchartExporter)
        {
            nodeExporter = flowchartExporter;
        }

        public void AddManipulator(IFlowchartEditorGraph graphView)
        {
            graphView.AddManipulatorToFlowchart(graphView.CreateNodeContextualMenu("Reaction"));
            graphView.AddManipulatorToFlowchart(graphView.CreateNodeContextualMenu("Step"));
            graphView.AddManipulatorToFlowchart(graphView.CreateNodeContextualMenu("Action"));
        }

        public RequirementData GetRequirementData(string nodeType, IFlowchartEditorNode node)
        {
            if (nodeType.ToLower() == "step")
                return new RequirementAction(null, 0f);

            return new RequirementGeneral(new TimeWindow(0, 2400), null, new WorkPlaceStateRequirment(), nodeType);
        }

        public string GetPath()
        {
            return "Reactive";
        }

        #region Get Type

        public FlowchartEditorMode GetMode()
        {
            return FlowchartEditorMode.REACTIVE;
        }

        public IFlowchartExporter GetExporter()
        {
            return nodeExporter;
        }

        public string GetObjectType(string type)
        {
            if (type == "Action")
                return $"{Controller.namespaceSeection}.ActionNode";

            return $"{Controller.namespaceSeection}.Reactive.{type}Node";
        }

        #endregion

        #region Export

        public void Export(IFlowchartEditorGraph flowchart, string fileAddress)
        {
            ExportReaction(flowchart, fileAddress);
            ExportStep(flowchart, fileAddress);
            ExportAction(flowchart, fileAddress);

            flowchart.NotifyExtensionsOnExport(fileAddress);

            AssetDatabase.SaveAssets();
        }

        private static void CreateOrReplaceAsset(ScriptableObject asset, string assetPath)
        {
            if (AssetDatabase.LoadAssetAtPath<ScriptableObject>(assetPath) != null)
                AssetDatabase.DeleteAsset(assetPath);

            AssetDatabase.CreateAsset(asset, assetPath);
        }

        bool ExportReaction(IFlowchartEditorGraph flowchart, string fileAddress)
        {
            var reactions = flowchart.GetNodes().OfType<ReactionNode>().ToList();
            var cleanedList = new DictionaryReaction();

            foreach (var node in reactions)
            {
                var candidate = (Reaction)node.GetData();
                candidate.nodeConnectionData = nodeExporter.CreateNodeConnections(node.GetConnections()).ToArray();
                cleanedList.Add(candidate.id, candidate);
            }

            var list = ScriptableObject.CreateInstance<ReactionList>();
            list.nodes = cleanedList;
            CreateOrReplaceAsset(list, fileAddress + "ReactionList.asset");

            return true;
        }

        bool ExportStep(IFlowchartEditorGraph flowchart, string fileAddress)
        {
            var steps = flowchart.GetNodes().OfType<StepNode>().ToList();
            var cleanedList = new DictionaryStep();

            foreach (var node in steps)
            {
                var candidate = (Step)node.GetData();
                candidate.nodeConnectionData = nodeExporter.CreateNodeConnections(node.GetConnections()).ToArray();
                cleanedList.Add(candidate.id, candidate);
            }

            var list = ScriptableObject.CreateInstance<StepList>();
            list.nodes = cleanedList;
            CreateOrReplaceAsset(list, fileAddress + "StepList.asset");

            return true;
        }

        bool ExportAction(IFlowchartEditorGraph flowchart, string fileAddress)
        {
            var actions = flowchart.GetNodes().OfType<ActionNode>().ToList();
            var cleanedList = new DictionaryAction();

            foreach (var node in actions)
            {
                var candidate = (Action)node.GetData();
                cleanedList.Add(candidate.id, candidate);
            }

            var list = ScriptableObject.CreateInstance<ActionList>();
            list.nodes = cleanedList;
            CreateOrReplaceAsset(list, fileAddress + "ActionList.asset");

            return true;
        }

        #endregion

        #region Import

        public void Import(IFlowchartEditorGraph flowchart, List<LayoutData> layoutData, string fileAddress, bool reportErrors)
        {
            flowchart.NotifyExtensionsOnImport(fileAddress);

            var nodes = new List<IFlowchartEditorNode>();

            foreach (Reaction node in ImportReaction(fileAddress, reportErrors) ?? System.Array.Empty<Reaction>())
            {
                var newNode = CreateNode(flowchart, "Reaction", node, layoutData);
                newNode.AddRequirements(ImportNodesV2.CopyNodeConnection(newNode.GetData()));
                nodes.Add(newNode);
            }

            foreach (Step node in ImportStep(fileAddress, reportErrors) ?? System.Array.Empty<Step>())
            {
                var newNode = CreateNode(flowchart, "Step", node, layoutData);
                newNode.AddRequirements(ImportNodesV2.CopyNodeConnection(newNode.GetData()));
                nodes.Add(newNode);
            }

            foreach (Action node in ImportAction(fileAddress, reportErrors) ?? System.Array.Empty<Action>())
            {
                var newNode = CreateNode(flowchart, "Action", node, layoutData);
                newNode.AddRequirements(ImportNodesV2.CopyNodeConnection(newNode.GetData()));
                nodes.Add(newNode);
            }

            foreach (var node in nodes)
                node.SetupConnection(flowchart);
        }

        IFlowchartEditorNode CreateNode(IFlowchartEditorGraph flowchart, string nodeType, Civil.Objects.BaseNode node, List<LayoutData> layoutData)
        {
            Vector2 position = Vector2.zero;
            LayoutData nodeLayoutData = layoutData?.Find(x => x.id == node.id);

            if (nodeLayoutData != null)
                position = nodeLayoutData.position;

            IFlowchartEditorNode nodeObj = flowchart.CreateNode(nodeType, position, nodeType, node, true);
            flowchart.AddNode(nodeObj);
            return nodeObj;
        }

        Reaction[] ImportReaction(string fileAddress, bool reportErrors)
        {
            var list = Resources.Load<ReactionList>(fileAddress + "ReactionList");

            if (list != null && list.nodes != null)
                return list.nodes.GetAll().ToArray();

            if (reportErrors)
                Debug.LogWarning("No Reactions were imported, is this expected?");

            return null;
        }

        Step[] ImportStep(string fileAddress, bool reportErrors)
        {
            var list = Resources.Load<StepList>(fileAddress + "StepList");

            if (list != null && list.nodes != null)
                return list.nodes.GetAll().ToArray();

            if (reportErrors)
                Debug.LogWarning("No Steps were imported, is this expected?");

            return null;
        }

        Action[] ImportAction(string fileAddress, bool reportErrors)
        {
            var list = Resources.Load<ActionList>(fileAddress + "ActionList");

            if (list != null && list.nodes != null)
                return list.nodes.Values.ToArray();

            if (reportErrors)
                Debug.LogWarning("No Actions were imported, is this expected?");

            return null;
        }

        #endregion
    }
}
#endif
