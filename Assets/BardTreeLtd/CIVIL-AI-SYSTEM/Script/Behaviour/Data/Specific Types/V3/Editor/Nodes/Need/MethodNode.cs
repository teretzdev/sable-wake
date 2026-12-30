#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Needs;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes.Needs
{
    public class MethodNode : Node
    {

        public MethodNode(UIToolkitFlowchartGraph graphView, Vector2 position) : base(graphView, position, "Job")
        {
            data = new Method("New Method", "", 0, 1000, 0, null, null);
            Setup();
        }

        public MethodNode(UIToolkitFlowchartGraph graphView, Vector2 position, Method dataRef) : base(graphView, position, "Job", dataRef)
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
            Method typedData = (Method)data;

            base.Draw();
            HeaderSection(typedData);

            customDataContainer.AsDataContainer();

            TextField name = EditorSystem.Utilities.Elements.TextElements.CreateTextArea(typedData.name, "Name", callback =>
            {
                typedData.name = callback.newValue;
                HeaderSection(typedData);
            });
            TextField desc = EditorSystem.Utilities.Elements.TextElements.CreateTextArea("", "Desc", callback => typedData.desc = callback.newValue);

            var affect = EditorSystem.Utilities.Elements.NumberElements.CreateFloatElement(typedData.affect, "Affect", callback => typedData.affect = callback.newValue);

            var eventKind = Interrupt.Editor.InterruptKindField.Create(
                "Event Kind",
                "Optional. Makes this method an interrupt flow: never run in order, only when an interrupt of this kind arrives, with the need resuming afterwards.",
                typedData.eventKind,
                chosen =>
                {
                    typedData.eventKind = chosen;
                    HeaderSection(typedData);
                });

            VisualElement connections = NodeGroup.CreateUIConnections(this, graphView);

            var popupWindow = new PopupWindow() { text = "Title" };
            popupWindow.Add(new Button());

            customDataContainer.Add(name);
            customDataContainer.Add(desc);
            customDataContainer.Add(affect);
            customDataContainer.Add(eventKind);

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

        void HeaderSection(Method casedData)
        {
            if (titleContainer.childCount > 1)
            {
                titleContainer.RemoveAt(1);
            }

            string label = casedData.eventKind != null
                ? $"{casedData.name} [on {casedData.eventKind.DisplayName}]"
                : casedData.name.ToString();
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
            Method typedData = (Method)data;

            return typedData.name;
        }

        public override string GetSearchText()
        {
            Method typedData = (Method)data;

            return $"{typedData.name} {typedData.desc}";
        }

        public override NODE_ITERATOR GetIterator()
        {
            return data.iterator;
        }
    }
}
#endif
