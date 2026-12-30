#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal interface IPreviewMode
    {
        string Name { get; }

        Transform FocusTarget { get; }

        VisualElement CreateSidebar(HoldPointEditorContext context);

        // Anything the mode had parented under the previous agent copy was destroyed with it.
        void OnAgentChanged(HoldPointEditorContext context);

        void OnDeactivated(HoldPointEditorContext context);

        PoseTimelineSequence BuildSequence();

        // The agent root has just been put back at the origin, so a mode that moves the agent does it here.
        void OnSampled(HoldPointEditorContext context, float time);

        // Called for every GUI event, not only repaints.
        void OnSceneGUI(HoldPointEditorContext context);

        void Dispose();
    }
}
#endif
