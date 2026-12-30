using UnityEngine;

namespace BardTreeLtd.Examples.Editor
{
    public static class ExampleMaterials
    {
        public static Material Blue => ExampleSceneTooling.GetOrCreateMaterial("ExampleBlue", new Color(0.2f, 0.4f, 0.8f));
        public static Material Orange => ExampleSceneTooling.GetOrCreateMaterial("ExampleOrange", new Color(0.9f, 0.5f, 0.1f));
        public static Material White => ExampleSceneTooling.GetOrCreateMaterial("ExampleWhite", new Color(0.9f, 0.9f, 0.9f));
        public static Material Stone => ExampleSceneTooling.GetOrCreateMaterial("ExampleStone", new Color(0.5f, 0.5f, 0.52f));
    }
}
