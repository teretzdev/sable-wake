#if UNITY_EDITOR
using BardTreeLtd.Shared.Utils.Editor;
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Items
{
    public class ItemAddWidget : EditorWindow
    {
        Type type;
        string textName;
        string[] modes;
        bool isPrexistingAddType;
        EventCallback<ChangeEvent<UnityEngine.Object>> onValueChangedPreexistingObject;
        Action onValueChangedNewObject;

        // New Item
        string newItemName;
        string newItemMode;

        public void InitLoad()
        {
            
        }

        public void Init(
            Type type,
            string[] modes,
            bool isPrexistingAddType,
            EventCallback<ChangeEvent<UnityEngine.Object>> onValueChangedPreexistingObject,
            Action onValueChangedNewObject,
            string textName = null
        )
        {
            this.modes = modes;
            this.type = type;
            this.textName = textName;
            this.onValueChangedPreexistingObject = onValueChangedPreexistingObject;
            this.onValueChangedNewObject = onValueChangedNewObject;
            this.isPrexistingAddType = isPrexistingAddType;

            SetSize();
        }

        public void OnDestroy()
        {
            
        }

        public void RequestClose()
        {
            EditorApplication.delayCall += CloseIfStillOpen;
        }

        public void CreateGUI()
        {
            VisualElement element = new();

            if (textName != null)
            {
                VisualElement title = TextElements.CreateTextElement(textName);
                element.Add(title);
            }

            element.Add(SelectMode());

            rootVisualElement.Add(element);
        }

        public void SetName(string name)
        {
            title = name;
        }

        public string GetNewItemName() { return newItemName; }

        public string GetNewItemMode() { return newItemMode; }

        private void SetSize()
        {
            Vector2 size;

            if(isPrexistingAddType)
            {
                size = new Vector2(350, 150);
            }
            else
            {
                size = new Vector2(350, 150);
            }

            minSize = size;
            maxSize = size;
        }

        private VisualElement SelectMode()
        {
            if(isPrexistingAddType)
            {
                return AddPrexisting();
            }

            return CreateNewObject();
        }

        private VisualElement AddPrexisting()
        {
            return ObjectElements.CreateObjectField(
               null,
               type,
               null,
               onValueChangedPreexistingObject
           );
        }

        private VisualElement CreateNewObject()
        {
            var element = new VisualElement();

            int index = 0;
            string conditionMode;

            element.Add(TextElements.CreateTextField(newItemName, "Name", callback =>
            {
                newItemName = callback.newValue;
            }));

            if (modes != null)
            {
                conditionMode = modes[0];
                newItemMode = modes[0];
                var selectionMode = Element.CreateDropDownField(index, "Selection Mode", modes, callback =>
                {
                    conditionMode = callback.newValue;
                    newItemMode = conditionMode;
                });
                element.Add(selectionMode);
            }

            var createButton = Element.CreateButton("Create", onValueChangedNewObject);
            element.Add(createButton);

            return element;
        }

        private void OnGUI()
        {
        }

        void CloseIfStillOpen()
        {
            EditorApplication.delayCall -= CloseIfStillOpen;

            if (this != null)
            {
                Close();
            }
        }
    }
}

#endif
