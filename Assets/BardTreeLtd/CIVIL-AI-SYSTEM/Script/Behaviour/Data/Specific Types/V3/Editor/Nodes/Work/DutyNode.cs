#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes.Work
{
    public class DutyNode : Node
    {
        public DutyNode(UIToolkitFlowchartGraph graphView, Vector2 position) : base(graphView, position, "Duty")
        {
            data = new Duty();
            Setup();
        }

        public DutyNode(UIToolkitFlowchartGraph graphView, Vector2 position, Duty dataRef) : base(graphView, position, "Duty", dataRef)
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
            Duty typedData = (Duty)data;
            base.Draw();

            HeaderSection(typedData);

            customDataContainer.AsDataContainer();

            TextField name = EditorSystem.Utilities.Elements.TextElements.CreateTextArea(typedData.name, "Name", callback =>
            {
                typedData.name = callback.newValue;
                HeaderSection(typedData);
            });
            TextField desc = EditorSystem.Utilities.Elements.TextElements.CreateTextArea("", "Desc", callback => typedData.desc = callback.newValue);

            var eventKind = Interrupt.Editor.InterruptKindField.Create(
                "Event Kind",
                "Optional. Makes this duty an interrupt flow: never run in order, only when an interrupt of this kind arrives, with the job resuming afterwards.",
                typedData.eventKind,
                chosen =>
                {
                    typedData.eventKind = chosen;
                    HeaderSection(typedData);
                });

            customDataContainer.Add(name);
            customDataContainer.Add(desc);
            customDataContainer.Add(eventKind);

            AddExtensionSections();

            customDataContainer.Add(weightingSlot);
            customDataContainer.Add(connectionsSlot);

            WeightingSection(false);
            UpdateConnectionsWidget(true);

            Connections(data, true, true);

            extensionContainer.Add(customDataContainer);

            RefreshExpandedState();

            data = typedData;
        }

        void HeaderSection(Duty typedData)
        {
            if (titleContainer.childCount > 1)
            {
                titleContainer.RemoveAt(1);
            }

            string label = typedData.eventKind != null
                ? $"{typedData.name} [on {typedData.eventKind.DisplayName}]"
                : typedData.name.ToString();
            VisualElement headerElement = NodeGroup.CreateHeaderTitle(data.id, label);
            titleContainer.Insert(1, headerElement);
            SetupLocalWeightingState();
        }

        public static new bool CheckConnectionAllowed(string childType)
        {
            return childType == "Task";
        }

        public override BaseNode GetData()
        {
            return data;
        }

        public override string GetName()
        {
            Duty typedData = (Duty)data;

            return typedData.name;
        }

        public override string GetSearchText()
        {
            Duty typedData = (Duty)data;

            return $"{typedData.name} {typedData.desc}";
        }

        public override NODE_ITERATOR GetIterator()
        {
            return data.iterator;
        }
    }
}
#endif