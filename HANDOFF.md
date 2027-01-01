# Handoff — Sable-Wake (26 Dec 2026)

Start here. This file tells the next person or agent where the work is and how to pick it up.

## Reference intake: Sci-Fi Frontier catalog + Salvage Union chassis 3D viewer (30 Dec 2026)

- Conversation: chat `Sci-Fi Frontier Catalog + Salvage Union Mechs`, thread
  `5b82d81f78d2af66d231e644` (no `WS - ` or `1 - ` prefix; reference only). The user pasted its
  handoff summary and asked to pull all of it into the project.
- Task list: pull every reachable file of the handoff into the repo as reference. Done for the
  files below. Blocked for the rest: the chat workspace `/workspace/chats/5b82d81f78d2af66d231e644/`
  is not on this PC, the Sci-Fi catalog preview is owner-only, and the GitHub repo has no large
  files. Follow-up (30 Dec 2026): the 51 official Leyline Press illustrations and 5 contact sheets
  were removed from the repo on user request; the reference README keeps links only (decision row 90).
  Follow-up 2 (30 Dec 2026): the user published the Sci-Fi Frontier catalog and its ZIP; the full
  87-file catalog is now in `sci-fi-frontier-catalog/` (decision row 91). Only the 53-chassis
  Salvage Union code (Strider, Raptor, gunpod) is still missing.
- Repo link: https://github.com/teretzdev/sable-wake (`main`, commit for this pass follows the
  Moveen rig commit `c8abd65`).
- Resources added in the repo (102 files including the README, about 18 MB):
  - `docs/reference/sci-fi-frontier-salvage-union/README.md` — source, contents, rights, gaps.
  - `docs/reference/sci-fi-frontier-salvage-union/salvage-union-mechs/` — full 51-chassis viewer
    from `salvage-union-mechs-handoff.zip`: `site/` (`index.html`, `app.js`, `data.js`, `mech.js`,
    `style.css`), `HANDOFF.md`, `build_data.py`. The illustrations and contact sheets are not in
    the repo; the README links them on the preview site.
  - `docs/reference/sci-fi-frontier-salvage-union/sci-fi-frontier-catalog/` — full Sci-Fi Frontier
    catalog from the public ZIP (87 files): viewer (`index.html` from the live site with the ZIP
    button, `styles.css`, `app.js`), `README.md`, `CATALOG.md`, `CONVERSATION.md`, `data/catalog.json`
    and `data/catalog.js` (660 entries), 45 `data/parts/*.json`, 33 `assets/images/P01..P33.jpg`,
    `scripts/build_catalog.mjs`. Public links: https://sci-fi-frontier-catalog-5hh7d3-preview.freebuff.site
    and https://sci-fi-frontier-catalog-5hh7d3-preview.freebuff.site/files/sci-fi-frontier-catalog.zip.
  - `docs/reference/sci-fi-frontier-salvage-union/github-handoff-repo/` — GitHub repo snapshot
    (`HANDOFF.md` with the 53-chassis state, `CONVERSATION.md`, `.gitignore`, partial
    `salvage-union-mechs/site/`; not runnable).
  - `planning/chats/sci-fi-frontier-salvage-union/` — `reply.md`, `conversation.md`,
    `manifest.json`; row added to `planning/chats/README.md`; decision row 89; T51 note.
- Not pulled (not reachable from here): Salvage Union 53-chassis `data.js`, `mech.js` and
  `app.js` with Strider, Raptor and the gunpod gear. The public
  https://salvage-union-mechs-41c7cb-preview.freebuff.site/files/salvage-union-mechs-handoff.zip
  (checked 200, 12,538,332 bytes) serves the 51-chassis state. Also the prod URL
  https://salvage-union-g5m0ei.freebuff.site now serves the play table, not the chassis viewer.
- Checks: catalog ZIP downloaded 14,888,325 bytes, SHA-256 matches (`b015d2e0...`), 87 files,
  660 entries; reference copy counted (102 files, about 18 MB); `node --input-type=module --check` on
  `mech.js`, `app.js`, `data.js` passes; `node --check` on the catalog `app.js` and
  `build_catalog.mjs` passes. Not run in a browser from this copy. Nothing was added to `Assets/`,
  `src/` or `public/`, so the Unity build does not change.
- Rights: the 51 illustrations are official art, (c) Leyline Press. They are not in the repo;
  only preview-site links remain in the reference README. Ask Leyline Press before you add them
  back or put them in the game. Salvage Union SRD text is under OGL 1.0b. The catalog is a fan
  reference; Synty Studios owns the original art. The 33 plate JPGs are reference only; do not
  ship them in the game.

## Moveen 2 leg robot rig and 460 attack loops in the Garage (30 Dec 2026)

- Item 2 of the Ironhold handoff is done on the PC. The Garage bay now shows the rigged Moveen
  `2 leg robot` prefab in place of `IronholdMechView`. The roster picker still picks the 46 mechs and a new
  attack panel (above the roster panel) cycles the 10 attacks of the chosen mech and plays or stops the loop.
- New `Assets/Scripts/Garage/MoveenAttackRig.cs` builds the upper-body rig at runtime from cubes
  (`TorsoPivot` at armature y 4.75, two shoulder pads, shoulder -> elbow -> hand chains). Attack targets map
  to ArmL/ArmR/LegL/LegR/Body (`EffectorFor`). Leg attacks move the two Moveen IK targets in `LateUpdate`;
  the hit event (`CreateAbility`) fires at `hitAt`, counts hits, sets `LastEvent` and shows an amber flash.
  Loops repeat until Stop. The robot root scale is `0.8 * mech.Height / 3.6` on the bay plate.
- `IronholdKit.RosterAttack` now parses `event`, `ability`, `timing`, `hitbox`, `fps` and `loop` for all 460
  attack rows. `GarageSceneBuilder` adds `Moveen Mech Rig` with the `Moveen Robot` prefab child, assigns
  `GarageRobotMat`, `GarageRobotArmorMat` and `GarageAttackFxMat`, sets the Mech layer and Ground layerMask.
  `GarageUI` adds the attack panel. `GarageSelfTest` has a new menu `Breachline > Run Garage Self Test`
  (runs the checks without closing the editor).
- Checks run on the PC editor: script compile 0 errors; `Breachline > Build Garage Scene` rebuilt
  `Assets/Scenes/Garage.unity` (rig present, robot scale 0.756 for Knucklebox, Standard material);
  self-test menu: `GARAGE ALL PASS 149/149`, 0 failures, all 460 loops fire their hit event
  (arm 310, leg 72, body 78). Play mode: rig built, Knucklebox with 10 loops, HUD read
  `PISTON JAB / ATTACK 01 / 10`; Piston Jab went WINDUP -> ACTIVE -> hit 1 (`CreateAbility`, frame 7,
  0.23 s), right arm raised and punched forward, hit flash shown; stopped clean and back to IDLE.
- Viewed: Game view screenshots of the idle robot and the Piston Jab active pose (`Temp/garage-rig-*.png`).
  Not viewed: the attack panel at full width, the leg IK kick in a screenshot, the other 45 mechs and the
  remaining attacks in motion; no `GarageSelfTest.Run` batch run (it calls `EditorApplication.Exit`).
- Still open from the Ironhold handoff: Union Crawler hub, T51 licence.

## Ironhold ring level built (30 Dec 2026)

- New scene `Assets/Scenes/IronholdRing.unity`, built by `Breachline > Build Ironhold Ring Scene`
  (open it from `Assets/Scenes`; it is not in Build Settings). Data: `Assets/StreamingAssets/data/ironhold-ring.json`
  (10 rooms, 10 connections, 18 mechs, 10 zone lights, 12 camera presets, spawn at (0, 0, 12) yaw 180).
- Layout: The Pit, Bay Ring & Belt (round hall, radius 22.5 m), Arena Doors, Gallery & Mech Display,
  Construction, Maintenance, Staging Hall, Practice Lane, Armory Workshop, Warehouse. 8 door corridors,
  1 hall and the entrance stairs (5 steps down to the exterior yard at y -0.55). Walls 6 m high, 0.45 m
  thick, door headers at 5.3 m. Round hall walls are 72 arc segments with gaps at doors 1, 5 and 6.
- Mechs: 18 Ironhold kit mechs at the reference positions and target heights, with own material assets
  (`IronholdRingMechMat_*.mat`). The 4 gallery mechs stand in glass display cases on plinths.
- Walk controller `Assets/Scripts/Ironhold/IronholdRingWalk.cs` on `Ring Walk`: WASD, Shift run (8 m/s),
  hold right mouse and drag to look, `C` toggles the preset camera, `[` and `]` cycle the 12 cameras, and
  an OnGUI HUD shows the area name. `inputEnabled` and `externalMove` drive the walk in checks.
- Rebuild: menu `Breachline > Build Ironhold Ring Scene` (log `[IronholdRing] IRONHOLD RING SCENE BUILT ...`).
  Check: menu `Breachline > Run Ironhold Ring Self Test` (log `[IronholdRingTest] IRONHOLD RING ALL PASS 52/52`).
- Checks run: build log objects=1164, 18/18 mechs; self-test 52/52 PASS, 0 console errors. Play mode:
  spawn grounded in THE PIT, walked forward 31 m to the south wall, preset camera on/off and cycling
  (Top-down, Overview, Warehouse wrap) work, then walked through door 1 into BAY RING & BELT and stopped
  at the round wall (z -69.63). No console errors after stop.
- Not viewed: no screenshot or visual review of the scene; the look, sign sizes and prop placement are
  unseen. The stairs and the other 8 doors were checked by ray casts in the self-test, not walked by hand.

## Garage scene rebuilt with the Ironhold kit (30 Dec 2026)

- Item 1 of the Ironhold handoff is finished on the PC: ran `Breachline > Build Garage Scene` in the open
  editor. Log: `[Breachline] GARAGE SCENE BUILT Assets/Scenes/Garage.unity roster=46 kitParts=374`.
- `Garage.unity` now holds `GarageRoot`, `GarageUI` and the `Ironhold Mech` child with `IronholdMechView`
  (no `Box Mech`). It is saved clean and left open in the editor.
- Checks: ran the five `GarageSelfTest` check groups (model, bench and blueprint, repair, test keys,
  scene) in the editor: 0 failed, 0 console errors. The batch `GarageSelfTest.Run` entry point was
  not run because it calls `EditorApplication.Exit`.
- Not viewed: the Garage was not looked at in Play mode or in a screenshot. Open the Garage scene in
  Play mode once to check the Ironhold mech and the roster picker.
- Still open from the Ironhold handoff: Union Crawler hub, T51 licence. Item 2 is done (see the section
  above).

## MoveenSquad fixes: arms, knockback, facing, ladder climb (30 Dec 2026)

- Bot arms: `BasicBotIdle` is rewritten to pose the bones in the bot-root right / up / forward frame.
  The old code rotated about bone axes and `Arm0.L` local X points down, so the arms barely moved.
  T-pose arms now lower to the sides (`armDownDegrees` 78), the arms swing while walking and the
  head and chest sway. Climb mode raises the arms and alternates hand reach and knee lift
  (`SetClimbing`, `ClimbBlend`, `HandL`).
- Ladder climb: `PilotController.ClimbBot` pulls the bot up in 0.45 m steps with a short pause at the
  end of each pull, and the bot faces the mech while it climbs.
- Facing: the bot and the mech turn to face the move direction before they move; motion scales with
  `Clamp01(dot(forward, move))`, so they never slide backwards or sideways. `mechTurnSpeed` is
  220 deg/s and `[System.NonSerialized]`: the prefab stored a stale 80 that overrode the code value.
- Knockback: on foot, when `MoveenUnit.BridgeHealth` drops, `PilotController` pushes the bot 2.5 m
  over 0.25 s away from the enemy `MoveenUnit` that targets it (`IsKnockedBack`). Emerald AI knockback
  is not used (`GuardMeleeAbility` has no knockback block).
- Self-test: ladder spots set the bot facing the mech; two new climb checks (companion, enemy: climb
  pose 1.00, hand moved 1.24-1.47 m, facing the mech 355/358 and 394/445 frames) and a knockback check
  after the enemy attack (moved 2.3 m, away 2.3 m). Result: 31/31 ALL PASS, zero console errors
  (`Temp/moveen-squad-result.txt`).
- Not viewed: these are self-test numbers; the arm and climb poses were not looked at in play mode.

## MoveenSquad: all mechs boardable, NavMesh in the level (30 Dec 2026)

- Every mech in `MoveenSquad.unity` is a parkable mech: the companion (`Mech_Lvl2`) and enemy (`Mech_Lvl3`) unit
  roots now carry `MechPilotable` + a disabled `CharacterController` (`MoveenEmeraldBuilder.ConfigureEmeraldUnit`).
  All three mechs start parked (crouched, cockpit open, ladder out); the bot starts out of boarding range
  (5.5 / 5.7 / 20.0 m) and must walk to one.
- The companion and enemy Emerald AI is suspended while its mech is parked or piloted (`MoveenUnit.SuspendAi`:
  NavMeshAgent off + every `Emerald*` component off) and resumes on dismount (`MoveenUnit.ResumeAi`). The pause
  is 0.25 s after scene start (`MechPilotable.SuspendAiSoon`) so the Emerald `Start` and 0.1 s setup calls run
  first. When the pilot dismounts, the mech parks while the bot climbs down, then `MechPilotable.WakeAiOwner`
  stands it up and hands it back to the AI (state `Active`).
- Dismount: the bot is never hidden. It steps out onto the ladder top, rides it down as the mech crouches and
  the ladder slides out, then climbs to the foot and steps clear (`PilotController.DismountRoutine`). Self-test
  checks that no bot renderer is off and the height goes down; stills `Screenshots/dismount-1..5-*.png`.
- NavMesh in the level: the scene has a `Nav Mesh` object with `NavMeshSurface` (AI Navigation package) that
  loads `Assets/Scenes/MoveenSquad_NavMesh.asset` (baked by the builder over Ground/Wall/Cover/Door, 76
  vertices, 60 x 20 x 60 bounds). The bake uses the new `Mech` NavMesh agent type (radius 1.0, height 5.5,
  climb 0.5, slope 45; added to `ProjectSettings/NavMeshAreas.asset` on first build) and the companion/enemy
  `NavMeshAgent`s use that type (`agentTypeID`). `MoveenNavMesh` stays only as a runtime fallback.
- `MoveenPlayerController.cs` (and its .meta) is deleted: nothing used it since the bot became the player.
- Check: `MoveenSquadSelfTest` 28/28 ALL PASS, zero console warnings or errors (result in
  `Temp/moveen-squad-result.txt`). Self-test object off: play runs with zero errors and the dismount stills were
  taken there.

## MoveenSquad NavMesh bootstrap (29 Dec 2026)

- The scene builds its NavMesh at start: `Assets/Scripts/Ai/MoveenNavMesh.cs` on the `Nav Mesh Bootstrap` scene
  object (`[DefaultExecutionOrder(-1000)]`, builds in `Awake`; bounds 60 x 20 x 60, radius 1.0, height 5.5).
  `MoveenSquadSelfTest` no longer builds it; `Ensure()` is only a fallback. The scene works with the self-test off.
- `Moveen_Player.prefab` (the parked mech) is now on the Mech layer (13), not Default (0): Emerald AI's detection
  mask is Default | Character, and on layer 0 the mech was taken for a target without health, which threw
  `NullReferenceException` in `EmeraldDetection.LineOfSightTargetsDistanceCheck` every frame and stopped AI
  detection. The mech still collides with the bot and the units on layer 13.
- Dismount landing point moved to 0.8 m in front of the ladder foot (clears the parked box); self-test margin is
  `outDist > 1.3 m`.
- Check: self-test on -> 19/19 ALL PASS, zero console warnings or errors. Self-test object off -> `NavMesh built:
  sources=3`, 76 vertices, companion and enemy `isOnNavMesh=True`, companion follows the bot, enemy patrols, zero
  errors; `Screenshots/nav-no-selftest.png`; decision row 82.
- Note: `Editor.log` grew very large today from the error spam before this fix; it can be deleted when Unity is closed.

## Basic bot pilots the mech (29 Dec 2026)

- The player now controls the Sci-Fi Robots Bundle basic bot `Engie` on foot: `Assets/Prefabs/Player_Bot.prefab`
  (CharacterController, `PilotController`, `BasicBotIdle` idle sway + walk swing, Emerald AI player bridge,
  Player faction, `MoveenUnit` role Player). WASD walks, Space jumps, E boards a parked mech at its ladder.
- `Assets/Prefabs/Moveen_Player.prefab` is the parkable Lvl1 mech (`MechPilotable`): **Parked** = crouched
  (`MechPose`), cockpit lid open (`Cockpit_CTRL`), boarding ladder out (`MechLadder`, built in code);
  **Piloted** = stands, lid closed, ladder in, driven by the bot with WASD; E dismounts and parks it again.
  The bot climbs the ladder, hops into the cockpit, hides and docks (parented to the mech), then climbs down.
- Base mechs now use lidded pack cockpits: Lvl1 `Cockpit_Shuttle`, Lvl2 `Cockpit_Rhino`, Lvl3 `Cockpit_Roadhog`
  (the `Cockpit_Humanoid_*` heads have no lid; the open/close clips drive `Cockpit_Base/Cockpit_Lid`).
  Yard bots are now Catherine, Paperman and Robert.
- New scripts: `Assets/Scripts/Ai/MechPose.cs`, `MechLadder.cs`, `MechPilotable.cs`, `PilotController.cs`;
  changed: `MechBody.cs` (`StopAnimation`), `BasicBotIdle.cs` (walk swing), `MoveenEmeraldBuilder.cs`,
  `MoveenSquadSelfTest.cs`. `MoveenPlayerController.cs` was removed (unused).
- Check: `MoveenSquadSelfTest` in play mode -> 19/19 ALL PASS (`Temp/moveen-squad-result.txt`): parked state,
  board / climb / dock, stand up (lid closed, ladder in, crouch cleared), drive (Run state), dismount and park
  again, plus the earlier Emerald AI, patrol, attack, follow and fight checks. Stills: `Screenshots/play-1-parked.png`,
  `play-3-cockpit.png`, `play-5-climbing.png`, `play-6-piloted-front.png`, `play-8-dismounting.png`,
  `play-9-after-dismount.png`, `play-10-parked-again.png`; decision row 81.
- Not checked: real keyboard/mouse play by hand (the self-test drives `PilotController` with `Teleport`,
  `TryBoard`, `TryDismount` and `externalMove`); the companion and enemy mechs are not boardable yet; a docked
  pilot is out of melee reach (the cockpit sits above the enemy's 2 m melee range).

## Moveen squad mech pass (29 Dec 2026)

- `MoveenSquad.unity` robot bodies are now Mech Constructor Humanoids instead of the 2 leg Moveen robot:
  base prefabs `Assets/Prefabs/Mechs/Mech_Lvl1/2/3.prefab` (body + mounted cockpit + backpack; Lvl3 has the
  minigun on its right forearm), humanoid controller `Assets/Ai/MechHumanoid.controller` (Idle/Walk/Run/Attack
  from the pack walker clips), role materials `MechPlayerMat` (yellow), `MechCompanionMat` (blue),
  `MechEnemyMat` (red), driver `Assets/Scripts/Ai/MechBody.cs`. Player = Lvl1, companion = Lvl2, enemy = Lvl3.
- The four Sci-Fi Robots Bundle bots (Catherine, Engie, Paperman, Robert) stand on the right side as
  `Yard Bots` with `BasicBotIdle` (the bundle has no clips).
- Rebuild: menu `Breachline/Build Moveen Squad Scene` in the open Editor (or `MoveenEmeraldBuilder.BuildAll`).
- Check: `MoveenSquadSelfTest` in play mode -> 12/12 ALL PASS (`Temp/moveen-squad-result.txt`), including
  the companion walk state and foot-bone movement. Stills: `Screenshots/moven-*.png`; decision rows 79-80.
- Not checked: player and enemy combat animation in motion beyond the state machine (Attack trigger is wired
  to the Emerald AI combat target); the Yard Bots are decorative only.
## Ironhold mech kit and 46 roster mechs in the Garage (29 Dec 2026, chat `bcb045b224925db0a336b4ea`)

- Item 1 of the reference docs: the Garage configurator now shows the Ironhold mech kit and a picker for the 46 roster mechs. Decision row 82; T11 and T51 updated; chat index row for `ironhold-3d-ring` set to Partly merged.
- Data: [mech-kit.json](https://github.com/teretzdev/sable-wake/blob/main/Assets/StreamingAssets/data/mech-kit.json) (374 parts) and [mech-roster.json](https://github.com/teretzdev/sable-wake/blob/main/Assets/StreamingAssets/data/mech-roster.json) (46 roster mechs, 460 attacks), written by [export-unity-mech-kit.mjs](https://github.com/teretzdev/sable-wake/blob/main/scripts/export-unity-mech-kit.mjs).
- Code: [IronholdKit.cs](https://github.com/teretzdev/sable-wake/blob/main/Assets/Scripts/Garage/IronholdKit.cs), [IronholdMechView.cs](https://github.com/teretzdev/sable-wake/blob/main/Assets/Scripts/Garage/IronholdMechView.cs), [RosterCatalog.cs](https://github.com/teretzdev/sable-wake/blob/main/Assets/Scripts/Garage/RosterCatalog.cs), [MiniJson.cs](https://github.com/teretzdev/sable-wake/blob/main/Assets/Scripts/Data/MiniJson.cs), [GarageUI.cs](https://github.com/teretzdev/sable-wake/blob/main/Assets/Scripts/UI/GarageUI.cs), [GarageSceneBuilder.cs](https://github.com/teretzdev/sable-wake/blob/main/Assets/Editor/GarageSceneBuilder.cs), [SceneCaptureTool.cs](https://github.com/teretzdev/sable-wake/blob/main/Assets/Editor/SceneCaptureTool.cs), [GarageSelfTest.cs](https://github.com/teretzdev/sable-wake/blob/main/Assets/Editor/GarageSelfTest.cs).
- Checks run: `node scripts/export-unity-mech-kit.mjs` (10 export checks OK); dotnet 8 stub harness in `Temp/ironhold-check/` (not committed): 33 checks PASS, `IRONHOLD ALL PASS`, all 46 mechs build (1,296 to 6,760 vertices, 7 to 12 submeshes); `dotnet build -p:DefineConstants=UNITY_WEBGL` on the harness: 0 errors.
- NOT checked: there is no Unity Editor in the VM and the PC Unity MCP was offline. Unity did not compile `GarageUI.cs`, `IronholdKit.cs`, `IronholdMechView.cs`, `RosterCatalog.cs`, `GarageSceneBuilder.cs`, `SceneCaptureTool.cs` or `GarageSelfTest.cs`. Nothing was viewed in Unity or in a browser. `Garage.unity` is still the old 8-box scene; rebuild it on the PC with **Breachline > Build Garage Scene**, or run `GarageSelfTest.Run` (it calls the builder first).
- Handoff bundle (conversation record, data, generator sources, configurator code, link list): [handoff/2026-12-29/](https://github.com/teretzdev/sable-wake/tree/main/handoff/2026-12-29). Zip: [sable-wake-handoff-2026-12-29.zip](https://github.com/teretzdev/sable-wake/raw/main/handoff/sable-wake-handoff-2026-12-29.zip).
- Next: the Union Crawler hub. Item 2 (Moveen `2 leg robot` rig + 460 attack loops) is done (section at the top); the Ironhold ring level is built.

## Scrapyard Circuit build pass (27 Dec 2026, chat `7f2dd0103870ed9a7877df8a`)

- Design doc gaps closed in `docs/reference/scrapyard-circuit/design` (parts 1-8 + assembled, 1,396 lines): raid wording, quit rule, Variant 3 priority, `saveVersion: 1`, Esc pause menu.
- New code: Arena (T13), Save store (T14), Raid loop (T21), Raid enemies (T22), 7 raid maps (T23), content depth T30-T34. See `planning/33-scrapyard-build-pass.md`.
- Checks: dotnet 8 harness - RulesSelfTest 172 PASS, ArenaSelfTest 64 PASS, RaidLoopSelfTest 75 PASS, RaidMap and Content harness pass; economy simulation numbers recorded (decision row 67).
- NOT compiled or run in Unity (no Editor here). Open gaps are listed in `planning/33-scrapyard-build-pass.md`.
- Decisions rows 62-68 (renumbered in the merge into `main`; they were 56-62 on the branch).
- Follow-up (same day): loose crates, exfil pad colours (rolled types) and Goblin Town trader stalls are wired in `RaidMission.cs` / `RaidActions.cs` / `TraderStall.cs` / `RaidBootstrap.cs`. Set `RaidBootstrap.mapKey = "goblin-town"` on the Raid scene to run the 2 trader stalls. Still not compiled or run in Unity.
- Follow-up (28 Dec 2026): no-wager arena option (decision row 69). `CanEnter`, `TryEnterArena` and `ApplyArenaResult` take `wager = false`; `LeagueUI` passes its wager toggle into the entry; `ArenaSession.WagerOn` carries the choice to `ArenaMatch`; `GarageModel` takes the option. Harness: RulesSelfTest 177 PASS, ArenaSelfTest 74 PASS. Still not compiled or run in Unity; `LeagueUI` is not wired into a scene yet.
- Follow-up (28 Dec 2026): Garage screens wired (decision row 70): `LeagueUI` (league buttons), `LoadoutUI` and `CraftUI` open over the Garage; `TraderUI` stays raid-only from Goblin Town stalls. New Garage raid button (`GarageModel.RaidBlock`, loads `Raid`); New Game adds Pistol C + Armor Plate C (`SaveRules.StarterGear`); the raid brings the loadout's picked cards (`RaidBringIn.BringLoadoutCards`). Harness: RulesSelfTest 179 PASS, ArenaSelfTest 74 PASS. Still not compiled or run in Unity.
- Merged into `main` on 29 Dec 2026 (`a95a568`), together with the town guard paths, puddles and Junkyard fixes on `main`. Decision rows renumbered 62-70.
- Follow-up (29 Dec 2026): raid loadout enters the raid (decision row 71). New `RaidLoadoutRules.Prepare` / `AddKitToHaul` in `RaidActions.cs`; `RaidMission` calls `Prepare` at start and `CommitExfil` now returns worn and fitted gear. Harness: 14 `LoadoutChecks` PASS (`RAID LOOP LOADOUT ALL PASS`). Not compiled or run in Unity; HP, weapon-in-hand, medkit, grenade and shield effects are still not wired into the raid view.

- Merge (29 Dec 2026): `freebuff/unity-desktop` (`09e73dd`) merged into `main`. Unity side: the desktop raid slice moved to namespace `Breachline.Depot` (`DepotBootstrap`, `DepotRaidAi`, `RaidRules`, `RaidData`), plus `Depot.unity` / `RaidSelfTest`, the raid kit model, streaming data, `Breachline.Runtime.asmdef` and the web-build package. Web side: main web game kept; the desktop net/camp TS files are parked in `reference/unity-desktop-web/`. `npm run build` passes. Unity compile and tests are not run yet on the merged tree.

## Links and ids

- Repo: https://github.com/teretzdev/sable-wake
- Main: https://github.com/teretzdev/sable-wake/tree/main — `origin/main` at `9eac211` (28 Dec 2026); Junkyard fix on `main`
- Chat id: `653e47ef-87a6-422e-a5ee-21c323a37863`
- Chat id (Ironhold Garage pass, 29 Dec 2026): `bcb045b224925db0a336b4ea`
- Session note: `.session/sessions/s-20261226-1422-b7e4.md`
- Session note (Ironhold Garage pass): `.session/sessions/s-20261229-2030-ironhold.md`
- Unity: 6000.3.22f1, Built-in pipeline, Unity CLI 1.4.0

## This conversation (26 Dec 2026)

1. Saved account skill `sable-map-layout` and made it the default map layout skill for this
   project (`AGENTS.md` section 2, decision row 38, commit `6dbe71a`).
2. Planned the Mecha Depot raid (T20) with that skill and gave the six-axis scorecard:
   Flow 4, Cover 4, Spacing 5, Risk/reward 3, Readability 4, Clock 5. Worst paper route about
   2:11 inside 18:00. Plan is decision row 39 (`b703c96`).
3. Built the T20 scene from the plan: `Assets/Editor/RaidSceneBuilder.cs`,
   `Assets/Scripts/Raid/RaidBootstrap.cs`, `Assets/Scenes/Raid.unity`, 34 `Raid*Mat` materials,
   runtime NavMesh with the built-in AI module (commit `8865c6b`).
   - Headless rebuild check: `RAID SCENE CHECKS PASS bays=12 skins=60 minSpotGap=18.6 exfils=3
     spawns=12 crates=10 gapCover=12 innerCover=12 wallCover=40`, then `RAID SCENE BUILT`,
     then `Exiting batchmode successfully`.
   - T20 set to `done` in `TASKS.md`; result logged as row 40.
4. Switched back to `main`, rewrote this handoff, saved the handoff fields as a default for
   every project (account skill `session-handoff`, rule row 55).

## Junkyard fix (27-28 Dec 2026)

### `2e7fcf3` on `main` (pushed by the previous agent; now under `26c54f5` and 8 commits later)

`215a3d6` (the first Junkyard push) had 11 C# files, 8 mesh `.asset` files and 5 `.mat` files.
`2e7fcf3` then fixed:

- **Compile error:** `Assets/Junkyard/JunkyardSceneChain.cs` pointed at `ArenaMatchManager` and
  `MatchPhase`, which do not exist. The chain now advances by ContextMenu (Junkyard to Garage
  to Arena to Raids). `ArenaMatchManager`/`MatchPhase` have 0 refs.
- **Pink materials:** the 5 `Assets/Materials/Junkyard/*.mat` files used the URP Lit shader.
  All 5 now use the Built-in Standard shader (GUID `168f5226e495f434b900ae1c334b1369`).
- **Orphan meta:** deleted `Assets/Junkyard/JunkyardApplyJunkMeshes.cs.meta` (no `.cs`).
- **Scene:** `Assets/Scenes/Junkyard.unity` now holds the `LLMController.Junkyard` scene.
  Added `Assets/Scenes/arena_a.unity` and `warehouse_garages.unity` (with metas) so the
  chain scene names resolve.

### `9eac211` on `main` (pushed 28 Dec 2026; `3711ff9` rebased onto `26c54f5`)

Fix on top of `2e7fcf3`:

- Removed the placeholder `AddBoxVerts(...)` stub in `Assets/Editor/JunkyardProceduralMeshes.cs`.
  It duplicated the real helper and stopped compilation (error CS8635).
- Changed `Assets/Editor/JunkyardMaterialSetup.cs` to load `Assets/Shaders/SableSurface.shader`
  (Built-in) and rebuilt the 5 `Assets/Materials/Junkyard/*.mat` files with it.
- Pointed `Assets/Junkyard/Editor/JunkyardSceneBuilder.cs` to
  `Assets/Scenes/JunkyardPrototype.unity` and menu `LLM Controller/Build Junkyard Prototype Scene`,
  so the prototype builder cannot overwrite the official scene.
- Restored the official T12 scene `Assets/Scenes/Junkyard.unity`; `2e7fcf3` had replaced it
  with the prototype scene. Generated `Assets/Scenes/JunkyardPrototype.unity` for the
  `LLMController.Junkyard` runtime.
- Added missing folder metas `Assets/Junkyard.meta` and `Assets/Materials/Junkyard.meta`.
- Checks: headless run compiles with no `error CS` and ends `Exiting batchmode successfully`;
  `Breachline.EditorTools.JunkyardSelfTest.Run` prints 105 PASS and `JUNKYARD ALL PASS`.
- Choice (row 61): the official `Breachline.Junkyard` system is canonical
  (`Assets/Scripts/Junkyard`, `Assets/Editor/JunkyardSceneBuilder.cs`,
  `Assets/Scenes/Junkyard.unity` in Build Settings). The `LLMController.Junkyard` prototype
  is kept only as `Assets/Scenes/JunkyardPrototype.unity` and is not in Build Settings.
  Its `JunkyardSceneChain` stays with the prototype; it is not in the main flow.
- Open: the two Junkyard systems still coexist in the code tree; `Assets/Scenes/arena_a.unity`
  and `warehouse_garages.unity` are unused copies added by `2e7fcf3`; the prototype scene
  was not played. Remove the prototype files later if the team wants one system only.
- Counts: `215a3d6` added 8 mesh assets and 5 materials, not 48/48.
- Unity compile of `3711ff9` was checked by headless run; `2e7fcf3` alone was checked by static
  inspection only. The rebased commit `9eac211` was checked again by headless run.

## Earlier in this chat (same session)

- Graphics pass 1 and 2: `Sable/Sky`, `Sable/Grade`, `Sable/Surface`, `Sable/Hazard` shaders,
  `SableLookBuilder` helpers, `SableAtmosphere`, reflection cubemap, new dressing in Garage,
  Junkyard and MainMenu.
- Junkyard cover layout with `sable-map-layout` (5 gap walls, 6 pad blocks), truck cab trim
  fix, cover collision in `JunkyardModel.MovePlayer`, `JunkyardLayoutSelfTest`.
- UI restyle, main menu, pause menu, confirm dialog, top nav bar, keyboard focus, Junkyard mech
  mount, save fix (rows 31, 32, 44-53).
- WebGL walk in headless Chrome (34 shots, 0 console exceptions); evidence in
  `artifacts/unity-graphics/walk3/`.
- `teretzdev/worldsmith-planner` copied in as reference only (row 54).

## Task list (`TASKS.md`)

Done: T00 baseline, T01 data, T02 core rules, T11 Garage, T12 Junkyard, T20 Mecha Depot scene,
T41 HUD and menus.

Next open tasks, in the order of the phases:

- **T21** raid loop: mission roll, doors and cards, holds, vault alarm, loot tables, 8-slot bag,
  3 exfil types, clock events, briefing, HUD. Owns `RaidMission.cs`, `RaidActions.cs`, `RaidHud.cs`.
- **T22** raid enemies, AI and weapons (needs Emerald AI copied in after user confirm).
- **T23** the other six raid maps and traits.
- **T03** collider helpers and physics self-test (`WorldBuild` `Cyl`/`Mesh`/`Part`, `WorldPhysics`).
- **T10** player controller and camera; **T13** Arena; **T14** save and load integration.
- **T24** network and session flow; **T30-T34** content depth; **T40** WebGL build; **T42**
  audio and minimap; **T50** playtests; **T51** licence check.

## Resources

- Rules and spec: `AGENTS.md`, `TASKS.md`, `planning/` (`Game_Overview.md`,
  `Game Design Document.md`, `Raid.md`, `Maps.md`, `LootTables.md`, `SaveSystem.md`, ...).
- Decisions: `planning/32-decisions-log.md` rows 1-56.
- Raid scene: `Assets/Editor/RaidSceneBuilder.cs`, `Assets/Scripts/Raid/RaidBootstrap.cs`,
  `Assets/Scenes/Raid.unity`, `Assets/StreamingAssets/data/raid-maps.json`.
  Rebuild: `NODE_OPTIONS= unity run . -- -nographics -executeMethod
  Breachline.EditorTools.RaidSceneBuilder.Build -logFile Temp/raid-build.log`.
- Layout audit and walk evidence: `artifacts/unity-graphics/map-audit.md`,
  `artifacts/unity-graphics/walk3/`, `artifacts/unity-graphics/final-evidence.md`.
- Reference copies (reference only, no code used): `planning/reference/` including
  `worldsmith-planner/` (upstream https://github.com/teretzdev/worldsmith-planner @ `a2166c30`).
- Account skills: `sable-map-layout` (default map layout), `session-handoff` (default handoff
  fields for every project).
- Self-tests: `Assets/Editor/RulesSelfTest.cs`, `DataSelfTest.cs`, `GarageSelfTest.cs`,
  `JunkyardSelfTest.cs`, `JunkyardLayoutSelfTest.cs`, `UISelfTest.cs`.

## Checks run

| Check | Command | Result |
|---|---|---|
| T20 scene rebuild | `NODE_OPTIONS= unity run . -- -nographics -executeMethod Breachline.EditorTools.RaidSceneBuilder.Build -logFile Temp/raid-build.log` | pass: `RAID SCENE CHECKS PASS ...`, `RAID SCENE BUILT`, `Exiting batchmode successfully`, exit 0 |
| Self-tests after the `main` merge | `-executeMethod Breachline.EditorTools.<X>SelfTest.Run` | pass, 0 FAIL: Rules 172, Data 78, Garage 100, Junkyard 104, Layout 10, UI 116 PASS |
| WebGL build (before merge) | `unity build --target WebGL --execute-method Breachline.EditorTools.BuildScript.BuildWebGL` | OK |
| WebGL walk | `node walk3.mjs` | 34 shots, 0 console exceptions; open items below |
| worldsmith-planner reference copy | `python -m pytest -q planning/reference/worldsmith-planner/tests` | 7 passed |

## Not checked (open)

- T20: not run in play mode or browser; runtime NavMesh bake (`RaidBootstrap.BakeNavMesh`) has
  not run; no guards AI (T22), no raid loop (T21), no raycast cover check; `Raid.unity` is not
  in Build Settings; player has no movement script (T10); camera is a fixed overview.
- WebGL walk open items: mount not completed (pilot undershot the mech), New Game confirm not
  reached, Garage pause / Quit confirm / leave confirm not tested, nav-confirm Enter-on-Cancel
  bug not fixed (cause is a guess).
- Rebuild WebGL from current HEAD before the next walk (T40).
- Truck wheels C/D sit outside the body on the east side (left as-is).
- Licence check for reference copies and Emerald AI (T51).
- Not played by hand: UI and graphics looked at through captures only.

## How to continue

1. Read `AGENTS.md`, `TASKS.md`, and this file.
2. Pick one open task (T21 is the suggested next step) and branch `agent/<task-id>-<short-name>`.
3. After the work, update `TASKS.md`, add a decision row for any new choice, update this
   handoff, and commit on the branch (do not push unless asked).

## MechForge GLB import and runtime mech loader (31 Dec 2026)

- GLB format verified: all 150 MechForge assets ship as `.glb` (glTF 2.0 binary).
- Import check: `Breachline/Check Mech Forge Import` against `MECH_VANGUARD_01`, `MOD_GAUNTLET_04`, `ATT_BACKPACK_01`, `FX_SHIELD_01` — all loaded and rendered; `report.json` and render tiles in `Screenshots/mechforge-check/`.
- RefitBay scene: `BuildImportedMech()` in `Assets/Editor/RefitBaySceneBuilder.cs` instantiates `MECH_VANGUARD_01.glb` as a display model at (-4.6, 0, 14), rotated 180°, colliders stripped. Scene rebuilt: 1363 objects, 0 errors. Self-test: `REFIT BAY ALL PASS 41/41`.
- Runtime loader: new `Assets/Scripts/RefitBay/MechLoader.cs` uses glTFast (`com.unity.cloud.gltfast`) for runtime GLB loading and swapping. `Breachline.Runtime.asmdef` updated to reference `glTFast`.
- GLBs stored at: `Assets/MechForgeCheck/Models/` (5 verified: `MECH_VANGUARD_01.glb`, `MOD_GAUNTLET_04.glb`, `ATT_BACKPACK_01.glb`, `FX_SHIELD_01.glb`, `constructor_bot.glb`).
- Repo: https://github.com/teretzdev/sable-wake (main, latest commit includes MechLoader + asmdef + scene builder changes).

## Refit Bay walk-around scene in Unity (31 Dec 2026)

- New scene `Assets/Scenes/RefitBay.unity` remakes the upgraded web Refit bay walk-around
  (`mech-kit.html`) in Unity. Rebuild: `Sable-Wake > Build Refit Bay Scene`
  (`Assets/Editor/RefitBaySceneBuilder.cs` plus `RefitBayKit.cs`, `RefitBayYard.cs`, `RefitBayBay.cs`,
  `RefitBayProps.cs`, `RefitBayPropsEast.cs`, `RefitBayTruck.cs`). It holds the yard, the IRONHOLD
  MECHA DEPOT facade, open bay 01 with racks, lockers, bench and service pad, hauler 04, containers,
  drums, barriers and the ring robot on its overhead track.
- Runtime `Assets/Scripts/RefitBay/RefitBayWalk.cs` on `Pilot`: W A S D walk, Shift run, left-drag
  look, wheel zoom, gait swing. The bay mech walks from the hauler to the service pad and turns to
  the bay door. The ring trolley circles the track and its saw spins. OnGUI HUD: title plate, hint
  pill, bay card in the bay zone, hauler card near the truck.
- The HUD starts 52 px from the top so the 40 px `SableNav` bar does not cover it.
- Signs use `Assets/Shaders/SableSign.shader` (`Sable/Sign`, material `RefitBaySignMat.mat`): it is
  depth-tested, so walls and props hide signs behind them.
- Yard concrete, marking paint and glow emission are tuned for the `SableGrade` pass: the edit-mode
  camera view has no grade, so the Play mode look is the one that counts.
- Fixed `WorldBuild.Cylinder()`: vertex and normal arrays were `ring * 4` and threw
  IndexOutOfRangeException on every `WorldBuild.Cyl` call; now `ring * 6`.
- Checks run: `Sable-Wake > Run Refit Bay Self Test` -> `REFIT BAY ALL PASS 41/41`. Play mode: walk
  speed, wall and rack collisions, mech walk incoming -> atBay, ring trolley and saw motion, camera
  collision, HUD seen at start and in the bay zone (screenshots in `Screenshots/refitbay/`).
- Not checked by hand: mouse drag, wheel and real key presses (moved with the `externalMove` /
  `externalRun` hooks). The hauler card was not captured on screen. A new HUD capture after the 52 px
  shift was not taken: another session had the editor on the MoveenSquad scene at that time.

## Freebuff conversation data extracted to repo (01 Jan 2027)

- Full conversation content extracted from four Freebuff Desktop databases on this machine and added
  to `planning/freebuff-conversations/`:
  - `README.md` — overview of the four conversation databases
  - `scan-summary.md` — scan of all 78 databases (4 with data, 74 without)
  - `mechassembly-conversations.md` — 16 threads, 156 messages
  - `tiddy-mountains-conversations.md` — 7 threads, 98 messages
  - `union-walker-conversations.md` — 5 threads, 252 messages
  - `ae35dac9-conversations.md` — 19 threads, 10 messages
- Total: 47 threads, 516 messages across 4 databases.
- Source: `C:/Users/Shadow/.config/freebuff-desktop/projects/<uuid>/desktop-v2.db`
- Local app data only — persists across account switches, but nothing is readable for accounts whose
  conversation data hasn't been written to disk yet.
- Caveats: empty `parts_json` (`[]`) messages appear as `[no text content]`; timestamps are in
  milliseconds since epoch converted to local time; some threads have zero messages.
- Database UUIDs:
  - MechAssembly: `ca678635-9c5c-4985-86b0-9b1a47e079ba-0a4df48f-02bf-448d-8ec3-e9de2dc84a8d`
  - Tiddy Mountains: `4aa38c16-d90e-4ccb-9ac6-d406fb351dc7-7c56cae4-e1e0-4241-bd13-a04acf11ba61`
  - Union Walker: `3ae54dee65b7f49db611c3c6bc52d46df8b7d7407ec14d5e-a2286b72-a719-4650-9fc8-650ed879b7cd`
  - ae35dac9: `ae35dac9c061b139450a10574c4dddcf6e5ecaf8be1a7f57-dc2ef5ee-b47f-4a10-aed2-9d0d66330522`
