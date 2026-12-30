#if UNITY_EDITOR
using System;
using System.Globalization;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal static class ViewOptionsFoldout
    {
        const string LIGHT_KEY = "Light";
        const string FLOOR_KEY = "Floor";

        public static void ApplySaved(PosePreviewScene scene)
        {
            scene.LightIntensity = float.TryParse(HoldPointEditorSettings.GetString(LIGHT_KEY), NumberStyles.Float, CultureInfo.InvariantCulture, out var light)
                ? light
                : PreviewLighting.DefaultIntensity;
            scene.ShowFloor = HoldPointEditorSettings.GetBool(FLOOR_KEY, true);
        }

        public static Foldout Create(PosePreviewScene scene, Action repaint)
        {
            var view = new Foldout { text = "View", value = false };
            view.style.marginTop = 8;

            var lightSlider = new Slider("Light", 0f, 20f)
            {
                value = scene.LightIntensity,
                showInputField = true,
                tooltip = "Intensity of the two preview lights. Render pipelines read light units differently, so tune to taste.",
            };
            lightSlider.RegisterValueChangedCallback(evt =>
            {
                scene.LightIntensity = evt.newValue;
                HoldPointEditorSettings.SetString(LIGHT_KEY, evt.newValue.ToString(CultureInfo.InvariantCulture));
                repaint();
            });
            view.Add(lightSlider);

            var floorToggle = new Toggle("Floor")
            {
                value = scene.ShowFloor,
                tooltip = "A grid on the ground at the agent's feet, as in the animation clip preview.",
            };
            floorToggle.RegisterValueChangedCallback(evt =>
            {
                scene.ShowFloor = evt.newValue;
                HoldPointEditorSettings.SetBool(FLOOR_KEY, evt.newValue);
                repaint();
            });
            view.Add(floorToggle);

            return view;
        }
    }
}
#endif
