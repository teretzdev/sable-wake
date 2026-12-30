#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using BardTreeLtd.Shared.Requirements.Conditions.Agent;
using BardTreeLtd.Shared.Requirements.Conditions.Blackboard;
using BardTreeLtd.Shared.Requirements.Conditions.Composite;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Requirements.Editor.Conditions
{
    public static class SharedAnimationConditionElementMapper
    {
        static readonly Dictionary<Type, Func<ConditionStrategy, VisualElement, VisualElement>> externalFactories = new();

        public static void RegisterElement(Type conditionType, Func<ConditionStrategy, VisualElement, VisualElement> factory)
        {
            externalFactories[conditionType] = factory;
        }

        public static VisualElement CreateConditionElement(ConditionStrategy condition, VisualElement parent)
        {
            if (externalFactories.TryGetValue(condition.GetType(), out var factory))
                return factory(condition, parent);

            return condition switch
            {
                ConditionItemCarried itemCarried => Agent.ConditionItemCarriedElement.Create(itemCarried, parent),
                ConditionItemTypeCarried itemTypeCarried => Agent.ConditionItemTypeCarriedElement.Create(itemTypeCarried, parent),
                ConditionItemCarrySizeCarried itemSizeCarried => Agent.ConditionItemSizeCarriedElement.Create(itemSizeCarried, parent),
                ConditionBlackboardCompare blackboardCompare => Blackboard.ConditionBlackboardCompareElement.Create(blackboardCompare, parent),
                ConditionBlackboardExists blackboardExists => Blackboard.ConditionBlackboardExistsElement.Create(blackboardExists, parent),
                ConditionBlackboardBoolEquals blackboardBoolEquals => Blackboard.ConditionBlackboardBoolEqualsElement.Create(blackboardBoolEquals, parent),
                ConditionBlackboardIntAtLeast blackboardIntAtLeast => Blackboard.ConditionBlackboardIntAtLeastElement.Create(blackboardIntAtLeast, parent),
                ConditionGroup conditionGroup => Composite.ConditionGroupElement.Create(conditionGroup, parent),
                ConditionNot conditionNot => Composite.ConditionNotElement.Create(conditionNot, parent),
                _ => new VisualElement(),
            };
        }
    }
}
#endif
