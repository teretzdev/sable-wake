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
            public class ConditionItemSizeCarriedElement
            {
                public static VisualElement Create(ConditionItemCarrySizeCarried condition, VisualElement parent = null)
                {
                    var itemCatalog = ModuleInitializer.GetService<IItemCatalog>();
                    var settings = ModuleSettingsLoader.GetModuleSettings(ModuleIdentifier.CivilAI);
                    var itemSizeCollection = itemCatalog?.ItemSizeCollection ?? settings?.GetProperty<IStringIntCollection>("itemSizeCollection");
                    var selectedValue = condition.itemSizeKey.HasValue
                        ? itemSizeCollection?.GetById(condition.itemSizeKey.Value)
                        : null;

                    return SharedItemElements.CreateItemSizeDropdownWithNone(selectedValue,
                    () => itemSizeCollection?.GetKeys(),
                    callback =>
                    {
                        if (callback.newValue == SharedItemElements.addOption)
                        {
                            Selection.activeObject = itemSizeCollection as UnityEngine.Object;
                            EditorWindowHelper.FocusInspectorWindow();
                            return;
                        }

                        condition.itemSizeKey = new NullableValueInt(
                            callback.newValue == "None"
                                ? null
                                : itemSizeCollection?.GetId(callback.newValue)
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
