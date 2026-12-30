using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Animation
{
    [Serializable]
    public sealed class AnimationLayerDefinition
    {
        [Tooltip("Name authored clip sets use to pick this layer. Renaming it orphans anything pointing at the old name.")]
        public string name = "Action";

        [Tooltip("Bones this layer drives. Empty drives the whole body; masked-out bones keep playing the locomotion blend underneath.")]
        public AvatarMask mask;

        [Tooltip("Add on top of the layers below rather than replacing them. Only for clips authored as offsets from a reference pose -- carrying and gesturing want this off.")]
        public bool additive;

        [Range(0f, 1f)]
        [Tooltip("Weight this layer reaches when something plays on it.")]
        public float weight = 1f;

        [Min(0f)]
        [Tooltip("Seconds to blend the layer in and out when a clip starts or ends.")]
        public float fadeSeconds = 0.15f;

        public AnimationLayerDefinition()
        {
        }

        public AnimationLayerDefinition(string name, AvatarMask mask = null, bool additive = false)
        {
            this.name = name;
            this.mask = mask;
            this.additive = additive;
        }
    }
}
