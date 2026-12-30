// Low-level helpers for the Ironhold ring scene builder (Assets/Scenes/IronholdRing.unity).
// Visual parts come from built-in primitives (no colliders). Solid blocks and floors come from
// WorldBuild.Box / Cyl so the mesh and collider share one call (AGENTS.md Unity rules).
// Part of Breachline.EditorTools.IronholdRingSceneBuilder.

using Breachline.World;
using UnityEditor;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static partial class IronholdRingSceneBuilder
    {
        // Primitive visual part: no collider, shared material, position and scale in the parent frame.
        static GameObject Prim(PrimitiveType type, Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, Vector3 euler, bool cast = true)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            var col = go.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(euler);
            go.transform.localScale = scale;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = cast ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = true;
            return go;
        }

        // Visual box with the bottom edge at yBottom.
        static GameObject BoxB(Transform parent, string name, Material mat, float x, float yBottom, float z, float w, float h, float d, float yaw = 0f)
        {
            return Prim(PrimitiveType.Cube, parent, name, new Vector3(x, yBottom + h * 0.5f, z), new Vector3(w, h, d), mat, new Vector3(0f, yaw, 0f));
        }

        // Visual box with its centre at pos.
        static GameObject BoxC(Transform parent, string name, Material mat, Vector3 pos, Vector3 size, float yaw = 0f)
        {
            return Prim(PrimitiveType.Cube, parent, name, pos, size, mat, new Vector3(0f, yaw, 0f));
        }

        // Visual cylinder: axis 'y' (up), 'x' or 'z'. pos is the centre; built-in cylinder is 2 high.
        static GameObject Cyl(Transform parent, string name, Material mat, Vector3 pos, float radius, float height, char axis = 'y', bool cast = true)
        {
            Vector3 euler = axis == 'x' ? new Vector3(0f, 0f, 90f) : axis == 'z' ? new Vector3(90f, 0f, 0f) : Vector3.zero;
            return Prim(PrimitiveType.Cylinder, parent, name, pos, new Vector3(radius * 2f, height * 0.5f, radius * 2f), mat, euler, cast);
        }

        static GameObject Ball(Transform parent, string name, Material mat, Vector3 pos, float radius, bool cast = true)
        {
            return Prim(PrimitiveType.Sphere, parent, name, pos, Vector3.one * (radius * 2f), mat, Vector3.zero, cast);
        }

        // Solid wall block (Wall layer, static): mesh + BoxCollider from WorldBuild.
        static GameObject Wall(Transform parent, string name, Vector3 centre, Vector3 size, Material mat, float yaw = 0f)
        {
            return WorldBuild.Box(parent, name, centre, size, yaw, mat, Layers.Wall);
        }

        // Walkable floor block (Ground layer, static).
        static GameObject Ground(Transform parent, string name, Vector3 centre, Vector3 size, Material mat)
        {
            return WorldBuild.Box(parent, name, centre, size, 0f, mat, Layers.Ground);
        }

        // Solid round block (Wall layer, static).
        static GameObject Drum(Transform parent, string name, Vector3 centre, float radius, float height, Material mat)
        {
            return WorldBuild.Cyl(parent, name, centre, radius, height, 0f, mat, Layers.Wall);
        }

        static GameObject Empty(Transform parent, string name, Vector3 localPos)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            return go;
        }

        static Color Hex(int rgb)
        {
            return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
        }

        static Font SignFont()
        {
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return font;
        }

        // World-space sign text (TextMesh). height is the cap height in metres.
        static TextMesh Text3D(Transform parent, string name, string text, Vector3 pos, float height, Color color,
            float yaw = 0f, float pitch = 0f, TextAnchor anchor = TextAnchor.MiddleCenter, bool cast = false)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
            var tm = go.AddComponent<TextMesh>();
            var font = SignFont();
            tm.font = font;
            tm.fontSize = 100;
            tm.characterSize = height * 0.1f;
            tm.anchor = anchor;
            tm.alignment = TextAlignment.Center;
            tm.color = color;
            tm.text = text;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = SignMat();
            mr.shadowCastingMode = cast ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            return tm;
        }

        static Material signMat;

        // Sign material: the built-in font atlas on the Breachline/IronholdSign shader (ZTest LEqual),
        // so walls and props hide signs that stand behind them.
        static Material SignMat()
        {
            if (signMat != null) return signMat;
            var font = SignFont();
            var sh = Shader.Find("Breachline/IronholdSign");
            if (sh == null) sh = Shader.Find("GUI/Text Shader");
            if (font == null || sh == null) return font != null ? font.material : null;
            const string path = "Assets/Materials/IronholdRingSignMat.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(sh);
                mat.name = "IronholdRingSignMat";
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shader = sh;
            mat.mainTexture = font.material.mainTexture;
            EditorUtility.SetDirty(mat);
            signMat = mat;
            return mat;
        }

        // Clear glass for the gallery display cases: Standard shader in Fade mode.
        static Material GlassMat()
        {
            const string path = "Assets/Materials/IronholdRingGlassMat.mat";
            var sh = Shader.Find("Standard");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(sh);
                mat.name = "IronholdRingGlassMat";
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shader = sh;
            mat.SetFloat("_Mode", 3f);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            mat.SetColor("_Color", new Color(0.55f, 0.78f, 0.86f, 0.16f));
            mat.SetFloat("_Metallic", 0.1f);
            mat.SetFloat("_Glossiness", 0.92f);
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
