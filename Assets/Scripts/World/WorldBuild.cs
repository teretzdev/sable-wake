// Collider-first scene builder helpers for Breachline in Unity (see planning/31-collider-plan.md).
// Every builder makes the mesh and its collider together, from the same data record, so no collider
// is ever placed by hand in a scene.

using UnityEngine;

namespace Breachline.World
{
    // Layer numbers from ProjectSettings/TagManager.asset. Keep both in step.
    public static class Layers
    {
        public const int Ground = 8;
        public const int Wall = 9;
        public const int Cover = 10;
        public const int Door = 11;
        public const int Character = 12;
        public const int Mech = 13;
        public const int Interact = 14;
        public const int Breach = 15;
        public const int Debris = 16;

        // What a walking body can stand on or bump into.
        public const int SolidMask = (1 << Ground) | (1 << Wall) | (1 << Cover) | (1 << Door) | (1 << Mech);
        // What a shot can hit.
        public const int ShotMask = SolidMask | (1 << Character);
        // Overlap-only volumes: loot, exits, shops, gate breaches.
        public const int TriggerMask = (1 << Interact) | (1 << Breach);
    }

    public static class WorldPhysics
    {
        static bool done;

        // Call once at scene start (or keep the same matrix in Project Settings).
        public static void Setup()
        {
            if (done) return;
            done = true;
            for (var l = 0; l < 32; l++)
            {
                Physics.IgnoreLayerCollision(Layers.Interact, l, true);
                Physics.IgnoreLayerCollision(Layers.Breach, l, true);
            }
        }
    }

    public static class WorldBuild
    {
        static Mesh cubeMesh;
        static Mesh cylMesh;

        // Unit cube, centred on the origin. Scaled by the transform for each block.
        static Mesh Cube()
        {
            if (cubeMesh != null) return cubeMesh;
            var m = new Mesh { name = "WB_Box" };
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

        // Unit cylinder: radius 0.5, height 1, centred on the origin, 16 sides.
        static Mesh Cylinder()
        {
            if (cylMesh != null) return cylMesh;
            const int sides = 16;
            var ring = sides + 1;
            var v = new Vector3[ring * 4];
            var n = new Vector3[ring * 4];
            var t = new int[sides * 12];
            var ti = 0;
            for (var i = 0; i < ring; i++)
            {
                var a = (i / (float)sides) * Mathf.PI * 2f;
                float cx = Mathf.Cos(a), cz = Mathf.Sin(a);
                float nx = cx, nz = cz;
                // side quad: bottom, top
                v[i * 2 + 0] = new Vector3(cx * 0.5f, -0.5f, cz * 0.5f);
                v[i * 2 + 1] = new Vector3(cx * 0.5f, 0.5f, cz * 0.5f);
                n[i * 2 + 0] = new Vector3(nx, 0f, nz);
                n[i * 2 + 1] = new Vector3(nx, 0f, nz);
            }
            for (var i = 0; i < sides; i++)
            {
                var b = i * 2;
                t[ti++] = b;
                t[ti++] = b + 1;
                t[ti++] = b + 2;
                t[ti++] = b + 2;
                t[ti++] = b + 1;
                t[ti++] = b + 3;
            }
            var topBase = ring * 2;
            var botBase = topBase + ring;
            v[topBase] = new Vector3(0f, 0.5f, 0f); n[topBase] = Vector3.up;
            v[botBase] = new Vector3(0f, -0.5f, 0f); n[botBase] = Vector3.down;
            for (var i = 0; i < sides; i++)
            {
                var a = (i / (float)sides) * Mathf.PI * 2f;
                var b1 = (i + 1) / (float)sides * Mathf.PI * 2f;
                v[topBase + 1 + i] = new Vector3(Mathf.Cos(a) * 0.5f, 0.5f, Mathf.Sin(a) * 0.5f); n[topBase + 1 + i] = Vector3.up;
                v[topBase + 1 + sides + i] = new Vector3(Mathf.Cos(b1) * 0.5f, 0.5f, Mathf.Sin(b1) * 0.5f); n[topBase + 1 + sides + i] = Vector3.up;
                v[botBase + 1 + i] = new Vector3(Mathf.Cos(a) * 0.5f, -0.5f, Mathf.Sin(a) * 0.5f); n[botBase + 1 + i] = Vector3.down;
                v[botBase + 1 + sides + i] = new Vector3(Mathf.Cos(b1) * 0.5f, -0.5f, Mathf.Sin(b1) * 0.5f); n[botBase + 1 + sides + i] = Vector3.down;
                t[ti++] = topBase;
                t[ti++] = topBase + 1 + i;
                t[ti++] = topBase + 1 + sides + i;
                t[ti++] = botBase;
                t[ti++] = botBase + 1 + sides + i;
                t[ti++] = botBase + 1 + i;
            }
            var m = new Mesh { name = "WB_Cyl" };
            m.vertices = v;
            m.normals = n;
            m.triangles = t;
            m.RecalculateBounds();
            cylMesh = m;
            return m;
        }

        static GameObject Make(Transform parent, string name, Vector3 pos, Quaternion rot, Mesh mesh, Material mat, int layer, bool isStatic)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = rot;
            go.layer = layer;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            if (isStatic && !Application.isPlaying) go.isStatic = true;
            return go;
        }

        static void Finish(GameObject go, bool isStatic, bool isTrigger)
        {
            if (isTrigger) return;
            if (isStatic) return;
            // Moving blocks (doors, gates, lifts, parked mechs) get a kinematic body so they can move
            // and still push bodies.
            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        // Box block: mesh and BoxCollider share size and place. `pos` is the centre of the block.
        public static GameObject Box(Transform parent, string name, Vector3 pos, Vector3 size, float yaw,
            Material mat, int layer, bool isStatic = true, bool isTrigger = false)
        {
            var go = Make(parent, name, pos, Quaternion.Euler(0f, yaw, 0f), Cube(), mat, layer, isStatic);
            go.transform.localScale = size;
            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = isTrigger;
            Finish(go, isStatic, isTrigger);
            return go;
        }

        // Animated body part (mech limb, door leaf): mesh + BoxCollider, no Rigidbody, no static flag.
        // The parent or a rig moves it. `localPos` and `size` are in the parent's frame.
        public static GameObject Part(Transform parent, string name, Vector3 localPos, Vector3 size,
            Material mat, int layer, bool isTrigger = false)
        {
            var go = Make(parent, name, localPos, Quaternion.identity, Cube(), mat, layer, false);
            go.transform.localScale = size;
            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = isTrigger;
            return go;
        }

        // Round block (tank, pipe, drum, pillar): mesh and CapsuleCollider on the same axis.
        public static GameObject Cyl(Transform parent, string name, Vector3 pos, float radius, float height, float yaw,
            Material mat, int layer, bool isStatic = true, bool isTrigger = false)
        {
            var go = Make(parent, name, pos, Quaternion.Euler(0f, yaw, 0f), Cylinder(), mat, layer, isStatic);
            go.transform.localScale = new Vector3(radius * 2f, height, radius * 2f);
            var col = go.AddComponent<CapsuleCollider>();
            col.direction = 1;
            col.radius = 0.5f;
            col.height = 1f;
            col.isTrigger = isTrigger;
            Finish(go, isStatic, isTrigger);
            return go;
        }

        // Custom mesh: MeshCollider. Static meshes stay non-convex; moving meshes become convex.
        public static GameObject Mesh(Transform parent, string name, Vector3 pos, float yaw, Mesh mesh,
            Material mat, int layer, bool isStatic = true, bool isTrigger = false)
        {
            var go = Make(parent, name, pos, Quaternion.Euler(0f, yaw, 0f), mesh, mat, layer, isStatic);
            var col = go.AddComponent<MeshCollider>();
            col.sharedMesh = mesh;
            col.convex = !isStatic;
            col.isTrigger = isTrigger;
            Finish(go, isStatic, isTrigger);
            return go;
        }
    }
}
