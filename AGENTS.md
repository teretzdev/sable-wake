# AGENTS.md — rules for helpers

This file is for every AI agent (and human helper) that works in this repository.
Read it before you change anything.

## 1. What this repo is

Breachline (working title) is one 3D town with three layers: **Grayhaven** (Modern),
**Neon Grid** (Sci-fi), **Marrowhold** (Fantasy). Players move between layers through breach gates.
The core loop is the **mecha depot raid** (`planning/23-raid-basis.md`).

The build target now is the browser game: **Three.js + TypeScript + Vite**. The long-term target is
**Unity 6000.3.22f1** with Emerald AI 2025 and Moveen (`planning/30-unity-migration.md`,
`planning/31-collider-plan.md`).

This repository starts from the design folder `planning/`. Earlier prototypes named in the
planning files are **not** in this tree. The planning files are the spec. Do not assume a file
named in them exists.

## 2. Read first

1. `README.md`
2. `TASKS.md` — pick one open task, or take the user's request
3. `planning/README.md` — index of design files
4. The planning files named in your task ("Read" column)
5. `planning/02-zone-rules.md` when your task touches a rule
6. `planning/32-decisions-log.md` before you make a new choice

## 3. Commands and checks

```bash
npm install
npm run typecheck   # tsc --noEmit
npm run build       # type check + static site in dist/
npm test            # vitest (rule tests)
npm run dev         # http://127.0.0.1:5173
```

Run the smallest check that covers your change. A rule change needs `npm test` and `npm run build`.
Never hide a failed check. Report what you ran and what you could not check.

Unity (only when your task asks for Unity work):

- Compile and import:
  `Unity.exe -batchmode -nographics -quit -projectPath <project> -logFile Temp/unity-import.log`.
  Look for `Exiting batchmode successfully` and no `error CS`.
- Run the editor self-tests with `-executeMethod` and read the PASS/FAIL lines.
- Clear `NODE_OPTIONS` before a WebGL build (it breaks Unity's old Node).
- Servers listen on `127.0.0.1` only.

## 4. Hard rules (do not break)

### Engine split

- Data lives in `src/data/`, rules live in `src/game/`. **No `three` import there.**
- Views live in `src/scene/`, overlays in `src/ui/`, wiring in `src/main.ts`.
- Keep rule numbers in data or one constants module. Views read them. Do not copy numbers.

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
- R23–R24: three currencies (dollar, chip, crown) at 1:1. Each shop exchanges at a 10% fee.
  Local resource costs 10, other zones' resources cost 20. No zone is stronger (R25).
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

- The same data record builds the view and the collider. Never place colliders by hand in scenes.
- Layers 8–16: `Ground`, `Wall`, `Cover`, `Door`, `Character`, `Mech`, `Interact`, `Breach`,
  `Debris`. `Interact` and `Breach` are overlap-only.
- NavMesh is baked from `Ground`, `Wall`, `Cover`, `Door` only.
- MeshCollider only on static objects. No collider on each bone of a rig.

### Licence, content, secrets

- Licence: all rights reserved, Jason James, 2026.
- No downloaded models, animations, textures or audio. Art is built in code.
  Check the licence of any outside asset (rule W6 in `planning/08`).
- Do not copy WorldSmith text as final text. Rewrite it.
- Never commit secrets, tokens or `.env*` files.

### Language and marking

- Write simple English: short sentences, common words, active voice.
- Mark a new guess as **guess**. Mark a fixed choice as **decision**.
- Do not describe this repo's older prototypes as built here.

## 5. Work as one of many agents

- **One task per agent.** Use a branch named `agent/<task-id>-<short-name>`,
  for example `agent/t02-breach-rules`.
- **Own only your task's files.** Do not reformat, rename or refactor code outside your scope.
- **Shared files** are edited by many tasks: `src/main.ts`, `index.html`, `src/style.css`,
  `package.json`, `TASKS.md`, `planning/32-decisions-log.md`. Keep diffs small, rebase on
  `main` before you finish, and list your changes there in your report.
- **No silent rule changes.** If you change a rule value or add a dependency, add a row to
  `planning/32-decisions-log.md` (number, date, area, decision, why, decision/guess).
  Use the libraries in `package.json` unless a decision says otherwise.
- **Do not edit another agent's claimed task.** If two tasks need the same code, comment in
  the task row and split it, or ask the repo owner.
- **When done:** run the checks, set your row in `TASKS.md` to `done` with the date and a one-line
  note, and commit. Commit subject in the imperative: `Add clock and breach rules (T02)`.
  Keep the commit author `Jason James <teretz@gmail.com>` (set it in local git config).
- **Do not push, open a remote, deploy or delete shared work** unless the repo owner asks.
- **Blocked?** Set the row to `blocked: <reason>`. Do not fake a pass.

## 6. Definition of done

- The task behavior works and fits the hard rules above.
- `npm run typecheck` and `npm run build` pass. Rule tasks also pass `npm test`.
- `TASKS.md` is updated. New choices are logged in `planning/32-decisions-log.md`.
- Your report says: what changed (files), checks run and their result, and what was **not** checked.
