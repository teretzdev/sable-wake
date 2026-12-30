#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.Shared.Requirements;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public static class OrderWidget
    {
        public static ListView Create(Node node, UIToolkitFlowchartGraph graphView, List<FlowchartConnection> data)
        {

            // These widths and the row direction came from DSOrderWidgetStyles.uss, which
            // selected on element name rather than class. Inline here now that the node styles
            // live in code -- without the row direction each field claims its own line and the
            // button stretches the full width of the node.
            Func<VisualElement> makeItem = () =>
            {
                var box = new VisualElement();
                box.name = "entry";
                box.style.flexDirection = FlexDirection.Row;
                box.style.alignItems = Align.Center;
                box.style.justifyContent = Justify.SpaceBetween;
                box.style.overflow = Overflow.Hidden;

                var rankLabel = new Label();
                rankLabel.name = "rankLabel";
                rankLabel.style.minWidth = 20;
                rankLabel.style.maxWidth = 20;
                rankLabel.style.flexShrink = 0;

                var idLabel = new Label();
                idLabel.name = "idLabel";
                idLabel.style.minWidth = 100;
                idLabel.style.flexGrow = 1;
                idLabel.style.overflow = Overflow.Hidden;

                var requirementButton = new Button();
                requirementButton.name = "requirementButton";
                requirementButton.style.minWidth = 100;
                requirementButton.style.flexShrink = 0;
                requirementButton.style.marginRight = 0;

                box.Add(rankLabel);
                box.Add(idLabel);
                box.Add(requirementButton);
                return box;
            };

            Action<VisualElement, int> bindItem = (e, i) =>
            {
                List<FlowchartConnection> connections = node.GetConnections();

                (e.ElementAt(0) as Label).text = i.ToString();
                (e.ElementAt(1) as Label).text = connections[i].entryId.ToString().Split("-")[0] + "...";

                var requirementSection = (e.ElementAt(2) as Button);

                requirementSection.text = connections[i].GetRequirementCollection() == null ? "No" : "Yes";

                requirementSection.clicked += () =>
                {
                    if (connections[i].GetRequirementCollection() == null)
                    {
                        connections[i].CreateRequirementCollection();
                    }

                    var result = data.Find(element => element.entryId == connections[i].GetEntryID());
                    if (result.GetRequirementCollection() == null)
                    {
                        result = new FlowchartConnection(Guid.Parse(connections[i].entryId));
                    }

                    var requirementWidget = ScriptableObject.CreateInstance<RequirementWindow>();
                    var requirementCollection = connections[i].GetRequirementCollection() ?? RequirementCollection.Create();
                    requirementWidget.InitLoad(graphView, node, result.GetEntryID(), requirementCollection, true);
                    requirementWidget.SetSize();
                    requirementWidget.titleContent = new GUIContent(
                        node.GetName() + " - " + graphView.FindNodebyID(connections[i].entryId).GetName() + " (" + connections[i].entryId + ")"
                    );
                    node.UpdateConnectionsWidget();
                    requirementWidget.ShowUtility();
                    graphView.AddRequirementWidget(requirementWidget);
                };
            };



            var table = new ListView()
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Simple,
                itemsSource = node.GetConnections(),
                selectionType = SelectionType.Single,
                makeItem = makeItem,
                bindItem = bindItem,
                fixedItemHeight = 20,
            };

            table.RegisterCallback<MouseEnterEvent>(e =>
            {
                node.SetStatic();
                graphView.RemoveDraggableSelector();
            });
            table.RegisterCallback<MouseLeaveEvent>(e =>
            {
                node.SetMovable();
                graphView.AddDraggableSelector();
            });

            return table;
        }
    }
}
#endif