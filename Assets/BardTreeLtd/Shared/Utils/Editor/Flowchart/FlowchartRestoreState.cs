using UnityEngine;

#if UNITY_EDITOR
namespace BardTreeLtd.Shared.Utils.Editor.Flowchart
{
    /// <summary>Where a flowchart window was, so a recompile can put it back there.</summary>
    /// <remarks>
    /// The nodes are not in here. They are re-imported from the snapshot the window's AutoSave
    /// writes to System/Temp, which already round-trips connections and positions, so all this has
    /// to carry is the viewport and enough to say which graph was open.
    ///
    /// Mode is an int rather than an enum because the Civil and Dialogue editors have a
    /// FlowchartEditorMode each; the windows cast at their own boundary.
    /// </remarks>
    public struct FlowchartRestoreState
    {
        public bool ShouldRestore;
        public int Mode;
        public string GroupName;
        public Vector2 Pan;
        public float Zoom;
    }
}
#endif
