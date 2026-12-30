#if UNITY_EDITOR
        using BardTreeLtd.Shared.Agent;
        using BardTreeLtd.Shared.Module;
        using BardTreeLtd.Shared.Requirements.Conditions.Agent;
        using BardTreeLtd.Shared.Utils.Base;
        using BardTreeLtd.Shared.Utils.Base.Unity;
        using BardTreeLtd.Shared.Utils.Editor;
        using UnityEditor;
        using UnityEngine.UIElements;

        namespace BardTreeLtd.Shared.Requirements.Editor.Conditions.Agent
        {
            public class ConditionItemCarriedElement
            {
                public static VisualElement Create(ConditionItemCarried condition, VisualElement parent = null)
                {
                    var itemCatalog = ModuleInitializer.GetService<IItemCatalog>();
                    var settings = ModuleSettingsLoader.GetModuleSettings(ModuleIdentifier.CivilAI);
                    var itemNameCollection = itemCatalog?.ItemNameCollection ?? settings?.GetProperty<IStringIntCollection>("itemNameCollection");
                    var selectedValue = condition.itemNameId.HasValue
                        ? itemNameCollection?.GetById(condition.itemNameId.Value)
                        : null;

                    return SharedItemElements.CreateItemNameDropdownWithNone(selectedValue,
                    () => itemNameCollection?.GetKeys(),
                    callback =>
                    {
                        if (callback.newValue == SharedItemElements.addOption)
                        {
                            Selection.activeObject = itemNameCollection as UnityEngine.Object;
                            EditorWindowHelper.FocusInspectorWindow();
                            return;
                        }

                        condition.itemNameId = new NullableValueInt(
                            callback.newValue == "None"
                                ? null
                                : itemNameCollection?.GetId(callback.newValue)
                            );

                        ObjectManipulation.SaveScriptableObject(condition);

                        if (parent != null)
                            parent.GetFirstAncestorOfType<ListView>().Rebuild();

                    },
                        true
                    );
                }
            }
        }
#endif
