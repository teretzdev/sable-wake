// Player controller: a basic bot on foot, its climb into a parked mech's cockpit, piloting that
// mech and dismounting (Dec 30, 2026).
//
// On foot: WASD walks the bot (CharacterController), Space jumps, E boards the nearest parked
// mech when the bot stands at its ladder. The bot turns to face the way it walks, so it always
// faces its movement. Boarding: the bot walks to the foot of the ladder, climbs it in
// hand-over-hand steps (BasicBotIdle climb pose: arms reach up and legs step, facing the mech),
// hops into the cockpit, hides and docks (parented to the mech); the mech then stands up, closes
// the lid, retracts the ladder and is driven by the bot.
// Piloting: WASD drives the mech (its CharacterController, MechBody plays Walk / Run). The mech
// turns to face the drive direction before it rolls, so it never drives sideways or backwards.
// E parks the mech (crouch, cockpit open, ladder out); the bot steps out onto the ladder top,
// climbs down in steps and stays visible the whole way.
// Knockback: when an Emerald AI enemy melee hit lands on the player bridge (health drops), the
// bot is pushed back 2.5 m away from the enemy over 0.25 s (no input while it is pushed).
// The camera follows the bot on foot and the mech while piloting.
// Self-test and cut-scene hooks: Teleport, TryBoard, TryDismount, CanBoard, NearParkedMech,
// externalMove, inputEnabled, IsKnockedBack.

using System.Collections;
using UnityEngine;

namespace Breachline.Ai
{
    [RequireComponent(typeof(CharacterController))]
    public class PilotController : MonoBehaviour
    {
        enum Mode { OnFoot, Climbing, Piloting, ClimbingDown }

        [Header("On foot")]
        public float moveSpeed = 5f;
        public float turnSpeed = 360f;
        public float gravity = -25f;
        public float jumpSpeed = 8f;
        public float ladderRange = 3.2f;
        public float climbSpeed = 2.4f;

        [Header("Piloting")]
        public float mechSpeed = 5f;
        [System.NonSerialized] public float mechTurnSpeed = 220f;   // quick pivot to face the drive direction; not serialized so the prefab keeps no stale value

        [Header("Knockback")]
        public float knockbackDistance = 2.5f;    // metres pushed back by a melee hit
        public float knockbackDuration = 0.25f;   // seconds of the push

        [Header("Camera")]
        public Transform cameraTransform;
        public Vector3 cameraOffset = new Vector3(0f, 5.2f, -10.5f);
        public float lookAtHeight = 1.5f;
        public Vector3 mechCameraOffset = new Vector3(0f, 12f, -22f);
        public float mechLookAtHeight = 3.5f;

        [Header("Control")]
        public bool inputEnabled = true;
        public Vector3 externalMove;

        public MechPilotable Mech { get; private set; }
        public bool IsOnFoot { get { return mode == Mode.OnFoot; } }
        public bool IsPiloting { get { return mode == Mode.Piloting; } }
        public bool IsKnockedBack { get { return knockTime > 0f; } }

        Mode mode = Mode.OnFoot;
        CharacterController cc;
        MoveenUnit unit;
        BasicBotIdle botAnim;
        float vertical;
        bool busy;
        bool nearParked;
        GUIStyle promptStyle;
        float lastHealth = -1f;
        float knockTime;
        Vector3 knockDir;

        void Awake()
        {
            cc = GetComponent<CharacterController>();
            unit = GetComponent<MoveenUnit>();
            botAnim = GetComponentInChildren<BasicBotIdle>(true);
        }

        // ----- public hooks -----

        /// <summary>Move the bot on foot (self-test / cut-scenes). Ignored while docked or climbing.</summary>
        public void Teleport(Vector3 position, float yaw)
        {
            if (mode != Mode.OnFoot) return;
            var was = cc.enabled;
            cc.enabled = false;
            transform.position = position;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            cc.enabled = was;
            vertical = 0f;
            knockTime = 0f;
        }

        public bool CanBoard(MechPilotable mech)
        {
            return mech != null && mech.IsParked && mech.Pilot == null && mech.DistanceToLadder(transform.position) <= ladderRange;
        }

        public bool NearParkedMech(out MechPilotable found)
        {
            found = null;
            var best = float.MaxValue;
            foreach (var m in FindObjectsByType<MechPilotable>(FindObjectsSortMode.None))
            {
                if (!CanBoard(m)) continue;
                var d = m.DistanceToLadder(transform.position);
                if (d < best) { best = d; found = m; }
            }
            return found != null;
        }

        public bool TryBoard(MechPilotable target)
        {
            if (busy || mode != Mode.OnFoot || target == null || !target.IsParked || target.Pilot != null) return false;
            if (target.DistanceToLadder(transform.position) > ladderRange + 0.5f) return false;
            Mech = target;
            busy = true;
            StopAllCoroutines();
            StartCoroutine(BoardRoutine(target));
            return true;
        }

        public bool TryDismount()
        {
            if (busy || mode != Mode.Piloting || Mech == null) return false;
            busy = true;
            StartCoroutine(DismountRoutine(Mech));
            return true;
        }

        // ----- update -----

        Vector3 InputMove()
        {
            var m = inputEnabled
                ? new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"))
                : new Vector3(externalMove.x, 0f, externalMove.z);
            return m.sqrMagnitude > 1f ? m.normalized : m;
        }

        void Update()
        {
            if (mode == Mode.OnFoot) UpdateFoot();
            else if (mode == Mode.Piloting) UpdatePiloting();
        }

        void UpdateFoot()
        {
            // A melee hit on the Emerald AI player bridge knocks the bot back.
            if (unit != null)
            {
                var h = unit.BridgeHealth;
                if (lastHealth > 0f && h >= 0f && h < lastHealth - 0.05f && knockTime <= 0f) StartKnockback();
                lastHealth = h;
            }
            if (knockTime > 0f)
            {
                knockTime -= Time.deltaTime;
                if (cc.enabled)
                    cc.Move((knockDir * (knockbackDistance / knockbackDuration) + Vector3.down * 2f) * Time.deltaTime);
                return;
            }
            var move = InputMove();
            if (move.sqrMagnitude > 0.0001f)
            {
                // Turn to face the way the bot moves, then walk along that facing.
                Face(transform, move, turnSpeed);
                var align = Mathf.Clamp01(Vector3.Dot(transform.forward, move.normalized));
                if (cc.enabled) Step(cc, transform.forward * (move.magnitude * align), moveSpeed, inputEnabled && Input.GetKeyDown(KeyCode.Space));
            }
            else if (cc.enabled) Step(cc, Vector3.zero, moveSpeed, inputEnabled && Input.GetKeyDown(KeyCode.Space));
            MechPilotable near;
            nearParked = NearParkedMech(out near);
            if (inputEnabled && Input.GetKeyDown(KeyCode.E) && near != null) TryBoard(near);
        }

        void UpdatePiloting()
        {
            var mech = Mech;
            if (mech == null) { mode = Mode.OnFoot; return; }
            var move = InputMove();
            var mcc = mech.GetComponent<CharacterController>();
            if (mcc != null && mcc.enabled)
            {
                // Turn the mech to face the way it drives, then drive along its facing.
                Face(mech.transform, move, mechTurnSpeed);
                var align = move.sqrMagnitude > 0.0001f ? Mathf.Clamp01(Vector3.Dot(mech.transform.forward, move.normalized)) : 1f;
                Step(mcc, mech.transform.forward * (move.magnitude * align), mechSpeed, false);
            }
            if (inputEnabled && Input.GetKeyDown(KeyCode.E)) TryDismount();
        }

        // Push the bot back, away from the enemy that hit it, for knockbackDuration seconds.
        void StartKnockback()
        {
            var away = -transform.forward;
            foreach (var u in FindObjectsByType<MoveenUnit>(FindObjectsSortMode.None))
            {
                if (u.role != MoveenUnit.UnitRole.Enemy) continue;
                if (u.CombatTarget != transform) continue;
                away = transform.position - u.transform.position;
                break;
            }
            away.y = 0f;
            if (away.sqrMagnitude < 0.0001f) away = -transform.forward;
            knockDir = away.normalized;
            knockTime = knockbackDuration;
        }

        /// <summary>Move a CharacterController for one frame: horizontal speed, gravity and the
        /// shared vertical speed (a jump only starts from the ground).</summary>
        void Step(CharacterController c, Vector3 horizontal, float speed, bool jump)
        {
            if (c.isGrounded)
            {
                vertical = -2f;
                if (jump) vertical = jumpSpeed;
            }
            else vertical += gravity * Time.deltaTime;
            c.Move((horizontal * speed + Vector3.up * vertical) * Time.deltaTime);
        }

        static void Face(Transform t, Vector3 dir, float speed)
        {
            if (dir.sqrMagnitude <= 0.01f) return;
            t.rotation = Quaternion.RotateTowards(t.rotation, Quaternion.LookRotation(dir, Vector3.up), speed * Time.deltaTime);
        }

        // ----- boarding and dismounting -----

        /// <summary>Flat front of the mech and the rotation of a bot that faces it.</summary>
        static void MechFront(MechPilotable mech, out Vector3 front, out Quaternion faceMech)
        {
            front = mech.transform.forward;
            front.y = 0f;
            front.Normalize();
            faceMech = Quaternion.LookRotation(-front, Vector3.up);
        }

        /// <summary>Move the bot in a straight line to a point over a fixed time, turning to face
        /// <paramref name="face"/>. A non-zero <paramref name="arc"/> adds a hop.</summary>
        IEnumerator MoveBot(Vector3 to, float time, Quaternion face, float arc = 0f)
        {
            var from = transform.position;
            for (var t = 0f; t < time; t += Time.deltaTime)
            {
                var u = Mathf.Clamp01(t / time);
                var p = Vector3.Lerp(from, to, u);
                p.y += Mathf.Sin(u * Mathf.PI) * arc;
                transform.position = p;
                transform.rotation = Quaternion.RotateTowards(transform.rotation, face, 540f * Time.deltaTime);
                yield return null;
            }
            transform.position = to;
            transform.rotation = face;
        }

        // Climb the ladder in short rung-by-rung pulls. The bot faces the mech and BasicBotIdle
        // plays the alternating arm reach and knee lift while it moves (no smooth glide).
        IEnumerator ClimbBot(Vector3 to, Quaternion face)
        {
            var from = transform.position;
            var dist = Vector3.Distance(from, to);
            var steps = Mathf.Max(1, Mathf.CeilToInt(dist / 0.45f));
            if (botAnim != null) botAnim.SetClimbing(true);
            for (var s = 1; s <= steps; s++)
            {
                var a = Vector3.Lerp(from, to, (float)(s - 1) / steps);
                var b = Vector3.Lerp(from, to, (float)s / steps);
                var pull = Mathf.Max(0.08f, (b - a).magnitude / climbSpeed);
                for (var t = 0f; t < pull; t += Time.deltaTime)
                {
                    var u = Mathf.Clamp01(t / pull);
                    var e = u * u * (3f - 2f * u);
                    transform.position = Vector3.Lerp(a, b, e);
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, face, 540f * Time.deltaTime);
                    yield return null;
                }
                transform.position = b;
                transform.rotation = face;
                yield return null;   // a short pause: the hands move to the next rung
            }
            transform.position = to;
            transform.rotation = face;
            if (botAnim != null) botAnim.SetClimbing(false);
        }

        IEnumerator BoardRoutine(MechPilotable target)
        {
            mode = Mode.Climbing;
            cc.enabled = false;
            vertical = 0f;

            Vector3 front;
            Quaternion faceMech;
            MechFront(target, out front, out faceMech);

            // 1) Walk to the foot of the ladder, just in front of it. 2) Climb the ladder to the top
            //    in steps, hugging its outer side (the ladder leans forward). 3) Hop into the cockpit.
            var bottom = target.LadderBottom;
            yield return MoveBot(new Vector3(bottom.x, 0.15f, bottom.z) + front * 0.45f, 0.3f, faceMech);
            var ladderTop = target.LadderTop + front * 0.45f + Vector3.up * 0.2f;
            yield return ClimbBot(ladderTop, faceMech);
            var cockpit = target.CockpitPoint;
            yield return MoveBot(cockpit, 0.35f, faceMech, 0.45f);

            // 4) Dock: parent to the mech, hide the bot, hand over control.
            transform.position = cockpit;
            transform.SetParent(target.transform, true);
            transform.localRotation = Quaternion.identity;
            SetBotVisible(false);
            target.TakeControl(transform);
            mode = Mode.Piloting;
            busy = false;
        }

        IEnumerator DismountRoutine(MechPilotable mech)
        {
            mode = Mode.ClimbingDown;

            Vector3 front;
            Quaternion faceMech;
            MechFront(mech, out front, out faceMech);

            // 1) Step out onto the ladder top. The bot stays visible the whole way: the mech
            //    crouches, the lid opens and the ladder slides out under it; the bot stands on the
            //    outer side of the ladder top and rides it down with the crouch.
            const float side = 0.45f;   // the bot clings to the outer side of the ladder
            transform.SetParent(null, true);
            SetBotVisible(true);
            transform.rotation = faceMech;
            if (botAnim != null) botAnim.SetClimbing(true);
            mech.ReleasePilot();
            var guard = 0f;
            while (!mech.LadderOut && guard < 3f)
            {
                guard += Time.deltaTime;
                transform.position = mech.LadderTop + front * side + Vector3.up * 0.2f;
                yield return null;
            }

            // 2) Climb down the ladder to its foot in steps. 3) Step clear of the parked mech's box.
            var topPoint = mech.LadderTop + front * side + Vector3.up * 0.2f;
            var foot = mech.LadderBottom + front * side;
            foot.y = 0.15f;
            yield return ClimbBot(foot, faceMech);
            var clear = foot + front * 0.35f;
            clear.y = 0.15f;
            yield return MoveBot(clear, 0.15f, faceMech);
            if (botAnim != null) botAnim.SetClimbing(false);

            // 4) Back on foot. An AI mech (companion, enemy) parked while the bot climbed down;
            //    now its Emerald AI brain takes the mech back (the mech stands up and walks).
            cc.enabled = true;
            vertical = 0f;
            Mech = null;
            mode = Mode.OnFoot;
            busy = false;
            if (mech.HasAi) mech.WakeAiOwner();
        }

        void SetBotVisible(bool visible)
        {
            foreach (var r in GetComponentsInChildren<Renderer>(true)) r.enabled = visible;
        }

        // ----- camera -----

        void LateUpdate()
        {
            if (cameraTransform == null) return;
            var piloting = mode == Mode.Piloting && Mech != null;
            var target = piloting ? Mech.transform : transform;
            var offset = piloting ? mechCameraOffset : cameraOffset;
            var height = piloting ? mechLookAtHeight : lookAtHeight;
            var look = target.position + Vector3.up * height;
            cameraTransform.position = target.position + offset;
            cameraTransform.rotation = Quaternion.LookRotation(look - cameraTransform.position, Vector3.up);
        }

        // ----- prompt -----

        void OnGUI()
        {
            if (!inputEnabled) return;
            string text = "";
            if (mode == Mode.OnFoot)
            {
                if (nearParked) text = "Press E to climb into the mech (cockpit open, ladder out)";
            }
            else if (mode == Mode.Piloting) text = "WASD drive     E  dismount and park the mech";
            else if (mode == Mode.Climbing) text = "Climbing to the cockpit ...";
            else if (mode == Mode.ClimbingDown) text = "Climbing down ...";
            if (text.Length == 0) return;

            if (promptStyle == null)
            {
                promptStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 20,
                    alignment = TextAnchor.MiddleCenter,
                    fontStyle = FontStyle.Bold
                };
            }
            var r = new Rect(0f, Screen.height - 96f, Screen.width, 36f);
            GUI.color = Color.black;
            GUI.Label(new Rect(r.x + 2f, r.y + 2f, r.width, r.height), text, promptStyle);
            GUI.color = new Color(1f, 0.9f, 0.45f);
            GUI.Label(r, text, promptStyle);
            GUI.color = Color.white;
        }
    }
}
