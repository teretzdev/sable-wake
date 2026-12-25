# 32 — Decisions log (this repo)

New decisions made while building in this repository go here, one table row each.
Older decision rows are in `18-merge-decisions.md` and in the decision blocks of each planning file.

Mark a fixed choice as **decision** and a guess as **guess**. Put the number of the task
from `TASKS.md` in the Area column when one applies.

| # | Date | Area | Decision | Why | Status |
|---|---|---|---|---|---|
| 1 | 2026-12-25 | Repo baseline (T00) | This repo starts from `planning/` with a starter app and an agent task board. | One shared tree, one build check, many agents can work in parallel. | decision |
| 2 | 2026-12-25 | Repo baseline (T00) | Data and rules stay engine-free: data tables in `Assets/StreamingAssets/data/*.json`, rule classes in `Assets/Scripts/Rules/` (plain C#, no `UnityEngine` types where possible); views in `Assets/Scripts/`; scene builders and helpers in `Assets/Editor/`. | Keeps rules testable without the view and ready for the Unity move (`21`, `22`, `30`). | decision |
| 3 | 2026-12-25 | Repo baseline (T00) | Older prototypes named in the planning files are not part of this tree. The planning files are the spec. | This repo starts clean from the planning folder. | decision |
| 4 | 2026-12-25 | Repo baseline (T00) | **Unity 6000.3.22f1** is the main build target. Unity project at the repo root, Built-in render pipeline (Standard shader), old Input Manager (`activeInputHandler: 0`). | `planning/30` moved the whole game to Unity; the earlier sable-wake project used the same pipeline and settings. | decision |
| 5 | 2026-12-25 | Repo baseline (T00) | `com.unity.pipeline` 1.2.0 installed and driven by Unity CLI 1.4.0 (`unity open . --batchmode --until-ready`, `unity recompile .`, `unity command`). | Agents can compile, inspect and test from the terminal without cold starts. | decision |
| 6 | 2026-12-25 | Repo baseline (T00) | The old Vite + Three.js starter moved to `reference/web-starter/` and is reference only, not in the build. | Unity is the single build target. | decision |
| 7 | 2026-12-25 | Repo baseline (T00) | Scenes are built by editor scripts, not by hand. `Assets/Scenes/Main.unity` comes from `Assets/Editor/StarterSceneBuilder.cs` using `WorldBuild.Box`. | Matches `planning/31`: the same call makes mesh and collider; no hand-edited scenes. | decision |
