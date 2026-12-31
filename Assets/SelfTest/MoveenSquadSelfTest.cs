// Play-mode self-test for the Moveen + Emerald AI squad (Dec 29, 2026).
// Scene: Assets/Scenes/MoveenSquad.unity (built by Breachline.EditorTools.MoveenEmeraldBuilder).
// The player controls a Sci-Fi Robots Bundle basic bot on foot (Engie; PilotController, MoveenUnit
// Player role, Emerald AI player bridge and Player faction). Three large Mech Constructor humanoid
// mechs stand in the scene and every one of them is a parkable mech (MechPilotable): the enemy's
// mech (Emerald AI), the companion's mech (Emerald AI, follows the bot) and the player's own mech.
// All three start parked: crouched, cockpit lid open and boarding ladder out; the bot starts out
// of boarding range, so it must walk to one of them. The companion's and enemy's Emerald AI is
// suspended while their mech is parked.
// Checks: Emerald AI is on the enemy, the companion and the player bot; the player is a basic bot
// on foot; all three mechs have a Mech Constructor body and a mounted cockpit; every mech starts
// parked; the companion and enemy AI is suspended; the bot starts out of range; the bot boards the
// player's mech, drives it, dismounts (the mech parks again); the bot takes over the companion's
// mech, drives it, dismounts (the mech parks while the bot climbs down, then the companion AI
// takes it back); the same for the enemy's mech (no drive); the enemy patrols and attacks the
// player bot (bridge health drops); the companion follows the player and plays its walk/run clip
// and steps its legs; the companion fights the enemy.
// The level carries its own NavMesh (NavMeshSurface + baked MoveenSquad_NavMesh.asset);
// MoveenNavMesh.Ensure is only a fallback when the level has none.
// The test runs only on purpose: tick Run On Start on the Squad SelfTest object before Play, or
// pass -moveenSquadSelfTest on the command line. A normal Play leaves the squad alone, so all
// three mechs boot parked with the companion and enemy AI paused.
// Result is written to Temp/moveen-squad-result.txt and the log lines start with [MoveenSquad].

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Breachline.Ai;
using UnityEngine;
using UnityEngine.AI;

public class MoveenSquadSelfTest : MonoBehaviour
{
    // Run gate: off by default. A normal Play does not start the test, so the squad boots parked.
    // Tick this in the Inspector (or pass -moveenSquadSelfTest) to run the self-test.
    [Tooltip("Off: a normal Play leaves the squad alone. On: press Play to run the squad self-test.")]
    public bool runOnStart;

    readonly StringBuilder result = new StringBuilder();
    int failed;
    bool waitOk;

    MoveenUnit playerUnit, companionUnit, enemyUnit;
    PilotController pilot;
    MechPilotable playerMech, companionMech, enemyMech;
    GameObject playerGo, companionGo, enemyGo;
    Transform companionFoot;
    MechBody companionBody;

    // Take-over probe results (companion / enemy mech).
    bool takeClimbOk, takeDockOk, takeParkedOnBoard, takeStandOk, takeDriveOk, takeParkClimbOk, takeOnFootOk, takeWakeOk;
    bool takeClimbMoveOk, takeClimbFacingOk;
    string takeDetail = "";
    string climbDetail = "";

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

    // The level carries its own NavMesh: the NavMeshSurface on the "Nav Mesh" object loads the
    // baked asset at scene start. Ensure here only builds one if the level has none.
    void BuildNavMesh()
    {
        var baked = MoveenNavMesh.HasNavMesh();
        var ready = MoveenNavMesh.Ensure();
        Debug.Log("[MoveenSquad] NavMesh ready=" + ready + " (baked in the level=" + baked + ")");
    }

    static Transform FindDeep(Transform root, string name)
    {
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t;
        return null;
    }

    static string Pos(Vector3 p) { return "(" + p.x.ToString("0.0") + ", " + p.z.ToString("0.0") + ")"; }

    static string P3(Vector3 p) { return "(" + p.x.ToString("0.0") + ", " + p.y.ToString("0.0") + ", " + p.z.ToString("0.0") + ")"; }

    static string CockpitName(GameObject go)
    {
        var mount = FindDeep(go.transform, "Mount_Cockpit");
        return mount != null && mount.childCount > 0 ? mount.GetChild(0).name : "";
    }

    static bool HasMountedCockpit(GameObject go)
    {
        return CockpitName(go).StartsWith("Cockpit");
    }

    static bool IsParkedMech(MechPilotable m)
    {
        return m != null && m.IsParked && m.CrouchAmount > 0.9f && m.CockpitOpen && m.LadderOut;
    }

    static string ParkedText(MechPilotable m)
    {
        if (m == null) return "none";
        return m.state + " crouch=" + m.CrouchAmount.ToString("0.00")
            + " cockpitOpen=" + m.CockpitOpen + " ladderOut=" + m.LadderOut;
    }

    // The bot walks to an AI mech's ladder, climbs in, docks, drives it (when asked), dismounts and
    // the AI takes the mech back. Fills the take* fields for the reports.
    IEnumerator TakeOver(MechPilotable mech, MoveenUnit unit, bool drive)
    {
        takeClimbOk = takeDockOk = takeParkedOnBoard = takeStandOk = takeDriveOk = takeParkClimbOk = takeOnFootOk = takeWakeOk = false;
        takeClimbMoveOk = takeClimbFacingOk = false;
        takeDetail = "";
        climbDetail = "";
        var agent = unit.GetComponent<NavMeshAgent>();

        var ladderBottom = mech.LadderBottom;
        var fwd = mech.transform.forward; fwd.y = 0f; fwd.Normalize();
        var spot = new Vector3(ladderBottom.x, 0.15f, ladderBottom.z) + fwd * 1.5f;
        pilot.Teleport(spot, mech.transform.eulerAngles.y + 180f);   // face the ladder
        yield return null;
        yield return null;
        takeClimbOk = pilot.CanBoard(mech);
        var started = pilot.TryBoard(mech);
        // Watch the climb: the bot faces the mech, BasicBotIdle is in its climb pose and its hand
        // bone moves (the old code glided the bot up the ladder with still arms).
        var climbAnim = playerGo.GetComponentInChildren<BasicBotIdle>(true);
        var climbHand = climbAnim != null ? climbAnim.HandL : null;
        Vector3 hand0 = Vector3.zero; var haveHand = false;
        var handMove = 0f; var climbBlendMax = 0f; var faceGood = 0; var samples = 0;
        waitOk = false;
        var climbT = 0f;
        while (climbT < 10f && !pilot.IsPiloting)
        {
            if (climbAnim != null) climbBlendMax = Mathf.Max(climbBlendMax, climbAnim.ClimbBlend);
            if (climbHand != null)
            {
                var rel = playerGo.transform.InverseTransformPoint(climbHand.position);
                if (!haveHand) { hand0 = rel; haveHand = true; }
                else handMove = Mathf.Max(handMove, Vector3.Distance(rel, hand0));
            }
            var toMech = mech.transform.position - playerGo.transform.position; toMech.y = 0f;
            if (toMech.sqrMagnitude > 0.01f)
            {
                var bf = playerGo.transform.forward; bf.y = 0f;
                if (Vector3.Dot(bf.normalized, toMech.normalized) > 0.5f) faceGood++;
            }
            samples++;
            climbT += Time.deltaTime;
            yield return null;
        }
        waitOk = pilot.IsPiloting;
        takeClimbMoveOk = climbAnim != null && climbBlendMax > 0.5f && handMove > 0.08f;
        takeClimbFacingOk = samples > 5 && faceGood >= samples * 0.6f;
        climbDetail = "climb pose " + climbBlendMax.ToString("0.00") + ", hand moved " + handMove.ToString("0.00")
            + " m, facing the mech " + faceGood + "/" + samples + " frames";
        takeDockOk = started && waitOk && pilot.IsPiloting && mech.IsPiloted && mech.PilotDocked && pilot.Mech == mech;
        takeParkedOnBoard = unit.AiSuspended && agent != null && !agent.enabled;

        yield return new WaitForSeconds(1.0f);
        takeStandOk = mech.CrouchAmount < 0.2f && !mech.CockpitOpen && !mech.LadderOut;

        if (drive)
        {
            var p0 = mech.transform.position;
            pilot.inputEnabled = false;
            pilot.externalMove = new Vector3(0f, 0f, 1f);
            yield return new WaitForSeconds(1.6f);
            pilot.externalMove = Vector3.zero;
            pilot.inputEnabled = true;
            var moved = Vector3.Distance(mech.transform.position, p0);
            var spd = mech.Body != null ? mech.Body.CurrentSpeed : 0f;
            var st = mech.Body != null ? mech.Body.StateName : "";
            takeDriveOk = moved > 1.2f && spd > 0.3f && (st == "Walk" || st == "Run");
            takeDetail += (takeDetail.Length > 0 ? "; " : "") + "moved " + moved.ToString("0.0") + " m, animator speed " + spd.ToString("0.0") + " m/s, state=" + st;
        }

        var down = pilot.TryDismount();
        var parkedDuringClimb = false;
        var t = 0f;
        while (t < 10f && !pilot.IsOnFoot)
        {
            if (mech.IsParked && mech.CockpitOpen && mech.LadderOut && mech.CrouchAmount > 0.8f) parkedDuringClimb = true;
            t += Time.deltaTime;
            yield return null;
        }
        yield return null;
        // The stand-up and the ladder retract run for 0.6 s: check their targets, not the animated state.
        var wakePose = mech.GetComponentInChildren<MechPose>(true);
        var wakeLadder = mech.GetComponentInChildren<MechLadder>(true);
        takeOnFootOk = down && pilot.IsOnFoot && pilot.Mech == null;
        takeParkClimbOk = parkedDuringClimb;
        takeWakeOk = !unit.AiSuspended && mech.state == MechPilotable.State.Active && agent != null && agent.enabled && agent.isOnNavMesh
            && wakePose != null && wakePose.crouch < 0.01f && wakeLadder != null && wakeLadder.Target < 0.01f && !mech.CockpitOpen;
        takeDetail += (takeDetail.Length > 0 ? "; " : "") + "parkedOnBoard=" + takeParkedOnBoard + " parkedDuringClimb=" + parkedDuringClimb
            + " aiSuspended=" + unit.AiSuspended + " state=" + mech.state
            + "; " + climbDetail;
    }

    static bool RunRequestedOnCommandLine()
    {
        foreach (var arg in Environment.GetCommandLineArgs())
            if (string.Equals(arg, "-moveenSquadSelfTest", StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    IEnumerator Start()
    {
        if (!runOnStart && !RunRequestedOnCommandLine())
        {
            Debug.Log("[MoveenSquad] self-test gated (off): tick Run On Start on Squad SelfTest, or pass -moveenSquadSelfTest, to run it");
            enabled = false;
            yield break;
        }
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
        if (playerGo != null) pilot = playerGo.GetComponent<PilotController>();
        foreach (var m in FindObjectsByType<MechPilotable>(FindObjectsSortMode.None))
            if (!m.HasAi) playerMech = m; // the player's own mech has no AI unit on it
        if (companionGo != null) companionMech = companionGo.GetComponent<MechPilotable>();
        if (enemyGo != null) enemyMech = enemyGo.GetComponent<MechPilotable>();
        if (companionGo != null)
        {
            companionBody = companionGo.GetComponentInChildren<MechBody>(true);
            companionFoot = FindDeep(companionGo.transform, "Mech_Humanoid_LeftFoot");
        }

        var missing = playerUnit == null || companionUnit == null || enemyUnit == null || pilot == null
            || playerMech == null || companionMech == null || enemyMech == null;
        Report("squad units found (player bot, companion, enemy, player mech)", !missing,
            "playerBot=" + (playerUnit != null) + " pilot=" + (pilot != null) + " companion=" + (companionUnit != null)
            + " enemy=" + (enemyUnit != null) + " playerMech=" + (playerMech != null)
            + " companionMech=" + (companionMech != null) + " enemyMech=" + (enemyMech != null));
        if (missing)
        {
            Finish();
            yield break;
        }

        var playerMechGo = playerMech.gameObject;
        yield return new WaitForSeconds(1.5f);

        // ----- 1. Emerald AI and bodies -----
        Report("enemy uses Emerald AI (EmeraldSystem)", enemyUnit.HasEmeraldSystem, enemyUnit.EmeraldTypeName);
        Report("companion uses Emerald AI (EmeraldSystem)", companionUnit.HasEmeraldSystem, companionUnit.EmeraldTypeName);
        Report("player bot uses the Emerald AI player bridge and Player faction", playerUnit.HasPlayerBridge && playerUnit.HasPlayerFaction,
            "bridge=" + playerUnit.HasPlayerBridge + " faction2=" + playerUnit.HasPlayerFaction);
        var botMesh = playerGo.GetComponentInChildren<SkinnedMeshRenderer>(true);
        Report("the player controls a basic Sci-Fi bot on foot (no mech body, not docked)", !playerUnit.HasMechBody && botMesh != null && pilot.IsOnFoot,
            "bot=" + playerGo.name + " mesh=" + (botMesh != null ? botMesh.name : "none") + " onFoot=" + pilot.IsOnFoot + " playerMechBody=" + playerUnit.HasMechBody);
        Report("the enemy and companion mechs use the Mech Constructor humanoid body", enemyUnit.HasMechBody && companionUnit.HasMechBody,
            "enemy=" + enemyUnit.MechBodyName + " companion=" + companionUnit.MechBodyName);
        Report("every large mech has a mounted cockpit (with lid)",
            HasMountedCockpit(enemyGo) && HasMountedCockpit(companionGo) && HasMountedCockpit(playerMechGo) && playerMech.CockpitName.Length > 0,
            "enemy=" + CockpitName(enemyGo) + " companion=" + CockpitName(companionGo) + " playerMech=" + CockpitName(playerMechGo));
        Report("companion follows the player bot (Emerald AI follow target)", companionUnit.FollowsLeader, "leader=" + (companionUnit.leader != null ? companionUnit.leader.name : "null"));

        // ----- 2. Every mech is a parkable mech and starts parked -----
        var companionAgent = companionUnit.GetComponent<NavMeshAgent>();
        var enemyAgent = enemyUnit.GetComponent<NavMeshAgent>();
        Report("companion and enemy mechs are parkable mechs too (MechPilotable on each AI unit)",
            companionMech.HasAi && enemyMech.HasAi && companionMech.Body != null && enemyMech.Body != null
            && companionMech.GetComponent<CharacterController>() != null && enemyMech.GetComponent<CharacterController>() != null,
            "companionAi=" + companionMech.HasAi + " enemyAi=" + enemyMech.HasAi
            + " companionCC=" + (companionMech.GetComponent<CharacterController>() != null) + " enemyCC=" + (enemyMech.GetComponent<CharacterController>() != null));
        Report("every mech starts parked: crouched, cockpit open, ladder out",
            IsParkedMech(playerMech) && IsParkedMech(companionMech) && IsParkedMech(enemyMech),
            "player=[" + ParkedText(playerMech) + "] companion=[" + ParkedText(companionMech) + "] enemy=[" + ParkedText(enemyMech) + "]");
        Report("the companion and enemy AI parks with its mech (Emerald AI suspended, NavMeshAgent off)",
            companionUnit.AiSuspended && enemyUnit.AiSuspended && companionAgent != null && !companionAgent.enabled && enemyAgent != null && !enemyAgent.enabled,
            "companion suspended=" + companionUnit.AiSuspended + " agent=" + (companionAgent != null && companionAgent.enabled)
            + " enemy suspended=" + enemyUnit.AiSuspended + " agent=" + (enemyAgent != null && enemyAgent.enabled));
        var dBot = playerMech.DistanceToLadder(playerGo.transform.position);
        var dComp = companionMech.DistanceToLadder(playerGo.transform.position);
        var dEnemy = enemyMech.DistanceToLadder(playerGo.transform.position);
        MechPilotable none;
        Report("the bot starts out of boarding range, so it must find one of the parked mechs",
            !pilot.NearParkedMech(out none) && dBot > pilot.ladderRange && dComp > pilot.ladderRange && dEnemy > pilot.ladderRange,
            "ladder distance: player " + dBot.ToString("0.0") + " m, companion " + dComp.ToString("0.0") + " m, enemy " + dEnemy.ToString("0.0")
            + " m (board range " + pilot.ladderRange.ToString("0.0") + " m)");

        // ----- 3. Basic bot boards the player's parked mech -----
        companionUnit.Warp(new Vector3(-26f, 0.1f, -26f), 0f); // out of the way
        var ladderBottom = playerMech.LadderBottom;
        var mechFwd = playerMech.transform.forward; mechFwd.y = 0f; mechFwd.Normalize();
        var botSpot = new Vector3(ladderBottom.x, 0.15f, ladderBottom.z) + mechFwd * 1.5f;
        pilot.Teleport(botSpot, playerMech.transform.eulerAngles.y + 180f);   // face the ladder
        yield return null;
        yield return null;
        Report("the bot stands at the foot of the ladder and can board", pilot.CanBoard(playerMech),
            "bot=" + P3(playerGo.transform.position) + " ladderBottom=" + P3(ladderBottom) + " dist=" + playerMech.DistanceToLadder(playerGo.transform.position).ToString("0.00") + " m");

        var started = pilot.TryBoard(playerMech);
        yield return WaitFor(() => pilot.IsPiloting, 10f);
        var docked = pilot.IsPiloting && playerMech.IsPiloted && playerMech.PilotDocked;
        Report("basic bot climbs the ladder, hops in and docks in the cockpit", started && waitOk && docked,
            "started=" + started + " piloting=" + pilot.IsPiloting + " docked=" + playerMech.PilotDocked + " botLocal=" + P3(playerGo.transform.localPosition));

        yield return new WaitForSeconds(1.0f);
        Report("mech stands up after docking: cockpit closes, ladder retracts, crouch clears",
            !playerMech.CockpitOpen && !playerMech.LadderOut && playerMech.CrouchAmount < 0.2f,
            "crouch=" + playerMech.CrouchAmount.ToString("0.00") + " cockpitOpen=" + playerMech.CockpitOpen + " ladderOut=" + playerMech.LadderOut + " botDocked=" + playerMech.PilotDocked);

        // ----- 4. The pilot drives the mech -----
        var m0 = playerMechGo.transform.position;
        pilot.inputEnabled = false;
        pilot.externalMove = new Vector3(0f, 0f, 1f);
        yield return new WaitForSeconds(1.6f);
        pilot.externalMove = Vector3.zero;
        pilot.inputEnabled = true;
        var mechMoved = Vector3.Distance(playerMechGo.transform.position, m0);
        var mechSpeed = playerMech.Body != null ? playerMech.Body.CurrentSpeed : 0f;
        var mechState = playerMech.Body != null ? playerMech.Body.StateName : "";
        Report("the pilot drives the mech: it walks and plays the walk clip",
            mechMoved > 1.2f && mechSpeed > 0.3f && (mechState == "Walk" || mechState == "Run"),
            "moved " + mechMoved.ToString("0.0") + " m, animator speed " + mechSpeed.ToString("0.0") + " m/s, state=" + mechState);

        // ----- 5. Dismount: the bot climbs down the ladder visibly, mech parks again, bot back on foot -----
        var botRenderers = playerGo.GetComponentsInChildren<Renderer>(true);
        var botHiddenWhileClimbing = false;
        var climbedDown = 0f;
        var prevBotY = playerGo.transform.position.y;
        var down = pilot.TryDismount();
        waitOk = false;
        var dismountT = 0f;
        while (dismountT < 10f && !pilot.IsOnFoot)
        {
            foreach (var r in botRenderers) if (r != null && !r.enabled) botHiddenWhileClimbing = true;
            var y = playerGo.transform.position.y;
            climbedDown += Mathf.Max(0f, prevBotY - y);
            prevBotY = y;
            dismountT += Time.deltaTime;
            yield return null;
        }
        waitOk = pilot.IsOnFoot;
        Report("the bot climbs down the ladder visibly: it never hides and its height goes down",
            down && waitOk && !botHiddenWhileClimbing && climbedDown > 0.8f,
            "started=" + down + " hiddenWhileClimbing=" + botHiddenWhileClimbing + " climbed down " + climbedDown.ToString("0.0") + " m");
        yield return new WaitForSeconds(0.8f);
        var botY = playerGo.transform.position.y;
        var botFlat = new Vector3(playerGo.transform.position.x, 0f, playerGo.transform.position.z);
        var mechFlat = new Vector3(playerMechGo.transform.position.x, 0f, playerMechGo.transform.position.z);
        var outDist = Vector3.Distance(botFlat, mechFlat);
        Report("the bot dismounts: mech parks again (crouched, cockpit open, ladder out), bot back on foot",
            down && waitOk && pilot.IsOnFoot && playerMech.IsParked && playerMech.CrouchAmount > 0.8f && playerMech.CockpitOpen && playerMech.LadderOut
            && botY < 1.0f && !playerGo.transform.IsChildOf(playerMechGo.transform) && outDist > 1.3f,
            "onFoot=" + pilot.IsOnFoot + " crouch=" + playerMech.CrouchAmount.ToString("0.00") + " cockpitOpen=" + playerMech.CockpitOpen
            + " ladderOut=" + playerMech.LadderOut + " botY=" + botY.ToString("0.00") + " botOut=" + outDist.ToString("0.0") + " m");

        // ----- 6. The bot takes over the companion's mech (an AI mech) -----
        yield return TakeOver(companionMech, companionUnit, true);
        Report("the bot takes over the companion mech: climbs in and docks (AI parked, mech crouched, cockpit open, ladder out)",
            takeClimbOk && takeDockOk && takeParkedOnBoard,
            "climb=" + takeClimbOk + " docked=" + takeDockOk + " " + takeDetail);
        Report("the pilot drives the companion mech: it walks and plays the walk clip", takeStandOk && takeDriveOk, takeDetail);
        Report("the bot dismounts the companion mech: it parks while the bot climbs down, then the companion AI takes it back",
            takeOnFootOk && takeParkClimbOk && takeWakeOk, takeDetail);
        Report("companion ladder climb: the bot faces the mech and climbs with moving arms", takeClimbMoveOk && takeClimbFacingOk, climbDetail);
        companionUnit.Warp(new Vector3(-26f, 0.1f, -26f), 0f); // away from the enemy

        // ----- 7. The bot takes over the enemy's mech (an AI mech) -----
        yield return TakeOver(enemyMech, enemyUnit, false);
        Report("the bot takes over the enemy mech: climbs in and docks (AI parked, mech crouched, cockpit open, ladder out)",
            takeClimbOk && takeDockOk && takeParkedOnBoard,
            "climb=" + takeClimbOk + " docked=" + takeDockOk + " " + takeDetail);
        Report("the bot dismounts the enemy mech: it parks while the bot climbs down, then the enemy AI takes it back",
            takeOnFootOk && takeParkClimbOk && takeWakeOk, takeDetail);
        Report("enemy ladder climb: the bot faces the mech and climbs with moving arms", takeClimbMoveOk && takeClimbFacingOk, climbDetail);
        pilot.Teleport(new Vector3(-10f, 0.15f, -12f), 0f); // out of the enemy's reach for the patrol check
        companionUnit.Warp(new Vector3(-26f, 0.1f, -26f), 0f);

        // ----- 8. Enemy patrol -----
        var e0 = enemyGo.transform.position;
        yield return WaitFor(() => Vector3.Distance(enemyGo.transform.position, e0) > 1.5f, 10f);
        Report("enemy patrols its waypoints", waitOk, "moved " + Vector3.Distance(enemyGo.transform.position, e0).ToString("0.0") + " m");

        // ----- 9. Enemy attacks the player bot (Emerald AI damage on the player bridge) -----
        var hpStart = playerUnit.BridgeStartingHealth;
        var hp0 = playerUnit.BridgeHealth;
        companionUnit.Warp(new Vector3(-26f, 0.1f, -26f), 0f); // far away, so the enemy picks the player first
        var ePos = enemyGo.transform.position;
        var inFront = ePos + enemyGo.transform.forward * 5.5f;
        inFront.y = 0.15f;
        pilot.Teleport(inFront, 180f);
        yield return WaitFor(() => playerUnit.BridgeHealth < hp0 - 0.5f, 20f);
        Report("enemy detects, chases and attacks the player bot (Emerald AI bridge damage)", waitOk,
            "health " + hp0.ToString("0") + "/" + hpStart.ToString("0") + " -> " + playerUnit.BridgeHealth.ToString("0") + "/" + hpStart.ToString("0"));

        // ----- 9b. Knockback: the enemy melee hit pushes the player bot back -----
        var hurtPos = playerGo.transform.position;
        yield return new WaitForSeconds(0.5f);
        var kbMove = Vector3.Distance(playerGo.transform.position, hurtPos);
        var kbAway = hurtPos - enemyGo.transform.position; kbAway.y = 0f;
        var kbMoved = playerGo.transform.position - hurtPos; kbMoved.y = 0f;
        var kbDot = kbAway.sqrMagnitude > 0.01f ? Vector3.Dot(kbMoved, kbAway.normalized) : 0f;
        Report("enemy melee knocks the player bot back (knockback push away from the enemy)",
            kbMove > 1.5f && kbDot > 1.0f,
            "moved " + kbMove.ToString("0.0") + " m, away " + kbDot.ToString("0.0") + " m");

        // ----- 10. Companion follows the player and steps its mech legs -----
        // Open ground far from the enemy: player at (-10, -12), companion 16 m north of the player.
        pilot.Teleport(new Vector3(-10f, 0.15f, -12f), 0f);
        companionUnit.Warp(new Vector3(-10f, 0.1f, 4f), 180f);
        yield return null;
        var c0 = companionGo.transform.position;
        var startDist = Vector3.Distance(c0, playerGo.transform.position);
        var foot0 = companionFoot != null ? companionFoot.position : Vector3.zero;
        var footMove = 0f;
        var maxSpeed = 0f;
        var stepTime = 0f;
        var bodyState = "";
        waitOk = false;
        var walkT = 0f;
        while (walkT < 15f)
        {
            var cp = companionGo.transform.position;
            if (companionFoot != null) footMove = Mathf.Max(footMove, Vector3.Distance(foot0, companionFoot.position));
            if (companionBody != null)
            {
                maxSpeed = Mathf.Max(maxSpeed, companionBody.CurrentSpeed);
                var st = companionBody.StateName;
                if (st == "Walk" || st == "Run") { stepTime += Time.deltaTime; bodyState = st; }
            }
            if (Vector3.Distance(cp, c0) > 1.5f && Vector3.Distance(cp, playerGo.transform.position) < startDist - 1.5f) { waitOk = true; break; }
            walkT += Time.deltaTime;
            yield return null;
        }
        var moved = Vector3.Distance(companionGo.transform.position, c0);
        var endDist = Vector3.Distance(companionGo.transform.position, playerGo.transform.position);
        Report("companion walks to the player", waitOk && companionUnit.FollowsLeader,
            "moved " + moved.ToString("0.0") + " m, distance " + startDist.ToString("0.0") + " -> " + endDist.ToString("0.0") + " m, followTarget=" + companionUnit.FollowsLeader);
        Report("companion mech body plays the walk/run clip and steps its legs while it walks",
            companionBody != null && companionFoot != null && footMove > 0.05f && maxSpeed > 0.3f && stepTime > 0.05f,
            "foot moved " + footMove.ToString("0.00") + " m, animator speed " + maxSpeed.ToString("0.0") + " m/s, walk/run state " + stepTime.ToString("0.00") + " s (" + bodyState + ")");

        // ----- 11. Companion fights the enemy -----
        // Companion 5 m in front of the enemy, facing it; player 12 m behind the enemy (out of its view).
        ePos = enemyGo.transform.position;
        var enemyFwd = enemyGo.transform.forward;
        var compPos = ePos + enemyFwd * 5f;
        compPos.y = 0.1f;
        var compYaw = Quaternion.LookRotation(new Vector3(ePos.x - compPos.x, 0f, ePos.z - compPos.z)).eulerAngles.y;
        companionUnit.Warp(compPos, compYaw);
        var playerPos2 = ePos - enemyFwd * 12f;
        playerPos2.y = 0.15f;
        pilot.Teleport(playerPos2, 0f);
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
