#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes.Work
{
    public class TaskNode : Node
    {
        new DutyTask data;

        public TaskNode(UIToolkitFlowchartGraph graphView, Vector2 position) : base(graphView, position, "Task")
        {
            data = new DutyTask("New Task", "", null, null);
            Setup();
        }

        public TaskNode(UIToolkitFlowchartGraph graphView, Vector2 position, DutyTask dataRef) : base(graphView, position, "Task", dataRef)
        {
            data = dataRef;
            Setup();
        }

        void Setup()
        {
            id = System.Guid.Parse(data.id);
            SetupLocalWeightingState();
        }

        public override void Draw()
        {
            base.Draw();

            HeaderSection();

            customDataContainer.AsDataContainer();

            TextField name = EditorSystem.Utilities.Elements.TextElements.CreateTextArea(data.name, "Name", callback =>
            {
                data.name = callback.newValue;
                HeaderSection();
            });
            TextField desc = EditorSystem.Utilities.Elements.TextElements.CreateTextArea("", "Desc", callback => data.desc = callback.newValue);

            customDataContainer.Add(name);
            customDataContainer.Add(desc);

            AddExtensionSections();

            customDataContainer.Add(weightingSlot);
            customDataContainer.Add(connectionsSlot);

            WeightingSection(false);
            UpdateConnectionsWidget(true);

            Connections(data, true, true);

            extensionContainer.Add(customDataContainer);

            RefreshExpandedState();
        }

        void HeaderSection()
        {
            if (titleContainer.childCount > 1)
            {
                titleContainer.RemoveAt(1);
            }

            VisualElement headerElement = NodeGroup.CreateHeaderTitle(data.id, data.name.ToString());
            titleContainer.Insert(1, headerElement);
            SetupLocalWeightingState();
        }

        public static new bool CheckConnectionAllowed(string childType)
        {
            return childType == "Method";
        }
        public override BaseNode GetData()
        {
            return data;
        }

        public override string GetName()
        {
            DutyTask typedData = data;

            return typedData.name;
        }

        public override string GetSearchText()
        {
            DutyTask typedData = data;

            return $"{typedData.name} {typedData.desc}";
        }

        public override NODE_ITERATOR GetIterator()
        {
            return data.iterator;
        }
    }
}
#endif