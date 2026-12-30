#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.Shared.Requirements.Conditions.Blackboard;
using BardTreeLtd.Shared.Requirements.Conditions.Agent;
using BardTreeLtd.Shared.Requirements.Conditions.Composite;
using BardTreeLtd.Shared.Utils.Editor;

namespace BardTreeLtd.Shared.Requirements.Editor.Conditions
{
    public class AgentConditionAddWidget
    {
        public static VisualElement CreateAddWidget(bool collapsed, Requirement trigger,
            EventCallback<ChangeEvent<Object>> onValueChangedPreexistingObject,
            EventCallback<ChangeEvent<Object>> onValueChangedNewObject
        )
        {
            VisualElement element = new VisualElement();
            VisualElement title = TextElements.CreateTextElement("Add Condition");
            
            element.Add(title);

            VisualElement section = new VisualElement();

            section.style.flexDirection = FlexDirection.Row;
            section.style.height = 60;

            element.Add(section);

            var preexistingTrigger = ObjectElements.CreateObjectField(
                null,
                typeof(IConditionStrategy),
                null,
                onValueChangedPreexistingObject
            );
            preexistingTrigger.style.width = 120;
            preexistingTrigger.style.height = 20;

            section.Add(preexistingTrigger);

            var orElement = TextElements.CreateTextElement("OR");
            orElement.style.width = 20;

            section.Add(orElement);

            var newTrigger = CreateNewObject(onValueChangedNewObject, trigger);

            section.Add(newTrigger);

            return element;
        }

        public static VisualElement CreateNewObject(
            EventCallback<ChangeEvent<UnityEngine.Object>> onValueChangedNewObject,
            Requirement data
        )
        {
            var element = new VisualElement();

            int index = 0;
            string name = "";
            string conditionMode = GetConditionsModes()[0];

            element.Add(TextElements.CreateTextField(name, "Name", callback =>
            {
                name = callback.newValue;
            }));

            element.Add(Element.CreateDropDownField(index, "Selection Mode", GetConditionsModes(), callback =>
            {
                conditionMode = callback.newValue;
            }));

            element.Add(Element.CreateButton("Create", () => CreateCondition(conditionMode, name, data)));
            return element;
        }

        public static string[] GetConditionsModes()
        {
            return new string[]
            {
                "Item Carried",
                "Item Type Carried",
                "Item Size Carried",
                "Blackboard Compare",
                "Condition Group",
                "Condition Not"
            };
        }

        static string CreateCondition(string conditionMode, string name, Requirement data)
        {
            string result = null;

            bool conditionNameAlreadyMade = ConditionNameInUse(name);

            if (name == "" || conditionNameAlreadyMade)
            {
                return "The name is not set or is in use";
            }

            if (!data)
            {
                return "There is no trigger present, this is needed";
            }

            ConditionStrategy condition = null;

            switch (conditionMode)
            {
                case "Item Carried":
                    condition = ScriptableObject.CreateInstance<ConditionItemCarried>();
                    break;
                case "Item Type Carried":
                    condition = ScriptableObject.CreateInstance<ConditionItemTypeCarried>();
                    break;
                case "Item Size Carried":
                    condition = ScriptableObject.CreateInstance<ConditionItemCarrySizeCarried>();
                    break;
                case "Blackboard Compare":
                    condition = ScriptableObject.CreateInstance<ConditionBlackboardCompare>();
                    break;
                case "Condition Group":
                    condition = ScriptableObject.CreateInstance<ConditionGroup>();
                    break;
                case "Condition Not":
                    condition = ScriptableObject.CreateInstance<ConditionNot>();
                    break;
            }

            if(condition != null)
            {
                condition.name = name;
                string fileAddress = SharedPaths.GetSharedResourceAssetPath(SharedPaths.ConditionsFolder) + "/";
                EnsureAssetFolder(fileAddress.TrimEnd('/'));
                AssetDatabase.CreateAsset(condition, fileAddress + name + ".asset");
                data.AddCondition(condition);
            }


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

        static bool ConditionNameInUse(string name)
        {
            string fullPath = GetConditionPath();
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

        static string GetConditionPath()
        {
            return SharedPaths.GetSharedResourceAbsolutePath(SharedPaths.ConditionsFolder);
        }
    }
}
#endif
