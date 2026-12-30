#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.IO;
using System;
using System.Reflection;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.Shared.Utils.Editor.Flowchart;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public static class ImportNodesV2
    {
        public static bool Import(IFlowchartEditorGraph flowchart, string groupType, string civilGroup, bool setGroupName = true, bool reportErrorsParam = true)
        {
            string fileAddress = $"{SettingsLoader.GetBehaviourTreeLocation()}/" + groupType + "/" + civilGroup + "/";
            bool reportErrors = reportErrorsParam;

            List<LayoutData> layoutData = LayoutNodes(fileAddress);

            flowchart.GetModeController().Import(flowchart, layoutData, fileAddress, reportErrors);

            if (setGroupName)
            {
                flowchart.SetGroupName(civilGroup);
            }

            return true;
        }

        public static Behaviours.Data.NodeConnection[] CopyNodeConnection(BardTreeLtd.CivilAiSystem.Civil.Objects.BaseNode toCopy)
        {
            if (toCopy != null)
            {
                if(toCopy.nodeConnectionData?.Length > 0)
                {
                    Behaviours.Data.NodeConnection[] copiedArray = new Behaviours.Data.NodeConnection[toCopy.nodeConnectionData.Length];
                    Array.Copy(toCopy.nodeConnectionData, copiedArray, toCopy.nodeConnectionData.Length);
                    return copiedArray;
                }
                else if(toCopy.nodeConnection?.Length > 0)
                {
                    List<Behaviours.Data.NodeConnection> copiedArray = new();
                    for (int i = 0; i < toCopy.nodeConnection.Length; i++)
                    {
                        copiedArray.Add(new Behaviours.Data.NodeConnection(toCopy.nodeConnection[i].GetGuid(), null));
                    }
                    return copiedArray.ToArray();
                }
            }

            return null;
        }

        public static T CopyObject<T>(T input)
        {
            var type = input.GetType();
            var fields = type.GetFields(BindingFlags.Instance |
                       BindingFlags.Static |
                       BindingFlags.NonPublic |
                       BindingFlags.Public);

            T clonedObj;
            clonedObj = (T)Activator.CreateInstance(type);

            foreach (var field in fields)
            {
                object value = field.GetValue(input);

                // Asset references are shared: the name check below misses ScriptableObjects outside the UnityEngine namespace.
                if (value is UnityEngine.Object)
                {
                    field.SetValue(clonedObj, value);
                    continue;
                }

                if (value != null && value.GetType().IsClass && !value.GetType().FullName.StartsWith("System."))
                {
                    string propType = value.GetType().ToString();

                    // Check for Array
                    if (propType.Contains("[]") || propType.Contains("Curve"))
                    {
                        field.SetValue(clonedObj, value);
                        continue;
                    }
                    else if(propType.Contains("UnityEngine"))
                    {
                        if (value == null)
                        {
                            field.SetValue(clonedObj, null);
                            continue;
                        }
                        else
                        {
                            field.SetValue(clonedObj, value);
                            continue;
                        }
                    }
                    
                    field.SetValue(clonedObj, CopyObject(value));
                }
                else
                {
                    field.SetValue(clonedObj, value);
                }
            }
            return clonedObj;
        }

        #region  Layout Nodes

        static List<LayoutData> LayoutNodes(string fileAddress)
        {
            List<LayoutData> layoutData = null;
            string resourcePath = SettingsLoader.GetAbsolutePathFromResourcesPath(fileAddress);

            if (Directory.Exists(resourcePath))
            {
                string[] fileEntries = Directory.GetFiles(resourcePath);
                foreach (string fileName in fileEntries)
                {
                    string name = Path.GetFileName(fileName);

                    if (name == "nodes.aiflowchart")
                    {
                        layoutData = LoadLayout(fileName);
                        break;
                    }
                }
            }

            return layoutData;
        }

        static List<LayoutData> LoadLayout(string file)
        {
            List<LayoutData> layout = new List<LayoutData>();

            string fileData = System.IO.File.ReadAllText(file);

            List<string> lines = new List<string>(fileData.Split("\n"[0]));

            foreach (string entry in lines)
            {
                if (entry.Length > 1 && entry.Contains(","))
                {
                    if (entry.Contains("V"))
                        continue;

                    List<string> columns = (entry.Trim()).Split(","[0]).ToList<string>();

                    LayoutData candidate = new LayoutData();

                    candidate.id = columns[0];
                    candidate.position.x = float.Parse(columns[1].Trim());
                    candidate.position.y = float.Parse(columns[2].Trim());

                    layout.Add(candidate);
                }
            }

            return layout;
        }

        #endregion
    }
}

#endif
