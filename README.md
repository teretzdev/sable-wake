# Breachline (working title)

One 3D town, three layers. Players breach between **Grayhaven** (Modern), **Neon Grid** (Sci-fi) and
**Marrowhold** (Fantasy). Every layer uses the same streets and landmarks with a new look and new
rules. The core game is the **mecha depot raid**: prepare, enter, loot, fight or hide, start the old
mecha or extract, keep or lose the loot. A town hub and a villain lab (the Hinge) sit around it.

## Main build target: Unity

This repository is a **Unity 6000.3.22f1** project. The Unity project files sit at the repo root.

- **Render pipeline:** Built-in (Standard shader). No URP package.
- **Input:** the old Input Manager (`activeInputHandler: 0`).
- **Unity CLI + Pipeline package:** `com.unity.pipeline` 1.2.0 is in `Packages/manifest.json`.
  Unity CLI 1.4.0 drives a running Editor from the terminal (compile, commands, tests, builds).
- **Layers 8–16** are set in `ProjectSettings/TagManager.asset`: `Ground`, `Wall`, `Cover`, `Door`,
  `Character`, `Mech`, `Interact`, `Breach`, `Debris` (planning/31).
- **Scenes are built by code.** `Assets/Scenes/Main.unity` comes from
  `Assets/Editor/StarterSceneBuilder.cs` and `WorldBuild.Box` (mesh and collider in one call).
  Do not edit scenes by hand.

The earlier Vite + Three.js starter is kept only as a reference in `reference/web-starter/`.
It is not part of the build.

## What is in this repo

| Path | What lives there |
|---|---|
| `Assets/` | Unity scripts, editor scene builders, materials and `Scenes/Main.unity`. |
| `Assets/Scripts/World/WorldBuild.cs` | Collider-first helpers: `Box`, `Cyl`, `Mesh`, `Part`, `Layers`. |
| `Assets/Scripts/Starter/StarterPlayer.cs` | Small WASD starter player on a CharacterController. |
| `Packages/` | `manifest.json` (with `com.unity.pipeline` 1.2.0), `packages-lock.json`. |
| `ProjectSettings/` | Unity settings, layers 8–16, product name Breachline. |
| `planning/` | The agreed design and build records (files 01–32). The spec. |
| `reference/web-starter/` | Old Vite + Three.js starter. Reference only. |
| `AGENTS.md` | Rules for AI agents and helpers. Read it first. |
| `TASKS.md` | Task board for parallel work. |
| `planning/32-decisions-log.md` | New decisions made in this repo (one row each). |

The planning files record earlier prototypes (Three.js slices 1b–4, raid steps 1–6, the first Unity
steps). That code is not in this tree. Treat the planning files as the spec.

## Open and run

Needs Unity 6000.3.22f1 and the Unity CLI (`unity --version`).

```bash
unity open .                              # open in the Unity Editor (GUI)
unity open . --batchmode --until-ready    # headless Editor with the Pipeline server
unity status                              # show connected Editors
unity command --project-path . --query scene   # list live Editor commands
unity recompile .                         # compile scripts and report errors
unity close .                             # stop the headless Editor
```

Rebuild the starter scene (headless):

```bash
NODE_OPTIONS= unity run . -- -nographics \
  -executeMethod Breachline.EditorTools.StarterSceneBuilder.Build \
  -logFile Temp/starter-build.log
```

Or use the Unity menu: **Breachline > Build Starter Scene**.

Direct Editor command (same as `unity run`, no CLI):

```bash
"D:/Unity/Hub/Editor/6000.3.22f1/Editor/Unity.exe" -batchmode -nographics -quit \
  -projectPath <repo> -executeMethod Breachline.EditorTools.StarterSceneBuilder.Build
```

The starter scene has a ground block, three colored blocks for Grayhaven, Neon Grid and Marrowhold,
a camera, a sun, and a blue capsule player. Press Play and move with **W A S D**.

## Start here

1. `AGENTS.md` — the rules every helper must follow.
2. `TASKS.md` — the task board. Pick one open task and claim it.
3. `planning/README.md` — the index of design files.

Good reading order for the game design:

- `planning/01-concept-and-decisions.md` — the idea, breach types, mission types.
- `planning/02-zone-rules.md` — rules R1–R30 (the hard rules).
- `planning/03-breach-map.md` — the 8 landmarks and 12 breaches.
- `planning/23-raid-basis.md` — the raid loop that is the game basis.
- `planning/30-unity-migration.md` and `planning/31-collider-plan.md` — Unity plan and colliders.
- `planning/29-step5-6-net-and-unity.md` — the ported rules, self-tests and WebGL notes.

## Checks

- `unity recompile .` reports no compile errors.
- Headless runs print `Exiting batchmode successfully` and no `error CS`.
- Rule tasks add an editor self-test under `Assets/Editor/` and it must pass.
- No tests exist yet; add the first one in T02.

## Licence and content rules

- **All rights reserved**, Jason James, 2026. See `LICENSE`.
- **No downloaded art.** No downloaded 3D models, animations, textures or audio. All art is made
  in code (`planning/21`, decision 2). Check the licence of any outside asset first (rule W6).
  Emerald AI 2025 and Moveen are owned Unity assets; add them only as `planning/30` says.
- **No copied WorldSmith text.** Use WorldSmith output as raw material, then rewrite it.
- **No secrets** in the repo (tokens, keys, `.env*` files).
- **Simple English** in planning files and docs: short sentences, common words.

## How to help

Read `AGENTS.md`. Then pick an open task in `TASKS.md`, make a branch
`agent/<task-id>-<short-name>`, and keep your change inside that task. Do not push, deploy or
rewrite shared history unless the repo owner asks.
