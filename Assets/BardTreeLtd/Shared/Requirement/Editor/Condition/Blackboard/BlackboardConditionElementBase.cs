#if UNITY_EDITOR
using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Requirements;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.Shared.Utils.Editor;
using System;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Requirements.Editor.Conditions.Blackboard
{
    internal static class BlackboardConditionElementBase
    {
        public static VisualElement CreateContainer(string title)
        {
            var container = new VisualElement();
            container.Add(TextElements.CreateTextElement(title));
            container.style.flexDirection = FlexDirection.Column;
            return container;
        }

        public static DropdownField CreateScopeDropdown(BlackboardScope value, Action<BlackboardScope> onChanged)
        {
            var scopes = BlackboardScopeCatalog.GetScopes();
            var scopeOptions = BlackboardScopeCatalog.GetNames(scopes);

            return Element.CreateDropDownField(BlackboardScopeCatalog.GetIndex(value, scopes), "Scope", scopeOptions, callback =>
            {
                onChanged(BlackboardScopeCatalog.Parse(callback.newValue, scopes));
            });
        }

        public static TextField CreateKeyField(string value, Action<string> onChanged)
        {
            return TextElements.CreateTextField(value, "Key", callback => onChanged(callback.newValue));
        }

        public static void SaveWithoutRebuild(ConditionStrategy condition)
        {
            ObjectManipulation.SaveScriptableObject(condition);
        }

        public static void Save(ConditionStrategy condition, VisualElement parent = null)
        {
            SaveWithoutRebuild(condition);
            parent?.GetFirstAncestorOfType<ListView>()?.Rebuild();
        }
    }
}
#endif
