#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Civil.Ownership;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.Common.POISystem.Editor;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Items;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.Shared.Module;
using SharedHelpBoxElements = BardTreeLtd.Shared.Utils.Editor.HelpBoxElements;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes
{
    public class ActionNode : Node
    {
        static string itemSectionTitle = "Item";

        new Action data;
        ActionTypeCollection actionTypeCollection;
        ItemNameCollection itemNameCollection;
        ItemTypeCollection itemTypeCollection;
        POITypeCollection poiInventoryTypeCollection;

        public ActionNode(UIToolkitFlowchartGraph graphView, Vector2 position) : base(graphView, position, "Action")
        {
            foreach (ActionNode item in graphView.FindNodesOfType("Action"))
            {
                item.UpdateItemField();
            }

            data = new Action(
                0, 
                null, 
                LOOKING_TYPES.NONE,
                OWNERSHIP.ALL,
                true, 
                false, 
                false, 
                new Common.Endpoint.EndpointBehaviour(), 
                new ItemSearch()
            );
            Setup();
        }

        public ActionNode(UIToolkitFlowchartGraph graphView, Vector2 position, Action actionRef) : base(graphView, position, "Action")
        {
            data = actionRef;
            Setup();
        }

        void Setup()
        {
            id = System.Guid.Parse(data.id);
            data.iterator = NODE_ITERATOR.NONE;
            title = id.ToString();
            SetupLocalWeightingState();
            actionTypeCollection = Resources.Load<ActionTypeCollection>(graphView.GetModuleSettings().GetActionTypeCollectionRepository());
            itemNameCollection = graphView.GetModuleSettings().GetItemNameCollection();
            itemTypeCollection = graphView.GetModuleSettings().GetItemTypeCollection();
            poiInventoryTypeCollection = graphView.GetModuleSettings().GetPOITypeGroupRepository().GetCollection("Inventory");
        }

        public override void Draw()
        {
            base.Draw();
            HeaderSection();

            DrawBody();

            AddExtensionSections();

            customDataContainer.Add(weightingSlot);

            WeightingSection(false);

            Connections(data, true, false);

            extensionContainer.Add(customDataContainer);

            RefreshExpandedState();
        }

        private void DrawBody()
        {
            customDataContainer.AsDataContainer();

            if (actionTypeCollection == null)
            {
                customDataContainer.Add(SharedHelpBoxElements.Create("Action type collection could not be loaded from module settings.", HelpBoxMessageType.Error));
                return;
            }

            var action = EditorSystem.Utilities.Elements.Element.CreateDropDownField(data.ActionType, "Action", actionTypeCollection.GetActionTypeName(), callback =>
            {
                data.ActionType = actionTypeCollection.GetActionTypeId(callback.newValue);
                HeaderSection();
            });

            customDataContainer.Add(action);

            var look = EditorSystem.Utilities.Elements.Element.CreateDropDownField((int)data.LookAt, "Look", System.Enum.GetNames(typeof(LOOKING_TYPES)), callback =>
            {
                data.LookAt = (LOOKING_TYPES)System.Enum.Parse(typeof(LOOKING_TYPES), callback.newValue);
            });

            var mount = EditorSystem.Utilities.Elements.Element.CreateDropDownField((int)data.mountRequirement, MountText.MOUNT_REQUIREMENT, System.Enum.GetNames(typeof(MOUNT_REQUIREMENT)), callback =>
            {
                data.mountRequirement = (MOUNT_REQUIREMENT)System.Enum.Parse(typeof(MOUNT_REQUIREMENT), callback.newValue);
            }, MountText.MOUNT_REQUIREMENT_TOOLTIP);

            var updateEachLoop = EditorSystem.Utilities.Elements.Element.CreateToggle(data.UpdateEachLoop, "Update Each Loop", callback =>
            {
                data.UpdateEachLoop = callback.newValue;
            });

            var CreateItemField = CreateItemNeededSection();

            var endpointBehaviour = EndpointBehaviourGroup.CreateEndpointBehaviour(this, graphView, data.endpointBehaviour, true);

            var OutputField = ItemGroupElements.CreateOutputField("Output", data.itemOutput, callback =>
            {
                Item result = callback.newValue as Item;
                data.itemOutput = result == null ? null : result.gameObject;
            },
                data.consumeActiveItem,
                callback => { data.consumeActiveItem = callback.newValue; }
            );

            customDataContainer.Add(look);
            customDataContainer.Add(mount);
            customDataContainer.Add(updateEachLoop);
            customDataContainer.Add(CreateItemField);
            customDataContainer.Add(endpointBehaviour);
            customDataContainer.Add(OutputField);
        }

        VisualElement CreateItemNeededSection()
        {
            return ItemGroupElements.CreateItemField(ActionNode.itemSectionTitle,
                data.itemSearch.NameKey.HasValue ? data.itemSearch.NameKey.Value + 1 : 0, // +1 for Allowing none
                data.itemSearch.TypeKey.HasValue ? data.itemSearch.TypeKey.Value + 1 : 0, // +1 for Allowing none
                (int)data.ownershipMode,
                data.SetItemInUse,
                data.SetItemReserved,
                data.NoResetItemOnEnd,
                data.slotTypeRequired?.NullableValue,
                callback => {
                    if (callback.newValue == ItemElements.addOption)
                    {
                        Selection.activeObject = graphView.GetModuleSettings().GetItemNameCollection();
                        EditorWindowHelper.FocusInspectorWindow();
                        return;
                    }

                     data.itemSearch = new ItemSearch(
                         callback.newValue == "None" ? null : itemNameCollection.GetId(callback.newValue),
                         data.itemSearch.TypeKey.NullableValue,
                         data.itemSearch.SizeKey.NullableValue,
                         data.itemSearch.InUse.NullableValue,
                         data.itemSearch.Reserved.NullableValue
                     );
                 },
                callback => {
                    if (callback.newValue == ItemElements.addOption)
                    {
                        Selection.activeObject = graphView.GetModuleSettings().GetItemTypeCollection();
                        EditorWindowHelper.FocusInspectorWindow();
                        return;
                    }

                     data.itemSearch = new ItemSearch(
                         data.itemSearch.NameKey.NullableValue,
                         callback.newValue == "None" ? null : itemTypeCollection.GetId(callback.newValue),
                         data.itemSearch.SizeKey.NullableValue,
                         data.itemSearch.InUse.NullableValue,
                         data.itemSearch.Reserved.NullableValue
                     );
                 },
                callback => {
                    data.ownershipMode = (OWNERSHIP)System.Enum.Parse(typeof(OWNERSHIP), callback.newValue);
                },
                callback => {
                    data.SetItemReserved = callback.newValue;
                },
                callback => {
                    data.SetItemInUse = callback.newValue;
                },
                callback => {
                    data.NoResetItemOnEnd = callback.newValue;
                },
                callback =>
                {
                    if (callback.newValue == POIElements.addOption)
                    {
                        Selection.activeObject = poiInventoryTypeCollection;
                        EditorWindowHelper.FocusInspectorWindow();
                        return;
                    }

                    data.slotTypeRequired = new BardTreeLtd.Shared.Utils.Base.Unity.NullableValueInt(poiInventoryTypeCollection.GetId(callback.newValue));
                },
                graphView.GetModuleSettings()
            );
        }

        public void UpdateItemField()
        {
            var element = customDataContainer.Q(ActionNode.itemSectionTitle);

            if (element == null || element.parent == null)
                return;

            customDataContainer.Insert(element.parent.IndexOf(element), CreateItemNeededSection());
            customDataContainer.Remove(element);
        }

        public override void WeightingSection(bool localWeightingShown = true)
        {
            weightingSlot.Clear();
            weightingSlot.Add(NodeGroup.CreateWeightingElement(localWeightingShown, data.GetGlobalWeighting(), data.GetLocalWeighting(),
                callback => { GlobalWeightingChange(callback.newValue); },
                callback => { LocalWeightingChange(callback.newValue); }));
        }

        void HeaderSection()
        {
            if (titleContainer.childCount > 1)
            {
                titleContainer.RemoveAt(1);
            }

            VisualElement headerElement = NodeGroup.CreateHeaderTitle(data.id, data.ActionType.ToString());
            titleContainer.Insert(1, headerElement);
            SetupLocalWeightingState();
        }

        public override BaseNode GetData()
        {
            return data;
        }

        public override string GetName()
        {
            return data.id;
        }

        /// <summary>
        /// The action's type label, which is the only human-readable thing an Action carries.
        /// </summary>
        /// <remarks>
        /// Actions have neither a name nor a description, so GetName returns the raw id. The
        /// label comes from the module settings collection, which is not loaded until the node
        /// draws and may be missing entirely -- both cases return null and simply do not match.
        /// </remarks>
        public override string GetSearchText()
        {
            string[] names = actionTypeCollection?.GetActionTypeName();

            if (names == null || data.ActionType < 0 || data.ActionType >= names.Length)
            {
                return null;
            }

            return names[data.ActionType];
        }

        public override NODE_ITERATOR GetIterator()
        {
            return data.iterator;
        }
    }
}
#endif
