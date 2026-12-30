using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.ObjectRepository
{
    public abstract class DeferredObjectRepositoryRegistrationBehaviour<T> : MonoBehaviour
        where T : class
    {
        bool isRegistered;
        IObjectRepositoryService<T> registeredRepository;

        protected bool IsRegistered => isRegistered;

        protected virtual bool CanRegister()
        {
            return true;
        }

        protected abstract Guid GetRegistrationId();

        protected abstract T GetRegistrationObject();

        protected abstract IObjectRepositoryService<T> GetRepository();

        protected virtual void OnEnable()
        {
            TryRegister();
        }

        protected virtual void Start()
        {
            TryRegister();
        }

        protected virtual void Update()
        {
            if (!isRegistered && isActiveAndEnabled)
                TryRegister();
        }

        protected virtual void OnDisable()
        {
            Unregister();
        }

        protected virtual void OnDestroy()
        {
            Unregister();
        }

        protected bool TryRegister()
        {
            if (isRegistered || !CanRegister())
                return false;

            var repository = GetRepository();
            if (repository == null)
                return false;

            if (!repository.Add(GetRegistrationId(), GetRegistrationObject()))
                return false;

            registeredRepository = repository;
            isRegistered = true;
            return true;
        }

        protected void Unregister()
        {
            if (!isRegistered || registeredRepository == null)
                return;

            registeredRepository.Remove(GetRegistrationId());
            registeredRepository = null;
            isRegistered = false;
        }
    }
}
