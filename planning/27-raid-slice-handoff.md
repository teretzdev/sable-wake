# 27 — Handoff: first playable raid slice

Written Dec 24, 2026. This file lets a third person (or another AI agent) pick up the
raid work without reading the chat. Read this file first, then `23-raid-basis.md`.

Reference sources on Google Drive: [Mecha Depot handoff folder](https://drive.google.com/drive/folders/1peRU3wtbNmF0Z5zfSkzQj-l0kaZloO35)
(raid loop, map shapes, rules; local copy in `docs/reference/mecha-depot-looter-shooter/`) and
[Sablewake handoff folder](https://drive.google.com/drive/folders/1FzRSV6nScWqm1jWeQvkAh7fy1i7q3R_D)
(zip: [sablewake-handoff.zip](https://drive.google.com/file/d/16kUXt8siOMGNoQcfbIvC5XAZVLOFQNdx/view);
local copy in `docs/reference/sablewake/`). Full list: `24-resource-table.md`.

## Where things stand

- Repo: `teretzdev/sable-wake` (new, Dec 24, 2026; the old copy is `teretzdev/crossworlds`). Branch `freebuff/bcb045b224925db0a336b4ea`, also merged to `main`.
- **Steps 1 and 2 are built (Dec 24, 2026):** raid data and map shapes in `src/data/raid.ts`,
  rules in `src/game/raid.ts`, the greybox map view in `src/scene/raid.ts`, wiring in
  `src/main.ts`, `index.html` and `src/style.css`. Start it with `?raid=1` (on foot) or
  `?raid=mecha` (in a mecha). The notes below are the spec it was built from; see the last
  section for what was checked.
- OhMyGame could not build it on Dec 24: all 10 free `oc/` models returned
  `429 Free usage limit reached`. The slice was built directly by Buffy. See `26-ai-setup.md`.
- The OhMyGame setup using 9Router free models on the default model, including a small
  edit test, is verified — see `26-ai-setup.md`.

## The goal

Start the first playable raid slice, in the build order of `23-raid-basis.md`:

1. **Raid config and map shapes** — data in `src/data/`; raid state types and rules in `src/game/`.
2. **One greybox depot map in Three.js** — 120 × 120 m map from the 12-piece kit; one player
   with two modes (on foot, in a mecha); storm timer; small exit and heavy exit; loot boxes;
   old mecha start.

Steps 3–6 (noise and enemy AI, camp and crawler, modes/server switch, Unity move) are **not**
in this slice. Do not add enemy AI, multiplayer, or art. Shapes and flat colours only.

## Rules that must not break

- Data and rules are engine-free: no `three` import in `src/data/` or `src/game/`.
  The view goes in `src/scene/`, the wiring in `src/main.ts`.
- Keep the town, Hinge, lab and capers working as they are. Do not regress `?zone=`, the Hinge
  start, the shop, the capers or the save dev hook.
- Plain words in raid rules: no story names. Existing Breachline names (Grayhaven, Neon Grid,
  Marrowhold, the Hinge, Doctor Marrow) stay where they already are.
- No downloaded models or textures. Art is built in code.
- Never commit `exports/` or `research/`; never commit secrets (`.env.local` holds `GITHUB_TOKEN`
  and is ignored).
- Licence: all rights reserved, Jason James 2026. Commit author and committer: `Jason James
  <teretz@gmail.com>`. Footer: `🤖 Generated with Freebuff` / `Co-Authored-By: Freebuff
  <noreply@freebuff.com>`.
- Default git flow: commit on the branch, merge `--ff-only` into `main`, push `main` and the branch.
- Do not commit `dist/`, `node_modules/`, `.ohmygame/`.

## Agreed slice behaviour (from 23-raid-basis.md and the Mecha Depot chat)

Raid clock: 5 minutes for the first test. Small exits open at the start. Heavy exit opens at
2:00. The storm closes the heavy exit at 4:00 (1 minute before the end). At 0 the raid ends
and the loot is lost.

| | On foot | In a mecha |
|---|---|---|
| Move speed (guess) | about 6.5 m/s | about 3.2 m/s |
| Can pass | small doors and vents | wide gates and open yards only |
| Bag | 10 small items (common, rare) | 4 heavy items (heavy, fuel) |
| Exit | small exit, 10 s call | heavy exit, 25 s call |

Hold-E actions and times (from `RAID_PROPS`): pick up loot 1 s; board or leave a mecha 2 s;
start the old mecha 30 s; call small exit 10 s; call heavy exit 25 s; revive partner 15 s
(not in this slice). Releasing E or leaving the exit zone resets the hold or the call.
Escape = the result keeps the bag; loss (timer at 0) = nothing kept.

Per-raid counts: 60 common, 12 rare, 8 heavy, 3 fuel cells, 1 old mecha, 2 small exits,
1 heavy exit, 6 foot spawns and 2 mecha spawns (all spawns 15 m or more apart).
Enemy AI count (24, 12 active at once) stays in `RAID_PROPS` for step 3; no AI in this slice.

Friendly fire (row 41) and teams do not matter in solo; do not build them now.

## Proposed design (a plan, not yet agreed in code — change it if a test shows a better way)

### Map (metres, centred on 0,0; x east, z south; map −60..60)

Compound: x −38..38, z −36..36, wall thickness 0.8 m, depot walls 5 m tall.

- **Outer yard**: everything outside the compound. Ring road look at radius 44–48 m.
  4 towers at the outer corners (landmarks by shape), crate stacks near foot spawns,
  tanks, broken walls, pipes.
- **South wide gate** (centred x 0, on z 36, 7 m wide): "open yard" route into the central yard.
- **West wide gate** (centred z −6, on x −38, 6 m wide): route into hangar bay 2.
- **Hangar row**: x −38..−18, z −36..22, split by walls at z −16 and z 4 into three bays.
  Each bay opens to the central yard through a wide gate on x −18 (centred z −26, −6, 12).
  One parked mecha dummy in each bay; crates, a tank.
- **Old mech bay**: x 18..38, z −36..−8. Wide gate on x 18, z −24..−20. One old mecha at
  (29, −22). On foot, reach it through the **vent**.
- **Vent (foot only)**: low tunnel at x 25.1..27.1, from z −45 (outer yard) to z −29
  (inside the old bay), crossing the north wall gap at x 24.9..27.3. Side cubes + top cube,
  brown. Mecha blocked.
- **Reactor room**: x 16..38, z 10..36. Wide gate on x 16, z 21..25. Reactor core (white glow)
  at (27, 23). 3 fuel cells on a ring 4.6–8 m around the core; rare and heavy loot here.
- **Small rooms (foot only)**: two brown 3.2 m rooms in the south-west pocket
  (x −38..−18, z 22..36): room A x −36..−29, z 24..31; room B x −26..−19, z 25..32.
  Each has a 2 m doorway on its east wall (mecha blocked).
- **Central yard**: x −18..18, z −36..36 plus the east pocket x 18..38, z −8..10.
  Cover at 3 heights: crates, tanks, pipes, broken walls, one catwalk + ramp (visual only:
  no vertical movement in this slice), walls.

Exits (outer yard, south side): small exit 1 at (−46, 52), small exit 2 at (46, 52);
heavy exit (wide gate with crane) at (0, 50).

Spawns: foot — (16, −50) default, (−50, −46), (−16, −50), (50, −46), (50, 26), (−50, 26);
mecha — (34, 48) default, (−34, 48).

### 12-piece kit (draw each once in `src/scene/raid.ts`)

wall panel · wall with door · wide gate (2 pillars + top bar) · ramp · catwalk (deck + rails)
· pipe (long cylinder) · tank (lying cylinder on 2 supports) · crate stack (3–5 cubes, slight
rotations) · broken wall (3–4 cubes at odd angles) · vent (2 side cubes + top cube) ·
mecha dummy (body + 2 legs + 2 arms) · tower (tall cylinder + top cube).

Colours: dark grey ground; mid-grey depot walls; brown rooms and vent; yellow common loot;
orange rare loot; white glowing fuel cells; green exits; blue player; grey mecha dummies.
Ash look: warm grey fog, low sun with shadows, hemisphere light.

### Data shape (`src/data/raid.ts`)

- Keep `RAID_PROPS`. Add a few guess values: `footSpeed: 6.5`, `mechaSpeed: 3.2`,
  `footRadius: 0.45`, `mechaRadius: 1.5`, and interaction radii
  (`lootPickupRadius: 2.4`, `boardMechaRadius: 4.2`, `oldMechaRadius: 4.6`,
  `smallExitCallRadius: 2.8`, `heavyExitCallRadius: 5.5`).
- Zones: `RAID_ZONES` — id, name, rect; order matters for lookup:
  vent, rooms, reactor, oldbay, hangars, yard (compound), outer.
- Shapes: `RAID_WALLS` (x1,z1,x2,z2, h, tone `depot` | `room`), `RAID_DOORS` (small, foot only:
  x, z, along `x` | `z`, width, tone), `RAID_GATES` (wide, passable: x, z, along, width),
  `RAID_VENTS` (x, z1, z2), `RAID_COVER` (kind, x, z, rot, w, d, h).
- `RAID_REACTOR = {x, z}`, `RAID_OLD_MECHA = {x, z, rot}`, `RAID_EXITS` (id `small1` | `small2` |
  `heavy`, kind, name, x, z), `RAID_SPAWNS_FOOT` (6), `RAID_SPAWNS_MECHA` (2).
- Loot: `LOOT_META` (name, bag `small` | `heavy`, colour) and `RAID_LOOT` (id, kind, x, z),
  generated once with a seeded random (mulberry32, seed 20261224) using area quotas:
  common: outer 20, yard 14, hangars 9, rooms 6, old bay 6, reactor 3, vent 2 = 60;
  rare: hangars 6, old bay 2, reactor 3, rooms 1 = 12;
  heavy: yard 2, hangars 3, reactor 3 = 8; fuel: reactor 3. Reject spots that hit a blocker,
  sit within 2.6 m of another loot or within 3.6 m of the old mecha or near exits/spawns.
- Collision (derived in `src/data/raid.ts`): `RAID_BLOCKERS` (walls, cover with rotated
  bounding box, room walls, vent sides, reactor core, old mecha dummy, parked dummies) and
  `RAID_MECHA_ONLY` (each small doorway and the vent). `raidBlocked(x, z, r, mode)` checks map
  bounds (`|x|, |z| ≤ 59.5 − r`), blockers, and for `mecha` the foot-only blockers.
  `raidZoneAt(x, z)` returns the zone.

### Rules (`src/game/raid.ts`, engine-free)

- `RaidState`: `time`, `phase: 'active' | 'escaped' | 'lost'`, `mode: 'foot' | 'mecha'`,
  `mechaKind: 'none' | 'brought' | 'old'`, `small: LootKind[]`, `heavy: LootKind[]`,
  `taken: Record<string, true>`, `oldMecha: {started, boarded}`, `parked: {x, z, rot, kind} |
  null`, `call: {exitId, progress} | null`, `result: {keptSmall, keptHeavy, mecha} | null`.
- Functions: `createRaidState(mode)`, `tickRaid(rs, dt)`, `raidSecondsLeft(rs)`,
  `heavyExitState(rs)` (`closed` < 120 s, `open`, `storm` ≥ 240 s), `raidActionAt(rs, x, z)`
  (nearest hold-E action or blocked reason), and the small state changes: take loot, start old
  mecha, board old / parked, leave mecha at (x, z, rot), complete exit call.
- Hold progress is a timing detail of the input layer; keep the numbers in one place.

### Wiring (`src/main.ts`, `index.html`, `src/style.css`)

- New `src/scene/raid.ts`: `buildRaid()` returns `{group, update(timeSec, dt, view)}`. It draws
  the map, loot, exits, old mecha, a parked mecha group and the avatar (foot capsule + blocky
  blue mecha). It animates loot bob, reactor pulse, exit colours (dim / bright / red), a light
  beam over a calling exit, and the bay alarm light when the old mecha starts.
- `state.raid: RaidState | null`. `enterRaid(mode, spawnIndex = 0)`: hide the town, Hinge and
  lab groups; show `raidView.group`; place the player at a spawn; `player.setCollision(
  raidWalkable, () => 0)`; `document.body.dataset.zone = 'raid'`; own sky/fog/light setup.
  `player.group.visible = false` every raid frame (the raid avatar replaces Doctor Marrow).
- `stepGame`: if `state.raid`, run the raid branch and return (no town clock, heat, guards,
  hazard or syncDay). Movement speed = foot/mecha speed. Holding E stops the player and grows
  the hold for the current action; releasing E or leaving the zone resets it and clears
  `rs.call`. `tickRaid` runs each step.
- Input: in a raid, `E` adds to the key set (hold), `R` restarts the raid, `F` does nothing;
  `interact()` returns early in a raid. `V` (camera view) still works.
- HUD in a raid: raid timer, phase `RAID` / `STORM` / `OUT` / `LOST`, zone name, mode, small
  and heavy bag, "Raid exits" rows (small exits: OPEN / calling; heavy: opens in mm:ss / OPEN /
  closed by storm), prompt with hold progress, result line and "Press R to restart". Hide heat
  and warrant rows.
- Entry: `?raid=1` starts on foot; `?raid=mecha` starts in a mecha. Normal Hinge start and
  `?zone=` stay as they are.
- Dev hook `__breachline.raid`: `start(mode, spawn?)`, `state()`, `action()`, `holdE(down)`,
  `restart()`. `__breachline.tick(seconds)` already steps the game for hidden-tab tests.
- `src/style.css`: add `body[data-zone='raid']` colours (dark grey HUD, not the town colours).

## How to run and check

```bash
npm install                 # only if node_modules is missing
npx tsc --noEmit            # type check
npm run build               # type check + static site in dist/
npm run dev                 # http://localhost:3000 (host 0.0.0.0)
```

Then open `/?raid=1` and `/?raid=mecha` in the preview browser and check:
- the map reads as a depot with the zones above; spawn is clear of walls;
- on foot: pick up a common item (1 s hold), enter a small room, enter the vent to the old bay;
- mecha: blocked by the vent and small doors, opens loot from the heavy/fuel spots only;
- old mecha: 30 s start (alarm on), 2 s board, drive out the old bay wide gate;
- exits: small exit 10 s call on foot; heavy exit blocked before 2:00, opens 2:00, closes
  with the storm at 4:00; beam shows while calling; leaving the zone resets the call;
- timer at 0 shows lost; R restarts; result after escape shows kept items.

Useful dev checks in the browser console (dev build):
`__breachline.raid.start('foot')`, `__breachline.raid.holdE(true)`,
`__breachline.tick(10)`, `__breachline.raid.state()`, `__breachline.raid.action()`.
Also re-check the old game still starts: `/`, `/?zone=scifi`, shop E, save hook.

**OhMyGame draft (Dec 24, 2026):** chat `ed153b4d` added enemy AI and camp (steps 3 and 4,
uncommitted when the VM was restored). It type-checks and builds, but a play test found
serious bugs (raid clock, spawn kill, old mecha impossible). See `28-playtest-and-improvements.md`
for the findings and the fix plan.

**Checked on Dec 24, 2026 (built slice):** `npx tsc --noEmit` and `npm run build` pass. In the
cloud browser at `/?raid=1` and `/?raid=mecha`: loot counts 60/12/8/3; loot pickup on foot (1 s)
and in the mecha (heavy and fuel only; small blocked); old mecha 30 s start, 2 s board, 2 s
leave (parked), re-board; the mecha blocked by the vent mouth and a room doorway while foot
passes both; wide gates (south, west, old bay) passable in the mecha; small exit call on foot
with reset on release and on leaving the zone, then escape; heavy exit closed at the start,
opens after 2:00, call with reset on release, escape with the old mecha; timer at 0 gives the
lost result; `R` restarts. The Hinge start, `?zone=scifi` and the save hook still work. The
map was looked at in three screenshots (foot start, mecha at the south gate, old mech bay).
Not checked: the storm closing the heavy exit live in the browser (only the data rule),
small exit "escape" with loot in the bag (0 items kept in that run), and the mecha touch
on a real GPU.

## OhMyGame and 9Router (optional help)

The user asked to use OhMyGame (`omg`) by default for the work. Full setup and restore steps
are in `26-ai-setup.md`. Short version after a VM restore (processes do not survive):

```bash
export PATH="$HOME/.local/bin:$PATH"
(cd ~ && nohup setsid 9router --no-browser --skip-update --host 127.0.0.1 --log >> ~/.9router/server.log 2>&1 < /dev/null &)
# wait, then: curl -sS -m 5 http://127.0.0.1:20128/v1/models
omg chat start --mode auto
omg chat send --chat <id> "<brief>"
```

- 9Router is local only (`127.0.0.1:20128`). Its dashboard password is still the first-run
  `123456`; tell the user to change it.
- The default provider is `p9router` with the 10 free `oc/` models; default model
  `oc/deepseek-v4.1-flash-free`. See `26-ai-setup.md` to refresh dead free models.
- Never run `pkill -f 9router` (it kills its own shell); kill by PID.
- The free model reads files well but needs a tight brief and a check after every turn.
  Use `omg chat show --chat <id>` and `git status` to see what it changed. Also give it the
  "Rules that must not break" section above.
- `omg chat undo <changesItem> --chat <id>` reverts one turn of file changes.

## Open points (not blockers for the slice)

- Three layers (Grayhaven / Neon Grid / Marrowhold) as raid skins: still undecided (same 120 × 120
  map, one skin per raid). Do not build skins now.
- Ramp and catwalk are visual only in the slice (no vertical movement). Add height later if a
  test needs it.
- Noise circles, enemy AI (VerdantAI patterns), team rules and friendly fire are step 3 and
  later; `RAID_PROPS` already holds the numbers.
- Camp/prepare screen, stash and Garage are step 4. Until then, `?raid=1` / `?raid=mecha` is
  the entry point.
- Scrapyard Circuit edits (`teretzdev/scrapyard-circuit`, `planning/20-scrapyard-circuit.md`)
  and the fresh repo purge still wait for the user.
