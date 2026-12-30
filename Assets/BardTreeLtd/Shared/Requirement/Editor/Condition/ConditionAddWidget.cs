#if UNITY_EDITOR
using BardTreeLtd.Shared.Utils.Editor;
using System.Collections.Generic;
using System.IO;
using BardTreeLtd.Shared.Module;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Requirements.Editor.Conditions
{
    public class ConditionAddWidget
    {
        static string name = "Condition";
        static string addText = $"Add {name}";

        public static VisualElement CreateAddWidget(bool collapsed, Object owner, System.Action<Requirement> addRequirement,
            EventCallback<ChangeEvent<UnityEngine.Object>> onValueChangedPreexistingTrigger,
            EventCallback<ChangeEvent<UnityEngine.Object>> onValueChangedNewTrigger
        )
        {
            VisualElement element = new VisualElement();

            var expandedSection = Element.CreateFoldout(addText, collapsed);
            element.Add(expandedSection);

            var preexistingTrigger = ObjectElements.CreateObjectField(
                owner, 
                ScriptableObject.CreateInstance<Requirement>().GetType(),
                $"Add existing {name}:",
                onValueChangedPreexistingTrigger
            );

            expandedSection.Add(preexistingTrigger);
            expandedSection.Add(TextElements.CreateTextElement("OR"));

            var newTrigger = CreateNewCondition(onValueChangedNewTrigger, addRequirement);

            expandedSection.Add(newTrigger);

            return element;
        }

        public static VisualElement CreateNewCondition(
            EventCallback<ChangeEvent<UnityEngine.Object>> onValueChangedNewTrigger,
            System.Action<Requirement> addRequirement
        )
        {
            var element = new VisualElement();

            int index = 0;
            string name = "";

            element.Add(TextElements.CreateTextField(name, "Name", callback =>
            {
                name = callback.newValue;
            }));


            var createButton = Element.CreateButton("Create", () => CreateRequirement(name, addRequirement));
            element.Add(createButton);

            return element;
        }

        static string CreateRequirement(string name, System.Action<Requirement> addRequirement)
        {
            string result = null;

            bool conditionNameAlreadyMade = ConditionNameInUse(name);

            if (name == "" || conditionNameAlreadyMade)
            {
                return "The name is not set or is in use";
            }


            var trigger = ScriptableObject.CreateInstance<Requirement>();
            trigger.name = name;
            string fileAddress = SharedPaths.GetSharedResourceAssetPath(SharedPaths.ConditionsFolder) + "/";
            EnsureAssetFolder(fileAddress.TrimEnd('/'));
            AssetDatabase.CreateAsset(trigger, fileAddress + name + ".asset");
            addRequirement?.Invoke(trigger);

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
            string fullPath = SharedPaths.GetSharedResourceAssetPath(SharedPaths.ConditionsFolder) + "/";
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
    }
}
#endif
