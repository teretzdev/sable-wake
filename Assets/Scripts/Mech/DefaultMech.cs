// The default Moveen-style mecha for Breachline (Dec 25, 2026).
// Built from box parts in code (no downloaded art), with colliders on every part on the Mech
// layer, and a MoveenLegRig that walks it on a patrol line. It is a stand-in for the Moveen
// asset: the same six leg transforms and body group can host the Moveen rig later.

using System.Collections.Generic;
using UnityEngine;
using Breachline.World;

namespace Breachline.MechRig
{
    public class DefaultMech : MonoBehaviour
    {
        [Header("Patrol")]
        public Vector3 waypointA = new Vector3(26f, 0f, -50f);
        public Vector3 waypointB = new Vector3(34f, 0f, -50f);
        public float walkSpeed = 2.4f;
        public float turnRate = 110f;
        public float arriveRadius = 1.0f;
        public float pauseAtEnd = 1.0f;

        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        static Material baseMat;

        Transform body;
        bool toB = true;
        float pause;
        bool built;

        static Material Mat(string key, Color col)
        {
            Material m;
            if (mats.TryGetValue(key, out m) && m != null) return m;
            if (baseMat == null)
            {
                baseMat = Resources.Load<Material>("GreyboxMat");
                if (baseMat == null)
                {
                    var sh = Shader.Find("Standard") ?? Shader.Find("Sprites/Default");
                    if (sh != null) baseMat = new Material(sh);
                }
            }
            m = baseMat != null ? new Material(baseMat) : new Material(Shader.Find("Hidden/Internal-Colored"));
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
            if (m.HasProperty("_Color")) m.SetColor("_Color", col);
            mats[key] = m;
            return m;
        }

        static GameObject Part(Transform parent, string name, Vector3 localPos, Vector3 size, Material mat)
        {
            return WorldBuild.Part(parent, name, localPos, size, mat, Layers.Mech);
        }

        void Awake()
        {
            Build();
        }

        void Build()
        {
            if (built) return;
            built = true;

            WorldPhysics.Setup();
            gameObject.layer = Layers.Mech;
            var rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            transform.position = waypointA;

            var steel = Mat("steel", new Color(0.72f, 0.76f, 0.80f));
            var dark = Mat("dark", new Color(0.15f, 0.17f, 0.20f));
            var frame = Mat("frame", new Color(0.30f, 0.34f, 0.38f));
            var hazard = Mat("hazard", new Color(0.85f, 0.63f, 0.16f));
            var blue = Mat("blue", new Color(0.25f, 0.44f, 0.56f));
            var screen = Mat("screen", new Color(0.16f, 0.78f, 1.0f));

            // Body group sits at the hip line and bobs with the gait.
            body = new GameObject("Body").transform;
            body.SetParent(transform, false);
            body.localPosition = new Vector3(0f, 2.55f, 0f);

            Part(body, "Hips", new Vector3(0f, 0.15f, 0f), new Vector3(1.5f, 0.55f, 1.05f), dark);
            Part(body, "Waist", new Vector3(0f, 0.55f, 0f), new Vector3(0.95f, 0.42f, 0.85f), frame);
            Part(body, "Torso", new Vector3(0f, 1.42f, 0f), new Vector3(2.2f, 1.5f, 1.5f), steel);
            Part(body, "Chest", new Vector3(0f, 1.72f, 0.77f), new Vector3(1.15f, 0.36f, 0.12f), hazard);
            Part(body, "Visor", new Vector3(0f, 2.02f, 0.78f), new Vector3(0.8f, 0.3f, 0.1f), screen);
            Part(body, "Backpack", new Vector3(0f, 1.5f, -1.05f), new Vector3(1.4f, 1.1f, 0.7f), dark);
            Part(body, "PackVent", new Vector3(0f, 1.95f, -1.42f), new Vector3(1.0f, 0.14f, 0.08f), hazard);
            for (var s = -1; s <= 1; s += 2)
            {
                Part(body, "Shoulder", new Vector3(s * 1.58f, 1.85f, 0f), new Vector3(0.9f, 0.8f, 1.0f), blue);
                Part(body, "UpperArm", new Vector3(s * 1.78f, 1.05f, 0.03f), new Vector3(0.5f, 1.1f, 0.55f), dark);
                Part(body, "Forearm", new Vector3(s * 1.78f, 0.15f, 0.14f), new Vector3(0.56f, 1.0f, 0.62f), steel);
                Part(body, "Fist", new Vector3(s * 1.78f, -0.45f, 0.16f), new Vector3(0.6f, 0.36f, 0.68f), hazard);
            }
            Part(body, "Cannon", new Vector3(1.58f, 2.5f, 0.35f), new Vector3(0.36f, 0.36f, 1.7f), dark);
            Part(body, "Antenna", new Vector3(-0.85f, 2.55f, -0.45f), new Vector3(0.08f, 0.95f, 0.08f), hazard);

            // Six leg parts: the rig moves and scales them each frame (thigh, shin, foot per side).
            var thighL = Part(transform, "ThighL", new Vector3(-0.82f, 1.8f, 0f), new Vector3(0.64f, 1f, 0.7f), steel);
            var shinL = Part(transform, "ShinL", new Vector3(-0.82f, 0.8f, 0f), new Vector3(0.54f, 1f, 0.58f), dark);
            var footL = Part(transform, "FootL", new Vector3(-0.82f, 0.14f, 0f), new Vector3(0.85f, 0.28f, 1.35f), frame);
            var thighR = Part(transform, "ThighR", new Vector3(0.82f, 1.8f, 0f), new Vector3(0.64f, 1f, 0.7f), steel);
            var shinR = Part(transform, "ShinR", new Vector3(0.82f, 0.8f, 0f), new Vector3(0.54f, 1f, 0.58f), dark);
            var footR = Part(transform, "FootR", new Vector3(0.82f, 0.14f, 0f), new Vector3(0.85f, 0.28f, 1.35f), frame);

            var rig = gameObject.AddComponent<MoveenLegRig>();
            rig.body = body;
            rig.thighL = thighL.transform;
            rig.shinL = shinL.transform;
            rig.footL = footL.transform;
            rig.thighR = thighR.transform;
            rig.shinR = shinR.transform;
            rig.footR = footR.transform;

            // Overlap zone for boarding, same size as the raid board radius. No physics push.
            var zone = new GameObject("BoardZone");
            zone.transform.SetParent(transform, false);
            zone.transform.localPosition = new Vector3(0f, 2f, 0f);
            zone.layer = Layers.Interact;
            var sc = zone.AddComponent<SphereCollider>();
            sc.radius = 4.2f;
            sc.isTrigger = true;
        }

        void Update()
        {
            if (pause > 0f)
            {
                pause -= Time.deltaTime;
                return;
            }
            var target = toB ? waypointB : waypointA;
            var to = target - transform.position;
            to.y = 0f;
            var dist = to.magnitude;
            if (dist <= arriveRadius)
            {
                toB = !toB;
                pause = pauseAtEnd;
                return;
            }
            var want = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
            var yaw = Mathf.MoveTowardsAngle(transform.eulerAngles.y, want, turnRate * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            var off = Mathf.Abs(Mathf.DeltaAngle(yaw, want));
            if (off < 50f)
            {
                var step = Mathf.Clamp01(1f - off / 50f) * walkSpeed * Time.deltaTime;
                if (step > dist) step = dist;
                transform.position += transform.forward * step;
            }
        }
    }
}
