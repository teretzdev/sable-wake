using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Animation
{
    [CreateAssetMenu(fileName = "AgentAnimationProfile", menuName = "BardTreeLtd/Civil AI/Animation/Profile", order = 1)]
    public class AgentAnimationProfile : ScriptableObject
    {
        public const string DefaultActionLayerName = "Action";
        public const string DefaultOverlayLayerName = "Upper Body";

        [SerializeField] public AnimationLayerDefinition[] layers = Array.Empty<AnimationLayerDefinition>();

        public static AgentAnimationProfile CreateDefault()
        {
            var profile = CreateInstance<AgentAnimationProfile>();
            profile.layers = new[]
            {
                new AnimationLayerDefinition(DefaultActionLayerName),
                new AnimationLayerDefinition(DefaultOverlayLayerName),
            };
            return profile;
        }

        public int LayerCount => layers?.Length ?? 0;

        public AnimationLayerDefinition GetLayer(int index)
        {
            if (layers == null || index < 0 || index >= layers.Length)
                return null;

            return layers[index];
        }

        public int IndexOf(string layerName)
        {
            if (layers == null || string.IsNullOrEmpty(layerName))
                return -1;

            for (var i = 0; i < layers.Length; i++)
            {
                if (layers[i] != null && string.Equals(layers[i].name, layerName, StringComparison.OrdinalIgnoreCase))
                    return i;
            }

            return -1;
        }
    }
}
