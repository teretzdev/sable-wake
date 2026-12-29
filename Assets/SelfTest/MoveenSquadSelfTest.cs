// Play-mode self-test for the Moveen + Emerald AI squad (Dec 29, 2026).
// Scene: Assets/Scenes/MoveenSquad.unity (built by Breachline.EditorTools.MoveenEmeraldBuilder).
// One player robot, one companion robot and one enemy robot. Each robot uses the Moveen
// "2 leg robot" procedural walk body; the enemy and the companion are driven by Emerald AI 2025
// and the player carries the Emerald AI player bridge and Player faction.
// Checks: Emerald AI is on all three, the robot body is on all three, the enemy patrols, the
// enemy attacks the player (bridge health drops), the companion follows the player and steps its
// Moveen legs while walking, and the companion fights the enemy.
// Result is written to Temp/moveen-squad-result.txt and the log lines start with [MoveenSquad].

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Breachline.Ai;
using Breachline.World;
using UnityEngine;
using UnityEngine.AI;

public class MoveenSquadSelfTest : MonoBehaviour
{
    readonly StringBuilder result = new StringBuilder();
    int failed;
    bool waitOk;

    MoveenUnit playerUnit, companionUnit, enemyUnit;
    MoveenPlayerController controller;
    GameObject playerGo, companionGo, enemyGo;
    Transform[] companionFeet = new Transform[0];

    void Report(string name, bool pass, string detail = "")
    {
        var line = (pass ? "PASS " : "FAIL ") + name + (detail.Length > 0 ? " (" + detail + ")" : "");
        if (pass) Debug.Log("[MoveenSquad] " + line);
        else { failed++; Debug.LogError("[MoveenSquad] " + line); }
        result.AppendLine(line);
    }

    IEnumerator WaitFor(Func<bool> cond, float timeout)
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

    void BuildNavMesh()
    {
        var bounds = new Bounds(Vector3.zero, new Vector3(60f, 20f, 60f));
        var mask = (1 << Layers.Ground) | (1 << Layers.Wall) | (1 << Layers.Cover) | (1 << Layers.Door);
        var sources = new List<NavMeshBuildSource>();
        NavMeshBuilder.CollectSources(bounds, mask, NavMeshCollectGeometry.PhysicsColliders, 0, new List<NavMeshBuildMarkup>(), sources);
        var settings = NavMesh.GetSettingsByID(0);
        settings.agentRadius = 1.0f;
        settings.agentHeight = 5.5f;
        settings.agentClimb = 0.5f;
        settings.agentSlope = 45f;
        var data = NavMeshBuilder.BuildNavMeshData(settings, sources, bounds, Vector3.zero, Quaternion.identity);
        if (data != null) NavMesh.AddNavMeshData(data);
        Debug.Log("[MoveenSquad] NavMesh sources=" + sources.Count + " built=" + (data != null));
    }

    static Transform FindDeep(Transform root, string name)
    {
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t;
        return null;
    }

    static string Pos(Vector3 p) { return "(" + p.x.ToString("0.0") + ", " + p.z.ToString("0.0") + ")"; }

    IEnumerator Start()
    {
        BuildNavMesh();
        yield return null;

        foreach (var u in FindObjectsByType<MoveenUnit>(FindObjectsSortMode.None))
        {
            switch (u.role)
            {
                case MoveenUnit.UnitRole.Player: playerUnit = u; playerGo = u.gameObject; break;
                case MoveenUnit.UnitRole.Companion: companionUnit = u; companionGo = u.gameObject; break;
                case MoveenUnit.UnitRole.Enemy: enemyUnit = u; enemyGo = u.gameObject; break;
            }
        }
        if (playerGo != null) controller = playerGo.GetComponent<MoveenPlayerController>();
        if (companionGo != null)
        {
            var f0 = FindDeep(companionGo.transform, "IK_target");
            var f1 = FindDeep(companionGo.transform, "IK (1)_target");
            if (f0 != null && f1 != null) companionFeet = new[] { f0, f1 };
        }

        var missing = playerUnit == null || companionUnit == null || enemyUnit == null || controller == null;
        Report("squad units found (player, companion, enemy)", !missing,
            "player=" + (playerUnit != null) + " companion=" + (companionUnit != null) + " enemy=" + (enemyUnit != null));
        if (missing)
        {
            Finish();
            yield break;
        }

        yield return new WaitForSeconds(1.5f);

        // ----- 1. Emerald AI on all three -----
        Report("enemy uses Emerald AI (EmeraldSystem)", enemyUnit.HasEmeraldSystem, enemyUnit.EmeraldTypeName);
        Report("companion uses Emerald AI (EmeraldSystem)", companionUnit.HasEmeraldSystem, companionUnit.EmeraldTypeName);
        Report("player uses the Emerald AI player bridge and Player faction", playerUnit.HasPlayerBridge && playerUnit.HasPlayerFaction,
            "bridge=" + playerUnit.HasPlayerBridge + " faction2=" + playerUnit.HasPlayerFaction);
        Report("enemy, companion and player use the Moveen robot body",
            enemyUnit.HasMoveenBody && companionUnit.HasMoveenBody && playerUnit.HasMoveenBody,
            "enemy=" + enemyUnit.HasMoveenBody + " companion=" + companionUnit.HasMoveenBody + " player=" + playerUnit.HasMoveenBody);
        Report("companion follows the player (Emerald AI follow target)", companionUnit.FollowsLeader, "leader=" + (companionUnit.leader != null ? companionUnit.leader.name : "null"));

        // ----- 2. Enemy patrol -----
        var e0 = enemyGo.transform.position;
        yield return WaitFor(() => Vector3.Distance(enemyGo.transform.position, e0) > 1.5f, 10f);
        Report("enemy patrols its waypoints", waitOk, "moved " + Vector3.Distance(enemyGo.transform.position, e0).ToString("0.0") + " m");

        // ----- 3. Enemy attacks the player (Emerald AI damage on the player bridge) -----
        var hpStart = playerUnit.BridgeStartingHealth;
        var hp0 = playerUnit.BridgeHealth;
        companionUnit.Warp(new Vector3(-26f, 0.1f, -26f), 0f); // far away, so the enemy picks the player first
        var ePos = enemyGo.transform.position;
        var inFront = ePos + enemyGo.transform.forward * 5.5f;
        inFront.y = 0.1f;
        controller.Teleport(inFront, 180f);
        yield return WaitFor(() => playerUnit.BridgeHealth < hp0 - 0.5f, 20f);
        Report("enemy detects, chases and attacks the player (Emerald AI bridge damage)", waitOk,
            "health " + hp0.ToString("0") + "/" + hpStart.ToString("0") + " -> " + playerUnit.BridgeHealth.ToString("0") + "/" + hpStart.ToString("0"));

        // ----- 4. Companion follows the player and steps its Moveen legs -----
        // Open ground far from the enemy: player at (-10, -12), companion 16 m north of the player.
        controller.Teleport(new Vector3(-10f, 0.1f, -12f), 0f);
        companionUnit.Warp(new Vector3(-10f, 0.1f, 4f), 180f);
        yield return null;
        var c0 = companionGo.transform.position;
        var startDist = Vector3.Distance(c0, playerGo.transform.position);
        var foot0 = companionFeet.Length == 2 ? companionFeet[0].position : Vector3.zero;
        var foot1 = companionFeet.Length == 2 ? companionFeet[1].position : Vector3.zero;
        yield return WaitFor(() => Vector3.Distance(companionGo.transform.position, c0) > 1.5f
            && Vector3.Distance(companionGo.transform.position, playerGo.transform.position) < startDist - 1.5f, 15f);
        var moved = Vector3.Distance(companionGo.transform.position, c0);
        var endDist = Vector3.Distance(companionGo.transform.position, playerGo.transform.position);
        Report("companion walks to the player", waitOk && companionUnit.FollowsLeader,
            "moved " + moved.ToString("0.0") + " m, distance " + startDist.ToString("0.0") + " -> " + endDist.ToString("0.0") + " m, followTarget=" + companionUnit.FollowsLeader);
        var footMove = companionFeet.Length == 2
            ? Mathf.Max(Vector3.Distance(foot0, companionFeet[0].position), Vector3.Distance(foot1, companionFeet[1].position))
            : 0f;
        Report("companion Moveen legs step while it walks", companionFeet.Length == 2 && footMove > 0.05f,
            companionFeet.Length == 2 ? "foot target moved " + footMove.ToString("0.00") + " m" : "no IK targets found");

        // ----- 5. Companion fights the enemy -----
        // Companion 5 m in front of the enemy, facing it; player 12 m behind the enemy (out of its view).
        ePos = enemyGo.transform.position;
        var enemyFwd = enemyGo.transform.forward;
        var compPos = ePos + enemyFwd * 5f;
        compPos.y = 0.1f;
        var compYaw = Quaternion.LookRotation(new Vector3(ePos.x - compPos.x, 0f, ePos.z - compPos.z)).eulerAngles.y;
        companionUnit.Warp(compPos, compYaw);
        var playerPos2 = ePos - enemyFwd * 12f;
        playerPos2.y = 0.1f;
        controller.Teleport(playerPos2, 0f);
        yield return WaitFor(() => companionUnit.CombatTarget != null || enemyUnit.Health < enemyUnit.StartingHealth - 0.5f, 20f);
        var target = companionUnit.CombatTarget;
        Report("companion fights the enemy (Emerald AI combat target)", waitOk,
            "target=" + (target != null ? target.name : "none") + " enemyHealth=" + enemyUnit.Health.ToString("0") + "/" + enemyUnit.StartingHealth.ToString("0"));

        Finish();
    }

    void Finish()
    {
        var ok = failed == 0;
        result.AppendLine(ok ? "ALL PASS" : failed + " FAILED");
        try
        {
            var path = Path.Combine(Application.dataPath, "..", "Temp", "moveen-squad-result.txt");
            File.WriteAllText(path, result.ToString());
        }
        catch (Exception e) { Debug.LogWarning("[MoveenSquad] result file write failed: " + e.Message); }
        Debug.Log("[MoveenSquad] " + (ok ? "ALL PASS" : failed + " FAILED"));
#if UNITY_EDITOR
        if (Application.isBatchMode) UnityEditor.EditorApplication.Exit(ok ? 0 : 1);
#endif
    }
}
