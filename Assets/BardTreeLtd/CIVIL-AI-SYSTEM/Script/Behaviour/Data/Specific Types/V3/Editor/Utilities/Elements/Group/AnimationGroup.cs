#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.Animation.Dynamic;
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public class AnimationGroup
    {
        public static VisualElement CreateAnimationGroup(
            IDynamicAnimationGroup data,
            bool collapsed = true,
            ActionNode node = null,
            UIToolkitFlowchartGraph graphView = null
        )
        {
            var element = EditorSystem.Utilities.Elements.Element.CreateFoldout("Animations", collapsed);
            element.tooltip = "These are played on getting to the location of the action. Left to right is; start, middle and end animations. Middle animation will be played repeatly based on wait time";

            var rigidSets = EditorSystem.Utilities.Elements.Element.CreateToggle(data.HasRigidSets(), "Rigid Sets", callback =>
            {
                data.SetRigidSets(callback.newValue);
            });
            rigidSets.tooltip = "Enabled: System will not mix and match sets. Disabled: Will mix and match sets";

            var selectionMode = EditorSystem.Utilities.Elements.Element.CreateDropDownField((int)data.GetClipSelectionMode(), "Selection Mode", System.Enum.GetNames(typeof(CLIP_SELECTION_MODE)), callback =>
            {
                data.SetClipSelectionMode((CLIP_SELECTION_MODE)System.Enum.Parse(typeof(CLIP_SELECTION_MODE), callback.newValue));
            });
            selectionMode.tooltip = "This is how the animations will be used, random will select a range of start, middle (can be more than one) and end. Order will select from top to bottom, the middle can change based on what will best fit into the play length but will try to go from top to bottom";

            var layer = Animation.Editor.AnimationLayerPicker.Create(data, "Layer");

            ListView widget = AnimationWidget.Create(data, node, graphView);

            element.Add(rigidSets);
            element.Add(selectionMode);
            element.Add(layer);
            element.Add(widget);

            return element;
        }
    }
}
#endif