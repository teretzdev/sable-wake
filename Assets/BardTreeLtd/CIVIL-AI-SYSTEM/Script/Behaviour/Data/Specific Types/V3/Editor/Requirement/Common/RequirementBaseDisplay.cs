#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public class RequirementBaseDisplay : VisualElement
    {
        protected Vector2 size = new Vector2(400, 240);
        [SerializeField] protected string connectedNodeID = null;


        public string getConnectedNodeID()
        {
            if (connectedNodeID == null)
            {
                return "";
            }

            return connectedNodeID;
        }

        public void setConnectedNodeID(string id)
        {
            connectedNodeID = id;
        }

        public Vector2 GetSize()
        {
            return size;
        }

        public virtual VisualElement Display(UIToolkitFlowchartGraph flowchart, Node currentNode, RequirementData data, RequirementWindow widget) { return null; }

    }
}

#endif
