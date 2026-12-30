#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Population.Inspector
{
    [CustomEditor(typeof(CharacterPoolService), true)]
    public class CharacterPoolServiceInspector : Editor
    {
        VisualElement inspector;
        VisualElement body;
        List<string> characterPoolList = new List<string>() { "None" };

        int defaultPoolListIndex;

        public override VisualElement CreateInspectorGUI()
        {
            CharacterPoolService data = (CharacterPoolService)target;

            if (inspector == null)
            {
                inspector ??= new VisualElement();
                body ??= new VisualElement();
                inspector.Add(body);
            }

            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(data);
            }
            DisplayBody(data);

            return inspector;
        }


        void DisplayBody(ICharacterPoolService data)
        {
            try
            {
                body.Clear();

                var title = TextElements.CreateTextElement(CharacterPoolText.CHARACTER_POOL_SERVICE_TITLE);
                title.AddClasses("title01");
                title.AddStyleSheets("Inspector/stylesheet.uss");
                var desc = TextElements.CreateTextElement(CharacterPoolText.CHARACTER_POOL_SERVICE_DESC);

                SetupDefaultPoolList(data);

                var defaultCharacterPool = DropdownElements.CreateDropdownElement(
                    characterPoolList[data.GetDefaultPoolId()],
                    characterPoolList,
                    callback =>
                    {
                        int? id = null;

                        for (int i = 0; i < characterPoolList.Count; i++)
                        {
                            if (characterPoolList[i] == callback.newValue)
                                id = i;
                        }

                        if (id.HasValue)
                        {
                            data.SetDefaultPool(id.Value);
                            EditorChangeRecorder.MarkChanged(data as UnityEngine.Object);
                        }
                    },
                    CharacterPoolText.CHARACTER_POOL_SERVICE_DEFAULT_POOL_TITLE,
                    CharacterPoolText.CHARACTER_POOL_SERVICE_DEFAULT_POOL_TOOLTIP
                );

                var list = CharacterPoolServiceWidget.Create(data, characterPoolList, this);

                body.Add(title);
                body.Add(desc);
                body.Add(defaultCharacterPool);
                defaultPoolListIndex = 2;
                body.Add(list);
            }
            catch(Exception e)
            {
                body.Add(HelpBoxElements.Create("The data for this Character Pool Service is corrupted, please recreate.", HelpBoxMessageType.Error));
            }
        }

        public void SetupDefaultPoolList(ICharacterPoolService data)
        {
            var entries = data.GetAll();

            if (entries.Length == 0)
                characterPoolList = new List<string>() { "None" };
            else
                characterPoolList = new List<string>() { };

            for (int i = 0; i < entries.Length; i++)
            {
                characterPoolList.Add($"{entries[i].name} (Pool {i})");
            }
        }

        public void RefreshDefaultPoolList()
        {
            CharacterPoolService data = (CharacterPoolService)target;
            SetupDefaultPoolList(data);

            var defaultCharacterPool = DropdownElements.CreateDropdownElement(
                characterPoolList[data.GetDefaultPoolId()],
                characterPoolList,
                callback =>
                {
                    int? id = null;

                    for (int i = 0; i < characterPoolList.Count; i++)
                    {
                        if (characterPoolList[i] == callback.newValue)
                            id = i;
                    }

                    if (id.HasValue)
                    {
                        data.SetDefaultPool(id.Value);
                        EditorChangeRecorder.MarkChanged(data);
                    }
                },
                CharacterPoolText.CHARACTER_POOL_SERVICE_DEFAULT_POOL_TITLE,
                CharacterPoolText.CHARACTER_POOL_SERVICE_DEFAULT_POOL_TOOLTIP
            );

            body.RemoveAt(defaultPoolListIndex);
            body.Insert(defaultPoolListIndex, defaultCharacterPool);


        }
    }
}
#endif
