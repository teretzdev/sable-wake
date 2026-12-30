#if UNITY_EDITOR
using BardTreeLtd.Shared.Items;
using BardTreeLtd.Shared.Requirements.Conditions.Agent;
using BardTreeLtd.Shared.Requirements.Conditions.Blackboard;
using BardTreeLtd.Shared.Requirements.Conditions.Composite;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.Shared.Utils.Editor;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BardTreeLtd.Shared.Module;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Requirements.Editor.Conditions
{
    public class ConditionElements
    {
        static string name = "Condition";

        static readonly List<string> ModeOptions = new List<string>
        {
            RequirementEvaluationMode.All.ToString(),
            RequirementEvaluationMode.Any.ToString(),
        };

        public static VisualElement CreateConditionElement(RequirementCollection requirementCollection, Requirement requirement, Requirement[] requirements, VisualElement parent, int entry, bool allowRemoval = false)
        {
            VisualElement element = new VisualElement();

            ItemAddWidget widget = null;

            var header = new VisualElement();
            var title = TextElements.CreateTextElement(requirement.name);
            var spacer = new VisualElement();
            spacer.style.flexGrow = 1;

            header.Add(title);
            header.style.flexDirection = FlexDirection.Row;
            header.style.alignItems = Align.Center;
            header.Add(spacer);

            var deleteButton = Element.CreateButton("X", () =>
            {
                var list = requirements.ToList();
                list.Remove(requirement);
                requirementCollection.requirements = list.ToArray();
                ObjectManipulation.SaveScriptableObject(requirementCollection);
                RequestRebuild(parent.GetFirstAncestorOfType<ListView>());
            });
            deleteButton.style.height = 15;
            deleteButton.style.width = 5;
            header.Add(deleteButton);

            element.Add(header);

            var modeDropdown = DropdownElements.CreateDropdownElement(requirement.mode.ToString(), ModeOptions, callback =>
            {
                if (System.Enum.TryParse(callback.newValue, out RequirementEvaluationMode nextMode))
                {
                    requirement.mode = nextMode;
                    ObjectManipulation.SaveScriptableObject(requirement);
                }
            }, "Match");
            modeDropdown.style.maxWidth = 160;
            modeDropdown.style.alignSelf = Align.FlexStart;
            element.Add(modeDropdown);

            var content = new VisualElement();
            var conditions = requirement.conditions ?? new ConditionStrategy[0];

            if (conditions.Length == 0)
            {
                content.Add(TextElements.CreateTextElement($"No {name}s"));
            }
            else
            {
                content.Add(AddConditions(conditions, requirement));
            }

            var addSectionCondition = DropdownElements.CreateDropdownElement($"Add {name}", AddDropdownAddSection(), callback =>
            {
                (callback.target as DropdownField).SetValueWithoutNotify($"Add {name}");

                if (widget != null)
                {
                    widget.RequestClose();
                }

                widget = ScriptableObject.CreateInstance<ItemAddWidget>();
                widget.SetName(requirement.name + $" - Add {name}");

                bool isPrexistingAddType = callback.newValue == "Prexisting";

                widget.Init(typeof(ConditionStrategy), isPrexistingAddType ? null : AgentConditionAddWidget.GetConditionsModes(), isPrexistingAddType, callback =>
                {
                    if (callback.newValue != null)
                    {
                        bool shouldAdd = true;
                        foreach (var item in requirement.conditions ?? new ConditionStrategy[0])
                        {
                            if (item == (ConditionStrategy)callback.newValue)
                            {
                                shouldAdd = false; break;
                            }
                        }

                        if (shouldAdd)
                        {
                            requirement.AddCondition((ConditionStrategy)callback.newValue);
                            ObjectManipulation.SaveScriptableObject(requirement);
                            RequestRebuild(parent.GetFirstAncestorOfType<ListView>());
                        }
                    }
                    widget.RequestClose();

                }, () => {
                    var result = CreateCondition(widget.GetNewItemName(), widget.GetNewItemMode(), requirement);

                    if (result == null)
                    {
                        ObjectManipulation.SaveScriptableObject(requirement);
                        RequestRebuild(parent.GetFirstAncestorOfType<ListView>());
                        widget.RequestClose();
                        return;
                    }

                    Debug.LogWarning($"Failed to create condition: {result}");
                    EditorUtility.DisplayDialog("Create Condition Failed", result, "OK");
                });

                widget.ShowUtility();
            });
            var addSectionRow = new VisualElement();
            addSectionRow.style.flexDirection = FlexDirection.Row;
            addSectionRow.style.justifyContent = Justify.FlexEnd;
            addSectionRow.style.marginTop = 4;
            addSectionCondition.style.minWidth = 140;
            addSectionRow.Add(addSectionCondition);
            content.Add(addSectionRow);

            element.Add(content);

            return element;
        }

        static VisualElement AddConditions(ConditionStrategy[] conditions, Requirement dataParent)
        {
            VisualElement element = new VisualElement();

            foreach (var condition in conditions)
            {
                var row = new VisualElement();
                row.style.flexDirection = FlexDirection.Row;
                row.style.alignItems = Align.FlexStart;

                var content = new VisualElement();
                content.style.flexGrow = 1;
                content.style.flexShrink = 1;
                content.style.minWidth = 0;

                var conditionElement = SharedAnimationConditionElementMapper.CreateConditionElement(condition, element);
                conditionElement.style.flexGrow = 1;
                conditionElement.style.flexShrink = 1;
                conditionElement.style.minWidth = 0;
                content.Add(conditionElement);

                var deleteButton = Element.CreateButton("X", () =>
                {
                    var list = dataParent.conditions.ToList();
                    list.Remove(condition);
                    dataParent.conditions = list.ToArray();
                    ObjectManipulation.SaveScriptableObject(condition);
                    RequestRebuild(element.GetFirstAncestorOfType<ListView>());
                });
                deleteButton.style.width = 24;
                deleteButton.style.minWidth = 24;
                deleteButton.style.flexShrink = 0;
                deleteButton.style.marginLeft = 6;
                deleteButton.style.alignSelf = Align.FlexStart;

                row.Add(content);
                row.Add(deleteButton);

                element.Add(row);
            }

            return element;
        }

        static string CreateCondition(string name, string type, Requirement data)
        {
            string result = null;

            string fileAddress = SharedPaths.GetSharedResourceAssetPath(SharedPaths.ConditionsFolder);
            EnsureAssetFolder(fileAddress);
            bool nameAlreadyInUse = CheckNameInUse(name, fileAddress);

            if (name == "" || nameAlreadyInUse)
            {
                return "The name is not set or is in use";
            }

            ConditionStrategy item = null;
            switch (type)
            {
                case "Item Carried":
                    item = ScriptableObject.CreateInstance<ConditionItemCarried>();
                    break;
                case "Item Type Carried":
                    item = ScriptableObject.CreateInstance<ConditionItemTypeCarried>();
                    break;
                case "Item Size Carried":
                    item = ScriptableObject.CreateInstance<ConditionItemCarrySizeCarried>();
                    break;
                case "Blackboard Compare":
                    item = ScriptableObject.CreateInstance<ConditionBlackboardCompare>();
                    break;
                case "Condition Group":
                    item = ScriptableObject.CreateInstance<ConditionGroup>();
                    break;
                case "Condition Not":
                    item = ScriptableObject.CreateInstance<ConditionNot>();
                    break;
            }

            if (item == null)
                return $"Condition type '{type}' is not supported.";

            item.name = name;
            AssetDatabase.CreateAsset(item, $"{fileAddress}/{name}.asset");
            data.AddCondition(item);

            // Returns error or null if fine
            return result;
        }

        static void EnsureAssetFolder(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath))
            {
                return;
            }

            var normalizedPath = assetPath.Replace('\\', '/');
            var parts = normalizedPath.Split('/');

            if (parts.Length < 2)
            {
                return;
            }

            var current = parts[0];

            for (var i = 1; i < parts.Length; i++)
            {
                var next = $"{current}/{parts[i]}";

                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }

        static bool CheckNameInUse(string name, string address)
        {
            string fullPath = SharedPaths.GetSharedResourceAbsolutePath(SharedPaths.ConditionsFolder);
            List<string> entries = new List<string>();

            if (Directory.Exists(fullPath))
            {
                string[] groups = System.IO.Directory.GetFiles(fullPath);

                foreach (string group in groups)
                {
                    if (Path.GetExtension(group) == ".meta")
                        continue;

                    entries.Add(Path.GetFileNameWithoutExtension(group));
                }
            }

            foreach (string entry in entries)
            {
                if (entry == name)
                    return true;
            }

            return false;
        }

        static List<string> AddDropdownAddSection()
        {
            return new List<string> {
                "Prexisting",  
                "New" 
            };
        }

        static void RequestRebuild(ListView listView)
        {
            EditorApplication.delayCall += () =>
            {
                if (listView != null && listView.panel != null)
                {
                    listView.Rebuild();
                }
            };
        }
    }
}
#endif
