using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Base.Unity
{
    public sealed class KeyedCoroutineRunner
    {
        readonly MonoBehaviour host;
        readonly Dictionary<string, Slot> slots = new Dictionary<string, Slot>();

        public KeyedCoroutineRunner(MonoBehaviour host)
        {
            this.host = host;
        }

        public void Play(string key, IEnumerator routine, Action onComplete = null)
        {
            Stop(key);

            // A coroutine cannot start on an inactive GameObject, so the routine is skipped to its end.
            if (host == null || !host.isActiveAndEnabled)
            {
                onComplete?.Invoke();
                return;
            }

            var slot = new Slot { OnComplete = onComplete };
            slots[key] = slot;
            slot.Coroutine = host.StartCoroutine(Run(key, routine, slot));
        }

        public bool IsRunning(string key)
        {
            return slots.ContainsKey(key);
        }

        public void Complete(string key)
        {
            if (!slots.TryGetValue(key, out var slot))
                return;

            Halt(slot);
            slots.Remove(key);
            slot.OnComplete?.Invoke();
        }

        public void Stop(string key)
        {
            if (!slots.TryGetValue(key, out var slot))
                return;

            Halt(slot);
            slots.Remove(key);
        }

        public void StopAll()
        {
            foreach (var slot in slots.Values)
                Halt(slot);

            slots.Clear();
        }

        public void SetCallback(string key, Action onComplete)
        {
            if (slots.TryGetValue(key, out var slot))
                slot.OnComplete = onComplete;
        }

        IEnumerator Run(string key, IEnumerator routine, Slot slot)
        {
            yield return routine;

            if (slots.TryGetValue(key, out var current) && ReferenceEquals(current, slot))
                slots.Remove(key);

            slot.OnComplete?.Invoke();
        }

        void Halt(Slot slot)
        {
            if (slot.Coroutine != null && host != null)
                host.StopCoroutine(slot.Coroutine);
        }

        sealed class Slot
        {
            public Coroutine Coroutine;
            public Action OnComplete;
        }
    }
}
