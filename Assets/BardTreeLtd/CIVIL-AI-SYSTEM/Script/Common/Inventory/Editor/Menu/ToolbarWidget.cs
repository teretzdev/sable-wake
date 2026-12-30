#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory.Menu
{
    public class ToolbarWidget
    {
        ItemMenu owner;
        Toolbar toolbar;
        Dictionary<string, VisualElement> buttons = new Dictionary<string, VisualElement>();

        public ToolbarWidget(ItemMenu itemMenu)
        {
            owner = itemMenu;
            Create();
        }

        public void Create()
        {
            toolbar = new Toolbar();

            DropdownField sourceSelector = EditorSystem.Utilities.Elements.Element.CreateDropDownField(
                (int)owner.GetSource(),
                "",
                Enum.GetNames(typeof(ITEM_SOURCE)), callback =>
                {
                    owner.SetSource((ITEM_SOURCE)Enum.Parse(typeof(ITEM_SOURCE), callback.newValue));
                }
            );

            buttons.Add("Source", sourceSelector);

            buttons.Add("Refresh", EditorSystem.Utilities.Elements.Element.CreateButton("Refresh", () => {
                owner.RefreshItems();
            }));


            foreach (VisualElement button in buttons.Values)
            {
                toolbar.Add(button);
            }

            toolbar.AddStyleSheets("Flowchart/V2/DSVariables.uss");
            toolbar.AddStyleSheets("Flowchart/V2/DSToolbarStyles.uss");

        }

        public void Update()
        {
            foreach (VisualElement button in buttons.Values)
            {
                toolbar.Add(button);
            }

            toolbar.AddStyleSheets("Flowchart/V2/DSToolbarStyles.uss");
        }

        public Toolbar GetToolbar()
        {
            return toolbar;
        }


        public void ToggleButton(string buttonName, bool enable, bool update = true)
        {
            buttons[buttonName].SetEnabled(enable);
            Update();
        }
    }
}

#endif