# AGENTS.md — rules for helpers

This file is for every AI agent (and human helper) that works in this repository.
Read it before you change anything.

## 1. What this repo is

Breachline (working title) is one 3D town with three layers: **Grayhaven** (Modern),
**Neon Grid** (Sci-fi), **Marrowhold** (Fantasy). Players move between layers through breach gates.
The core loop is the **mecha depot raid** (`planning/23-raid-basis.md`).

The main build target is **Unity 6000.3.22f1** at the repo root. Render pipeline: Built-in
(Standard shader). Input: the old Input Manager. The **Unity CLI** and the **Pipeline package**
(`com.unity.pipeline` 1.2.0) are set up, so an agent can compile, inspect and test from the
terminal. The old Vite + Three.js starter in `reference/web-starter/` is **reference only**.
Do not add features there.

The planning files in `planning/` are the spec. Earlier prototypes named in them are **not** in
this tree. Do not assume a file named in them exists.

## 2. Read first

1. `README.md`
2. `TASKS.md` — pick one open task, or take the user's request
3. `planning/README.md` — index of design files
4. The planning files named in your task ("Read" column)
5. `planning/02-zone-rules.md` when your task touches a rule
6. `planning/32-decisions-log.md` before you make a new choice

## 3. Commands and checks

Run Unity commands from the repo root. Clear `NODE_OPTIONS` in bash first:
`NODE_OPTIONS= unity ...`.

```bash
unity --version                              # Unity CLI (1.4.0 here)
unity status                                 # live connected Editors
unity open . --batchmode --until-ready       # start a headless Editor with the Pipeline server
unity command --project-path . --query scene # list live commands (groups: scene, script, test, ...)
unity recompile .                            # compile scripts, report errors as a table
unity command test run --project-path .      # run edit/play tests (once a test package/framework is set up)
unity close .                                # stop the headless Editor (graceful)
```

One-shot headless editor method (like batch mode):

```bash
unity run . -- -nographics -executeMethod Breachline.EditorTools.StarterSceneBuilder.Build \
  -logFile Temp/starter-build.log
```

- `unity run` adds `-quit` and batch mode itself. Do **not** pass `-quit` after `--`.
- The starter-scene rebuild is the known-good example. Use the same pattern for new builders and
  self-tests (`Assets/Editor/*.cs`).
- Check the log for `error CS` and for `Exiting batchmode successfully`.
- Rule tests in this repo are **editor self-tests** (static methods with `-executeMethod`), like
  `RaidSelfTest` in `planning/29`. They print PASS/FAIL and exit non-zero on failure.
- WebGL build: `unity build --target WebGL .` (also clear `NODE_OPTIONS`). Check that the WebGL
  output loads with no console errors and that physics colliders work (planning/29, 31).
- Servers listen on `127.0.0.1` only.

**Project lock:** only one Unity process can use this project at a time. Before a one-shot
`unity run`, close any open Editor on this project (`unity close .`). Do not kill or close the
user's own Editor windows.

### Unity rules

- **Scenes and prefabs are built by editor scripts.** Do not hand-edit `.unity`, `.prefab` or
  `.asset` YAML. Change the builder script and rebuild.
- **Commit `.meta` files** with their assets. Never delete or change a `.meta` GUID.
- **Mesh and collider come from one call** (`WorldBuild.Box / Cyl / Mesh / Part`). Never add
  colliders by hand in a scene.
- Put editor-only code under `Assets/Editor/`. Put runtime code under `Assets/Scripts/`.
- Data tables ship as JSON in `Assets/StreamingAssets/data/`. Rule classes are plain C# with no
  `UnityEngine` types where possible. Views and components read data and rules.
- Save format is plain JSON with `saveVersion: 1` (`planning/22-data-shapes.md`).

## 4. Hard rules (do not break)

### World and breaches (`planning/02`, `03`, `10`)

- R1–R3: all three layers share one map shape and the same landmark spots.
  The 8 landmarks (L1–L8) never move and are never fully blocked.
- Names: Grayhaven (Modern), Neon Grid (Sci-fi), Marrowhold (Fantasy).
- R11: a stabilizer is needed to cross any breach.
- R12: during an open timed window, a small item can pass through the breach without crossing.
- R13: crossing takes 4 seconds of standing still at the breach. Damage cancels it.
- R14: a timed breach opens at the same clock time in every zone.
- R15: a keyed gate needs its key item. The key recharges for 10 game minutes after use.
- R16: unstable gates are always open. Without the matching ward you take damage each second.
- R17: a crew gate needs 3 players with anchors from 3 different zones. It stays open 3 minutes.
- B01–B12 types, links, gear and schedule are fixed in `planning/03-breach-map.md`.

### Character, money, time

- R7: 8 shared bag slots + 4 local pocket slots.
- R8: heat is local to one zone. A cross-zone warrant lasts 8 game hours (about 24 minutes of play).
- R19–R20: at 0 health you are downed for 30 s. Then you wake at that zone's breacher shop,
  keep the shared bag, and lose pocket items and 10% of that zone's currency.
- R22: breacher shops are safe spots.
- R23–R25: three currencies (dollar, chip, crown) at 1:1. Each shop exchanges at a 10% fee.
  Local resource costs 10, other zones' resources cost 20. No zone is stronger.
- R29: one game day is 72 minutes: 36 light, then 36 dark. Same clock in all zones.
- R30: Wait at a safe spot skips to the next dawn or dusk. Blocked during a chase or an open
  gate window. A party needs a vote.

### Party and network (`planning/23`, `29`)

- Max 6 humans: **two teams of 3**. Solo is a team of one.
- Friendly fire defaults: off inside a team, on between teams, none in solo. The host can set it.
- The host (server) decides health, loot, doors, exits and hits. Players send input only.
- The town is the safe hub. No town heat inside a raid.

### Raid basis (`planning/23`, `27`, `29`)

- Map about 120 × 120 m. Raid clock 5:00 for the first test.
- Small exits open at the start. Heavy exit opens at 2:00. The storm closes it at 4:00.
  At 0:00 the raid ends and the loot is lost.
- Counts: 60 common, 12 rare, 8 heavy, 3 fuel cells, 1 old mecha, 24 enemy posts
  (about 12 active at once), 2 small exits, 1 heavy exit, 6 foot spawns, 2 mecha spawns.
- Bags: 10 small items on foot, 4 heavy items in a mecha.
- Hold times: loot 1 s, board or leave a mecha 2 s, start the old mecha 30 s,
  small exit 10 s, heavy exit 25 s.
- Hit the numbers through one config table; values marked **guess** may change after a test.

### Unity and colliders (`planning/30`, `31`)

- Layers 8–16: `Ground`, `Wall`, `Cover`, `Door`, `Character`, `Mech`, `Interact`, `Breach`,
  `Debris`. `Interact` and `Breach` are overlap-only.
- NavMesh is baked from `Ground`, `Wall`, `Cover`, `Door` only.
- MeshCollider only on static objects. No collider on each bone of a rig.
- Humanoid combat uses Emerald AI 2025; town life uses CIVIL-AI-SYSTEM when it is added. Do not
  write walking animation code until the user adds Moveen (T34 is blocked on it).

### Licence, content, secrets

- Licence: all rights reserved, Jason James, 2026.
- No downloaded models, animations, textures or audio. Art is built in code.
  Check the licence of any outside asset (rule W6 in `planning/08`).
- Do not copy WorldSmith text as final text. Rewrite it.
- Never commit secrets, tokens or `.env*` files. Do not commit `Library/`, `Temp/`, `Logs/`,
  `UserSettings/`, `Build/` or `reference/web-starter/node_modules/`.

### Language and marking

- Write simple English: short sentences, common words, active voice.
- Mark a new guess as **guess**. Mark a fixed choice as **decision**.
- Do not describe this repo's older prototypes as built here.

## 5. Work as one of many agents

- **One task per agent.** Use a branch named `agent/<task-id>-<short-name>`,
  for example `agent/t02-core-rules`.
- **Own only your task's files.** Do not reformat, rename or refactor code outside your scope.
- **Shared files** are edited by many tasks: `Packages/manifest.json`, `ProjectSettings/*`,
  `README.md`, `TASKS.md`, `planning/32-decisions-log.md`, and `Assets/Scenes/Main.unity`
  (which is rebuilt by a script, so never edit it by hand). Keep diffs small, rebase on `main`
  before you finish, and list your shared changes in your report.
- **One Unity user at a time.** The project has a lock file. Keep Unity runs short, close the
  Editor when done (`unity close .`), and never kill the user's Editor. Agents without the lock
  can work on rules, data and docs.
- **No silent rule changes.** If you change a rule value or add a dependency, add a row to
  `planning/32-decisions-log.md` (number, date, area, decision, why, decision/guess).
  Use the packages already in `Packages/manifest.json` unless a decision says otherwise.
- **Do not edit another agent's claimed task.** If two tasks need the same file, split the task
  or ask the repo owner.
- **When done:** run the checks, set your row in `TASKS.md` to `done` with the date and a one-line
  note, and commit. Commit subject in the imperative: `Add core rules in C# (T02)`.
  Keep the commit author `Jason James <teretz@gmail.com>` (set it in local git config).
- **Do not push, open a remote, deploy or delete shared work** unless the repo owner asks.
- **Blocked?** Set the row to `blocked: <reason>`. Do not fake a pass.

## 6. Definition of done

- The task behavior works and fits the hard rules above.
- Unity compiles with no errors (`unity recompile .` or a one-shot headless run with no `error CS`).
- Rule tasks pass their editor self-test and print `ALL PASS`.
- Scene-builder tasks rebuild the scene from the script, and the log ends with
  `Exiting batchmode successfully`.
- `TASKS.md` is updated. New choices are logged in `planning/32-decisions-log.md`.
- Your report says: what changed (files), checks run and their result, and what was **not** checked.
