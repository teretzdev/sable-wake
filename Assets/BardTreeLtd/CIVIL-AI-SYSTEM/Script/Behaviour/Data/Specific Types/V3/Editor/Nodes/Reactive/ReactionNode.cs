#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Reactive;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.Interrupt;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes.Reactive
{
    public class ReactionNode : Node
    {
        public ReactionNode(UIToolkitFlowchartGraph graphView, Vector2 position) : base(graphView, position, "Job")
        {
            data = new Reaction("New Reaction", "", null, null, null);
            Setup();
        }

        public ReactionNode(UIToolkitFlowchartGraph graphView, Vector2 position, Reaction dataRef) : base(graphView, position, "Job", dataRef)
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
            Reaction typedData = (Reaction)data;

            base.Draw();
            HeaderSection(typedData);

            customDataContainer.AsDataContainer();

            TextField name = TextElements.CreateTextArea(typedData.name, "Name", callback =>
            {
                typedData.name = callback.newValue;
                HeaderSection(typedData);
            });
            TextField desc = TextElements.CreateTextArea("", "Desc", callback => typedData.desc = callback.newValue);

            var kind = Interrupt.Editor.InterruptKindField.Create(
                "Kind",
                "The interrupt kind this reaction handles.",
                typedData.kind,
                chosen =>
                {
                    typedData.kind = chosen;
                    HeaderSection(typedData);
                });

            customDataContainer.Add(name);
            customDataContainer.Add(desc);
            customDataContainer.Add(kind);

            AddExtensionSections();

            customDataContainer.Add(weightingSlot);
            customDataContainer.Add(connectionsSlot);

            WeightingSection(false);
            UpdateConnectionsWidget(true);

            Connections(typedData, false, true);

            extensionContainer.Add(customDataContainer);

            RefreshExpandedState();

            data = typedData;
        }

        public static new bool CheckConnectionAllowed(string childType)
        {
            return childType == "Step";
        }

        #region UI Components

        void HeaderSection(Reaction casedData)
        {
            if (titleContainer.childCount > 1)
                titleContainer.RemoveAt(1);

            string label = casedData.kind != null ? $"{casedData.name} [{casedData.kind.DisplayName}]" : casedData.name;
            VisualElement headerElement = NodeGroup.CreateHeaderTitle(data.id, label);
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
            return ((Reaction)data).name;
        }

        public override string GetSearchText()
        {
            Reaction typedData = (Reaction)data;
            string kindName = typedData.kind != null ? typedData.kind.DisplayName : string.Empty;

            return $"{typedData.name} {typedData.desc} {kindName}";
        }

        public override NODE_ITERATOR GetIterator()
        {
            return data.iterator;
        }
    }
}
#endif
