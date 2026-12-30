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
            public class ConditionItemTypeCarriedElement
            {
                public static VisualElement Create(ConditionItemTypeCarried condition, VisualElement parent = null)
                {
                    var itemCatalog = ModuleInitializer.GetService<IItemCatalog>();
                    var settings = ModuleSettingsLoader.GetModuleSettings(ModuleIdentifier.CivilAI);
                    var itemTypeCollection = itemCatalog?.ItemTypeCollection ?? settings?.GetProperty<IStringIntCollection>("itemTypeCollection");
                    var selectedValue = condition.itemTypeKey.HasValue
                        ? itemTypeCollection?.GetById(condition.itemTypeKey.Value)
                        : null;

                    return SharedItemElements.CreateItemTypeDropdownWithNone(selectedValue,
                    () => itemTypeCollection?.GetKeys(),
                    callback =>
                    {
                        if (callback.newValue == SharedItemElements.addOption)
                        {
                            Selection.activeObject = itemTypeCollection as UnityEngine.Object;
                            EditorWindowHelper.FocusInspectorWindow();
                            return;
                        }

                        condition.itemTypeKey = new NullableValueInt(
                            callback.newValue == "None"
                                ? null
                                : itemTypeCollection?.GetId(callback.newValue)
                            );

                        if (parent != null)
                            parent.GetFirstAncestorOfType<ListView>().Rebuild();

                    },
                        true
                    );
                }
            }
        }
#endif
