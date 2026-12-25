# TASKS.md — task board

Work other agents can pick up. Read `AGENTS.md` first.

## How to claim a task

1. Pick one `open` task.
2. Make a branch: `agent/<task-id>-<short-name>`.
3. Change the row status to `claimed: <your name>`.
4. Touch only the files in the "Owns" column, plus tests and docs your task needs.
5. When done, set the row to `done` with the date and a one-line note. Commit.

Status values: `open` · `claimed: <name>` · `blocked: <reason>` · `done`.

Tasks with no shared files are safe to do in parallel. `src/main.ts`, `index.html`,
`src/style.css`, `package.json`, `TASKS.md` and `planning/32-decisions-log.md` are shared:
keep diffs small and rebase before you finish.

**Good first parallel set:** T01, T02, T03, T04, T05, T06 (separate engine-free files).
T10 is the app shell that later view tasks plug into.

## Phase 0 — Repo baseline

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T00 | Repo baseline: planning docs, agent rules, task board, starter app (Vite + Three.js + TS) | `planning/README.md` | repo root, `package.json`, `src/main.ts`, `src/style.css`, `index.html` | `npm run build` passes; `npm run dev` starts | done 2026-12-25 |

## Phase 1 — Engine-free data and rules (`src/data`, `src/game`, `tests`)

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T01 | World, town, breach and shop data tables | 03, 04, 10, 12 | `src/data/world.ts`, `src/data/shops.ts`, `src/data/types.ts` | 8 districts, 8 landmarks, 12 breaches, timed schedules, 3 shops, stock and prices match the docs; typecheck passes | open |
| T02 | Clock and breach rules (R11–R17, R29–R30) | 02, 03, 04 | `src/game/clock.ts`, `src/game/breach.ts`, `tests/breach.test.ts` | 72-min day; timed windows for B01/B03/B04/B10; 4 s channel; key recharge 10 min; hazards + wards; crew gate; Wait blocks; tests pass | open |
| T03 | Inventory, shop, job and rank rules | 02 (R7, R23–R25), 04, 12 | `src/game/inventory.ts`, `src/game/shop.ts`, `src/game/jobs.ts`, `tests/shop.test.ts` | 8 shared + 4 pocket slots; 3 currencies 1:1 with 10% fee; prices from 04; ranks at 3 and 8 jobs; buy, sell, exchange, hints, key copy, key recharge; tests pass | open |
| T04 | Heat, warrant, downed/fall and save rules | 02 (R8, R19–R22), 12, 22 | `src/game/heat.ts`, `src/game/save.ts`, `tests/heat-save.test.ts` | heat 0–5 per zone; 8 game hour warrant; 30 s downed; 10% currency loss; save `saveVersion: 1` round trip and bad-version reject; tests pass | open |
| T05 | Raid data and map: 120 × 120 depot from the 12-piece kit | 23, 27, 29 | `src/data/raid.ts`, `tests/raid-data.test.ts` | counts 60/12/8/3 loot, 1 old mecha, 24 enemy posts, 6+2 spawns, 2 small exits + 1 heavy exit; zones, walls, doors, gates, vents, cover, blockers per 27; seed 20261224; tests pass | open |
| T06 | Raid rules: clock, loot, old mecha, exits, result | 23, 27 | `src/game/raid.ts`, `tests/raid.test.ts` | 5:00 clock; loot 1 s; start old mecha 30 s; board/leave 2 s; small exit 10 s; heavy exit opens 2:00, storms 4:00, call 25 s and resets on leave; bags 10 small / 4 heavy; lost at 0:00; result kept/lost; tests pass | open |

## Phase 2 — Three.js town

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T10 | App shell: state, game loop, input, HUD frame, URL params | 12, 21 | `src/main.ts`, `index.html`, `src/style.css`, `src/ui/hud.ts` | starts in Grayhaven; `?zone=modern\|scifi\|fantasy` works; small hooks for view tasks; dev server starts and build passes | open |
| T11 | Town map from data: river, bay, Old Bridge, districts, roads, 8 landmarks, buildings | 03, 10, 12 | `src/scene/town.ts`, `src/scene/landmarks.ts` | built from `src/data/world.ts`; every landmark matches L1–L8 shape and spot; walkable collision; no hand-placed map blocks | open |
| T12 | Three zone skins and day/night look | 10, 12 | `src/scene/skins.ts`, `src/scene/textures.ts` | Grayhaven, Neon Grid and Marrowhold look per 10; 36/36 light/dark; all textures made in code | open |
| T13 | Player controller and camera | 12 | `src/scene/player.ts` | WASD; mouse drag turn; wheel zoom; V first/third person; buildings, cover and river rules block movement | open |
| T14 | Breach gates, markers, crossing and hand-off | 02, 03, 12 | `src/scene/gates.ts`, `src/scene/markers.ts` | B01–B12 state lines from rules; hold E 4 s to cross; key/ward messages; F hand-off works between two local tabs | open |
| T15 | Breacher shops UI: Rift & Co., The Gateworks, The Threshold | 04, 12 | `src/ui/shop.ts` | buy, sell, exchange (10% fee); Wait; rank 1–3; job board; key copies; hints; key recharge | open |
| T16 | Town life: 10 Grayhaven NPCs with schedules, needs and use spots | 10, 21, 22 | `src/data/townLife.ts`, `src/scene/townLife.ts` | 10 agents with home, workplace, role, routine; needs interrupt work; travel on the shared map; 72-min clock drives it | open |
| T17 | Town heat, guards, chases and warrant | 02 (R8, R9, R22, R29–R30), 12 | `src/scene/guards.ts`, `src/game/heat.ts` hooks | City Police, Grid Security, Town Watch looks; patrol day/night; chase at heat 3+; 20% fine and shop doorstep safe; warrant in all 3 zones | open |

## Phase 3 — Depot raid view, AI and network

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T20 | Raid greybox view and playable loop on foot and in a mecha | 23, 27 | `src/scene/raid.ts`, raid wiring in `src/main.ts` | `?raid=1` and `?raid=mecha` work; hold-E actions with progress; bags, exits, old mecha, result; R restarts; raid HUD | open |
| T21 | Raid AI and noise | 23, 27 | `src/game/raidAi.ts`, `src/scene/raidAi.ts` | 24 enemy posts, max 12 active; patrol, investigate noise, sight cone + line of sight, chase, contact damage; noise circles; mecha loud, foot quiet | open |
| T22 | Weapon and friendly fire: Depot Pistol | 23, 29 | `src/game/weapon.ts`, `src/scene/tracers.ts` | 12 damage, 0.35 s cooldown, 38 m range, 0.75 m half-width, 16 m noise; walls and high cover block; friendly-fire defaults; tracers | open |
| T23 | Free browser multiplayer: solo, join a friend, PvPvE | 23, 29 | `src/data/net.ts`, `src/game/net.ts`, `src/net/session.ts` | PeerJS public broker; room codes; two teams of 3, cap 6; host is server; snapshot; server switch hand-off; no late join after start | open |
| T24 | Camp, crawler, Garage and stash | 23, 29 | `src/game/camp.ts`, `src/data/camp.ts`, `src/ui/camp.ts` | prepare (kit or mecha + goal); stash; Garage build/take; result keep or lose | open |
| T25 | Scrapyard Circuit side: Junkyard, Garage, Arena | 20, 23 | later task files | camp side loop works; Scrapyard as raid Map 2; warehouse block as Map 3 | open |

## Phase 4 — Hinge lab and capers (villain mode; separate scenes)

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T30 | Hinge Hall, Room Dial, 3 front doors and Hinge front in town | 12, 13 | `src/scene/hinge.ts`, `src/data/hinge.ts` | start in Hall as Doctor Marrow; dial turns Modern / Sci-fi / Fantasy; doors enter each zone at the Hinge front; staff door returns; hazards off in Hall | open |
| T31 | Map Room, Theatre, Caper 1 and Mother's vat | 12, 13, 14 | `src/scene/lab.ts`, `src/data/lab.ts`, `src/game/capers.ts`, `src/game/vat.ts` | plan Caper 1 at the table; 3 jobs in 3 zones; reward 2 storm charges + Applause; vat brews 12 game min; wake Stitched Colossus; Evil plans HUD | open |
| T32 | Caper 2, Marrow Tonic, Suspicion, back doors, Room Dial Lock | 13, 14, 18-session-summary | `src/game/suspicion.ts`, `src/game/lock.ts`, `src/game/tonic.ts` | Caper 2 prep and loot; tonic brew/sell/hum at 10; suspicion 0–6 per layer; 8 back doors; lock sockets/keys within 30 s; tests pass | open |
| T33 | Capers 3–6 and other monsters | 13, 14, 15, 16, 17 | later task files | capers playable with jobs, twists and unlocks | open |

## Phase 5 — Unity migration (after the browser loops are proven)

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T40 | Unity 6000.3.22f1 project, data export to StreamingAssets, rule self-tests | 29, 30 | Unity project folders, `scripts/export-unity-data.ts`, `Assets/Editor/*` | same JSON data; batch compile has 0 errors; rule self-tests pass | open |
| T41 | Collider layers, `WorldBuild` helper and physics self-test | 31 | `Assets/Scripts/World/WorldBuild.cs`, `ProjectSettings/TagManager.asset` | layers 8–16; Box/Cyl/Mesh make mesh + collider; trigger layers overlap-only; wall blocks capsule, doorway passes, cover blocks shot, loot/exit triggers fire, gate collider follows state | open |
| T42 | Depot raid in Unity with colliders | 29, 31 | `Assets/Scripts/Raid/*`, `Assets/Scenes/Depot.unity`, `Assets/Editor/RaidSceneBuilder.cs` | ground, walls, gates, cover, loot and exits from `WorldBuild`; player CharacterController; guards NavMeshAgent; walk, loot, start/board mech, exit; WebGL keeps physics | open |
| T43 | Humanoid prefab and Emerald AI 2025 test scene | 30 step 1, 31 §4 | `Assets/Scripts/Ai/*`, `Assets/Prefabs/Guard_Humanoid.prefab`, `Assets/Scenes/GuardSelfTest.unity`, `Assets/Editor/GuardPrefabBuilder.cs` | one guard walks waypoints, investigates noise, chases and attacks a capsule player; batch self-test passes | open |
| T44 | Moveen procedural animation on the humanoid rig | 30, 31 | blocked | user must add Moveen to the project first; do not write walking animation code before that | blocked: waiting on user |
| T45 | Town, Hinge, lab, raid views and uGUI in Unity + WebGL | 30 phases 2–4 | later task files | town walk, shops and gates, capers, HUD; WebGL build loads with no console errors | open |

## Phase 6 — Mission content, tools and polish

| ID | Task | Read | Owns | Done when | Status |
|---|---|---|---|---|---|
| T50 | "The Quiet Ledger" mission | 07, 11, 12 | `src/data/mission.ts`, `src/scene/quietLedger.ts` | beats, NPCs and the Broker as in the brief; playtest script passes | open |
| T51 | WorldSmith batch 2 and licence check (W6) | 08, 26 | `planning/08-worldsmith-plan.md`, data tables | NPCs, routines, events, rumours and side quests rewritten in our words; licence noted for every outside asset | open |
| T52 | Audio, minimap, 3D labels, mobile controls | 12 | later task files | features work; frame rate checked on a normal GPU | open |
| T53 | Playtest rounds and fixes | 05, 16, 17 | playtest notes in `planning/` | runs follow `05`; findings fixed or logged | open |
