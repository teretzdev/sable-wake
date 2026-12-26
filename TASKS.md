# TASKS.md — task board

Work other agents can pick up. Read `AGENTS.md` first. Unity 6000.3.22f1 is the main build target.

## How to claim a task

1. Pick one `open` task.
2. Make a branch: `agent/<task-id>-<short-name>`.
3. Change the row status to `claimed: <your name>`.
4. Touch only the files in the "Owns" column, plus tests and docs your task needs.
5. When done, set the row to `done` with the date and a one-line note. Commit.

Status values: `open` · `claimed: <name>` · `blocked: <reason>` · `done`.

Tasks that do not share a file are safe to do in parallel. Shared files:
`Packages/manifest.json`, `ProjectSettings/*`, `README.md`, `TASKS.md`,
`planning/32-decisions-log.md` and `Assets/Scenes/Main.unity` (rebuilt by script, never edited by
hand). **Only one Unity process can use the project at a time.** Plan headless runs one by one.

**Good first parallel set (rules and data, no Unity lock needed for most of the work):**
T01, T02, T03, T04.

## Phase 0 — Repo baseline

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T00 | Unity baseline: Unity 6000.3.22f1 project at root, Built-in pipeline, `com.unity.pipeline` 1.2.0, `WorldBuild` helper, starter scene built from code, docs on Unity, web starter moved to `reference/web-starter/` | 30, 31 | `Assets/`, `Packages/`, `ProjectSettings/`, docs | headless compile passes; `unity open . --batchmode --until-ready` connects; `Main.unity` built by script | done 2026-12-25 |

## Phase 1 — Data, rules and colliders in Unity

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T01 | Data export: all design tables to `Assets/StreamingAssets/data/*.json` (world, town, shops, jobs, lab, palettes, camp, net, pinball, raid config/map/loot) and a C# loader | 22, 27, 29, 30 | `Assets/StreamingAssets/data/`, `Assets/Scripts/Data/UniverseData.cs`, `Assets/Editor/DataSelfTest.cs` | JSON loads in Editor and WebGL; counts match the docs (8 districts, 8 landmarks, 12 breaches, 3 shops, 2 capers, 8 back doors); self-test passes | done 2026-12-25: 12 JSON files, `UniverseData` (`Load` + WebGL `LoadRoutine`), `DataSelfTest` 55 PASS. WebGL load path is not yet run in a browser build |
| T02 | Core rules in C# (Sable-Wake): parts and mech rating, arena leagues/heat/entry/prize/repair, junkyard node rolls/salvage/crusher/run, raid clock/exfil/cards/alarm/map roll/loot tables, blueprints and bench, save (`saveVersion: 1`) | Game Design Document, Mechanics_and_Parts, Garage, Junkyard, Arena, Raid, LootTables, Blueprints, Maps, SaveSystem | `Assets/Scripts/Rules/*`, `Assets/Editor/RulesSelfTest.cs` | rules match the Sable-Wake planning; self-test prints `ALL PASS` | done 2026-12-26: 172 PASS, `RULES ALL PASS`; rewritten for the new planning |
| T03 | Raid data and rules in C#: 120 × 120 depot map data, loot quotas, exits, spawns, raid clock, bags, old mecha, exit calls, result | 23, 27, 29 | `Assets/Scripts/Data/RaidData.cs`, `Assets/Scripts/Rules/RaidRules.cs`, `Assets/Editor/RaidSelfTest.cs` | counts 60/12/8/3; 24 posts; 6+2 spawns; 5:00 clock; heavy exit 2:00–4:00; hold times; self-test passes | open |
| T04 | Collider helpers and physics self-test: extend `WorldBuild` with `Cyl`, `Mesh`, `Part`; `WorldPhysics.Setup`; layer matrix | 31 | `Assets/Scripts/World/WorldBuild.cs`, `Assets/Scripts/World/WorldPhysics.cs`, `Assets/Editor/ColliderSelfTest.cs` | wall blocks a 0.4 m capsule; doorway passes; cover blocks a shot ray; loot/exit triggers fire; gate collider follows open/closed state; self-test passes | open |

## Phase 2 — Player, town and gates in Unity

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T10 | Player controller and camera: WASD, CharacterController, drag to turn, wheel zoom, V first/third person, gravity and ramps | 12, 27 | `Assets/Scripts/Player/PlayerController.cs` | player walks on Ground and is blocked by Wall, Cover, Door, Mech; replaces `StarterPlayer` | open |
| T11 | Town scene from data: river, bay, Old Bridge (L1), 8 districts, roads and Lantern Ring, 8 landmarks, buildings for Grayhaven, Neon Grid, Marrowhold | 03, 10, 12 | `Assets/Editor/TownSceneBuilder.cs`, `Assets/Scripts/World/TownBuilder.cs` | one shared shape, three skins; L1–L8 present; colliders via `WorldBuild`; scene rebuilt from script | open |
| T12 | Zone skins and day/night: modern day/night, sci-fi night-neon, fantasy dusk; 72-min clock lighting | 10, 12 | `Assets/Scripts/World/ZoneSkins.cs`, `Assets/Scripts/World/DayNight.cs` | three looks match planning/10; 36 light / 36 dark; textures and materials made in code | open |
| T13 | Breach gates: triggers, B01–B12 state lines, 4 s crossing, key recharge, unstable hazards and wards, crew gates, timed hand-off, gate HUD list | 02, 03, 12 | `Assets/Scripts/Breach/BreachGate.cs`, `Assets/Scripts/UI/GateHud.cs` | all 12 gates match planning/03; crossing rules R11–R17 hold; self-test or play check passes | open |
| T14 | Breacher shops UI: Rift & Co., The Gateworks, The Threshold | 04, 12 | `Assets/Scripts/UI/ShopUI.cs` | buy, sell, exchange (10% fee); Wait; rank 1–3; job board; key copies; hints; key recharge | open |
| T15 | Town heat and guards: City Police, Grid Security, Town Watch; patrol, chase, fine, safe shop, cross-zone warrant | 02 (R8, R9, R22, R29–R30), 12 | `Assets/Scripts/Ai/TownGuards.cs`, `Assets/Scripts/Rules/Heat.cs` hooks | chase at heat 3+; 20% fine and shop doorstep safe; patrols fewer at night; warrant in all 3 zones | open |

## Phase 3 — Depot raid in Unity (core loop)

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T20 | Depot raid scene with colliders: ground, walls, gates, cover, loot, exits, old mecha, parked mecha, vents; runtime NavMesh | 27, 29, 31 | `Assets/Editor/RaidSceneBuilder.cs`, `Assets/Scripts/Raid/DepotBootstrap.cs` | built from the JSON map with `WorldBuild`; player CharacterController; guards NavMeshAgent; WebGL keeps physics | open |
| T21 | Raid playable loop: hold-E actions with progress (loot 1 s, board/leave 2 s, start old mecha 30 s, exits 10 s / 25 s), bags, exits, result, R restart, raid HUD | 23, 27 | `Assets/Scripts/Raid/RaidActions.cs`, `Assets/Scripts/UI/RaidHud.cs` | all hold times and call resets follow T03; HUD shows timer, phase, health, bag, prompt; escape keeps loot | open |
| T22 | Raid AI and noise: 24 enemy posts (max 12 active), patrol, investigate noise, sight cone and line of sight, chase, contact damage, noise circles | 23, 27 | `Assets/Scripts/Raid/RaidAi.cs` | guards react to noise and sight; mecha loud, foot quiet; contact damage works | open |
| T23 | Weapon and friendly fire: Depot Pistol (12 damage, 0.35 s, 38 m, 0.75 m half-width, 16 m noise), walls/high cover block, tracers | 23, 29 | `Assets/Scripts/Raid/Weapon.cs` | shot rule shared by host and client; friendly-fire defaults hold; tracers show hits and blocks | open |
| T24 | Humanoid guard prefab + Emerald AI 2025 test scene: code-built bone rig, collider on `Character`, NavMeshAgent, Animator, patrol / investigate / chase / attack | 30 step 1, 31 §4 | `Assets/Scripts/Ai/HumanoidRig.cs`, `Assets/Prefabs/Guard_Humanoid.prefab`, `Assets/Scenes/GuardSelfTest.unity`, `Assets/Editor/GuardPrefabBuilder.cs` | one guard chases and attacks a capsule player in a test scene; headless self-test passes. Needs `Assets/Emerald AI/` copied in first (owned asset; confirm with user) | open |
| T25 | Raid guards use the humanoid prefab; camp, crawler, Garage and stash | 23, 29, 30 | later task files | Depot guards from data use the prefab; prepare screen (kit or mecha + goal); stash; Garage build/take | open |
| T26 | Network approach and session flow: solo, join a friend, PvPvE; two teams of 3; host is server | 23, 29, 30 phase 4 | `Assets/Scripts/Net/*` | one free option chosen (decision logged); room rules, hand-off and host authority work | open |

## Phase 4 — Hinge lab, capers, town life and extras

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T30 | Hinge Hall, Room Dial, three front doors and the Hinge front in town | 12, 13 | `Assets/Editor/HingeSceneBuilder.cs`, `Assets/Scripts/Hinge/*` | Hall starts as Doctor Marrow; dial turns Modern / Sci-fi / Fantasy; doors enter each zone at the Hinge front; staff door returns; hazards off in Hall | open |
| T31 | Map Room, Theatre, Caper 1–2, Mother's vat, Marrow Tonic, Suspicion, back doors, Room Dial Lock | 12, 13, 14, 18-session-summary | `Assets/Scripts/Lab/*`, `Assets/Editor/LabSelfTest.cs` | Capers 1–2 playable; tonic brew/sell/hum; suspicion 0–6 per layer; 8 back doors; lock within 30 s; self-test passes | open |
| T32 | Capers 3–6 and other monsters | 13, 14, 15, 16, 17 | later task files | capers playable with jobs, twists and unlocks | open |
| T33 | Town life NPCs (CIVIL-AI-SYSTEM owned asset) | 10, 21, 22, 30 | later task files | 10 Grayhaven NPCs on schedules and needs; travel on the shared map; 72-min clock drives it | blocked: add CIVIL-AI-SYSTEM first |
| T34 | Moveen procedural animation on the humanoid rig | 30, 31 | blocked | user must add Moveen first; do not write walking animation code before that | blocked: waiting on user |

## Phase 5 — Builds, UI polish, content and checks

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T40 | WebGL build and browser smoke check | 29, 30, 31 | build profile, `Assets/Editor/BuildScript.cs` (if needed) | `unity build --target WebGL .` succeeds; page loads with no console errors; physics colliders are present | open |
| T41 | HUD and overlay system (uGUI), main menu and pause | 30 phase 4, 12 | `Assets/Scripts/UI/*`, `Assets/Editor/UI*.cs` | HUD panels share one style; menus work with keyboard and mouse | open |
| T42 | Audio, minimap, 3D labels and mobile controls | 12 | later task files | features work; frame rate checked on a normal GPU | open |
| T50 | "The Quiet Ledger" mission | 07, 11, 12 | `Assets/Scripts/Mission/*`, data in `Assets/StreamingAssets/data/mission.json` | beats, NPCs and the Broker as in the brief; playtest script passes | open |
| T51 | WorldSmith batch 2 and licence check (W6) | 08, 26 | `planning/08-worldsmith-plan.md`, data tables | NPCs, routines, events, rumours and side quests rewritten in our words; licence noted for every outside asset | open |
| T52 | Playtest rounds and fixes | 05, 16, 17 | playtest notes in `planning/` | runs follow `05`; findings fixed or logged | open |
