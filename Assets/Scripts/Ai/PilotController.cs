// Player controller: a basic bot on foot, its climb into a parked mech's cockpit, piloting that
// mech and dismounting (Dec 30, 2026).
//
// On foot: WASD walks the bot (CharacterController), Space jumps, E boards the nearest parked
// mech when the bot stands at its ladder. Boarding: the bot walks to the foot of the ladder,
// climbs it, hops into the cockpit, hides and docks (parented to the mech); the mech then stands
// up, closes the lid, retracts the ladder and is driven by the bot.
// Piloting: WASD walks the mech (its CharacterController, MechBody plays Walk / Run), E parks
// the mech (crouch, cockpit open, ladder out); the bot steps out onto the ladder top, climbs
// down and stays visible the whole way.
// The camera follows the bot on foot and the mech while piloting.
// Self-test and cut-scene hooks: Teleport, TryBoard, TryDismount, CanBoard, NearParkedMech,
// externalMove and inputEnabled.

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
        public float mechTurnSpeed = 80f;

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

        Mode mode = Mode.OnFoot;
        CharacterController cc;
        float vertical;
        bool busy;
        bool nearParked;
        GUIStyle promptStyle;

        void Awake()
        {
            cc = GetComponent<CharacterController>();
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
            var move = InputMove();
            if (cc.enabled) Step(cc, move, moveSpeed, inputEnabled && Input.GetKeyDown(KeyCode.Space));
            Face(transform, move, turnSpeed);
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
                Step(mcc, move, mechSpeed, false);
                Face(mech.transform, move, mechTurnSpeed);
            }
            if (inputEnabled && Input.GetKeyDown(KeyCode.E)) TryDismount();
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

        IEnumerator BoardRoutine(MechPilotable target)
        {
            mode = Mode.Climbing;
            cc.enabled = false;
            vertical = 0f;

            Vector3 front;
            Quaternion faceMech;
            MechFront(target, out front, out faceMech);

            // 1) Walk to the foot of the ladder, just in front of it. 2) Climb the ladder to the top,
            //    hugging its outer side (the ladder leans forward). 3) Hop into the cockpit.
            var bottom = target.LadderBottom;
            yield return MoveBot(new Vector3(bottom.x, 0.15f, bottom.z) + front * 0.45f, 0.3f, faceMech);
            var ladderTop = target.LadderTop + front * 0.45f + Vector3.up * 0.2f;
            yield return MoveBot(ladderTop, Mathf.Max(0.5f, Vector3.Distance(transform.position, ladderTop) / climbSpeed), faceMech);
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
            mech.ReleasePilot();
            var guard = 0f;
            while (!mech.LadderOut && guard < 3f)
            {
                guard += Time.deltaTime;
                transform.position = mech.LadderTop + front * side + Vector3.up * 0.2f;
                yield return null;
            }

            // 2) Climb down the ladder to its foot. 3) Step clear of the parked mech's box.
            var topPoint = mech.LadderTop + front * side + Vector3.up * 0.2f;
            var foot = mech.LadderBottom + front * side;
            foot.y = 0.15f;
            yield return MoveBot(foot, Mathf.Max(0.4f, Vector3.Distance(topPoint, foot) / climbSpeed), faceMech);
            var clear = foot + front * 0.35f;
            clear.y = 0.15f;
            yield return MoveBot(clear, 0.15f, faceMech);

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
