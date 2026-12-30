using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Actions
{
    public interface IActionLocation 
    {
        bool IsObject();

        Item GetItem();

        Vector3 Position();
    }
}