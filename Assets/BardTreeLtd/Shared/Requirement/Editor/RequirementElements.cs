#if UNITY_EDITOR
using BardTreeLtd.Shared.Items;
using BardTreeLtd.Shared.Requirements.Editor.Conditions;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.Shared.Utils.Editor;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using BardTreeLtd.Shared.Module;

namespace BardTreeLtd.Shared.Requirements.Editor
{
    public class RequirementElements 
    {
        static readonly string name = "Requirement";
        static readonly string addText = $"Add {name}";

        static readonly List<string> ModeOptions = new List<string>
        {
            RequirementEvaluationMode.All.ToString(),
            RequirementEvaluationMode.Any.ToString(),
        };

        public static VisualElement CreateRequirementCollection(RequirementCollection requirementCollection, string pathPrefix = null)
        {
            ItemAddWidget widget = null;

            VisualElement element = new VisualElement();

            VisualElement header = new();
            header.style.flexDirection = FlexDirection.Row;
            header.style.alignItems = Align.Center;

            var title = TextElements.CreateTextElement($"{name}s");
            var addSection = AddRequirementButton(widget, requirementCollection, requirementCollection?.name, element, pathPrefix);
            var spacer = new VisualElement();
            spacer.style.flexGrow = 1;

            header.Add(title);
            header.Add(spacer);
            header.Add(addSection);

            element.Add(header);

            if (requirementCollection != null)
            {
                var modeDropdown = DropdownElements.CreateDropdownElement(requirementCollection.mode.ToString(), ModeOptions, callback =>
                {
                    if (System.Enum.TryParse(callback.newValue, out RequirementEvaluationMode nextMode))
                    {
                        requirementCollection.mode = nextMode;
                        ObjectManipulation.SaveScriptableObject(requirementCollection);
                    }
                }, "Match");
                modeDropdown.style.maxWidth = 160;
                modeDropdown.style.alignSelf = Align.FlexStart;
                element.Add(modeDropdown);
            }

            element.Add(AddRequirements(requirementCollection?.requirements, requirementCollection));

            return element;
        }

        static string CreateRequirement(string name, RequirementCollection data, string pathPrefix = null)
        {
            string result = null;

            string prefix = pathPrefix == null ? "Requirement" : $"{pathPrefix}";

            string fileAddress = SharedPaths.GetSharedResourceAssetPath(prefix);
            EnsureAssetFolder(fileAddress);
            bool nameAlreadyInUse = CheckNameInUse(name, fileAddress);

            if (name == "" || nameAlreadyInUse)
            {
                return "The name is not set or is in use";
            }

            var requirement = ScriptableObject.CreateInstance<Requirement>();
            requirement.name = name;
            AssetDatabase.CreateAsset(requirement, $"{fileAddress}/{name}.asset");
            data.Add(requirement);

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

        static VisualElement AddRequirementButton(ItemAddWidget widget, RequirementCollection requirementCollection, string title, VisualElement parent, string pathPrefix = null)
        {
            var element = DropdownElements.CreateDropdownElement(addText, AddDropdownAddSection(), callback =>
            {
                (callback.target as DropdownField).SetValueWithoutNotify(addText);

                if (widget != null)
                {
                    widget.RequestClose();
                }

                widget = ScriptableObject.CreateInstance<ItemAddWidget>();
                widget.SetName($"{title} - {addText}");

                bool isPrexistingAddType = callback.newValue == "Prexisting";

                widget.Init(typeof(Requirement), null, isPrexistingAddType, callback =>
                {
                    if (callback.newValue != null)
                    {
                        bool shouldAdd = true;

                        if (requirementCollection?.requirements != null)
                        {
                            foreach (var trigger in requirementCollection.requirements)
                            {
                                if (trigger == (Requirement)callback.newValue)
                                {
                                    shouldAdd = false; break;
                                }
                            }
                        }

                        if (shouldAdd)
                        {
                            requirementCollection.Add((Requirement)callback.newValue);
                            ForceUpdate(parent, requirementCollection);

                        }
                    }
                    widget.RequestClose();

                    ObjectManipulation.SaveScriptableObject(requirementCollection);

                }, () => {
                    if(CreateRequirement(widget.GetNewItemName(), requirementCollection) == null)
                    {
                        ObjectManipulation.SaveScriptableObject(requirementCollection);

                        ForceUpdate(parent, requirementCollection);
                        widget.RequestClose();
                    }
                });

                widget.ShowUtility();

            });

            element.style.minWidth = 140;
            element.style.alignSelf = Align.FlexEnd;

            return element;
        }

        static VisualElement AddRequirements(Requirement[] requirements, RequirementCollection requir3ementCollection)
        {
            VisualElement element = new VisualElement();

            element.style.borderLeftWidth = 10;

            if (requirements != null && requirements.Length > 0)
            {
                for(int i = 0; i < requirements.Length; i++)
                {
                    var requirement = requirements[i];
                    element.Add(ConditionElements.CreateConditionElement(requir3ementCollection, requirement, requirements, element, i));
                }
            }
            else
            {
                element.Add(TextElements.CreateTextElement($"No {name}"));
            }

            return element;
        }

        static bool CheckNameInUse(string name, string address)
        {
            string fullPath = Path.Combine(Application.dataPath, address.Replace("Assets/", string.Empty));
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

        static void ForceUpdate(VisualElement parent, RequirementCollection requirementCollection)
        {
            var listViewElement = parent.GetFirstAncestorOfType<ListView>();

            if (listViewElement != null)
            {
                RequestRebuild(listViewElement);
                return;
            }

            Debug.LogWarning("Failed to update requirements UI, please try closing and opening the window.");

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
