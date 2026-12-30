#if UNITY_EDITOR
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public class LoadingWidget : EditorWindow
    {
        IFlowchartEditorGraph flowchart;
        string type = "";
        bool autoSetup = false;
        List<string> importableGroups = new List<string>();

        string newCivilGroup = "";
        string currentCivilGroup = "";
        string errorMessageExport = null;

        public void Setup(IFlowchartEditorGraph flowchartRef)
        {
            flowchart = flowchartRef;
            currentCivilGroup = flowchart.GetGroupName();
        }

        public void SetType(string name, bool autoSetup = false)
        {
            type = name;
            this.autoSetup = autoSetup;
        }

        // Update is called once per frame
        void OnGUI()
        {
            importableGroups = CreateNodeGroups(flowchart.GetModeController().GetPath());

            switch(type)
            {
                case "import":
                    Import(false);
                    break;
                case "load":
                    Import();
                    break;
                case "save":
                    if (currentCivilGroup != "")
                    {
                        Export(currentCivilGroup);
                    }
                    else
                    {
                        errorMessageExport = "Group Name missing for Save, please select/type name";
                    }
                    break;
                case "saveAs":
                    Export();
                    break;
            }
        }

        void Import(bool clear = true)
        {
            foreach (string civilGroup in importableGroups)
            {
                if (GUILayout.Button(civilGroup))
                {
                    ImportNodesV2.Import(flowchart, flowchart.GetModeController().GetPath(), civilGroup, true, !clear);
                    flowchart.RefreshView();

                    if (clear)
                    {
                        flowchart.SetGroupName(civilGroup);
                    }
                    this.Close();
                }
            }
        }

        void Export(string civilGroup)
        {
            flowchart.GetModeController().GetExporter().Export(flowchart, flowchart.GetModeController().GetPath(), civilGroup);
            flowchart.SetGroupName(civilGroup);
            ApplyAutoSetup(civilGroup);
            this.Close();
        }

        void Export()
        {
            foreach (string civilGroup in importableGroups)
            {
                if (GUILayout.Button(civilGroup))
                {
                    Export(civilGroup);
                }
            }

            EditorGUILayout.BeginHorizontal();

            newCivilGroup = EditorGUILayout.TextField(newCivilGroup);
            if (EditorGUILayout.LinkButton("Create Civil Group"))
            {
                
                if (CreateCivilGroup())
                {
                    flowchart.SetGroupName(newCivilGroup);
                    ApplyAutoSetup(newCivilGroup);
                    errorMessageExport = null;
                }

                this.Close();
            }
            EditorGUILayout.EndHorizontal();

            if (errorMessageExport != null)
            {
                EditorGUILayout.HelpBox(errorMessageExport, MessageType.Warning);
            }
        }


        List<string> CreateNodeGroups(string nodeType)
        {
            List<string> nodeGroups = new List<string>();
            string fullPath = SettingsLoader.GetAbsolutePath(SettingsLoader.GetBehaviourTreeFolderName(), flowchart.GetModeController().GetPath());

            if (!Directory.Exists(fullPath))
                return nodeGroups;

            string[] groups = Directory.GetDirectories(fullPath);

            foreach (string group in groups)
            {
                nodeGroups.Add(Path.GetFileName(group));
            }

            return nodeGroups;
        }


        bool CreateCivilGroup()
        {
            if (newCivilGroup.Length > 0)
            {
                bool nameExists = false;
                foreach (string groupName in importableGroups)
                {
                    if (groupName == newCivilGroup)
                    {
                        nameExists = true;
                        break;
                    }
                }

                if (!nameExists)
                {
                    flowchart.GetModeController().GetExporter().Export(flowchart, flowchart.GetModeController().GetPath(), newCivilGroup);
                    return true;
                }
                else
                {
                    errorMessageExport = "Group already exist, select from list to overwrite";
                    return false;
                }
            }

            errorMessageExport = "Name is requried, add one in the text box above";
            return false;
        }

        void ApplyAutoSetup(string behaviourTree)
        {
            CivilAIModuleSettings moduleSettings;
            moduleSettings = Resources.Load<CivilAIModuleSettings>(SettingsLoader.GetModuleSettingsLocation());

            string groupName = Path.GetFileName(behaviourTree);

            switch(flowchart.GetModeController().GetMode())
            {
                case FlowchartEditorMode.WORK:
                    moduleSettings.workBehaviourRepository = groupName;
                    break;
                case FlowchartEditorMode.NEED:
                    moduleSettings.needBehaviourRepository = groupName;
                    break;
                case FlowchartEditorMode.REACTIVE:
                    moduleSettings.reactiveBehaviourRepository = groupName;
                    break;
            };

            EditorUtility.SetDirty(moduleSettings);
        }
    }
}

#endif
