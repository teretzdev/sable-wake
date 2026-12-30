using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    [Serializable]
    public sealed class InterruptSettings
    {
        [Tooltip("Master switch. Off, no agent receives an offer and nothing else here matters.")]
        public bool enabled = true;

        [Tooltip("Attach an interrupt receiver to every civil agent as it starts. Off, only agents that carry one in their prefab can be interrupted.")]
        public bool autoAttachReceivers = true;

        [Min(0), Tooltip("Agents that may be mid-interrupt at once, across the whole scene. 0 = unlimited.")]
        public int maxConcurrentInterrupts = 16;

        [Min(0), Tooltip("How many recent offers and outcomes the debug trace keeps.")]
        public int debugRingBufferSize = 64;

        [Tooltip("Log every offer and outcome to the console.")]
        public bool logInterrupts;

        [Tooltip("Draw marks and interrupt volumes in the scene view.")]
        public bool drawGizmos = true;
    }
}
