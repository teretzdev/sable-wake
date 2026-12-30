using System.Collections.Generic;
using UnityEngine;


namespace BardTreeLtd.CivilAiSystem.Animation.Dynamic.Selector
{
    public interface IDynamicSelector
    {
        public List<AnimationClip> Select();
    }
}