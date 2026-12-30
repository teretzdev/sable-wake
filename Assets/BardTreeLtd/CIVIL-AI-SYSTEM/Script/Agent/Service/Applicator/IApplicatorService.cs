using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.Shared.Pause;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent.Applicator
{
    public interface IApplicatorService : IPauseable
    {
        ILookApplicator GetLookApplicator();

        IMoveApplicator GetMoveApplicator();

        IAnimationService GetAnimationService();
    }
}
