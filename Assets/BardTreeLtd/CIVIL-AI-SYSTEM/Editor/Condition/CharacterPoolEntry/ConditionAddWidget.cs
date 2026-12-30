#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn.Inspector
{ 
    public class ConditionAddWidget
    {
        public static VisualElement CreateAddWidget(bool collapsed, IPoolEntry parent,
            EventCallback<ChangeEvent<Object>> onValueChangedPreexistingObject,
            EventCallback<ChangeEvent<Object>> onValueChangedNewObject
        )
        {
            VisualElement element = new VisualElement();
            VisualElement title = TextElements.CreateTextElement("Add Requirement");
            
            element.Add(title);

            VisualElement section = new VisualElement();

            section.style.flexDirection = FlexDirection.Row;
            section.style.height = 60;

            element.Add(section);

            var preexistingTrigger = ObjectElements.CreateObjectField(
                null,
                typeof(PoolEntryRequirement),
                null,
                onValueChangedPreexistingObject
            );
            preexistingTrigger.style.width = 120;
            preexistingTrigger.style.height = 20;

            section.Add(preexistingTrigger);

            var orElement = TextElements.CreateTextElement("OR");
            orElement.style.width = 20;

            section.Add(orElement);

            var newTrigger = CreateNewObject(onValueChangedNewObject, parent);

            section.Add(newTrigger);

            return element;
        }

        public static VisualElement CreateNewObject(
            EventCallback<ChangeEvent<UnityEngine.Object>> onValueChangedNewObject,
            IPoolEntry parent
        )
        {
            var element = new VisualElement();

            int index = 0;
            string name = "";

            element.Add(TextElements.CreateTextField(name, "Name", callback =>
            {
                name = callback.newValue;
            }));

            element.Add(Element.CreateButton("Create", () => CreateCondition(name, parent)));
            return element;
        }

        public static string CreateCondition(string name, IPoolEntry parent)
        {
            string result = null;

            bool conditionNameAlreadyMade = ConditionNameInUse(name);

            if (name == "" || conditionNameAlreadyMade)
            {
                return "The name is not set or is in use";
            }

            if (parent == null)
            {
                return "There is no entry present, this is needed";
            }

            PoolEntryRequirement condition = ScriptableObject.CreateInstance<WorkPoolEntryRequirement>(); ;

            if(condition)
            {
                condition.name = name;
                string fileAddress = SettingsLoader.GetAssetPath(SettingsLoader.GetSpawnFolderName(), "Requirement") + "/";
                AssetDatabase.CreateAsset(condition, fileAddress + name + ".asset");
                parent.SetRequirement(new PoolEntryRequirement[] { condition });
            }


            // Returns error or null if fine
            return result;
        }

        static bool ConditionNameInUse(string name)
        {
            string fullPath = SettingsLoader.GetAbsolutePath(SettingsLoader.GetSpawnFolderName(), "Requirement");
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
