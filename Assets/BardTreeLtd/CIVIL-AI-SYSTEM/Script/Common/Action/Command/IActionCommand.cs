using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Actions
{
    public interface IActionCommand
    {
        public Action GetAction();

        public bool IsCustom();

        public bool UpdateEachLoop();

        public AI_STATE? GetCustomState();

        public IActionLocation? GetLocationOverride();

    }
}
