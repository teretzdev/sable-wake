#if UNITY_EDITOR

using System.Collections.Generic;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public interface IFlowchartExporter
    {
        public bool Export(IFlowchartEditorGraph flowchart, string groupType, string civilGroup, bool exportLayout = true);

        public bool CreateExportFolder(string groupType, string civilGroup);

        public List<Behaviours.Data.NodeConnection> CreateNodeConnections(List<FlowchartConnection> flowchartConnections);
    }
}

#endif
