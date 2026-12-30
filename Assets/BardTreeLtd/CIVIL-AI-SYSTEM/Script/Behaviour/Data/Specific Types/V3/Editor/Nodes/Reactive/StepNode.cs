#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Reactive;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes.Reactive
{
    public class StepNode : Node
    {
        public StepNode(UIToolkitFlowchartGraph graphView, Vector2 position) : base(graphView, position, "Job")
        {
            data = new Step("New Step", "", null, null);
            Setup();
        }

        public StepNode(UIToolkitFlowchartGraph graphView, Vector2 position, Step dataRef) : base(graphView, position, "Job", dataRef)
        {
            data = dataRef;
            Setup();
        }

        void Setup()
        {
            id = System.Guid.Parse(data.id);
            title = id.ToString();
            SetupLocalWeightingState();
        }

        public override void Draw()
        {
            Step typedData = (Step)data;

            base.Draw();
            HeaderSection(typedData);

            customDataContainer.AsDataContainer();

            TextField name = TextElements.CreateTextArea(typedData.name, "Name", callback =>
            {
                typedData.name = callback.newValue;
                HeaderSection(typedData);
            });
            TextField desc = TextElements.CreateTextArea("", "Desc", callback => typedData.desc = callback.newValue);

            VisualElement connections = NodeGroup.CreateUIConnections(this, graphView);

            customDataContainer.Add(name);
            customDataContainer.Add(desc);

            AddExtensionSections();

            customDataContainer.Add(weightingSlot);
            customDataContainer.Add(connections);

            WeightingSection(false);

            Connections(typedData, true, true);

            extensionContainer.Add(customDataContainer);

            RefreshExpandedState();

            data = typedData;
        }

        public static new bool CheckConnectionAllowed(string childType)
        {
            return childType == "Action";
        }

        #region UI Components

        void HeaderSection(Step casedData)
        {
            if (titleContainer.childCount > 1)
                titleContainer.RemoveAt(1);

            VisualElement headerElement = NodeGroup.CreateHeaderTitle(data.id, casedData.name.ToString());
            titleContainer.Insert(1, headerElement);
            SetupLocalWeightingState();
        }

        #endregion

        public override BaseNode GetData()
        {
            return data;
        }

        public override string GetName()
        {
            return ((Step)data).name;
        }

        public override string GetSearchText()
        {
            Step typedData = (Step)data;

            return $"{typedData.name} {typedData.desc}";
        }

        public override NODE_ITERATOR GetIterator()
        {
            return data.iterator;
        }
    }
}
#endif
