using UnityEngine;
using BardTreeLtd.CivilAiSystem.Common.Performance;
using BardTreeLtd.CivilAiSystem.Common.ObjectRepository;
using System;
using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.Shared.Utils.Base.Unity;

namespace BardTreeLtd.CivilAiSystem.ItemSystem
{
    public class Item : DeferredObjectRepositoryRegistrationBehaviour<Item>, IItem
    {
        System.Guid id;
        public int quanity;
        [SerializeField] public bool inUse = false;
        [SerializeField] public bool reserved = false;
        [SerializeField, Obsolete] public Interactor[] interaction = null;
        [SerializeField] public Transform handlePoint = null;
        [SerializeField] public Transform storagePoint = null;

        [SerializeReference] public IPOICollectionService poiCollection = new POICollectionService();
        [SerializeReference] public IPOICollectionService poiActionCollection = new POICollectionService();
        [SerializeField] public Animator animator = null;

        /// <summary>Overrides the "Use Spot" child lookup when set.</summary>
        [SerializeField] public Transform useSpot = null;

        [SerializeField] public int nameKey = 0;
        [SerializeReference] public NullableValueInt typeKey = new NullableValueInt(null);
        [SerializeField] public int sizeKey = 0;
        [SerializeReference] public List<Interactor> interactors = null;

        RendererController rendererController;

        Transform cachedUseSpot;
        bool cachedUseSpotMissing;

        static IObjectRepositoryService<Item> objectRepositoryService;

        public static void SetObjectRepository(IObjectRepositoryService<Item> objectRepositoryService)
        {
            Item.objectRepositoryService = objectRepositoryService;
        }

        void Awake()
        {
            id = System.Guid.NewGuid();
            rendererController = new RendererController(gameObject);
        }

        public int GetNameKey()
        {
            return nameKey;
        }

        public void SetNameKey(int key)
        {
            nameKey = key;
        }

        public int? GetTypeKey()
        {
            return typeKey != null ? typeKey.NullableValue : null;
        }

        public void SetTypeKey(int? key)
        {
            typeKey = new NullableValueInt(key);
        }

        public void SetSizeKey(int key)
        {
            sizeKey = key;
        }

        public int GetSizeKey()
        {
            return sizeKey;
        }

        public bool IsInUse()
        {
            return inUse;
        }

        public void SetInUse(bool update)
        {
            if (interactors != null && interactors.Count > 0)
            {
                foreach (var item in interactors)
                {
                    item.Apply(update);
                }
            }

            if (animator != null)
            {
                animator.SetBool("inUse", update);
            }

            inUse = update;
        }

        public bool IsReserved()
        {
            return reserved;
        }

        public void SetReserved(bool update)
        {
            reserved = update;
        }

        public System.Guid GetId()
        {
            return id;
        }

        public void UpdateRenderState(bool value)
        {
            rendererController.SetRendered(value);
        }

        protected override Guid GetRegistrationId()
        {
            return id;
        }

        protected override Item GetRegistrationObject()
        {
            return this;
        }

        protected override IObjectRepositoryService<Item> GetRepository()
        {
            return objectRepositoryService;
        }

        public IPOICollectionService GetInventoryPOICollectionService()
        {
            return poiCollection;
        }

        public IPOICollectionService GetActionPOICollectionService()
        {
            return poiActionCollection;
        }

        /// <summary>
        /// The use spot to fall back on when no action names a POI: the explicit
        /// <see cref="useSpot"/> if assigned, otherwise a direct child named "Use Spot".
        /// Null when the item has neither.
        /// </summary>
        /// <remarks>
        /// Cached, because this is hit once per action tick per agent and Find walks the
        /// child list. A spot that is destroyed after being cached resolves again; an item
        /// that never had one does not pay for a second lookup.
        /// </remarks>
        public Transform GetDefaultUseSpot()
        {
            if (cachedUseSpot != null)
                return cachedUseSpot;

            if (cachedUseSpotMissing)
                return null;

            cachedUseSpot = useSpot != null ? useSpot : transform.Find(UseSpot.CHILD_NAME);
            cachedUseSpotMissing = cachedUseSpot == null;

            return cachedUseSpot;
        }

        /// <summary>Drops the cached use spot; call after reparenting or renaming one.</summary>
        public void InvalidateUseSpot()
        {
            cachedUseSpot = null;
            cachedUseSpotMissing = false;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (rendererController != null)
            {
                if (!rendererController.IsRendered())
                {
                    Gizmos.color = Color.blue;
                    Gizmos.DrawSphere(transform.position, 0.3f);
                }
            }
        }
#endif
    }
}
