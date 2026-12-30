// Code-made humanoid bone rig for Breachline (Dec 25, 2026).
// Builds a simple box-art skeleton: Hips, Spine, Chest, Head, arms (Shoulder, UpperArm, Forearm, Hand)
// and legs (Thigh, Shin, Foot). No downloaded art and no avatar: the Animator animates the bone
// transforms directly with clips made in code (see Assets/Editor/GuardPrefabBuilder.cs).
// Emerald AI uses the Head bone as its eye point and the root BoxCollider as the body collider.

using UnityEngine;

namespace Breachline.Ai
{
    public class HumanoidRig : MonoBehaviour
    {
        public Transform hips, spine, chest, head;
        public Transform shoulderL, upperArmL, forearmL, handL;
        public Transform shoulderR, upperArmR, forearmR, handR;
        public Transform thighL, shinL, footL, thighR, shinR, footR;

        static Mesh cubeMesh;

        // Unit cube mesh centred on the origin (same shape as WorldBuild.Box, without a collider).
        static Mesh Cube()
        {
            if (cubeMesh != null) return cubeMesh;
            var m = new Mesh { name = "RigBox" };
            var v = new Vector3[24];
            var n = new Vector3[24];
            var t = new int[36];
            Vector3[] normals =
            {
                Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back,
            };
            for (var f = 0; f < 6; f++)
            {
                var nn = normals[f];
                var u = Mathf.Abs(nn.y) > 0.5f ? Vector3.right : Vector3.up;
                var w = Vector3.Cross(nn, u);
                if (w == Vector3.zero) w = Vector3.right;
                var c = nn * 0.5f;
                v[f * 4 + 0] = c - u * 0.5f - w * 0.5f;
                v[f * 4 + 1] = c + u * 0.5f - w * 0.5f;
                v[f * 4 + 2] = c + u * 0.5f + w * 0.5f;
                v[f * 4 + 3] = c - u * 0.5f + w * 0.5f;
                for (var k = 0; k < 4; k++) n[f * 4 + k] = nn;
                var b = f * 4;
                t[f * 6 + 0] = b;
                t[f * 6 + 1] = b + 1;
                t[f * 6 + 2] = b + 2;
                t[f * 6 + 3] = b;
                t[f * 6 + 4] = b + 2;
                t[f * 6 + 5] = b + 3;
            }
            m.vertices = v;
            m.normals = n;
            m.triangles = t;
            m.RecalculateBounds();
            cubeMesh = m;
            return m;
        }

        static Transform Bone(Transform parent, string name, Vector3 localPos, int layer)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.layer = layer;
            return go.transform;
        }

        static void Part(Transform bone, string name, Vector3 localPos, Vector3 size, Material mat, int layer)
        {
            var go = new GameObject(name);
            go.transform.SetParent(bone, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = size;
            go.layer = layer;
            go.AddComponent<MeshFilter>().sharedMesh = Cube();
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }

        /// <summary>Build the rig under `root` (inside the prefab or at runtime). Safe to call twice.</summary>
        public static HumanoidRig Build(Transform root, Material body, Material joint, int layer)
        {
            var rig = root.GetComponent<HumanoidRig>();
            if (rig == null) rig = root.gameObject.AddComponent<HumanoidRig>();
            if (rig.hips != null) return rig;

            // Pelvis and spine chain. Hips local y = 0.96 puts the feet on the ground plane.
            rig.hips = Bone(root, "Hips", new Vector3(0f, 0.96f, 0f), layer);
            Part(rig.hips, "Pelvis", Vector3.zero, new Vector3(0.34f, 0.2f, 0.24f), joint, layer);

            rig.spine = Bone(rig.hips, "Spine", new Vector3(0f, 0.16f, 0f), layer);
            Part(rig.spine, "Abdomen", new Vector3(0f, 0.1f, 0f), new Vector3(0.3f, 0.26f, 0.2f), joint, layer);

            rig.chest = Bone(rig.spine, "Chest", new Vector3(0f, 0.28f, 0f), layer);
            Part(rig.chest, "Torso", new Vector3(0f, 0.14f, 0f), new Vector3(0.44f, 0.38f, 0.26f), body, layer);
            Part(rig.chest, "Backpack", new Vector3(0f, 0.16f, -0.17f), new Vector3(0.3f, 0.28f, 0.1f), joint, layer);

            rig.head = Bone(rig.chest, "Head", new Vector3(0f, 0.36f, 0f), layer);
            Part(rig.head, "Skull", new Vector3(0f, 0.12f, 0f), new Vector3(0.24f, 0.24f, 0.24f), body, layer);
            Part(rig.head, "Visor", new Vector3(0f, 0.14f, 0.125f), new Vector3(0.2f, 0.07f, 0.02f), joint, layer);

            // Arms.
            rig.shoulderL = Bone(rig.chest, "ShoulderL", new Vector3(-0.3f, 0.28f, 0f), layer);
            Part(rig.shoulderL, "ShoulderPadL", Vector3.zero, new Vector3(0.16f, 0.14f, 0.18f), body, layer);
            rig.upperArmL = Bone(rig.shoulderL, "UpperArmL", new Vector3(-0.03f, 0f, 0f), layer);
            Part(rig.upperArmL, "UpperArmMeshL", new Vector3(0f, -0.16f, 0f), new Vector3(0.12f, 0.32f, 0.12f), joint, layer);
            rig.forearmL = Bone(rig.upperArmL, "ForearmL", new Vector3(0f, -0.32f, 0f), layer);
            Part(rig.forearmL, "ForearmMeshL", new Vector3(0f, -0.15f, 0f), new Vector3(0.11f, 0.3f, 0.11f), body, layer);
            rig.handL = Bone(rig.forearmL, "HandL", new Vector3(0f, -0.3f, 0f), layer);
            Part(rig.handL, "FistL", new Vector3(0f, -0.06f, 0f), new Vector3(0.14f, 0.14f, 0.14f), joint, layer);

            rig.shoulderR = Bone(rig.chest, "ShoulderR", new Vector3(0.3f, 0.28f, 0f), layer);
            Part(rig.shoulderR, "ShoulderPadR", Vector3.zero, new Vector3(0.16f, 0.14f, 0.18f), body, layer);
            rig.upperArmR = Bone(rig.shoulderR, "UpperArmR", new Vector3(0.03f, 0f, 0f), layer);
            Part(rig.upperArmR, "UpperArmMeshR", new Vector3(0f, -0.16f, 0f), new Vector3(0.12f, 0.32f, 0.12f), joint, layer);
            rig.forearmR = Bone(rig.upperArmR, "ForearmR", new Vector3(0f, -0.32f, 0f), layer);
            Part(rig.forearmR, "ForearmMeshR", new Vector3(0f, -0.15f, 0f), new Vector3(0.11f, 0.3f, 0.11f), body, layer);
            rig.handR = Bone(rig.forearmR, "HandR", new Vector3(0f, -0.3f, 0f), layer);
            Part(rig.handR, "FistR", new Vector3(0f, -0.06f, 0f), new Vector3(0.14f, 0.14f, 0.14f), joint, layer);

            // Legs.
            rig.thighL = Bone(rig.hips, "ThighL", new Vector3(-0.11f, -0.08f, 0f), layer);
            Part(rig.thighL, "ThighMeshL", new Vector3(0f, -0.21f, 0f), new Vector3(0.16f, 0.42f, 0.18f), joint, layer);
            rig.shinL = Bone(rig.thighL, "ShinL", new Vector3(0f, -0.42f, 0f), layer);
            Part(rig.shinL, "ShinMeshL", new Vector3(0f, -0.2f, 0f), new Vector3(0.13f, 0.4f, 0.15f), body, layer);
            rig.footL = Bone(rig.shinL, "FootL", new Vector3(0f, -0.4f, 0f), layer);
            Part(rig.footL, "FootMeshL", new Vector3(0f, -0.02f, 0.06f), new Vector3(0.16f, 0.09f, 0.28f), joint, layer);

            rig.thighR = Bone(rig.hips, "ThighR", new Vector3(0.11f, -0.08f, 0f), layer);
            Part(rig.thighR, "ThighMeshR", new Vector3(0f, -0.21f, 0f), new Vector3(0.16f, 0.42f, 0.18f), joint, layer);
            rig.shinR = Bone(rig.thighR, "ShinR", new Vector3(0f, -0.42f, 0f), layer);
            Part(rig.shinR, "ShinMeshR", new Vector3(0f, -0.2f, 0f), new Vector3(0.13f, 0.4f, 0.15f), body, layer);
            rig.footR = Bone(rig.shinR, "FootR", new Vector3(0f, -0.4f, 0f), layer);
            Part(rig.footR, "FootMeshR", new Vector3(0f, -0.02f, 0.06f), new Vector3(0.16f, 0.09f, 0.28f), joint, layer);

            return rig;
        }

        void Awake()
        {
            if (hips != null) return;
            // Runtime fallback: build with the shared greybox material when the prefab has no rig yet.
            var baseMat = Resources.Load<Material>("GreyboxMat");
            var body = baseMat != null ? new Material(baseMat) : new Material(Shader.Find("Standard"));
            var joint = new Material(body);
            if (body.HasProperty("_BaseColor")) body.SetColor("_BaseColor", new Color(0.55f, 0.58f, 0.62f));
            if (body.HasProperty("_Color")) body.SetColor("_Color", new Color(0.55f, 0.58f, 0.62f));
            if (joint.HasProperty("_BaseColor")) joint.SetColor("_BaseColor", new Color(0.2f, 0.22f, 0.25f));
            if (joint.HasProperty("_Color")) joint.SetColor("_Color", new Color(0.2f, 0.22f, 0.25f));
            Build(transform, body, joint, gameObject.layer);
        }
    }
}
