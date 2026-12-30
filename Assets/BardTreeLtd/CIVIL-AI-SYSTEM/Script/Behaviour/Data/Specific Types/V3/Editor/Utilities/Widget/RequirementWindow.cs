#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.Shared.Requirements;
using BardTreeLtd.Shared.Requirements.Editor;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using SharedFlowchart = BardTreeLtd.Shared.Utils.Editor.Flowchart;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public class RequirementWindow : EditorWindow
    {
        bool onOrderWidget;
        Vector2 size = new Vector2(450, 250);

        // Data Ref
        Node node;
        UIToolkitFlowchartGraph flowchart;
        string connectedNodeID;

        // Values
        RequirementBaseDisplay requirementDisplay;
        [SerializeField] RequirementCollection requirementCollection;


        public void InitLoad(UIToolkitFlowchartGraph graphView, Node nodeRef, string connectedNodeIDRef, RequirementCollection newRequirementData, bool onOrderWidget = false)
        {
            this.flowchart = graphView;
            node = nodeRef;
            connectedNodeID = connectedNodeIDRef;

            if (newRequirementData != null)
            {
                SelectType();
                requirementCollection = newRequirementData;
            }

            if(onOrderWidget)
            {
                graphView.CloseOnOrderWidgetRequirementInfo();
                this.onOrderWidget = true;
            }

            graphView.AddRequirementWidget(this);

            requirementCollection = newRequirementData; 

            //position = new Rect(Screen.width / 2, Screen.height / 2, 250, 150);

        }

        public void Init(UIToolkitFlowchartGraph flowchart, Node nodeRef, string connectedNodeIDRef, Vector3 locateWindow, string nodeType)
        {
            this.flowchart = flowchart;
            node = nodeRef;
            connectedNodeID = connectedNodeIDRef;


            // requirementCollection

            if (requirementDisplay == null)
            {
                SelectType();
            }

            node.UpdateConnectionsWidget();
            //position = new Rect(Screen.width / 2, Screen.height / 2, 250, 150);
        }

        public void SetSize()
        {
            minSize = size;
            maxSize = size;
        }


        /// <summary>Disposes of a window that a domain reload left with nothing to edit.</summary>
        /// <remarks>
        /// requirementCollection is serialized but node and flowchart are not, so the window comes
        /// back through a reload pointing at nothing. There is no repairing it either: the node it
        /// was opened on has been replaced by the one the window's restore imported. Closing is
        /// deferred because a window is still being brought up while OnEnable runs.
        ///
        /// OnEnable also runs on a window that has only just been created and is about to be
        /// initialised, so the callback has to test node a second time: by the time it fires,
        /// InitLoad has run on a live window and there is nothing to dispose of. Testing only in
        /// OnEnable closed every window a tick after it opened.
        /// </remarks>
        private void OnEnable()
        {
            if (node != null)
            {
                return;
            }

            EditorApplication.delayCall += () =>
            {
                if (this != null && node == null)
                {
                    Close();
                }
            };
        }

        public void OnDestroy()
        {
            if (node == null)
            {
                return;
            }

            node.UpdateConnection(connectedNodeID, requirementCollection);
            node.UpdateConnectionsWidget();
        }

        public void CreateGUI()
        {
            if (flowchart == null || node == null)
            {
                return;
            }

            VisualElement element = Draw();
            rootVisualElement.Add(element);
        }

        private void OnGUI()
        {
        }

        private void SelectType()
        {
            string type = node.GetNodeType();

            switch (type)
            {
                case "Need":
                    requirementDisplay = new RequirementNeedDisplay();
                    break;
                case "Method":
                    requirementDisplay = new RequirementActionDisplay();
                    break;
                default:
                    requirementDisplay = new RequirementGeneralDisplay();
                    break;
            }
        }

        public string GetConnectedNodeID()
        {
            if(requirementCollection == null)
            {
                return null;
            }

            return requirementDisplay.getConnectedNodeID();
        }

        public VisualElement Draw()
        {
            VisualElement element = new();
            element.Add(RequirementWidget.Create(
                requirementCollection ?? RequirementCollection.Create(),
                $"{flowchart.GetModeController().GetPath()}/{flowchart.GetGroupName()}"));
            element.Add(EditorSystem.Utilities.Elements.Element.CreateButton("Remove", () => { DeleteRequirement(); }));
            element.Add(EditorSystem.Utilities.Elements.Element.CreateButton("Close", () => { Close(); }));
            return element;
        }

        public void DeleteRequirement()
        {
            requirementCollection = null;
            Close();
        }

        public bool IsOnOrderWidget()
        {
            return onOrderWidget;
        }

        public RequirementCollection GetRequirementData()
        {
            return requirementCollection;
        }
    }
}
#endif
