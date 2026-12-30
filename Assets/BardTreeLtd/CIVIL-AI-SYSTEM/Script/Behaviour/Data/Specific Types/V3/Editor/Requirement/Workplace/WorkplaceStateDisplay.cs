#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using System.Collections.Generic;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public static class WorkplaceStateDisplay
    {
        public static List<string> GetShortHandOperator()
        {
            List<string> shortHandOperator = new List<string>
            {
                ">",
                "=>",
                "=",
                "<=",
                "<"
            };

            return shortHandOperator;
        }

        public static List<PossibleWorkItem> GetPossibleWork(UIToolkitFlowchartGraph flowchart, Node node)
        {
            List<FlowchartConnection> flowchartConnections = node.GetConnections();

            List<PossibleWorkItem> possibleWork = new List<PossibleWorkItem>();

            foreach (var i in flowchartConnections)
            {
                Node candidate = (Node)flowchart.FindNodebyID(i.GetEntryID());

                PossibleWorkItem possibleWorkItem = new PossibleWorkItem(candidate.GetId().ToString(), candidate.GetName());
                possibleWork.Add(possibleWorkItem);
            }

            return possibleWork;
        }
    }
}

#endif