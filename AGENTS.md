# AGENTS.md — rules for helpers

This file is for every AI agent (and human helper) that works in this repository.
Read it before you change anything.

## 1. What this repo is

**Sable-Wake** (working title) is a 3D mech game. Scavenge parts in the **Junkyard**, build a
mech in the **Garage**, fight rivals in the **Arena**, and run the **Raid** for rare parts,
cards and blueprints. The three loops feed each other: junk pays for repairs and fuel, the
arena pays scrap and prizes, and the raid brings rare parts and blueprints.

The main build target is **Unity 6000.3.22f1** at the repo root. Render pipeline: Built-in
(Standard shader). Input: the old Input Manager. The **Unity CLI** and the **Pipeline package**
(`com.unity.pipeline` 1.2.0) are set up, so an agent can compile, inspect and test from the
terminal. The old Vite + Three.js starter in `reference/web-starter/` is **reference only**.
Do not add features there.

The active Unity scenes live in `Assets/Scenes/`: `Main.unity`, `MainMenu.unity`, `Garage.unity`, `Junkyard.unity`, `Raid.unity`. The old prototype scenes (Breathline town, Three.js-era dungeons, test maps) were moved out of `Assets/Scenes/` into `planning/archive/scenes/` (with a notes `README.md`); they are not imported.

The planning files in `planning/` are the spec:

- `Game_Overview.md` — the idea, the three loops and the quick numbers.
- `Game Design Document.md` — core loops, mech system, leagues, phases and technical plan.
- `Mechanics_and_Parts.md` — part tiers, stats, personal weapons, attachments and gear.
- `Garage.md` — part slots, stat rules, bench, league gates, repair and stash.
- `Junkyard.md` — sections, junk nodes, salvage, scavengers, crusher, exit and payout.
- `Arena.md` — match rules, controls, weapons, heat, punch, match flow.
- `Raid.md` — raid flow, rooms, cards, exfil, alarm, map roll, enemies and loot.
- `Maps.md` — the seven raid maps and their traits.
- `LootTables.md` — junkyard, vault, armory, motor pool, side room and crate tables.
- `Blueprints.md` — blueprint items, sources, carry rules and crafting bench.
- `SaveSystem.md` — save file, core state, phase state and transitions.
- `32-decisions-log.md` — new decisions made while building in this repo.
- `36-ai-slot-system.md` — AI slot system design spec (all 9 items implemented).
- `39-ai-slots-designer-docs.md` — AI slot designer documentation (includes Section 9: AI × Junkyard Integration).
- `20-scrapyard-circuit.md` — Scrapyard Circuit design doc (Junkyard → Garage → Arena + raids).
- `23-raid-basis.md` — raid loop basis and merged-game mapping.
- `29-unity-move.md` — Unity move plan.
- `34-action-combat.md` — action combat doc.
- `35-mecha-strike-arena-reference.md` — Mecha Strike Arena reference.

`planning/archive/reference/` (earlier prototypes) and `planning/screenshots/` are reference only. `planning/archive/` holds archived Breachline town docs, Three.js plans, OhMyGame setup, resource tables, chat merges, and other superseded material.
Earlier prototypes named in the planning files are **not** in this tree. Do not assume that
code exists here.

## 2. Read first

1. `TASKS.md` — pick one open task, or take the user's request
2. `planning/Game_Overview.md` — the idea and quick numbers
3. The planning files named in your task ("Read" column)
4. `planning/32-decisions-log.md` before you make a new choice
5. Account skill `sable-map-layout` — use it by default for every layout, level, room, arena, junkyard or raid map change (rule 38 in `planning/32-decisions-log.md`)
6. `HANDOFF.md` — the handoff for the next agent. Every handoff has these fields by default (rule 55): the conversation, the task list, the repo link, the resources, and the chat id. Account skill `session-handoff`.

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
  `RulesSelfTest.Run` in `Assets/Editor/RulesSelfTest.cs`. They print PASS/FAIL and exit non-zero
  on failure.
- WebGL build: `unity build --target WebGL .` (also clear `NODE_OPTIONS`). Check that the WebGL
  output loads with no console errors and that physics colliders work.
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
- Save format is plain JSON with `saveVersion: 1` (`planning/SaveSystem.md`).

## 4. Hard rules (do not break)

### Junkyard (`planning/Junkyard.md`, `planning/LootTables.md`)

- The Junkyard is always open. No locked doors and no vaults. It is the only safe income.
- Run clock: 10:00. A 60 s warning shows on the HUD. The gate closes at 10:00 and the haul is
  lost. A death or a crusher slam also loses the haul.
- 6 sections at x = 10, 35, 60, 85, 110, 135. 8 junk nodes per section. Sections 1–3 are common
  junk, 4–5 are deep junk, section 6 has the wreck node.
- Hold F for 2.5 s to salvage. Release F or move more than 0.5 m to cancel. Common and deep nodes
  fill 2 slots; the wreck node fills 4 slots. Bag full: show «Bag full» and take nothing.
- Base bag: 8 slots. Backpack Rig adds +2 / +3 / +4 slots (C / U / R).
- Exit truck: hold 5 s to leave. On exit, scrap goes to the save, and parts, fuel cells and repair
  kits go to the stash. The bag is cleared.
- 8 scavengers (2 per section in sections 3–6): 60 HP, 3 m/s, 10 damage/s at 2 m. Three pistol
  hits kill one.
- Crusher: a 90 s cycle per section, sections 1→6 in order. 10 s warning, 3 s slam. A player on
  the section pad at slam loses the run.
- Player on foot: 100 HP, 5 m/s. Pistol: 20 damage, 2 shots/s, 30 m.

### Parts, mech, Garage and Arena (`planning/Garage.md`, `planning/Mechanics_and_Parts.md`, `planning/Arena.md`, `planning/Blueprints.md`)

- 6 part slots: Chassis, Core, Legs, Arms, WeaponL, WeaponR. 4 tiers: Common, Uncommon, Rare,
  Epic. Tier ratings: 2, 3, 5, 8. Starter mech: all Common, rating 12. All Uncommon: 18. All Rare:
  30. All Epic: 48.
- Stat tables: Chassis health 1000 / 1250 / 1600 / 2000; Core energy 60 / 80 / 110 / 150; Legs
  speed 5 / 6 / 7 / 8 m/s; Arms punch 40 / 60 / 90 / 130; weapon damage x1.0 / x1.2 / x1.45 / x1.8.
- Champion's Chassis: Epic, rating 8, health 2200. First Championship win only.
- Leagues: Junkyard Bouts, Circuit, Prime Circuit, Championship. Rating gates 0 / 18 / 28 / 40.
  Wagers 50 / 100 / 200 / 500. Repair costs 60 / 120 / 220 / 350. Blueprint chance 5 / 15 / 35 / 60%.
- Arena entry: 1 fuel cell (2 with overdrive), unwrecked mech, all 6 slots filled, rating ≥ league
  minimum, wager in scrap. Win: 2× stake + prize. Draw: no prize, no wreck, stake returns. Lose:
  no prize, mech wrecked, repair cost by the league that wrecked it.
- Repair: use 1 repair kit if you hold one, else pay the scrap cost. Blocked while wrecked: «Mech
  is wrecked».
- Match: 3:00 clock. Reduce the rival to 0 health, or have the higher health percent at the clock.
  Equal health percent is a draw.
- Heat: cool 10/s after 1.2 s without firing. Lock at 100%, unlock at 40% while cooling 20/s. A full
  lock lasts 3 s. Each weapon has its own heat.
- Overdrive: 4 s, +40% fire rate, +25% speed, no heat, needs 1 extra fuel cell.
- Punch: 4 m range, 1.5 s cooldown, arms punch damage, pushes the rival 3 m.
- Part bench: Uncommon 200 scrap (no blueprint); Rare 250 scrap + blueprint; Epic 500 scrap +
  blueprint. The blueprint is not consumed. A blueprint only crafts its own part kind; weapons fit
  WeaponL or WeaponR.
- Blueprints: carry 1 slot. On exfil, the blueprint unlocks its part in the save. Death loses it.
  Duplicates have no effect. A blueprint picked up in a raid cannot be crafted until the raid ends.
- Weapon table (`Arena.md`): Machine Gun 12 / 8 per s / 25 m / heat 3; Autocannon 30 / 2 per s /
  45 m / heat 9; Scatter Cannon 18 x 5 / 0.8 per s / 15 m / heat 22; Plasma Repeater 45 / 1.2 per s
  / 35 m / heat 15; Rocket Pod 80 + 4 m splash / 0.5 per s / 60 m / heat 25; Rail Cannon 180 / 0.4
  per s / 90 m / heat 40.

### Raid (`planning/Raid.md`, `planning/Maps.md`, `planning/LootTables.md`, `planning/SaveSystem.md`)

- Raid clock: 18:00. Standard exfil: 03:00–15:00, 10 s channel. Quiet exfil: all raid, 15 s channel.
  Hot exfil: opens at the primary vault alarm or at 12:00, 10 s channel. Last call at 16:00. At
  18:00 the raid ends and players still inside lose the haul.
- Damage of 1+ or stepping out resets the exfil hold. Entry costs 1 fuel cell (not refunded).
- Bring-in cap: 2 cards. 4 card types: Primary Vault, Secondary Vault, Armory, Motor Pool. Cards
  fill 1 slot each. Unmatched cards return to the stash at exfil; on death cards are lost.
- Room holds: Primary Vault 20 s, Secondary Vault 5 s, Armory 8 s, Motor Pool 15 s, Side Room 3–5 s.
- Primary vault alarm: fires once on door open. 4 s banner, 30 s map marker, vault container
  spawns at the open moment.
- Mecha Depot map roll: 12 spots at least 15 m apart. 1 primary vault and 1 secondary vault at
  least 40 m apart (30 m on Cyberpunk City). 1–2 armories (50/50), 1–2 motor pools (50/50), 2–4 side
  rooms (equal odds). No spot twice. 6 raider spawns, the spots farthest from the primary vault
  (nearest at least 50 m away).
- Raid enemy stats: raider and goblin 60 HP, 3 m/s, 10 dmg/s at 2 m; klown 60 HP, 4 m/s; creature
  90 HP, 4 m/s; turret 40 HP, 10 dmg every 0.8 s, 20 m, 90°/s; boss 500 HP, 4 m/s, 20 dmg every
  1.5 s at 3 m. Alert rule: 25 m with clear line of sight, or a shot within 25 m.
- On exfil: carried items, unused cards and scrap go to the stash. Blueprints unlock. Fuel is not
  refunded. Death or 18:00: carried items and cards are lost; the stash is not touched.
- Values marked **guess** in the planning files may change after a test.

### Save (`planning/SaveSystem.md`)

- Path: `Application.persistentDataPath/save.json`. JSON, `saveVersion: 1`. Write on every change.
  Load on boot. A bad file starts a new save. Missing fields get defaults. New Game resets
  everything.
- Starter save: all 6 Common parts equipped, rating 12, 2 fuel cells, 0 scrap, 0 repair kits, not
  wrecked.

### Unity and colliders

- Layers 8–16 (set in `ProjectSettings/TagManager.asset`): `Ground`, `Wall`, `Cover`, `Door`,
  `Character`, `Mech`, `Interact`, `Breach`, `Debris`. `Interact` and `Breach` are overlap-only.
- NavMesh is baked from `Ground`, `Wall`, `Cover`, `Door` only.
- MeshCollider only on static objects. No collider on each bone of a rig.
- Humanoid enemies and mech rivals use Emerald AI 2025 (owned Unity asset). Do not add it to the
  repo until the user confirms. No downloaded art.

### Licence, content, secrets

- Licence: all rights reserved, Jason James, 2026.
- No downloaded models, animations, textures or audio in the game. Art is built in code. Check the
  licence of any outside asset before you add it.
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
- **Handoff (by default):** update `HANDOFF.md` with the conversation, the task list, the repo
  link, the resources and the chat id. See rule 55 in `planning/32-decisions-log.md`.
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
