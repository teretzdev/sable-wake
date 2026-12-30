// Editor self-test scene runner for the guard humanoid prefab (Dec 25, 2026).
// Scene: Assets/Scenes/GuardSelfTest.unity. One guard (Guard_Humanoid prefab, Emerald AI 2025) walks
// its waypoints, hears the moving capsule player behind a wall and investigates, then chases and
// attacks the player once the player is on the open side. Logs PASS/FAIL and quits with the result.
// Run in batch mode: Unity.exe -batchmode -nographics -projectPath <sable-wake>
//   -executeMethod Breachline.EditorTools.GuardSelfTestLauncher.Run -logFile <log>

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.AI;
using EmeraldAI;
using Breachline.World;

public class GuardSelfTest : MonoBehaviour
{
    public GameObject guard;
    public Transform player;
    public EmeraldGeneralTargetBridge bridge;
    public Vector3 noisePoint = new Vector3(2f, 0f, 0f);

    private readonly StringBuilder result = new StringBuilder();
    private int failed;
    private bool waitOk;
    private bool noiseReactionLogged;

    private void OnLog(string condition, string stackTrace, LogType type)
    {
        if (condition != null && condition.Contains("GUARD_NOISE_REACTION")) noiseReactionLogged = true;
    }

    private void Report(string name, bool pass, string detail = "")
    {
        var line = (pass ? "PASS " : "FAIL ") + name + (detail.Length > 0 ? " (" + detail + ")" : "");
        if (pass) Debug.Log("[GuardSelfTest] " + line);
        else { failed++; Debug.LogError("[GuardSelfTest] " + line); }
        result.AppendLine(line);
    }

    private IEnumerator WaitFor(Func<bool> cond, float timeout)
    {
        waitOk = false;
        var t = 0f;
        while (t < timeout)
        {
            if (cond()) { waitOk = true; yield break; }
            t += Time.deltaTime;
            yield return null;
        }
    }

    // Runtime NavMesh over the ground and wall colliders (no scene bake step needed).
    private void BuildNavMesh()
    {
        var bounds = new Bounds(new Vector3(0f, 5f, 0f), new Vector3(80f, 20f, 80f));
        var mask = (1 << Layers.Ground) | (1 << Layers.Wall) | (1 << Layers.Cover);
        var sources = new List<NavMeshBuildSource>();
        NavMeshBuilder.CollectSources(bounds, mask, NavMeshCollectGeometry.PhysicsColliders, 0, new List<NavMeshBuildMarkup>(), sources);
        var settings = NavMesh.GetSettingsByID(0);
        settings.agentRadius = 0.4f;
        settings.agentHeight = 1.9f;
        settings.agentClimb = 0.3f;
        var data = NavMeshBuilder.BuildNavMeshData(settings, sources, bounds, Vector3.zero, Quaternion.identity);
        if (data != null) NavMesh.AddNavMeshData(data);
        Debug.Log("[GuardSelfTest] NavMesh sources=" + sources.Count + " built=" + (data != null));
    }

    private IEnumerator Start()
    {
        Application.logMessageReceived += OnLog;
        BuildNavMesh();
        yield return null;

        // Player starts on the far side of the wall at the noise spot.
        player.position = new Vector3(noisePoint.x, 0.02f, noisePoint.z);
        guard.SetActive(true);
        var sys = guard.GetComponent<EmeraldSystem>();
        yield return new WaitForSeconds(0.8f);
        Report("guard has Emerald AI and NavMeshAgent", sys != null && sys.m_NavMeshAgent != null && sys.m_NavMeshAgent.isOnNavMesh,
            sys == null ? "no EmeraldSystem" : "onNavMesh=" + (sys.m_NavMeshAgent != null && sys.m_NavMeshAgent.isOnNavMesh));

        // ----- 1. Patrol -----
        var p0 = guard.transform.position;
        yield return WaitFor(() => Vector3.Distance(guard.transform.position, p0) > 1.5f, 8f);
        Report("guard patrols its waypoints", waitOk, "moved " + Vector3.Distance(guard.transform.position, p0).ToString("0.0") + " m");

        // ----- 2. Noise: player moves at the noise spot behind the wall -----
        noiseReactionLogged = false;
        float gx0 = guard.transform.position.x;
        var t = 0f;
        while (t < 12f && !noiseReactionLogged && !sys.CombatComponent.CombatState)
        {
            t += Time.deltaTime;
            var s = Mathf.PingPong(t * 2.5f, 3f); // 2.5 m/s back and forth, 3 m long
            player.position = new Vector3(noisePoint.x, 0.02f, noisePoint.z - 1.5f + s);
            yield return null;
        }
        var heard = noiseReactionLogged;
        // Stop moving and let the guard walk to the noise. It turns towards the noise first, so allow time.
        if (heard)
        {
            yield return WaitFor(() => guard.transform.position.x > gx0 + 1f, 10f);
        }
        Report("guard investigates noise (hears and moves to it)", heard && waitOk,
            "heard=" + heard + " movedX=" + (guard.transform.position.x - gx0).ToString("0.0") + " m combat=" + sys.CombatComponent.CombatState);

        // ----- 3. Chase: player steps onto the open side of the wall, 3.5 m to the guard's side (in view) -----
        var side = guard.transform.right;
        var chasePos = guard.transform.position + side * 3.5f;
        if (chasePos.x > -5.5f) chasePos = guard.transform.position - side * 3.5f; // stay on the guard's side of the wall
        chasePos = new Vector3(Mathf.Clamp(chasePos.x, -13.5f, -5.5f), 0.02f, Mathf.Clamp(chasePos.z, -8f, 8f));
        player.position = chasePos;
        var d0 = Vector3.Distance(guard.transform.position, player.position);
        yield return WaitFor(() => sys.CombatComponent.CombatState && sys.CombatTarget != null, 8f);
        var chasing = waitOk;
        if (chasing)
        {
            yield return WaitFor(() => Vector3.Distance(guard.transform.position, player.position) < 2.6f
                || (bridge != null && bridge.Health < bridge.StartingHealth), 8f);
        }
        Report("guard chases the player", chasing && waitOk,
            "combat=" + chasing + " startDist=" + d0.ToString("0.0") + " endDist=" + Vector3.Distance(guard.transform.position, player.position).ToString("0.0"));

        // ----- 4. Attack: the player bridge takes damage -----
        yield return WaitFor(() => bridge != null && bridge.Health < bridge.StartingHealth, 12f);
        var hurt = waitOk;
        Report("guard attacks the player (damage dealt)", hurt && chasing,
            bridge == null ? "no bridge" : "health " + bridge.Health + "/" + bridge.StartingHealth);

        Application.logMessageReceived -= OnLog;
        var ok = failed == 0;
        result.AppendLine(ok ? "ALL PASS" : failed + " FAILED");
        var path = Path.Combine(Application.dataPath, "..", "Temp", "guard-selftest-result.txt");
        File.WriteAllText(path, result.ToString());
        Debug.Log("[GuardSelfTest] " + (ok ? "ALL PASS" : failed + " FAILED"));
        yield return new WaitForSeconds(0.2f);
#if UNITY_EDITOR
        if (Application.isBatchMode) UnityEditor.EditorApplication.Exit(ok ? 0 : 1);
#else
        Application.Quit(ok ? 0 : 1);
#endif
    }
}
