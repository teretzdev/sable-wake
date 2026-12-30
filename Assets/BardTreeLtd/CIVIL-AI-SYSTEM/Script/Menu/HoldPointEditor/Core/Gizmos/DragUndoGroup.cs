#if UNITY_EDITOR
using UnityEditor;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    // A whole drag is one undo step, however many mouse events it took.
    internal sealed class DragUndoGroup
    {
        int group = -1;

        public void Track(bool wasDragging, bool isDragging, string undoName)
        {
            if (!wasDragging && isDragging)
            {
                Undo.IncrementCurrentGroup();
                group = Undo.GetCurrentGroup();
            }
            else if (wasDragging && !isDragging && group >= 0)
            {
                Undo.SetCurrentGroupName(undoName);
                Undo.CollapseUndoOperations(group);
                group = -1;
            }
        }
    }
}
#endif
