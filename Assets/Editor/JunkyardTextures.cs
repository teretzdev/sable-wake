using UnityEngine;
using UnityEditor;
using System.IO;

public class JunkyardTextures
{
    [MenuItem("Junkyard/Apply Textures")]
    public static void Apply()
    {
        Directory.CreateDirectory("Assets/Textures");

        var groundTex = MakeNoise("GroundConcrete", new Color(0.17f, 0.15f, 0.13f), 0.06f, 0.15f);
        var junkTex = MakeNoise("JunkMetal", new Color(0.45f, 0.4f, 0.35f), 0.1f, 0.2f);
        var wreckTex = MakeNoise("WreckRust", new Color(0.3f, 0.22f, 0.18f), 0.08f, 0.25f);
        var truckTex = MakeNoise("TruckTeal", new Color(0.15f, 0.65f, 0.65f), 0.1f, 0.1f);

        AssetDatabase.Refresh();

        // Apply to scene objects
        var ground = GameObject.Find("Junkyard_Ground");
        if (ground != null) ground.GetComponent<Renderer>().material = new Material(Shader.Find("Standard")) { mainTexture = (Texture)AssetDatabase.LoadAssetAtPath("Assets/Textures/GroundConcrete.png", typeof(Texture)) };

        var nodeFolder = GameObject.Find("Junk_Nodes");
        if (nodeFolder != null)
        {
            foreach (Transform t in nodeFolder.transform)
            {
                var mat = new Material(Shader.Find("Standard"));
                mat.mainTexture = (Texture)AssetDatabase.LoadAssetAtPath("Assets/Textures/JunkMetal.png", typeof(Texture));
                t.GetComponent<Renderer>().material = mat;
            }
        }

        var truck = GameObject.Find("Exit_Truck");
        if (truck != null) truck.GetComponent<Renderer>().material = new Material(Shader.Find("Standard")) { mainTexture = (Texture)AssetDatabase.LoadAssetAtPath("Assets/Textures/TruckTeal.png", typeof(Texture)) };

        Debug.Log("[Junkyard] Textures applied");
    }

    static Texture2D MakeNoise(string name, Color baseCol, float varAmt, float freq)
    {
        var tex = new Texture2D(64, 64);
        for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                float n = Mathf.PerlinNoise(x * freq, y * freq);
                tex.SetPixel(x, y, new Color(baseCol.r + n * varAmt, baseCol.g + n * varAmt, baseCol.b + n * varAmt));
            }
        tex.Apply();
        File.WriteAllBytes("Assets/Textures/" + name + ".png", tex.EncodeToPNG());
        return tex;
    }
}
