# TASKS.md — task board

Work other agents can pick up. Read `AGENTS.md` first. Unity 6000.3.22f1 is the main build target.
The spec is the Sable-Wake planning in `planning/` (`Game_Overview.md`, `Game Design Document.md`,
`Mechanics_and_Parts.md`, `Garage.md`, `Junkyard.md`, `Arena.md`, `Raid.md`, `Maps.md`,
`LootTables.md`, `Blueprints.md`, `SaveSystem.md`).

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

**Good first parallel set:** T01 (data), T03 (collider helpers), T11 (Garage), T20 (raid scene).
Rules and data work can start without the Unity lock; runs of Unity go one by one.

## Phase 0 — Repo baseline

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T00 | Unity baseline: Unity 6000.3.22f1 project at root, Built-in pipeline, `com.unity.pipeline` 1.2.0, `WorldBuild` helper, starter scene built from code, Unity notes, web starter moved to `reference/web-starter/` | Game_Overview, Game Design Document | `Assets/`, `Packages/`, `ProjectSettings/`, docs | headless compile passes; `unity open . --batchmode --until-ready` connects; `Main.unity` built by script | done 2026-12-25 |

## Phase 1 — Data, rules and colliders

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T01 | Data export: Sable-Wake tables to `Assets/StreamingAssets/data/*.json` (parts, weapons, arena leagues, junkyard node tables, loot tables, raid map spots, blueprints, save defaults) and a C# loader. Replace the old Breachline JSON files | Game Design Document, Mechanics_and_Parts, Garage, Junkyard, Arena, Raid, LootTables, Maps, Blueprints, SaveSystem | `Assets/StreamingAssets/data/`, `Assets/Scripts/Data/*`, `Assets/Editor/DataSelfTest.cs` | JSON loads in Editor and WebGL; counts match the docs (6 part slots x 4 tiers, 6 mech weapons, 4 leagues, 4 card types, 12 Mecha Depot spots, 7 raid maps); self-test passes | done 2026-12-26: 78 PASS, `DATA ALL PASS`; 9 JSON files plus `SableData` loader (`Load` for Editor/desktop, `LoadRoutine` for WebGL); old Breachline data removed; WebGL path not run |
| T02 | Core rules in C# (Sable-Wake): parts and mech rating, arena leagues/heat/entry/prize/repair, junkyard node rolls/salvage/crusher/run, raid clock/exfil/cards/alarm/map roll/loot tables, blueprints and bench, save (`saveVersion: 1`) | Game Design Document, Mechanics_and_Parts, Garage, Junkyard, Arena, Raid, LootTables, Blueprints, Maps, SaveSystem | `Assets/Scripts/Rules/*`, `Assets/Editor/RulesSelfTest.cs` | rules match the Sable-Wake planning; self-test prints `ALL PASS` | done 2026-12-26: 172 PASS, `RULES ALL PASS`; rewritten for the new planning |
| T03 | Collider helpers and physics self-test: extend `WorldBuild` with `Cyl`, `Mesh`, `Part`; `WorldPhysics.Setup`; layer matrix for `Ground`, `Wall`, `Cover`, `Door`, `Character`, `Mech`, `Interact`, `Breach`, `Debris` | Mechanics_and_Parts, Maps, Game Design Document | `Assets/Scripts/World/WorldBuild.cs`, `Assets/Scripts/World/WorldPhysics.cs`, `Assets/Editor/ColliderSelfTest.cs` | wall blocks a 0.4 m capsule; doorway passes; cover blocks a shot ray; loot and exit triggers fire; mech boxes use `Character` / `Mech` layers; self-test passes | open |

## Phase 2 — Player, Garage, Junkyard and Arena (Phase A spine)

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T10 | Player controller and camera: on foot (100 HP, 5 m/s, WASD, drag to turn, wheel zoom) and mech movement (legs speed); jump 15 energy 1.6 m, dash 20 energy 8 m in 0.2 s with 1.2 s cooldown; punch 4 m / 1.5 s; fire WeaponL and WeaponR | Junkyard, Arena, Mechanics_and_Parts, Garage | `Assets/Scripts/Player/*` | player walks on Ground and is blocked by Wall, Cover, Door, Mech; jump and dash use the arena numbers; left and right weapons fire with their own heat; replaces `StarterPlayer` | open |
| T11 | Garage scene and UI: box mech built from 6 slots (tier tint grey/green/blue/purple), rating, scrap, fuel cells, repair kits; buttons Junkyard run, league entry (1 fuel, 2 with overdrive), Part bench, Repair when wrecked, New Game; stash and equip | Garage, Mechanics_and_Parts, Arena, Blueprints, SaveSystem | `Assets/Editor/GarageSceneBuilder.cs`, `Assets/Scripts/Garage/*`, `Assets/Scripts/UI/GarageUI.cs` | Garage test checklist passes: starter 6 Common boxes rating 12, equip changes rating, league gates 0/18/28/40, bench 200/250/500, repair 60 scrap or 1 kit, New Game resets | done 2026-12-26: 98 PASS, `GARAGE ALL PASS`; `Garage.unity` built by `GarageSceneBuilder.Build`, checked by `GarageSelfTest.Run`; save write/load is T14 |
| T12 | Junkyard scene and run: 6 sections at x = 10, 35, 60, 85, 110, 135 with 8 junk nodes each, section colors; salvage hold F 2.5 s (2 slots, wreck 4); 8 scavengers in sections 3–6; crusher 90 s cycle (10 s warning, 3 s slam); exit truck 5 s hold; 10:00 clock, 60 s warning; payout | Junkyard, LootTables, Mechanics_and_Parts, SaveSystem | `Assets/Editor/JunkyardSceneBuilder.cs`, `Assets/Scripts/Junkyard/*`, `Assets/Scripts/UI/JunkyardHud.cs` | Junkyard test checklist passes: node vanishes and fills slots, bag full message, crusher slam ends the run, exit truck resets on step out, payout matches rolls, no cheat keys | done 2026-12-26: 88 PASS, `JUNKYARD ALL PASS`; `Junkyard.unity` built by `JunkyardSceneBuilder.Build`, checked by `JunkyardSelfTest.Run`; payout goes to an in-memory save (save file is T14); Garage Junkyard run button loads the Junkyard scene (`GarageUI.OnJunkyardRun`, added on the T41 branch); not played in the browser; review 2026-12-26 added the code-built crusher horn and fixed the player capsule body |
| T13 | Arena scene and match: 80 x 80 arena with pillars and catwalks; 1v1 vs Rustfang rival (all Common, Brawler); 3:00 clock; weapon heat lock/unlock; punch; overdrive; win/lose/draw with prize, wager and repair; result screen 3 s then back to Garage | Arena, Garage, Mechanics_and_Parts, Game Design Document | `Assets/Editor/ArenaSceneBuilder.cs`, `Assets/Scripts/Arena/*`, `Assets/Scripts/UI/ArenaHud.cs` | Arena test checklist passes: entry rules, movement, jump, dash, Machine Gun locks on shot 34, Scatter Cannon 5 pellets at 5 m, punch, win +150–300 scrap and one part, loss wrecks and needs 60 scrap repair, draw returns the stake | open |
| T14 | Save and load integration: write `save.json` on every change, load on boot, bad file starts a new save, missing fields get defaults, New Game resets; Phase A test keys F1–F6 for development only | SaveSystem, Garage, Arena, Junkyard | `Assets/Scripts/Save/*`, `Assets/Editor/SaveSelfTest.cs` | SaveSystem test checklist passes; save survives exit and enter Play; wrong save text starts a new save; repair, championship flag and stash state persist | open |

## Phase 3 — Raid layer (Phase B)

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T20 | Raid scene Mecha Depot (90 x 90) with colliders: 12 candidate spots at least 15 m apart, vaults, armories, motor pools, side rooms, doors, loot nodes, exits, spawn points; runtime NavMesh | Maps, Raid, LootTables, Mechanics_and_Parts | `Assets/Editor/RaidSceneBuilder.cs`, `Assets/Scripts/Raid/RaidBootstrap.cs` | built from the map data with `WorldBuild`; player CharacterController; guards NavMeshAgent; WebGL keeps physics | open |
| T21 | Raid loop: mission roll (1 primary, 1 secondary >=40 m apart, 1–2 armories, 1–2 motor pools, 2–4 side rooms, no spot twice); doors and cards; holds 20/5/8/15/3–5 s; primary vault alarm; loot tables; 8-slot bag; 3 exfil types with channel resets; clock events 12:00, 15:00, 16:00, 18:00; briefing lists room types only; HUD | Raid, Maps, LootTables, Blueprints, SaveSystem | `Assets/Scripts/Raid/RaidMission.cs`, `Assets/Scripts/Raid/RaidActions.cs`, `Assets/Scripts/UI/RaidHud.cs` | Raid test checklist passes; release at 19 s gives no alarm; exfil via quiet zone saves the haul; death or 18:00 loses the haul and keeps the stash | open |
| T22 | Raid enemies, AI and weapons: raider, goblin, klown, creature, turret, boss with stats from `Raid.md`; alert on 25 m sight or shot; patrol, investigate, chase; player pistol and mech weapons; noise; friendly fire defaults | Raid, Arena, Mechanics_and_Parts, Maps | `Assets/Scripts/Raid/RaidAi.cs`, `Assets/Scripts/Raid/Weapon.cs`, `Assets/Prefabs/*`, `Assets/Editor/GuardPrefabBuilder.cs` | enemies react to sight and shot noise at 25 m, chase and damage per stats; turret and boss follow their timers; weapons match the tables; headless self-test passes. Needs `Assets/Emerald AI/` copied in first (owned asset; confirm with user) | open |
| T23 | Remaining raid maps and variants: Raiders Base, Cyberpunk City, Mad Scientist's Lab, Goblin Town, Dungeon, Klown Playground + Funhouse; traits (fortified, crowded vaults 30 m, hot exfil 10:00, rare parts, boss locked container, early standard close, trader stalls); encounter variants 1–3 | Maps, Raid, LootTables | `Assets/Scripts/Data/RaidMaps.cs`, `Assets/Scripts/Raid/*`, `Assets/Editor/RaidMapSelfTest.cs` | all 7 maps build and match `Maps.md` (floor size, spots, armory and motor pool spots, enemies, trait); self-test passes | open |
| T24 | Network and session flow: solo and multiplayer raid (join a friend, PvPvE); host decides health, loot, doors, exits and hits; players send input only; room entry uses 1 fuel cell and 2 cards | Raid, Game Design Document, SaveSystem | `Assets/Scripts/Net/*` | one free option chosen (decision logged); host authority works; a solo raid and a two-player raid both complete exfil and loss rules | open |

## Phase 4 — Content and depth (Phase C)

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T30 | Blueprints and crafting UI: blueprint pick-up, exfil unlock, crafting bench screen (Uncommon 200, Rare 250, Epic 500), duplicate handling, disabled button reasons «Need blueprint» / «Need 250 scrap» / «Need 500 scrap»; blueprint cannot be crafted during a raid | Blueprints, Garage, LootTables | `Assets/Scripts/Garage/Blueprint*.cs`, `Assets/Scripts/UI/CraftUI.cs` | Blueprints test checklist passes; duplicate blueprint has no extra effect; crafting twice makes two parts; death loses a carried blueprint | open |
| T31 | Full loot tables and checks: armory, motor pool, tool shed, fuel store, supply cache, office safe, trader stall, loose crates (10 per map); F10 mission roll x100 and F11 loot roll x100 checks | LootTables, Maps, Raid, Blueprints | `Assets/Scripts/Data/LootData.cs`, `Assets/Scripts/Rules/Loot*.cs`, `Assets/Editor/LootSelfTest.cs` | all tables match `LootTables.md`; F10 100 rolls pass; F11 rolls land within 5 points of the table; self-test passes | open |
| T32 | Parts, personal weapons and gear: 24 part assets (4 slots x 4 tiers, Machine Gun and Scatter Cannon), all 8 personal weapons, attachments (Scope, Grip, Suppressor), gear (Armor Plate, Backpack Rig, Ammo, Medkit, Grenade, Shield Belt), loadout screen and loadout save | Mechanics_and_Parts, Garage, Arena, SaveSystem | `Assets/Scripts/Data/PartData.cs`, `Assets/Scripts/World/MechRig.cs`, `Assets/Scripts/UI/LoadoutUI.cs` | part and weapon stats match the tables; gear effects match (HP 125/150/180/220, bag +2/+3/+4, shield 50 with 6 s recharge); loadout saves and loads; loses loadout on death | open |
| T33 | Trader stalls (Goblin Town): two side rooms as trader stalls; open with F; prices for cards, fuel cells and gear from scrap carried in the raid | LootTables, Maps, Raid | `Assets/Scripts/Raid/TraderStall.cs`, `Assets/Scripts/UI/TraderUI.cs` | trader stall sells the listed items at the listed scrap prices and takes carried scrap only | open |
| T34 | Rival pilots and league UI: 13 rival pilots with styles and builds; 4 leagues with prize tables; rival brain (5 checks per second, style rules); wagers, overdrive and repair on the league screens | Game Design Document, Arena, Garage, Mechanics_and_Parts | `Assets/Scripts/Arena/Rivals.cs`, `Assets/Scripts/UI/LeagueUI.cs` | all 13 rivals and 4 league prize rows match the GDD; rival uses style rules; Championship win gives Champion's Chassis once | open |

## Phase 5 — Builds, UI polish and checks

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T40 | WebGL build and browser smoke check | Game Design Document, SaveSystem, Mechanics_and_Parts | build profile, `Assets/Editor/BuildScript.cs` (if needed) | `unity build --target WebGL .` succeeds; page loads with no console errors; physics colliders are present; save works in the browser | open |
| T41 | HUD, menu and pause system (uGUI): main menu, pause, and one HUD style for Garage, Junkyard, Arena and Raid | Garage, Junkyard, Arena, Raid, Game Design Document | `Assets/Scripts/UI/*`, `Assets/Editor/UI*.cs` | HUD panels share one style; menus work with keyboard and mouse; every HUD value reads from the rules | done 2026-12-26: 70 PASS, `UI ALL PASS`; SableUi style from row 31; main menu (`MainMenu.unity` built by `UIMainMenuBuilder.Build`, links Garage / Junkyard run / Quit), pause menu (`PauseMenu`, installs itself in every scene, Esc toggles, Resume / Restart / Main menu / Quit), keyboard (arrows, Tab, Enter, Esc) and mouse in `SableUi`, `SableMenu`, `MainMenuUI`, `PauseMenu`; menus tested headless through EventSystem events only, not played by hand; the Garage Junkyard run button loads the Junkyard scene (`GarageUI.OnJunkyardRun`), checked in `GarageSelfTest`; WebGL build (`BuildScript.BuildWebGL`) starts at MainMenu, then Garage, Junkyard and Main, built (`WebGL BUILD OK`) and loaded in headless Chrome: main menu shown, no console errors, buttons not clicked in the browser; Arena HUD is on `agent/t13-arena-match`, Raid HUD waits for T20/T21 |
| T42 | Audio, minimap, 3D labels and card pings: vault marker and card door pings on the map overlay; sound effects built in code | Raid, Maps, Arena, Game Design Document | later task files | card pings show on pickup and on the map; primary vault marker lasts 30 s; audio plays; frame rate checked on a normal GPU | open |
| T50 | Playtest rounds and fixes: run the checklists in `Junkyard.md`, `Garage.md`, `Arena.md`, `Raid.md`, `Blueprints.md` and `SaveSystem.md`; remove development keys at the end of Phase A | Junkyard, Garage, Arena, Raid, Blueprints, SaveSystem | playtest notes in `planning/` | each checklist passes; findings fixed or logged in `planning/32-decisions-log.md`; no test keys remain | open |
| T51 | Licence check: confirm licences for Emerald AI 2025 (owned), the reference prototypes in `planning/reference/` and every outside asset; keep downloaded art out of the game | Game Design Document, Raid, Mechanics_and_Parts | notes in `planning/32-decisions-log.md` | licence noted for each outside asset; no unlicensed asset in `Assets/` | open |
