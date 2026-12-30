using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IActionService 
{
    bool? PerformAction(int id, IAgentService agent);
}
