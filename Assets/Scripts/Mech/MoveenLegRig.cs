// Moveen-style two-leg walk rig for Unity (code only, no asset needed yet).
// Feet stay planted in the world, the hips move, and a foot swings to a new spot when the body
// gets too far ahead. Two-bone IK places thigh and shin. When the Moveen asset is in the project,
// this rig can be swapped out behind the same six leg transforms and collider groups.
// Dec 25, 2026: one foot swings at a time in turns too, planted feet keep their yaw, and the
// body bob and roll follow the step phase instead of a free-running cycle.

using UnityEngine;

namespace Breachline.MechRig
{
    public class MoveenLegRig : MonoBehaviour
    {
        [Header("Body")]
        public Transform body;
        public float hipHeight = 2.88f;
        public float halfWidth = 0.82f;
        public float thigh = 1.45f;
        public float shin = 1.45f;
        public float ankleHeight = 0.3f;
        [Header("Gait")]
        public float stepTrigger = 0.85f;
        public float swivelTrigger = 0.5f;
        public float strideAhead = 0.95f;
        public float lift = 0.5f;
        public float swingTime = 0.36f;
        public float bob = 0.07f;
        public float rollDeg = 2.2f;
        [Header("Parts")]
        public Transform thighL, shinL, footL;
        public Transform thighR, shinR, footR;

        class Leg
        {
            public Transform thigh, shin, foot;
            public int side;
            public Vector3 plant;
            public bool swinging;
            public bool settle; // small turn-in-place step: lower lift
            public float t;
            public Vector3 from, to;
            public float yaw, toYaw;
        }

        Leg[] legs;
        Vector3 bodyBase;
        Vector3 lastPos;
        float bobY, rollZ;
        bool ready;

        void Start()
        {
            if (body != null) bodyBase = body.localPosition;
            var yaw0 = transform.eulerAngles.y;
            legs = new[]
            {
                new Leg { side = -1, thigh = thighL, shin = shinL, foot = footL, yaw = yaw0, toYaw = yaw0 },
                new Leg { side = 1, thigh = thighR, shin = shinR, foot = footR, yaw = yaw0, toYaw = yaw0 },
            };
            foreach (var l in legs) l.plant = FootSpot(l.side);
            lastPos = transform.position;
            ready = true;
            Solve(0f, false);
        }

        Vector3 FootSpot(int side)
        {
            var p = transform.position + transform.right * (side * halfWidth);
            p.y = 0f;
            return p;
        }

        void LateUpdate()
        {
            if (!ready) return;
            Solve(Time.deltaTime, true);
        }

        void Solve(float dt, bool animate)
        {
            var move = transform.position - lastPos;
            move.y = 0f;
            var speed = dt > 0.0001f ? move.magnitude / dt : 0f;
            var walking = speed > 0.08f;
            var dir = move.sqrMagnitude > 1e-6f ? move.normalized : transform.forward;
            lastPos = transform.position;
            var yawNow = transform.eulerAngles.y;

            // Step choice first: one leg swings at a time, the planted leg pushes.
            for (var i = 0; i < legs.Length; i++)
            {
                var l = legs[i];
                var other = legs[1 - i];
                if (l.swinging || other.swinging) continue;
                var rest = FootSpot(l.side);
                var apart = rest - l.plant;
                apart.y = 0f;
                if (walking && apart.magnitude > stepTrigger)
                {
                    l.swinging = true;
                    l.settle = false;
                    l.t = 0f;
                    l.from = l.plant;
                    var goal = rest + dir * strideAhead;
                    goal.y = 0f;
                    l.to = goal;
                    l.toYaw = yawNow;
                }
                else if (animate && !walking && apart.magnitude > swivelTrigger)
                {
                    // Settle: pull a foot in when the body turns on the spot or stops.
                    l.swinging = true;
                    l.settle = true;
                    l.t = 0f;
                    l.from = l.plant;
                    l.to = rest;
                    l.toYaw = yawNow;
                }
            }

            for (var i = 0; i < legs.Length; i++)
            {
                var l = legs[i];
                if (!l.swinging) continue;
                l.t += dt / Mathf.Max(0.05f, l.settle ? swingTime * 0.8f : swingTime);
                if (l.t >= 1f)
                {
                    l.t = 1f;
                    l.plant = l.to;
                    l.yaw = l.toYaw;
                    l.swinging = false;
                }
            }

            // Body bob and roll follow the step: high at mid-swing, low at footfall, lean over
            // the planted leg. Eased so the body does not snap when a step starts or stops.
            if (animate && body != null)
            {
                var bobTarget = 0f;
                var rollTarget = 0f;
                for (var i = 0; i < legs.Length; i++)
                {
                    var l = legs[i];
                    if (!l.swinging) continue;
                    var s = Mathf.Sin(l.t * Mathf.PI);
                    bobTarget = -bob * (1f - s);
                    rollTarget = l.side * s * rollDeg;
                    break;
                }
                var k = 1f - Mathf.Exp(-dt * 18f);
                bobY = Mathf.Lerp(bobY, bobTarget, k);
                rollZ = Mathf.Lerp(rollZ, rollTarget, k);
                body.localPosition = bodyBase + new Vector3(0f, bobY, 0f);
                body.localRotation = Quaternion.Euler(0f, 0f, rollZ);
            }

            // Place feet, then solve each leg with two-bone IK.
            for (var i = 0; i < legs.Length; i++)
            {
                var l = legs[i];
                var pos = l.plant;
                var footPitch = 0f;
                var footLift = 0f;
                var footYaw = l.yaw;
                if (l.swinging)
                {
                    var u = l.t;
                    var e = u * u * (3f - 2f * u);
                    pos = Vector3.Lerp(l.from, l.to, e);
                    var arc = Mathf.Sin(u * Mathf.PI);
                    footLift = arc * (l.settle ? lift * 0.45f : lift);
                    footPitch = arc * (l.settle ? 6f : 20f);
                    footYaw = Mathf.LerpAngle(l.yaw, l.toYaw, e);
                }
                pos.y = 0f;
                if (l.foot != null)
                {
                    l.foot.position = pos + Vector3.up * (0.14f + footLift);
                    l.foot.rotation = Quaternion.Euler(0f, footYaw, 0f) * Quaternion.Euler(footPitch, 0f, 0f);
                }
                var hip = transform.TransformPoint(new Vector3(l.side * halfWidth, 0f, 0f)) + Vector3.up * hipHeight;
                if (body != null) hip.y += body.localPosition.y - bodyBase.y;
                var ankle = pos + Vector3.up * ankleHeight;
                Vector3 knee;
                var reached = SolveKnee(hip, ankle, out knee);
                PlaceLimb(l.thigh, hip, knee, 0.64f, 0.7f);
                PlaceLimb(l.shin, knee, reached, 0.54f, 0.58f);
            }
        }

        // Two-bone IK: hip and ankle are world points. The knee bends toward the mech's forward
        // direction. Returns the ankle point (clamped if the leg cannot reach), knee out.
        Vector3 SolveKnee(Vector3 hip, Vector3 ankle, out Vector3 knee)
        {
            var axis = ankle - hip;
            var d = axis.magnitude;
            if (d < 1e-4f)
            {
                knee = hip + Vector3.down * thigh;
                return ankle;
            }
            var dir = axis / d;
            d = Mathf.Clamp(d, Mathf.Abs(thigh - shin) + 0.02f, thigh + shin - 0.02f);
            var end = hip + dir * d;
            var along = (thigh * thigh - shin * shin + d * d) / (2f * d);
            var h = Mathf.Sqrt(Mathf.Max(0f, thigh * thigh - along * along));
            var pole = transform.forward;
            var bend = pole - dir * Vector3.Dot(pole, dir);
            if (bend.sqrMagnitude < 1e-5f) bend = Vector3.up - dir * dir.y;
            bend.Normalize();
            knee = hip + dir * along + bend * h;
            return end;
        }

        // Stretch a unit box between two world points and give it the matching rotation.
        static void PlaceLimb(Transform part, Vector3 a, Vector3 b, float width, float depth)
        {
            if (part == null) return;
            var d = b - a;
            var len = d.magnitude;
            if (len < 1e-4f) return;
            part.position = (a + b) * 0.5f;
            part.rotation = Quaternion.FromToRotation(Vector3.up, d / len);
            part.localScale = new Vector3(width, len, depth);
        }
    }
}
