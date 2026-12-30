#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Animation.Dynamic;
using BardTreeLtd.Shared.Utils.Editor;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Animation.Editor
{
    public static class AnimationLayerPicker
    {
        const string FirstLayerChoice = "(first layer)";

        public static DropdownField Create(IDynamicAnimationGroup animationGroup, string label = "Layer")
        {
            var choices = BuildChoices();
            var authored = animationGroup?.GetLayer();
            var current = string.IsNullOrEmpty(authored) ? FirstLayerChoice : authored;

            if (!choices.Contains(current))
                choices.Add(current);

            return DropdownElements.CreateDropdownElement(
                current,
                choices,
                changed => animationGroup?.SetLayer(changed.newValue == FirstLayerChoice ? string.Empty : changed.newValue),
                label,
                "Layer from the animation profile these clips play on. Its avatar mask decides which bones they drive.");
        }

        static List<string> BuildChoices()
        {
            var choices = new List<string> { FirstLayerChoice };
            var profile = (Module.Utils.SettingsLoader.GetModuleSettings() as CivilAIModuleSettings)?.animation?.profile;

            for (var i = 0; i < (profile?.LayerCount ?? 0); i++)
            {
                var layer = profile.GetLayer(i);

                if (layer != null && !string.IsNullOrEmpty(layer.name))
                    choices.Add(layer.name);
            }

            return choices;
        }
    }
}
#endif
