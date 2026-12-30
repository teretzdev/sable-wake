using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public interface IMountInteractionService 
    {

        void MoveTo(Vector3 position);

        float GetRemainingDistance();

        ISeatService GetSeatService();

        Transform GetPreviousParentOfAgent();
    }
}
