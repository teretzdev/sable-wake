# Sable-Wake (working title)

A 3D mech game. Scavenge parts in the **Junkyard**, build a mech in the **Garage**, fight rivals in
the **Arena**, and run the **Raid** for rare parts, cards and blueprints. The three loops feed each
other: junk pays for repairs and fuel, the arena pays scrap and prizes, and the raid brings rare
parts and blueprints.

The spec is the Sable-Wake planning in `planning/`. The older Breachline planning files are gone.

## Main build target: Unity

This repository is a **Unity 6000.3.22f1** project. The Unity project files sit at the repo root.

- **Render pipeline:** Built-in (Standard shader). No URP package.
- **Input:** the old Input Manager (`activeInputHandler: 0`).
- **Unity CLI + Pipeline package:** `com.unity.pipeline` 1.2.0 is in `Packages/manifest.json`.
  Unity CLI 1.4.0 drives a running Editor from the terminal (compile, commands, tests, builds).
- **Layers 8–16** are set in `ProjectSettings/TagManager.asset`: `Ground`, `Wall`, `Cover`, `Door`,
  `Character`, `Mech`, `Interact`, `Breach`, `Debris`.
- **Scenes are built by code.** Do not edit scenes by hand. `Assets/Scenes/Main.unity` comes from
  `Assets/Editor/StarterSceneBuilder.cs`; `Assets/Scenes/Garage.unity` comes from
  `Assets/Editor/GarageSceneBuilder.cs`. Both use `WorldBuild` calls (mesh and collider in one
  call).
- The Unity product name in `ProjectSettings/ProjectSettings.asset` is still `Breachline`.

The earlier Vite + Three.js starter is kept only as a reference in `reference/web-starter/`.
It is not part of the build.

## What is in this repo

| Path | What lives there |
|---|---|
| `Assets/Scripts/Rules/` | Sable-Wake core rules in plain C#: parts and mech, arena, junkyard, raid, loot, blueprints, garage, save (`saveVersion: 1`). |
| `Assets/Scripts/Garage/` | Garage model (`GarageModel.cs`), the Ironhold mech kit view and roster catalog (`IronholdKit.cs`, `IronholdMechView.cs`, `RosterCatalog.cs`), and the box mech view (`BoxMechView.cs`, still used for the Junkyard pilot mech). |
| `Assets/Scripts/UI/GarageUI.cs` | Garage screen (uGUI built from code at runtime). |
| `Assets/Scripts/World/WorldBuild.cs` | Collider-first helpers: `Box`, `Cyl`, `Mesh`, `Part`, `Layers`. |
| `Assets/Scripts/Starter/StarterPlayer.cs` | Small WASD starter player on a CharacterController. |
| `Assets/Scripts/Data/`, `Assets/StreamingAssets/data/` | `SableData` loader (`Load` for Editor/desktop, `LoadRoutine` for WebGL) and 9 Sable-Wake JSON tables: parts, weapons, leagues, junkyard node tables, raid loot tables, blueprints, cards, raid maps, save defaults. Also 2 Ironhold mech tables: `mech-kit.json` (374 kit parts) and `mech-roster.json` (46 roster mechs, 460 attacks), built by `scripts/export-unity-mech-kit.mjs`. |
| `Assets/Editor/` | Scene builders (`StarterSceneBuilder`, `GarageSceneBuilder`) and self-tests (`RulesSelfTest`, `GarageSelfTest`, `DataSelfTest`). |
| `Assets/Scenes/` | `Main.unity` (starter scene) and `Garage.unity` (Garage screen). |
| `Packages/` | `manifest.json` (with `com.unity.pipeline` 1.2.0), `packages-lock.json`. |
| `ProjectSettings/` | Unity settings and layers 8–16. |
| `planning/` | The Sable-Wake spec and build records. |
| `handoff/2026-12-29/` | Handoff bundle for the Ironhold Garage pass: conversation record, Ironhold data and generator sources, configurator code, and a link list with full URLs (`README.md`). Zip: `handoff/sable-wake-handoff-2026-12-29.zip`. |
| `reference/web-starter/` | Old Vite + Three.js starter. Reference only. |
| `AGENTS.md` | Rules for AI agents and helpers. Read it first. |
| `TASKS.md` | Task board for parallel work. |
| `planning/32-decisions-log.md` | New decisions made in this repo (one row each). |

`planning/reference/` (earlier prototypes) and `planning/screenshots/` are reference only. The
code of earlier prototypes is not in this tree.

## Open and run

Needs Unity 6000.3.22f1 and the Unity CLI (`unity --version`). Clear `NODE_OPTIONS` in bash before
Unity commands.

```bash
unity open .                              # open in the Unity Editor (GUI)
unity open . --batchmode --until-ready    # headless Editor with the Pipeline server
unity status                              # show connected Editors
unity command --project-path . --query scene   # list live Editor commands
unity recompile .                         # compile scripts and report errors
unity close .                             # stop the headless Editor
```

Rebuild a scene (headless):

```bash
NODE_OPTIONS= unity run . -- -nographics \
  -executeMethod Breachline.EditorTools.StarterSceneBuilder.Build \
  -logFile Temp/starter-build.log

NODE_OPTIONS= unity run . -- -nographics \
  -executeMethod Breachline.EditorTools.GarageSceneBuilder.Build \
  -logFile Temp/garage-build.log
```

Or use the Unity menu: **Breachline > Build Starter Scene** and **Breachline > Build Garage Scene**.

Run the editor self-tests (headless):

```bash
NODE_OPTIONS= unity run . -- -nographics \
  -executeMethod Breachline.EditorTools.RulesSelfTest.Run \
  -logFile Temp/rules-selftest.log

NODE_OPTIONS= unity run . -- -nographics \
  -executeMethod Breachline.EditorTools.DataSelfTest.Run \
  -logFile Temp/data-selftest.log

NODE_OPTIONS= unity run . -- -nographics \
  -executeMethod Breachline.EditorTools.GarageSelfTest.Run \
  -logFile Temp/garage-selftest.log
```

Direct Editor command (same as `unity run`, no CLI):

```bash
"D:/Unity/Hub/Editor/6000.3.22f1/Editor/Unity.exe" -batchmode -nographics -quit \
  -projectPath <repo> -executeMethod Breachline.EditorTools.StarterSceneBuilder.Build
```

The starter scene has a ground block, a camera, a sun, and a blue capsule player. Press Play and
move with **W A S D**. The Garage scene has a floor, a camera, a light, the Ironhold mech (built at
runtime from the kit data) and the Garage screen (rating, scrap, fuel cells, repair kits, league
buttons, Part bench, Repair, New Game, stash, plus the roster picker with Prev / Next for the 46
mechs). Press Play to use it. The committed `Garage.unity` still holds the old 8-box mech; rebuild
it on the PC with **Breachline > Build Garage Scene** (or run `GarageSelfTest.Run`, which calls the
builder first).

## Start here

1. `AGENTS.md` — the rules every helper must follow.
2. `TASKS.md` — the task board. Pick one open task and claim it.
3. `planning/32-decisions-log.md` — choices made while building.

The planning files in `planning/` are the spec:

- `Game_Overview.md` — the idea, the three loops and the quick numbers.
- `Game Design Document.md` — core loops, mech system, leagues, phases and technical plan.
- `Mechanics_and_Parts.md` — part tiers, stats, personal weapons, attachments and gear.
- `Garage.md` — part slots, stat rules, box mech, bench, league gates, repair and stash.
- `Junkyard.md` — sections, junk nodes, salvage, scavengers, crusher, exit and payout.
- `Arena.md` — match rules, controls, weapons, heat, punch, match flow.
- `Raid.md` — raid flow, rooms, cards, exfil, alarm, map roll, enemies and loot.
- `Maps.md` — the seven raid maps and their traits.
- `LootTables.md` — junkyard, vault, armory, motor pool, side room and crate tables.
- `Blueprints.md` — blueprint items, sources, carry rules and crafting bench.
- `SaveSystem.md` — save file, core state, phase state and transitions.
- `32-decisions-log.md` — new decisions made in this repo.

## Checks

- `unity recompile .` reports no compile errors.
- Headless runs print `Exiting batchmode successfully` and no `error CS`.
- Rule tasks add an editor self-test under `Assets/Editor/` and it must pass. Test logs print
  `RULES ALL PASS`, `DATA ALL PASS` or `GARAGE ALL PASS` on success, and the process exits 0.
- Scene builders rebuild their scene from the script and log `SCENE BUILT`.
- Only one Unity process can use the project at a time. Close any open Editor on this project
  before a one-shot `unity run`.

## Licence and content rules

- **All rights reserved**, Jason James, 2026. See `LICENSE`.
- **No downloaded art.** No downloaded 3D models, animations, textures or audio. All art is made
  in code. Check the licence of any outside asset first.
- Emerald AI 2025 is an owned Unity asset. Add it only when the repo owner confirms.
- **No secrets** in the repo (tokens, keys, `.env*` files).
- **Simple English** in planning files and docs: short sentences, common words.

## How to help

Read `AGENTS.md`. Then pick an open task in `TASKS.md`, make a branch
`agent/<task-id>-<short-name>`, and keep your change inside that task. Commit `.meta` files with
their assets. Keep the commit author `Jason James <teretz@gmail.com>`. Do not push, deploy or
rewrite shared history unless the repo owner asks.
