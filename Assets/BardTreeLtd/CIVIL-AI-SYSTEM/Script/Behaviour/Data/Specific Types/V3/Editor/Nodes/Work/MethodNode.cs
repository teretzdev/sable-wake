#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes.Work
{
    public class MethodNode : Node
    {
        new TaskMethod data;

        public MethodNode(UIToolkitFlowchartGraph graphView, Vector2 position) : base(graphView, position, "Method")
        {
            data = new TaskMethod("New Method", "testing", null);
            Setup();
        }

        public MethodNode(UIToolkitFlowchartGraph graphView, Vector2 position, TaskMethod dataRef) : base(graphView, position, "Method", dataRef)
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
            return childType == "Action";
        }

        public override BaseNode GetData()
        {
            return data;
        }

        public override string GetName()
        {
            TaskMethod typedData = (TaskMethod)data;

            return typedData.name;
        }

        public override string GetSearchText()
        {
            TaskMethod typedData = (TaskMethod)data;

            return $"{typedData.name} {typedData.desc}";
        }

        public override NODE_ITERATOR GetIterator()
        {
            return data.iterator;
        }
    }
}
#endif