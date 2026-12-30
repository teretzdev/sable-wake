using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Ownership;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Actions
{
    public interface ILocateService 
    {
        List<Item> GetLocaLItems(Vector3 fromSection, float size, bool careReserved, ItemSearch search = null);
        List<Item> GetItems(IAgentService databoard, bool careReserved, OWNERSHIP ownership, ItemSearch search = null);
        List<Item> FindWithinDistance(Vector3 fromSection, float size);
    }
}