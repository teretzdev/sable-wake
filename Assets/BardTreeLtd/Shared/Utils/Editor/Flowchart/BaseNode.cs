using System;

namespace BardTreeLtd.Shared.Utils.Editor.Flowchart
{
    [System.Serializable]
    public class BaseNode
    {
        public string id; // Guid - limitation with serialization in unity
        public FlowchartConnection[] connections;

        public BaseNode()
        {
            id = Guid.NewGuid().ToString();
        }
    }
}