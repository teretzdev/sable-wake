#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes.Work
{
    public class JobNode : Node
    {
        new Job data;

        public JobNode(UIToolkitFlowchartGraph graphView, Vector2 position) : base(graphView, position, "Job")
        {
            data = new Job("New Job", "", 0, 2400, null, null, true);
            Setup();
        }

        public JobNode(UIToolkitFlowchartGraph graphView, Vector2 position, Job dataRef) : base(graphView, position, "Job", dataRef)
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
            Job typedData = (Job)data;

            base.Draw();
            HeaderSection(typedData);
            
            customDataContainer.AsDataContainer();

            TextField name = TextElements.CreateTextArea(data.name, "Name", callback =>
            {
                typedData.name = callback.newValue;
                HeaderSection(typedData);
            });
            TextField desc = TextElements.CreateTextArea("", "Desc", callback => typedData.desc = callback.newValue);

            Toggle globalCharacterPool = EditorSystem.Utilities.Elements.Element.CreateToggle(typedData.useGlobals, "Global Character Pool", callback =>
            {
                typedData.useGlobals = callback.newValue;
            });

            Toggle checkin = EditorSystem.Utilities.Elements.Element.CreateToggle(data.checkIn, "Require Check In", callback =>
            {
                typedData.checkIn = callback.newValue;
            });
            
            VisualElement timeWindow = ElementGroup.CreateTwoSliderTimeGroup(typedData.startTime, typedData.endTime, "Global Work Hours",
                "Start", "End",
                callback => typedData.startTime = callback.newValue, callback => typedData.endTime = callback.newValue);

            var popupWindow = new PopupWindow() { text = "Title" };
            popupWindow.Add(new Button());

            customDataContainer.Add(name);
            customDataContainer.Add(desc);
            customDataContainer.Add(globalCharacterPool);
            customDataContainer.Add(checkin);
            customDataContainer.Add(timeWindow);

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
            return childType == "Duty";
        }

        #region UI Components
        void HeaderSection(Job casedData)
        {
            if (titleContainer.childCount > 1)
            {
                titleContainer.RemoveAt(1);
            }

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
            Job typedData = (Job)data;

            return typedData.name;
        }

        public override string GetSearchText()
        {
            Job typedData = (Job)data;

            return $"{typedData.name} {typedData.desc}";
        }

        public override NODE_ITERATOR GetIterator()
        {
            return data.iterator;
        }
    }
}
#endif
