#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Needs;
using BardTreeLtd.CivilAiSystem.Common.Weighting;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes.Needs
{
    public class NeedNode : Node
    {
        public NeedNode(UIToolkitFlowchartGraph graphView, Vector2 position) : base(graphView, position, "Job")
        {
            data = new Need("New Need", "", null, 0, 1000, null, null);
            Setup();
        }

        public NeedNode(UIToolkitFlowchartGraph graphView, Vector2 position, Need dataRef) : base(graphView, position, "Job", dataRef)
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
            Need typedData = (Need)data;

            base.Draw();
            HeaderSection(typedData);

            customDataContainer.AsDataContainer();

            TextField name = TextElements.CreateTextArea(typedData.name, "Name", callback =>
            {
                typedData.name = callback.newValue;
                HeaderSection(typedData);
            });
            TextField desc = TextElements.CreateTextArea("", "Desc", callback => typedData.desc = callback.newValue);

            var range = ElementGroup.CreateRangeGroup("Range", typedData.range[0], typedData.range[1],
                callback => typedData.range[0] = callback.newValue,
                callback => typedData.range[1] = callback.newValue
            );

            var globalWeighting = ObjectElements.CreateCurveField("Global Weighting", 
                (AnimationCurve)typedData.weighting, Color.green, new Rect(0,0,1,1),
                callback => typedData.weighting = (Curve)callback.newValue
            );


            var popupWindow = new PopupWindow() { text = "Title" };
            popupWindow.Add(new Button());

            customDataContainer.Add(name);
            customDataContainer.Add(desc);
            customDataContainer.Add(globalWeighting);
            customDataContainer.Add(range);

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
            return childType == "Method";
        }


        #region UI Components

        void HeaderSection(Need casedData)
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
            Need typedData = (Need)data;

            return typedData.name;
        }

        public override string GetSearchText()
        {
            Need typedData = (Need)data;

            return $"{typedData.name} {typedData.desc}";
        }
        public override NODE_ITERATOR GetIterator()
        {
            return data.iterator;
        }
    }
}
#endif
