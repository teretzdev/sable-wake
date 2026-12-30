#if UNITY_EDITOR
using System.Collections.Generic;
using BardTreeLtd.Shared.Utils.Editor.Flowchart;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public interface Controller
    {
        public const string namespaceSeection = "BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes";

        public abstract void AddManipulator(IFlowchartEditorGraph graphView);
        public abstract RequirementData GetRequirementData(string nodeType, IFlowchartEditorNode node);
        public abstract string GetPath();
        public abstract FlowchartEditorMode GetMode();

        public abstract IFlowchartExporter GetExporter();
        public abstract string GetObjectType(string type);
        public abstract void Export(IFlowchartEditorGraph flowchart, string fileAddress);
        public abstract void Import(IFlowchartEditorGraph flowchart, List<LayoutData> layoutData, string fileAddress, bool reportErrors);
    }
}
#endif
