#if UNITY_EDITOR

using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes;
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes.Needs;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Needs;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Needs;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Needs.Serializer;
using BardTreeLtd.Shared.Utils.Editor.Flowchart;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared.Serializer;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public class NeedSystemController : Controller
    {
        IFlowchartExporter nodeExporter = new ExportNodesV2(new IOFileHelper());

        public NeedSystemController(IFlowchartExporter flowchartExporter)
        {
            nodeExporter = flowchartExporter;
        }

        public void AddManipulator(IFlowchartEditorGraph graphView)
        {
            graphView.AddManipulatorToFlowchart(graphView.CreateNodeContextualMenu("Need"));
            graphView.AddManipulatorToFlowchart(graphView.CreateNodeContextualMenu("Method"));
            graphView.AddManipulatorToFlowchart(graphView.CreateNodeContextualMenu("Action"));
        }

        public RequirementData GetRequirementData(string nodeType, IFlowchartEditorNode node)
        {
            RequirementData requirementData;

            if (nodeType.ToLower() == "method")
            {
                requirementData = new RequirementAction(null, 0f);
            }
            else
            {
                requirementData = new RequirementGeneral(new TimeWindow(0, 2400), null, new WorkPlaceStateRequirment(), nodeType);
            }

            return requirementData;
        }

        public string GetPath()
        {
            return "Need";
        }

        #region Get Type

        public FlowchartEditorMode GetMode()
        {
            return FlowchartEditorMode.NEED;
        }

        public IFlowchartExporter GetExporter()
        {
            return nodeExporter;
        }

        public string GetObjectType(string type)
        {
            if (type == "Action")
            {
                return $"{Controller.namespaceSeection}.ActionNode";
            }
            else
            {
                return $"{Controller.namespaceSeection}.Needs.{type}Node";
            }
        }

        #endregion

        #region Export
        public void Export(IFlowchartEditorGraph flowchart, string fileAddress)
        {
            ExportNeed(flowchart, fileAddress);
            ExportMethod(flowchart, fileAddress);
            ExportAction(flowchart, fileAddress);

            flowchart.NotifyExtensionsOnExport(fileAddress);

            AssetDatabase.SaveAssets();
        }

        private static void CreateOrReplaceAsset(ScriptableObject asset, string assetPath)
        {
            if (AssetDatabase.LoadAssetAtPath<ScriptableObject>(assetPath) != null)
            {
                AssetDatabase.DeleteAsset(assetPath);
            }

            AssetDatabase.CreateAsset(asset, assetPath);
        }

        bool ExportNeed(IFlowchartEditorGraph flowchart, string fileAddress)
        {
            var needs = flowchart.GetNodes().OfType<NeedNode>().ToList();

            DictionaryNeed cleanedList = new DictionaryNeed();

            foreach (var cleanedItem in needs)
            {
                Need candidate = (Need)cleanedItem.GetData();
                List<Behaviours.Data.NodeConnection> connections = nodeExporter.CreateNodeConnections(cleanedItem.GetConnections());
                candidate.nodeConnectionData = connections.ToArray();
                cleanedList.Add(candidate.name, candidate);
            }

            // Create Scriptable Object
            NeedList listScriptableObject = ScriptableObject.CreateInstance<NeedList>();
            listScriptableObject.nodes = cleanedList;
            CreateOrReplaceAsset(listScriptableObject, fileAddress + "NeedList.asset");

            return true;
        }

        bool ExportMethod(IFlowchartEditorGraph flowchart, string fileAddress)
        {
            var methods = flowchart.GetNodes().OfType<MethodNode>().ToList();

            DictionaryMethod cleanedList = new DictionaryMethod();

            foreach (var cleanedItem in methods)
            {
                Method candidate = (Method)cleanedItem.GetData();
                List<Behaviours.Data.NodeConnection> connections = nodeExporter.CreateNodeConnections(cleanedItem.GetConnections()); 
                candidate.nodeConnectionData = connections.ToArray();
                cleanedList.Add(candidate.id, candidate);
            }

            // Create Scriptable Object
            MethodList listScriptableObject = ScriptableObject.CreateInstance<MethodList>();
            listScriptableObject.nodes = cleanedList;
            CreateOrReplaceAsset(listScriptableObject, fileAddress + "MethodList.asset");

            return true;
        }

        bool ExportAction(IFlowchartEditorGraph flowchart, string fileAddress)
        {
            var actions = flowchart.GetNodes().OfType<ActionNode>().ToList();

            DictionaryAction cleanedList = new DictionaryAction();

            foreach (var actionCleaned in actions)
            {
                Action candidate = (Action)actionCleaned.GetData();
                cleanedList.Add(candidate.id, candidate);
            }

            // Create Scriptable Object
            ActionList ActionListScriptableObject = ScriptableObject.CreateInstance<ActionList>();
            ActionListScriptableObject.nodes = cleanedList;
            CreateOrReplaceAsset(ActionListScriptableObject, fileAddress + "ActionList.asset");

            return true;
        }

        #endregion

        #region Import
        public void Import(IFlowchartEditorGraph flowchart, List<LayoutData> layoutData, string fileAddress, bool reportErrors)
        {
            flowchart.NotifyExtensionsOnImport(fileAddress);

            List<IFlowchartEditorNode> nodes = new List<IFlowchartEditorNode>();

            foreach (Need node in ImportNeed(fileAddress, reportErrors))
            {
                var newNode = CreateNode(flowchart, "Need", node, layoutData);
                newNode.AddRequirements(ImportNodesV2.CopyNodeConnection(newNode.GetData()));
                nodes.Add(newNode);
            }
            foreach (Method node in ImportMethod(fileAddress, reportErrors))
            {
                var newNode = CreateNode(flowchart, "Method", node, layoutData);
                newNode.AddRequirements(ImportNodesV2.CopyNodeConnection(newNode.GetData()));
                nodes.Add(newNode);
            }
            foreach (Action node in ImportAction(fileAddress, reportErrors))
            {
                var newNode = CreateNode(flowchart, "Action", node, layoutData);
                newNode.AddRequirements(ImportNodesV2.CopyNodeConnection(newNode.GetData()));
                nodes.Add(newNode);
            }
            foreach (IFlowchartEditorNode node in nodes)
            {
                node.SetupConnection(flowchart);
            }
        }

        IFlowchartEditorNode CreateNode(IFlowchartEditorGraph flowchart, string nodeType, BardTreeLtd.CivilAiSystem.Civil.Objects.BaseNode node, List<LayoutData> layoutData)
        {
            Vector2 position = Vector2.zero;
            LayoutData nodeLayoutData = layoutData?.Find(x => x.id == node.id);

            if (nodeLayoutData != null)
                position = nodeLayoutData.position;

            IFlowchartEditorNode nodeObj = flowchart.CreateNode(nodeType, position, nodeType, node, true);
            flowchart.AddNode(nodeObj);
            return nodeObj;
        }

        Need[] ImportNeed(string fileAddress, bool reportErrors)
        {
            NeedList list = Resources.Load<NeedList>(fileAddress + "NeedList");

            if (list != null)
            {
                if (list.nodes != null)
                {
                    return list.nodes.Values.ToArray();
                }
            }

            if (reportErrors)
            {
                Debug.LogWarning("No Jobs were imported, is this expected?");
            }
            return null;
        }

        Method[] ImportMethod(string fileAddress, bool reportErrors)
        {
            MethodList methodList = Resources.Load<MethodList>(fileAddress + "MethodList");

            if (methodList != null)
            {
                if (methodList.nodes != null)
                {
                    return methodList.nodes.GetAll().ToArray();
                }
            }

            if (reportErrors)
            {
                Debug.LogWarning("No Methods were imported, is this expected?");
            }
            return null;
        }

        Action[] ImportAction(string fileAddress, bool reportErrors)
        {
            ActionList list = Resources.Load<ActionList>(fileAddress + "ActionList");

            if (list != null)
            {
                if (list.nodes != null)
                {
                    return list.nodes.Values.ToArray();
                }
            }

            if (reportErrors)
            {
                Debug.LogWarning("No Actions were imported, is this expected?");
            }
            return null;
        }
        #endregion
    }
}
#endif
