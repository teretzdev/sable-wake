#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes;
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes.Work;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared.Serializer;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Work.Serializer;
using BardTreeLtd.Shared.Utils.Editor.Flowchart;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public class WorkSystemController : Controller
    {
        IFlowchartExporter nodeExporter = new ExportNodesV2(new IOFileHelper());

        public WorkSystemController(IFlowchartExporter flowchartExporter) 
        { 
            nodeExporter = flowchartExporter;
        }

        public void AddManipulator(IFlowchartEditorGraph graphView)
        {
            graphView.AddManipulatorToFlowchart(graphView.CreateNodeContextualMenu("Job"));
            graphView.AddManipulatorToFlowchart(graphView.CreateNodeContextualMenu("Duty"));
            graphView.AddManipulatorToFlowchart(graphView.CreateNodeContextualMenu("Task"));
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
            return "Work";
        }

        #region Get Type

        public FlowchartEditorMode GetMode()
        {
            return FlowchartEditorMode.WORK;
        }

        public IFlowchartExporter GetExporter()
        {
            return nodeExporter;
        }

        public string GetObjectType(string type)
        {
            if(type == "Action")
            {
                return $"{Controller.namespaceSeection}.ActionNode";
            }
            else
            {
                return $"{Controller.namespaceSeection}.Work.{type}Node";
            }
        }

        #endregion

        #region Export
        public void Export(IFlowchartEditorGraph flowchart, string fileAddress)
        {
            ExportJob(flowchart, fileAddress);
            ExportDuty(flowchart, fileAddress);
            ExportTask(flowchart, fileAddress);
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

        bool ExportJob(IFlowchartEditorGraph flowchart, string fileAddress)
        {
            var jobs = flowchart.GetNodes().OfType<JobNode>().ToList();

            DictionaryJob cleanedJobList = new();

            foreach (var candidate in jobs)
            {
                Job candidate_job = (Job)candidate.GetData();
                List<Behaviours.Data.NodeConnection> connections = nodeExporter.CreateNodeConnections(candidate.GetConnections());
                candidate_job.nodeConnectionData = connections.ToArray();
                cleanedJobList.Add(candidate.GetId().ToString(), candidate_job);
            }

            // Create Scriptable Object
            JobList jobListScriptableObject = ScriptableObject.CreateInstance<JobList>();
            jobListScriptableObject.nodes = cleanedJobList;
            CreateOrReplaceAsset(jobListScriptableObject, fileAddress + "JobList.asset");

            return true;
        }

        bool ExportDuty(IFlowchartEditorGraph flowchart, string fileAddress)
        {
            var duties = flowchart.GetNodes().OfType<DutyNode>().ToList();

            DictionaryDuty cleanedDutyList = new();

            foreach (var candidate in duties)
            {
                Duty candidate_duty = (Duty)candidate.GetData();
                List<Behaviours.Data.NodeConnection> connections = nodeExporter.CreateNodeConnections(candidate.GetConnections());
                candidate_duty.nodeConnectionData = connections.ToArray();
                cleanedDutyList.Add(candidate.GetId().ToString(), candidate_duty);
            }

            // Create Scriptable Object
            DutyList dutiesListScriptableObject = ScriptableObject.CreateInstance<DutyList>();
            dutiesListScriptableObject.nodes = cleanedDutyList;
            CreateOrReplaceAsset(dutiesListScriptableObject, fileAddress + "DutyList.asset");

            return true;
        }

        bool ExportTask(IFlowchartEditorGraph flowchart, string fileAddress)
        {
            var tasks = flowchart.GetNodes().OfType<TaskNode>().ToList();

            DictionaryDutyTask cleanedTaskList = new();

            foreach (var candidate in tasks)
            {
                DutyTask candidate_task = (DutyTask)candidate.GetData();
                List<Behaviours.Data.NodeConnection> connections = nodeExporter.CreateNodeConnections(candidate.GetConnections());
                candidate_task.nodeConnectionData = connections.ToArray();
                cleanedTaskList.Add(candidate_task.id, candidate_task);
            }

            // Create Scriptable Object
            DutyTaskList dutyTaskListScriptableObject = ScriptableObject.CreateInstance<DutyTaskList>();
            dutyTaskListScriptableObject.nodes = cleanedTaskList;
            CreateOrReplaceAsset(dutyTaskListScriptableObject, fileAddress + "DutyTaskList.asset");

            return true;
        }

        bool ExportMethod(IFlowchartEditorGraph flowchart, string fileAddress)
        {
            var methods = flowchart.GetNodes().OfType<MethodNode>().ToList();

            DictionaryTaskMethod cleanedMethodsList = new();

            foreach (var candidate in methods)
            {
                TaskMethod candidate_method = (TaskMethod)candidate.GetData();
                List<Behaviours.Data.NodeConnection> connections = nodeExporter.CreateNodeConnections(candidate.GetConnections());
                candidate_method.nodeConnectionData = connections.ToArray();
                cleanedMethodsList.Add(candidate_method.id, candidate_method);
            }

            // Create Scriptable Object
            TaskMethodList taskMethodListScriptableObject = ScriptableObject.CreateInstance<TaskMethodList>();
            taskMethodListScriptableObject.nodes = cleanedMethodsList;
            CreateOrReplaceAsset(taskMethodListScriptableObject, fileAddress + "TaskMethodList.asset");

            return true;
        }

        bool ExportAction(IFlowchartEditorGraph flowchart, string fileAddress)
        {
            var actions = flowchart.GetNodes().OfType<ActionNode>().ToList();

            DictionaryAction cleanedActionList = new();

            foreach (var candidate in actions)
            {
                Action candidate_action = (Action)candidate.GetData();
                cleanedActionList.Add(candidate_action.id ,candidate_action);
            }

            // Create Scriptable Object
            ActionList actionListScriptableObject = ScriptableObject.CreateInstance<ActionList>();
            actionListScriptableObject.nodes = cleanedActionList;
            CreateOrReplaceAsset(actionListScriptableObject, fileAddress + "ActionList.asset");

            return true;
        }

        #endregion

        #region Import
        public void Import(IFlowchartEditorGraph flowchart, List<LayoutData> layoutData, string fileAddress, bool reportErrors)
        {
            flowchart.NotifyExtensionsOnImport(fileAddress);

            List<IFlowchartEditorNode> nodes = new List<IFlowchartEditorNode>();

            foreach (Job node in ImportJob(fileAddress, reportErrors))
            {
                var newNode = CreateNode(flowchart, "Job", node, layoutData);
                newNode.AddRequirements(ImportNodesV2.CopyNodeConnection(newNode.GetData()));
                nodes.Add(newNode);
            }
            foreach (Duty node in ImportDuty(fileAddress, reportErrors))
            {

                var newNode = CreateNode(flowchart, "Duty", node, layoutData);
                newNode.AddRequirements(ImportNodesV2.CopyNodeConnection(newNode.GetData()));
                nodes.Add(newNode);
            }
            foreach (DutyTask node in ImportTask(fileAddress, reportErrors))
            {
                var newNode = CreateNode(flowchart, "Task", node, layoutData);
                newNode.AddRequirements(ImportNodesV2.CopyNodeConnection(newNode.GetData()));
                nodes.Add(newNode);
            }
            foreach (TaskMethod node in ImportMethod(fileAddress, reportErrors))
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

        Job[] ImportJob(string fileAddress, bool reportErrors)
        {
            JobList list = Resources.Load<JobList>(fileAddress + "JobList");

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

        Duty[] ImportDuty(string fileAddress, bool reportErrors)
        {
            DutyList list = Resources.Load<DutyList>(fileAddress + "DutyList");

            if (list != null)
            {
                if (list.nodes != null)
                {
                    return list.nodes.Values.ToArray();
                }
            }

            if (reportErrors)
            {
                Debug.LogWarning("No Duties were imported, is this expected?");
            }
            return null;
        }

        DutyTask[] ImportTask(string fileAddress, bool reportErrors)
        {
            DutyTaskList list = Resources.Load<DutyTaskList>(fileAddress + "DutyTaskList");

            if (list != null)
            {
                if (list.nodes != null)
                {
                    return list.nodes.Values.ToArray();
                }
            }

            if (reportErrors)
            {
                Debug.LogWarning("No Tasks were imported, is this expected?");
            }
            return null;
        }

        TaskMethod[] ImportMethod(string fileAddress, bool reportErrors)
        {
            TaskMethodList list = Resources.Load<TaskMethodList>(fileAddress + "TaskMethodList");

            if (list != null)
            {
                if (list.nodes != null)
                {
                    return list.nodes.Values.ToArray();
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
