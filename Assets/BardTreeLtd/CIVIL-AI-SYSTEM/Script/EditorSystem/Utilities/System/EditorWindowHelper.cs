#if UNITY_EDITOR

using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor;
using UnityEditor;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities
{
    public static class EditorWindowHelper
    {
        public static void FocusInspectorWindow()
        {
            var type = typeof(EditorWindow).Assembly.GetType("UnityEditor.InspectorWindow");
            EditorWindow.GetWindow(type);
        }

        public static void FocusProjectWindow()
        {
            EditorUtility.FocusProjectWindow();
        }

        public static IFlowchartEditorGraph GetGraphViewFlowchartIfOpen()
        {
            if(!EditorWindow.HasOpenInstances<FlowchartWindow>())
                return null;

            return EditorWindow.GetWindow<FlowchartWindow>("Behaviour Tree Editor", false).GetGraphViewFlowchart();
        }

        public static IFlowchartEditorGraph GetGraphViewFlowchart()
        {
            return EditorWindow.GetWindow<FlowchartWindow>("Behaviour Tree Editor", false).GetGraphViewFlowchart();
        }

        public static IFlowchartEditorGraph GetGraphViewFlowchart(FlowchartEditorMode flowchartEditorMode)
        {
            return EditorWindow.GetWindow<FlowchartWindow>("Behaviour Tree Editor", false).GetGraphViewFlowchart(flowchartEditorMode);
        }
    }
}
#endif