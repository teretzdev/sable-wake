#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Agent.Inspector
{
    public sealed class AgentAnimationInspectorSection
    {
        TextElement modeLabel;
        TextElement locomotionLabel;
        VisualElement layerList;

        public VisualElement Build()
        {
            var foldout = Element.CreateFoldout("Animation", collapsed: true);
            foldout.tooltip = "Live readout of the agent's playback graph: the core group it is using, its locomotion blend, and every layer above it.";
            foldout.AddClasses("groupBreak");

            var content = new VisualElement();
            content.AddClasses("ident01");

            modeLabel = TextElements.CreateTextElement("");
            modeLabel.AddClasses("textOutlined");
            content.Add(modeLabel);

            locomotionLabel = TextElements.CreateTextElement("");
            locomotionLabel.AddClasses("textOutlined");
            content.Add(locomotionLabel);

            layerList = new VisualElement();
            content.Add(layerList);

            foldout.Add(content);
            return foldout;
        }

        public void Update(IAgentService service)
        {
            if (modeLabel == null)
                return;

            var state = service?.GetApplicatorService()?.GetAnimationService()?.CaptureDebugState();

            if (state == null)
            {
                modeLabel.text = "No animation service";
                locomotionLabel.text = string.Empty;
                layerList.Clear();
                return;
            }

            modeLabel.text = "Core group: " + (string.IsNullOrEmpty(state.coreGroupName) ? "none" : state.coreGroupName);
            locomotionLabel.text =
                $"Locomotion: idle {state.weights.Idle:0.00}  move {state.weights.Move:0.00}  rotate {state.weights.Rotate:0.00}";

            RebuildLayers(state);
        }

        void RebuildLayers(Animation.AnimationDebugState state)
        {
            if (layerList.childCount != state.layers.Length)
            {
                layerList.Clear();

                foreach (var _ in state.layers)
                {
                    var label = TextElements.CreateTextElement("");
                    label.AddClasses("textOutlined");
                    layerList.Add(label);
                }
            }

            for (var i = 0; i < state.layers.Length; i++)
            {
                if (layerList[i] is TextElement label)
                    label.text = Describe(state.layers[i]);
            }
        }

        static string Describe(Animation.AnimationDebugState.LayerReadout layer)
        {
            if (layer == null)
                return string.Empty;

            var mask = string.IsNullOrEmpty(layer.maskName) ? "whole body" : layer.maskName;
            var mode = layer.additive ? "additive" : "override";
            var clip = string.IsNullOrEmpty(layer.clipName) ? "nothing" : layer.clipName;
            var held = layer.held ? ", held" : string.Empty;

            return $"{layer.name}: {layer.weight:0.00}  {clip} @ {layer.normalizedTime:0.00}  [{mask}, {mode}{held}]";
        }
    }
}
#endif
