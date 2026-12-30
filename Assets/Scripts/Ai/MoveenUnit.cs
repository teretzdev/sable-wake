// Moveen + Emerald AI unit component (Dec 29, 2026).
// Sits on an enemy or companion robot that uses Emerald AI 2025 for its behaviour and a Mech
// Constructor humanoid mech (MechBody) for its body. The Emerald AI types are found by name at
// runtime, so the project still compiles on a machine without the owned Emerald AI asset.
// On a companion it calls Emerald AI's EmeraldDetection.SetTargetToFollow(leader), which turns
// the AI into a follower that protects the leader (see EmeraldAPI.Detection.SetTargetToFollow).
// On a player it only reports the bridge and faction for the self-test.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.AI;

namespace Breachline.Ai
{
    public class MoveenUnit : MonoBehaviour
    {
        public enum UnitRole { Enemy, Companion, Player }

        public UnitRole role = UnitRole.Enemy;
        public Transform leader;              // companion: the player robot to follow
        public float followStoppingDistance = 5f;
        public bool verbose = true;

        const BindingFlags AnyMember = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

        Component emeraldSystem, emeraldDetection, emeraldBehaviors, emeraldHealth, emeraldBridge, factionExtension;
        readonly List<MonoBehaviour> suspendedAi = new List<MonoBehaviour>();
        bool resolved;
        bool companionApplied;
        bool aiSuspended;

        /// <summary>True while the Emerald AI brain is suspended because the mech is parked or piloted.</summary>
        public bool AiSuspended { get { return aiSuspended; } }

        /// <summary>True when this object has an Emerald AI EmeraldSystem component (enemy, companion).</summary>
        public bool HasEmeraldSystem { get { Resolve(); return emeraldSystem != null; } }

        /// <summary>True when this object has the Emerald AI player bridge (player).</summary>
        public bool HasPlayerBridge { get { Resolve(); return emeraldBridge != null; } }

        /// <summary>True when the Emerald AI faction extension is on the Player faction (index 2).</summary>
        public bool HasPlayerFaction { get { Resolve(); return factionExtension != null && ReadInt(factionExtension, "CurrentFaction") == 2; } }

        /// <summary>True when the companion has a follow target set on its Emerald AI system or behaviors.</summary>
        public bool FollowsLeader
        {
            get
            {
                Resolve();
                if (emeraldSystem == null) return false;
                var want = leader != null ? leader : FindPlayer();
                if (want == null) return false;
                var a = ReadMember(emeraldSystem, "TargetToFollow") as Transform;
                var b = emeraldBehaviors != null ? ReadMember(emeraldBehaviors, "TargetToFollow") as Transform : null;
                return a == want || b == want;
            }
        }

        /// <summary>The current Emerald AI combat target, or null.</summary>
        public Transform CombatTarget { get { Resolve(); if (emeraldSystem == null) return null; return ReadMember(emeraldSystem, "CombatTarget") as Transform; } }

        /// <summary>Current Emerald AI health (enemy, companion), or -1 when there is no EmeraldHealth.</summary>
        public float Health { get { Resolve(); return emeraldHealth == null ? -1f : ReadFloat(emeraldHealth, "CurrentHealth"); } }
        public float StartingHealth { get { Resolve(); return emeraldHealth == null ? -1f : ReadFloat(emeraldHealth, "StartingHealth"); } }

        /// <summary>Current health on the Emerald AI player bridge (player), or -1 when there is no bridge.</summary>
        public float BridgeHealth { get { Resolve(); return emeraldBridge == null ? -1f : ReadFloat(emeraldBridge, "Health"); } }
        public float BridgeStartingHealth { get { Resolve(); return emeraldBridge == null ? -1f : ReadFloat(emeraldBridge, "StartingHealth"); } }

        /// <summary>The Mech Constructor humanoid body on this unit, or null.</summary>
        public MechBody MechBody { get { return GetComponentInChildren<MechBody>(true); } }

        /// <summary>True when a child carries the Mech Constructor humanoid mech (MechBody, Animator, skinned mesh).</summary>
        public bool HasMechBody
        {
            get
            {
                var body = MechBody;
                return body != null
                    && body.GetComponent<Animator>() != null
                    && body.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length > 0;
            }
        }

        /// <summary>Name of the mesh on the mech body (for logs and the self-test).</summary>
        public string MechBodyName
        {
            get
            {
                var body = MechBody;
                if (body == null) return "";
                foreach (var t in body.GetComponentsInChildren<Transform>(true))
                    if (t.name.StartsWith("Mech_Humanoid_")) return t.name;
                return body.name;
            }
        }

        /// <summary>Full type name of the Emerald AI system component (proof it uses Emerald AI).</summary>
        public string EmeraldTypeName { get { Resolve(); return emeraldSystem == null ? "" : emeraldSystem.GetType().FullName; } }

        void Start()
        {
            Resolve();
            if (role != UnitRole.Player)
            {
                // The robot body is 6 m tall and its root box is 2.6 m wide. Do not let that box
                // push the player's CharacterController around (it would push the player off the floor).
                var box = GetComponent<Collider>();
                var playerCol = FindPlayer()?.GetComponent<Collider>();
                if (box != null && playerCol != null) Physics.IgnoreCollision(box, playerCol, true);
            }
            if (role == UnitRole.Companion) StartCoroutine(ApplyCompanionRoutine());
        }

        // Emerald AI builds its components in its own Start. Wait until it is ready, then set the
        // follower target; retry while the components are still null.
        IEnumerator ApplyCompanionRoutine()
        {
            for (var i = 0; i < 30 && !companionApplied; i++)
            {
                yield return new WaitForSeconds(i < 2 ? 0.35f : 0.25f);
                ApplyCompanion();
            }
            if (!companionApplied && verbose) Debug.LogWarning("[MoveenUnit] Companion follow target was not set for " + name);
        }

        public void Resolve()
        {
            if (resolved) return;
            resolved = true;
            foreach (var mb in GetComponents<MonoBehaviour>())
            {
                if (mb == null) continue;
                switch (mb.GetType().Name)
                {
                    case "EmeraldSystem": emeraldSystem = mb; break;
                    case "EmeraldDetection": emeraldDetection = mb; break;
                    case "EmeraldBehaviors": emeraldBehaviors = mb; break;
                    case "EmeraldHealth": emeraldHealth = mb; break;
                    case "EmeraldGeneralTargetBridge": emeraldBridge = mb; break;
                    case "FactionExtension": factionExtension = mb; break;
                }
            }
            if (emeraldSystem != null)
            {
                if (emeraldDetection == null) emeraldDetection = ReadMember(emeraldSystem, "DetectionComponent") as Component;
                if (emeraldBehaviors == null) emeraldBehaviors = ReadMember(emeraldSystem, "BehaviorsComponent") as Component;
                if (emeraldHealth == null) emeraldHealth = ReadMember(emeraldSystem, "HealthComponent") as Component;
            }
        }

        /// <summary>Change the follow target. Call ApplyCompanion again, or wait for the next Start.</summary>
        public void SetLeader(Transform newLeader)
        {
            leader = newLeader;
            companionApplied = false;
        }

        /// <summary>Turn this Emerald AI into a companion that follows and protects its leader.</summary>
        public void ApplyCompanion()
        {
            Resolve();
            if (companionApplied || emeraldSystem == null || emeraldDetection == null) return;
            var target = leader != null ? leader : FindPlayer();
            if (target == null)
            {
                if (verbose) Debug.LogWarning("[MoveenUnit] No leader for companion " + name);
                return;
            }
            if (!SetFollowerTarget(target)) return;
            leader = target;
            companionApplied = true;
            if (verbose) Debug.Log("[MoveenUnit] " + name + " follows " + target.name);
        }

        // Calls Emerald AI's SetTargetToFollow on the detection component. Returns false while
        // Emerald AI is not initialized yet; the routine calls again.
        bool SetFollowerTarget(Transform target)
        {
            try
            {
                var m = emeraldDetection.GetType().GetMethod("SetTargetToFollow", AnyMember);
                if (m == null) return false;
                m.Invoke(emeraldDetection, new object[] { target, true });
            }
            catch (TargetInvocationException e)
            {
                if (verbose) Debug.Log("[MoveenUnit] Waiting for Emerald AI before setting the follower target: " + (e.InnerException != null ? e.InnerException.ToString() : e.Message));
                return false;
            }
            if (emeraldBehaviors != null) WriteFloat(emeraldBehaviors, "FollowingStoppingDistance", followStoppingDistance);
            return true;
        }

        // Emerald AI clears EmeraldSystem.TargetToFollow when its look-at target (the leader)
        // gets farther away than the detection radius. EmeraldBehaviors then sees no follow
        // target on EmeraldSystem and wanders instead of following for good. Put the follow
        // target back after Emerald AI's Update while the companion is awake and not fighting.
        void LateUpdate()
        {
            if (role != UnitRole.Companion || aiSuspended || !companionApplied) return;
            Resolve();
            var sys = emeraldSystem as MonoBehaviour;
            if (sys == null || !sys.enabled || emeraldDetection == null) return;
            var want = leader != null ? leader : FindPlayer();
            if (want == null) return;
            if (ReadMember(emeraldSystem, "CombatTarget") != null) return;
            var sysTarget = ReadMember(emeraldSystem, "TargetToFollow") as Transform;
            var behTarget = emeraldBehaviors != null ? ReadMember(emeraldBehaviors, "TargetToFollow") as Transform : null;
            if (sysTarget == want && (emeraldBehaviors == null || behTarget == want)) return;
            SetFollowerTarget(want);
        }

        /// <summary>Place a NavMeshAgent unit at a new spot (companion, enemy). Also works while
        /// the AI is suspended (the body is moved; the agent snaps to it when it resumes).</summary>
        public bool Warp(Vector3 pos, float yaw = float.NaN)
        {
            var agent = GetComponent<NavMeshAgent>();
            bool ok = false;
            if (NavMesh.SamplePosition(pos, out var hit, 5f, NavMesh.AllAreas)) pos = hit.position + Vector3.up * 0.1f;
            if (agent != null && agent.enabled) ok = agent.Warp(pos);
            else { transform.position = pos; ok = true; }
            if (ok && !float.IsNaN(yaw)) transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            return ok;
        }

        // ----- AI suspend / resume (parkable AI mechs) -----

        /// <summary>Pause the Emerald AI brain: the mech is parked or a pilot drives it. Every Emerald
        /// component on the root stops and the NavMeshAgent is parked off; the AI keeps its state
        /// (follow target, health, faction) and continues when ResumeAi runs.</summary>
        public void SuspendAi()
        {
            if (aiSuspended || role == UnitRole.Player) return;
            aiSuspended = true;
            suspendedAi.Clear();
            foreach (var mb in GetComponents<MonoBehaviour>())
            {
                if (mb == null || !mb.enabled) continue;
                if (!mb.GetType().Name.StartsWith("Emerald")) continue;
                mb.enabled = false;
                suspendedAi.Add(mb);
            }
            var agent = GetComponent<NavMeshAgent>();
            if (agent != null && agent.enabled)
            {
                if (agent.isOnNavMesh) agent.ResetPath();
                agent.enabled = false;
            }
        }

        /// <summary>Run the Emerald AI brain again after the mech was parked or piloted: the
        /// NavMeshAgent goes back on the NavMesh under the body, the Emerald components turn on.</summary>
        public void ResumeAi()
        {
            if (!aiSuspended) return;
            aiSuspended = false;
            var agent = GetComponent<NavMeshAgent>();
            if (agent != null)
            {
                if (NavMesh.SamplePosition(transform.position, out var hit, 5f, NavMesh.AllAreas))
                    transform.position = hit.position + Vector3.up * 0.1f;
                agent.enabled = true;
                if (agent.isOnNavMesh) agent.ResetPath();
            }
            foreach (var mb in suspendedAi) if (mb != null) mb.enabled = true;
            suspendedAi.Clear();
        }

        public static Transform FindPlayer()
        {
            var go = GameObject.FindGameObjectWithTag("Player");
            return go != null ? go.transform : null;
        }

        static MemberInfo FindMember(Type type, string name)
        {
            var f = type.GetField(name, AnyMember);
            if (f != null) return f;
            return type.GetProperty(name, AnyMember);
        }

        static object ReadMember(object target, string name)
        {
            if (target == null) return null;
            var m = FindMember(target.GetType(), name);
            if (m is FieldInfo fi) return fi.GetValue(target);
            if (m is PropertyInfo pi) return pi.CanRead ? pi.GetValue(target, null) : null;
            return null;
        }

        static int ReadInt(object target, string name)
        {
            var v = ReadMember(target, name);
            return v is int ? (int)v : (v is float ? (int)(float)v : -1);
        }

        static float ReadFloat(object target, string name)
        {
            var v = ReadMember(target, name);
            return v is float ? (float)v : (v is int ? (float)(int)v : -1f);
        }

        static void WriteFloat(object target, string name, float value)
        {
            var m = FindMember(target.GetType(), name);
            if (m is FieldInfo fi) fi.SetValue(target, value);
            else if (m is PropertyInfo pi && pi.CanWrite) pi.SetValue(target, value, null);
        }
    }
}
