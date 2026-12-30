// Parked / piloted state for a parkable Mech Constructor mech (Dec 30, 2026).
// Parked: the mech crouches (MechPose), the cockpit lid opens (Cockpit animator "Open"), the
// boarding ladder (MechLadder) slides out and the BoxCollider is on. The MechBody animator driver
// is off and the CharacterController is off.
// Piloted: the mech stands, the lid closes, the ladder retracts, the BoxCollider is off, the
// CharacterController is on for PilotController and MechBody drives Walk / Run.
// AI mechs (companion, enemy) carry a MoveenUnit with Emerald AI. While the mech is parked or
// piloted its Emerald AI is suspended (MoveenUnit.SuspendAi). When the pilot is off, the mech
// parks again while the bot climbs down, then WakeAiOwner stands it up and gives it back to the
// AI (state Active: the AI drives it, the BoxCollider is on).
// Mechs in the scene start as Parked (crouched, lid open, ladder out, AI off).

using System.Collections;
using UnityEngine;

namespace Breachline.Ai
{
    public class MechPilotable : MonoBehaviour
    {
        public enum State { Parked, Piloted, Active }

        public State state = State.Parked;

        public bool IsParked { get { return state == State.Parked; } }
        public bool IsPiloted { get { return state == State.Piloted; } }
        /// <summary>True when this mech belongs to an AI unit (companion, enemy).</summary>
        public bool HasAi { get { return unit != null; } }
        /// <summary>The pilot's transform while it is docked (child of this mech), else null.</summary>
        public Transform Pilot { get; private set; }
        public bool PilotDocked { get { return Pilot != null && Pilot.IsChildOf(transform); } }
        public bool CockpitOpen { get; private set; }
        public bool LadderOut { get { return ladder.IsOut; } }
        public float CrouchAmount { get { return pose != null ? pose.CrouchAmount : 0f; } }
        public MechBody Body { get { return body; } }

        /// <summary>Foot of the ladder (stand here to board; the climb starts here).</summary>
        public Vector3 LadderBottom { get { return ladder.BottomPoint; } }
        /// <summary>Top of the ladder, next to the cockpit.</summary>
        public Vector3 LadderTop { get { return ladder.TopPoint; } }
        /// <summary>Where the pilot sits inside the cockpit.</summary>
        public Vector3 CockpitPoint { get { return cockpit.position + Vector3.up * 0.35f; } }
        public string CockpitName { get { return cockpit.name; } }

        MechPose pose;
        MechBody body;
        MechLadder ladder;
        Transform cockpit;
        Animator cockpitAnimator;
        CharacterController cc;
        BoxCollider box;
        MoveenUnit unit;

        void Awake()
        {
            pose = GetComponentInChildren<MechPose>(true);
            body = GetComponentInChildren<MechBody>(true);
            cc = GetComponent<CharacterController>();
            box = GetComponent<BoxCollider>();
            ladder = GetComponentInChildren<MechLadder>(true);
            if (ladder == null) ladder = gameObject.AddComponent<MechLadder>();
            // The AI unit on this object (companion, enemy) makes it an AI mech. The player's bot
            // also has a MoveenUnit, but with role Player; it is not an AI mech.
            unit = GetComponent<MoveenUnit>();
            if (unit != null && unit.role == MoveenUnit.UnitRole.Player) unit = null;

            // The cockpit part is named "Cockpit" by the builder (a Cockpit_* prefab with a lid).
            foreach (var t in GetComponentsInChildren<Transform>(true))
            {
                if (t.name != "Cockpit") continue;
                cockpit = t;
                break;
            }
            if (cockpit == null) cockpit = transform;   // no cockpit: sit at the mech root
            cockpitAnimator = cockpit.GetComponent<Animator>();
            if (cockpitAnimator != null)
            {
                cockpitAnimator.applyRootMotion = false;
                cockpitAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            }
            ladder.top = cockpit;
        }

        void Start()
        {
            if (state == State.Parked)
            {
                ParkNow(true);
                // An AI mech pauses its Emerald AI a moment after the scene starts: the Emerald
                // components must run their Start and their 0.1 s setup calls (factions, layers)
                // before they are switched off, or their fields stay empty.
                if (unit != null) StartCoroutine(SuspendAiSoon());
            }
            else if (state == State.Active) WakeAiOwner(true);
            else PilotNow(true);
        }

        IEnumerator SuspendAiSoon()
        {
            yield return new WaitForSeconds(0.25f);
            if (state == State.Parked && unit != null) unit.SuspendAi();
        }

        // ----- public API -----

        /// <summary>Park the mech: crouch, open the cockpit, slide the ladder out. An AI mech that
        /// was awake pauses its AI.</summary>
        public void ParkNow(bool instant)
        {
            if (state == State.Active && unit != null) unit.SuspendAi();
            state = State.Parked;
            if (body != null) { body.piloted = false; body.StopAnimation(); body.enabled = false; }
            SetPose(true, instant);
            SetLadder(true, instant);
            SetCockpit(true, instant);
            SetDrivable(false);
            SetSolid(true);
        }

        /// <summary>Stand the mech up and hand it to the pilot: close the lid, retract the ladder, pause the AI.</summary>
        public void PilotNow(bool instant)
        {
            if (unit != null) unit.SuspendAi();
            state = State.Piloted;
            if (body != null) { body.piloted = true; body.enabled = true; }
            SetPose(false, instant);
            SetLadder(false, instant);
            SetCockpit(false, instant);
            SetDrivable(true);
            SetSolid(false);
        }

        /// <summary>Give an AI mech back to its Emerald AI after the pilot is off: the mech stands
        /// up, the lid closes, the ladder retracts, the AI drives it again (state Active).</summary>
        public void WakeAiOwner(bool instant = false)
        {
            if (unit == null) return;
            state = State.Active;
            if (body != null) { body.piloted = false; body.enabled = true; }
            SetPose(false, instant);
            SetLadder(false, instant);
            SetCockpit(false, instant);
            SetDrivable(false);
            SetSolid(true);
            unit.ResumeAi();
        }

        /// <summary>Called when the pilot is docked: now the pilot drives the mech.</summary>
        public void TakeControl(Transform pilotTransform)
        {
            Pilot = pilotTransform;
            PilotNow(false);
        }

        /// <summary>Called when the pilot climbs out: the mech parks. An AI stays paused until WakeAiOwner.</summary>
        public void ReleasePilot()
        {
            Pilot = null;
            ParkNow(false);
        }

        /// <summary>Flat distance from a world point to the foot of the ladder.</summary>
        public float DistanceToLadder(Vector3 worldPoint)
        {
            var a = LadderBottom;
            a.y = 0f;
            worldPoint.y = 0f;
            return Vector3.Distance(a, worldPoint);
        }

        // ----- pose, ladder, lid, drive -----

        void SetPose(bool crouch, bool instant)
        {
            if (pose == null) return;
            if (instant) pose.Snap(crouch ? 1f : 0f);
            pose.crouch = crouch ? 1f : 0f;
        }

        void SetLadder(bool extended, bool instant)
        {
            if (instant) ladder.Instant(extended ? 1f : 0f);
            ladder.Target = extended ? 1f : 0f;
        }

        void SetDrivable(bool on)
        {
            if (cc != null) cc.enabled = on;
        }

        void SetSolid(bool on)
        {
            if (box != null) box.enabled = on;
        }

        void SetCockpit(bool open, bool instant)
        {
            CockpitOpen = open;
            if (cockpitAnimator == null || cockpitAnimator.runtimeAnimatorController == null) return;
            cockpitAnimator.Play(open ? "Open" : "Close", 0, instant ? 1f : 0f);
            if (instant) cockpitAnimator.Update(0f);
        }
    }
}
