#if UNITY_EDITOR
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public interface IFlowchartNodeExtension
    {
        VisualElement CreateNodeSection(string nodeId, string nodeType);

        void OnExport(string fileAddress, IFlowchartEditorGraph flowchart);

        void OnImport(string fileAddress, IFlowchartEditorGraph flowchart);

        void OnClear();
    }
}
#endif
