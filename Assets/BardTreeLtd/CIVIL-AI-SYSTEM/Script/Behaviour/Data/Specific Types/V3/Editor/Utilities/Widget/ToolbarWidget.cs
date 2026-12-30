#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public class ToolbarWidget
    {
        Toolbar toolbar;
        Dictionary<string, VisualElement> buttons = new Dictionary<string, VisualElement>();
        private LoadingWidget loadingWidget;
        private FlowchartWindow flowchartWindow;

        ToolbarSearchField searchField;
        Label searchCount;
        IReadOnlyList<FlowchartNodeElement> matches = System.Array.Empty<FlowchartNodeElement>();
        int matchIndex = -1;

        public void Create(FlowchartWindow flowchartWindowRef)
        {
            toolbar = new Toolbar();

            flowchartWindow = flowchartWindowRef;

            var changeMode = EditorSystem.Utilities.Elements.Element.CreateDropDownField((int)flowchartWindow.GetFlowchartMode(), "", System.Enum.GetNames(typeof(FlowchartEditorMode)), callback =>
            {
                flowchartWindow.SetFlowchartMode((FlowchartEditorMode)System.Enum.Parse(typeof(FlowchartEditorMode), callback.newValue));
            });

            buttons.Add("Change Mode", changeMode);
            buttons.Add("Save", EditorSystem.Utilities.Elements.Element.CreateButton("Save", () => Save()));
            buttons.Add("Save As", EditorSystem.Utilities.Elements.Element.CreateButton("Save As", () => SaveAs()));
            buttons.Add("Load", EditorSystem.Utilities.Elements.Element.CreateButton("Load", () => Load()));
            buttons.Add("Import", EditorSystem.Utilities.Elements.Element.CreateButton("Import", () => Import()));
            buttons.Add("Load Previous", EditorSystem.Utilities.Elements.Element.CreateButton("Load Previous", () => flowchartWindow.LoadPrevious()));
            buttons.Add("Clear", EditorSystem.Utilities.Elements.Element.CreateButton("Clear", () => flowchartWindow.Clear()));

            foreach (VisualElement button in buttons.Values)
            {
                toolbar.Add(button);
            }

            AddSearch();

            toolbar.AddStyleSheets("Flowchart/V2/DSToolbarStyles.uss");

        }

        #region Search

        void AddSearch()
        {
            searchField = new ToolbarSearchField();
            searchField.tooltip = "Find a node by name, description or id. Enter steps through the matches, shift+enter goes back.";
            searchField.style.width = 200;
            searchField.style.marginLeft = 8;
            searchField.RegisterValueChangedCallback(changed => OnQueryChanged(changed.newValue));
            searchField.RegisterCallback<KeyDownEvent>(OnSearchKeyDown);

            searchCount = new Label();
            searchCount.style.unityTextAlign = TextAnchor.MiddleLeft;
            searchCount.style.marginLeft = 4;
            searchCount.style.marginRight = 4;
            searchCount.style.minWidth = 52;

            var spacer = new VisualElement();
            spacer.style.flexGrow = 1;

            toolbar.Add(spacer);
            toolbar.Add(searchField);
            toolbar.Add(EditorSystem.Utilities.Elements.Element.CreateButton("<", () => Step(-1), "Previous match"));
            toolbar.Add(EditorSystem.Utilities.Elements.Element.CreateButton(">", () => Step(1), "Next match"));
            toolbar.Add(searchCount);

            UpdateSearchCount();
        }

        void OnQueryChanged(string query)
        {
            var graph = flowchartWindow?.GetGraphViewFlowchart() as UIToolkitFlowchartGraph;

            matches = graph == null
                ? System.Array.Empty<FlowchartNodeElement>()
                : FlowchartNodeSearch.Find(graph.Elements, query);

            // Start before the first match so the next step lands on it rather than skipping it.
            matchIndex = -1;

            UpdateSearchCount();
        }

        void OnSearchKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode == KeyCode.Escape)
            {
                searchField.value = string.Empty;
                evt.StopPropagation();
                return;
            }

            if (evt.keyCode != KeyCode.Return && evt.keyCode != KeyCode.KeypadEnter)
            {
                return;
            }

            Step(evt.shiftKey ? -1 : 1);
            evt.StopPropagation();
        }

        /// <summary>Moves to the next or previous match and brings it into view.</summary>
        /// <remarks>
        /// The matches are recomputed here rather than trusted, because nodes can be deleted or
        /// moved between typing and stepping, and a stale list would focus something that is no
        /// longer on the canvas.
        /// </remarks>
        void Step(int direction)
        {
            var graph = flowchartWindow?.GetGraphViewFlowchart() as UIToolkitFlowchartGraph;

            if (graph == null || searchField == null)
            {
                return;
            }

            matches = FlowchartNodeSearch.Find(graph.Elements, searchField.value);

            if (matches.Count == 0)
            {
                matchIndex = -1;
                UpdateSearchCount();
                return;
            }

            matchIndex = matchIndex < 0 && direction < 0
                ? matches.Count - 1
                : ((matchIndex + direction) % matches.Count + matches.Count) % matches.Count;

            // FocusOnNode selects it, centres the view, and re-runs culling on the way, so a
            // match that was scrolled off the canvas becomes visible again.
            graph.FocusOnNode(matches[matchIndex]);

            UpdateSearchCount();
        }

        void UpdateSearchCount()
        {
            if (searchCount == null)
            {
                return;
            }

            if (matches.Count == 0)
            {
                searchCount.text = string.IsNullOrWhiteSpace(searchField?.value) ? string.Empty : "none";
                return;
            }

            searchCount.text = matchIndex < 0
                ? $"{matches.Count}"
                : $"{matchIndex + 1} / {matches.Count}";
        }

        #endregion

        public void Update()
        {
            foreach (VisualElement button in buttons.Values)
            {
                // Only add a button that is not on the toolbar yet. Re-adding one that is
                // moves it to the end, which shuffled the whole row past the search box the
                // first time anything was enabled or disabled.
                if (button.parent != toolbar)
                {
                    toolbar.Add(button);
                }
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

        #region Actions
        private void SaveAs()
        {
            loadingWidget = (LoadingWidget)EditorWindow.GetWindow(typeof(LoadingWidget), false, "Save");
            loadingWidget.Setup(flowchartWindow.GetGraphViewFlowchart());
            loadingWidget.SetType("saveAs");
        }

        private void Save()
        {
            flowchartWindow.AutoSave();
            loadingWidget = (LoadingWidget)EditorWindow.GetWindow(typeof(LoadingWidget), false, "Save");
            loadingWidget.Setup(flowchartWindow.GetGraphViewFlowchart());
            loadingWidget.SetType("save");
        }

        private void Load()
        {
            flowchartWindow.AutoSave();
            flowchartWindow.Clear();
            loadingWidget = (LoadingWidget)EditorWindow.GetWindow(typeof(LoadingWidget), false, "Load");
            loadingWidget.Setup(flowchartWindow.GetGraphViewFlowchart());
            loadingWidget.SetType("load");
        }

        private void Import()
        {
            loadingWidget = (LoadingWidget)EditorWindow.GetWindow(typeof(LoadingWidget), false, "Import");
            loadingWidget.Setup(flowchartWindow.GetGraphViewFlowchart());
            loadingWidget.SetType("import");
        }

        #endregion
    }
}

#endif