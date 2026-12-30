using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Ownership;
using BardTreeLtd.Shared.Utils.Base.Unity;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared
{
    [Serializable]
    public class Action : BaseNode
    {
        public int ActionType; // Action type
        public GameObject itemOutput;
        public bool consumeActiveItem = false;
        public LOOKING_TYPES LookAt = LOOKING_TYPES.NONE;
        public OWNERSHIP ownershipMode = OWNERSHIP.ALL;
        public bool SetItemInUse = false;
        public bool SetItemReserved = false;
        public bool NoResetItemOnEnd = false;
        public bool UpdateEachLoop = false;
        public MOUNT_REQUIREMENT mountRequirement = MOUNT_REQUIREMENT.AUTO;
        public EndpointBehaviour endpointBehaviour = null;

        [SerializeReference] public ItemSearch itemSearch = null;
        public NullableValueInt slotTypeRequired = null;

        public Action()
        {

        }

        public Action(
            int ActionType_temp
        )
        {
            id = Guid.NewGuid().ToString();
            iterator = NODE_ITERATOR.NONE;
            ActionType = ActionType_temp;
        }

        public Action(
            int ActionType_temp,
            GameObject ItemOutput_temp,
            LOOKING_TYPES lookAt_temp,
            OWNERSHIP ownershipMode,
            bool SetItemInUseTemp,
            bool SetItemReservedTemp,
            bool NoResetItemOnEndTemp,
            EndpointBehaviour endpointBehaviour,
            ItemSearch itemSearch
        )
        {
            id = Guid.NewGuid().ToString();
            iterator = NODE_ITERATOR.NONE;
            ActionType = ActionType_temp;
            itemOutput = ItemOutput_temp;
            LookAt = lookAt_temp;
            this.ownershipMode = ownershipMode;
            SetItemInUse = SetItemInUseTemp;
            SetItemReserved = SetItemReservedTemp;
            NoResetItemOnEnd = NoResetItemOnEndTemp;
            this.endpointBehaviour = endpointBehaviour;
            this.itemSearch = itemSearch;
        }

        public Action(
            string entry_id,
            int ActionType_temp,
            OWNERSHIP ownershipMode,
            GameObject ItemOutput_temp,
            LOOKING_TYPES lookAt_temp,
            bool SetItemInUseTemp,
            bool SetItemReservedTemp,
            bool NoResetItemOnEndTemp,
            EndpointBehaviour endpointBehaviour,
            ItemSearch itemSearch
        )
        {
            id = entry_id;
            ActionType = ActionType_temp;
            itemOutput = ItemOutput_temp;
            this.ownershipMode = ownershipMode;
            LookAt = lookAt_temp;
            SetItemInUse = SetItemInUseTemp;
            SetItemReserved = SetItemReservedTemp;
            NoResetItemOnEnd = NoResetItemOnEndTemp;
            this.itemSearch = itemSearch;
        }

        public int actionType()
        {
            return ActionType;
        }

        public OWNERSHIP OwnershipMode()
        {
            return ownershipMode;
        }

        public GameObject ItemOutput()
        {
            return itemOutput;
        }

        public ItemSearch GetItemSearch()
        {
            return itemSearch;
        }

    }
}
