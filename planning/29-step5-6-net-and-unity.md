# 29 — Step 5 and step 6: modes/servers and the Unity move (Dec 24, 2026)

Build record for the last two items of the build order in `23-raid-basis.md`, done with free tools only.
Previous work is in `28-phase1-raid-material.md`.

## Step 5 — modes and server switch (Three.js)

### Data and rules (engine-free)

- `src/data/net.ts`: `MODES` (Solo, Join a friend, PvPvE), two teams of 3 (6 humans max), friendly-fire defaults
  (off inside a team, on between teams, none in solo), the location directory `LOCATIONS`
  (Crawler camp, Depot raid, Grayhaven town; each has its own server name) and `NET` values
  (room code length, public PvPvE slots `pvp-1..6`, sync timings).
- `src/game/net.ts`: room and team rules (`newRoom`, `addPlayer` with cap, private solo and "no joining after
  start", `friendlyFireAllowed`), server names (`blw-<CODE>-<location>`), `switchLocation` with the
  `PlayerHandoff` (stash, kit, mecha state, health) and `makeHandoff` / `applyHandoff`,
  host raid players (`NetRaidPlayer`), the host snapshot (`buildSnapshot` / `applySnapshot`) and
  `hostApplyRequest` (the host decides loot, the old mecha, parked mecha, leaving and exits),
  `hostDamagePlayer`, `hostTimeoutPlayer`.

### Free network option in the browser

- `src/net/session.ts` uses **PeerJS 1.5.x** (MIT) with its **free public broker** `0.peerjs.com` (no key,
  no account). One peer id per room code and location. The host tab is the server for its session.
- Modes: Solo (no network), Join a friend (host a room, friend joins with the code or `?room=CODE`),
  PvPvE (`Find a public depot`: joins the first open public slot `pvp-1..6`, or hosts one when none is open).
- Server switch: the host opens the new location server while the old one is still up, asks every guest for
  its player data (`prepare-move` → `handoff`), hands the data over, sends `move` to the guests, guests join
  the new server with the same id, then the old server closes. Going to the Depot starts the raid there.
- Host raid: the host runs the shared clock, loot taken (`taken` lock), the old mecha, the parked mecha,
  guard contact damage for guests and exit calls; guests send position and action requests only. The host
  sends a snapshot every 150 ms. Other humans draw in the raid view (team A blue, team B red).
- If the host leaves, a guest goes back to solo play in its local raid.

### UI

- Camp card (C in a raid, `?camp=1`): mode chips, room panel (code, server, location, players with team and
  slot, friendly-fire toggle for the host, location directory buttons, Leave session).
- Raid HUD: a Session row (room, mode, humans, your role, team).

### Checked (Dec 24, 2026)

- `npx tsc --noEmit` and `npm run build` pass.
- Rules test (esbuild + node): rooms, slots, teams, cap 6, solo privacy, no joining after start, friendly fire
  defaults and host option, server names, location switch, hand-off, host request validation (pickup distance,
  taken lock, bag rules, old mecha start/board/leave/board parked, small exit), snapshot roundtrip, contact
  damage and downed. ALL PASS.
- Two separate headless Chromium browser contexts over the real free PeerJS broker:
  - host room with code, guest joined via `?room=CODE`, 2 players, slots 0/1, team A;
  - host started the raid: both moved `blw-<CODE>-crawler` → `blw-<CODE>-depot`; shared clock matched;
  - guest pickup accepted by the host (bag 1, taken lock), host could not take the same loot;
  - guest started and boarded the old mecha; host saw the guest in a mecha while itself on foot;
  - host switched back to the crawler: guest followed, camp open, its own stash kept after the hand-off;
  - host left: guest went back to solo with a clear log line;
  - a late guest could not join a started raid (moved server / refused);
  - PvPvE: first tab hosted public slot `pvp-1`, second tab found and joined it as guest;
  - no console errors in any context.
- Screenshots looked at: host camp with room panel, guest in the old mecha in the depot with the Session HUD
  row, guest camp after the hand-off.

### Not done (step 5 limits)

- No weapons, so PvP damage does not happen yet; friendly fire is only a room rule and a HUD/camp value.
- Guests do not attack with guards; guards chase the host and hurt any guest on contact while alerted.
- The shared clock stops when the host's own raid ends, and `R` (restart) is solo only in a session.
- Voice chat is not built (needs a service such as Vivox).
- The two-tab BroadcastChannel lobby from step 4 still exists for the older hand-off test.

## Step 6 — the Unity move (free tools only)

- OhMyGame Unity plugin 0.1.2 installed (`omg plugin add ohmygame/unity`). Commands: `omg unity check`,
  `omg unity test`, `omg unity export`, `omg unity open`, `omg unity status`.
- The Unity project is at the root of this OhMyGame project (what the plugin expects): `Assets/`, `Packages/`,
  `ProjectSettings/` (Unity **6000.3.22f1**). `Library/`, `Logs/`, `Temp/`, `UserSettings/`, `Build/` are ignored.
- `scripts/export-unity-data.ts` writes the engine-free data as JSON to `Assets/StreamingAssets/data/`:
  `raid-config.json`, `raid-map.json` (walls, doors, gates, vents, cover, zones, exits, spawns), `raid-loot.json`
  (loot, meta, 24 enemy posts), `camp.json`, `net.json`.
- C# (`Assets/Scripts/Raid/`):
  - `RaidData.cs`: plain data classes and `JsonUtility` loader for the JSON files.
  - `RaidRules.cs`: port of the core raid rules (create state, clock, heavy-exit states, phase labels, contact
    damage, loot take with bag rules and taken lock, old mecha start/board/leave/board parked, escape and
    result, result line) and camp rules (Garage build, take mecha, goals, `ApplyRaidResult`).
  - `DepotBootstrap.cs`: builds the greybox depot from the same JSON (walls, gates, cover, loot, exits, old
    mecha) and walks a capsule with WASD. View only; it does not run the rules yet.
- `Assets/Editor/RaidSceneBuilder.cs` creates `Assets/Scenes/Depot.unity` and adds it to the build list.
- `Assets/Editor/RaidSelfTest.cs`: headless self-test of the data and the ported rules
  (`-executeMethod Breachline.EditorTools.RaidSelfTest.Run`).
- Free tier: Unity Personal (this PC's Unity 6000.3.22f1 installation), no paid Asset Store packages used.
  - Meta avatars: not built. The adapter script `docs/reference/mecha-depot-looter-shooter/PlayerPlatformAdapter.cs`
    has no licence set; the planning rule says to decide the licence before Unity use.
  - Emerald AI 2025 and CIVIL-AI-SYSTEM are paid assets (owned, per `21-unified-game-and-engine-plan.md`) and
    are not installed in this project; they were left out to keep to free tools.
  - Scrapyard Circuit loops (Junkyard, Garage, Arena) are not moved; only the camp Garage rules are ported.

### Checked (Dec 24, 2026)

- `omg unity check`: "Compiled with Unity 6000.3.22f1: no errors."
- `RaidSelfTest.Run` in Unity batch mode: 40 checks PASS, "ALL PASS" (data counts 60/12/8/3, 24 posts,
  6+2 spawns, 30 walls, 61 cover; clock, heavy exit, storm, timeout loss; damage 100→86 and 400→395; loot bag
  rules and taken lock; Hauler 12 slots/90 hp, Bruiser 120 hp; old mecha start/board/leave/board parked and
  escape; heavy exit closed before 2:00; small exit foot only; camp Garage and goal; lost raid keeps nothing).
- `RaidSceneBuilder.CreateDepotScene`: saved `Assets/Scenes/Depot.unity`, added to the build list.
- `omg unity test` (Unity Test Framework) could not run here: adding `com.unity.test-framework` failed with
  `EPERM` on `Library/PackageCache` inside this workspace path. The self-test above covers the same cases
  without that package.

### WebGL build (checked)

- `omg unity export` / Unity `BuildPipeline` (built-in `Packages/ai.ohmygame.webbuild`, written by the plugin):
  "OHMYGAME: Succeeded with Assets/Scenes/Depot.unity, 0 errors", output in `.ohmygame/build/web` (ignored).
- The build was served from a local static server and opened in headless Chromium: the Unity loader started, the
  console showed `[Breachline] Data loaded: 83 loot, 30 walls, 24 enemy posts.`, no errors, and the screenshot
  showed the greybox depot (grey ground and walls, tan room block, yellow loot blocks, blue player block).
- Fixes found by the WebGL run (all in this commit):
  - StreamingAssets is a URL in WebGL, so `RaidData.LoadRoutine` reads the JSON with `UnityWebRequest`
    (`DepotBootstrap` runs it in a coroutine); the sync `RaidData.Load(dir)` stays for the editor self-test.
  - The WebGL build drops the physics module, so the view builds its blocks from one code-made cube mesh and
    does not use `GameObject.CreatePrimitive` (no BoxCollider / MeshCollider / CapsuleCollider).
  - `Shader.Find` returns null in a build, so `Assets/Resources/GreyboxMat.mat` (Standard shader) is created by
    the scene builder and copied per colour at runtime.
- Environment notes on this PC:
  - The WebGL build failed while `NODE_OPTIONS` (set by the desktop app to preload `node-loopback.cjs`) reached
    Unity's old Emscripten Node. Run the build with `NODE_OPTIONS=` cleared.
  - The Bee build step once failed with "Unable to rename state file 'Library/Bee/TundraBuildState.state'"
    after an aborted build; removing `Library/Bee` fixed it.

### Rules wired into the Depot scene

- `RaidAi.cs` (partial `RaidRules`) adds the rest of the Three.js rules: collision (`RaidBlocked`, with the
  walls, cover, vent, reactor, the old mecha blocker that turns off while it is driven or parked, and the
  foot-only doorways), guards (`MakeEnemies`, `RaidMakeNoise`, patrol / investigate / chase with sight cones
  and line of sight, contact damage), `TickRaid` (clock, storm call reset, noise fade, guards, downed) and
  `RaidActionAt` (what hold E does at a point, with blocked reasons).
- `DepotBootstrap` now runs the raid: WASD with collision and axis slide, hold E for loot pickup (1 s),
  start the old mecha (30 s), board / leave (2 s), small exit call (10 s) and heavy exit call (25 s), the
  exit call reset rules, guard blocks that change colour by state, loot blocks that vanish when taken, and
  an IMGUI HUD (phase, timer, mode, health, bag, chasers, prompt with progress bar, messages). `R` restarts.
- `RaidSelfTest` grew from 40 to 55 checks: spawn and wall collision, old mecha blocker, 24 guards, close
  noise -> chase, far noise -> investigate, sight -> chase -> damage, timer loss through `TickRaid`, and the
  hold-E action at common loot, taken loot, heavy loot on foot (blocked), old mecha (start, board, leave,
  board parked), small exit, heavy exit on foot (blocked), heavy exit before 2:00 (blocked), heavy exit
  open in a mecha, and escape. All 55 PASS (`ALL PASS`).
- WebGL build succeeded again (0 errors) and the page loaded in headless Chromium with no console errors;
  with W held the player block moved, and the HUD showed the raid timer, health, bag and the start message.
  Guards showed as dark red blocks. I did not drive a full pickup/escape run in the browser; those flows are
  covered by the rule checks.

## Weapon, shooting and friendly fire (Three.js raid)

- `WEAPON` in `src/data/raid.ts`: Depot Pistol, 12 damage per hit, 0.35 s cooldown, 38 m range, 0.75 m
  shot half-width, 16 m noise radius (a shot is loud, guards come to look), 0.35 s tracer life. Every human
  in the raid has it. Placeholder visuals only: a yellow tracer box, red for a hit, grey for a blocked shot.
- `hostApplyShot` in `src/game/net.ts` is the single weapon rule. The host server calls it for its own shots
  and for each guest `fire` request: it rate-limits on the shared raid clock, stops the shot at walls and
  high cover, picks the nearest other active human on the shot line (foot 0.45 m half-width, mecha 1.2 m),
  and checks `friendlyFireAllowed` (inside team off by default, on when the host turns it on, between teams
  on, solo none). A blocked shot does no damage and shows a grey tracer and a note. An allowed hit takes 12
  HP; at 0 HP the target is downed (phase lost) and keeps nothing. Shots and tracers travel in the host
  snapshot so guests see them within about 150 ms.
- `src/main.ts`: F or left click fires along the camera yaw. Solo and host fire at once; a guest sends
  `{ type: 'req', req: { type: 'fire', dx, dz } }` and the host answers with a note to the shooter and to the
  person hit. The HUD shows a Depot Pistol row with the friendly-fire rule in force, and the prompt shows the
  weapon hint when no hold-E action is nearby. Dev hooks: `raid.fire()`, `raid.setFire(bool)`,
  `raid.aim(dx, dz)`, `raid.shots()`, `raid.net().raidPlayers`.
- `src/scene/raid.ts`: shot tracer pool drawn from `rs.shots`; noise colour for `shot`.
- Checked with typecheck and `npm run build`; then a live headless run against the free PeerJS broker:
  - Solo: one fire gives a 38 m tracer and a `shot` noise; a second fire right away is held by the cooldown;
    after 0.5 s the tracer is gone. Screenshot showed the tracer, the yellow noise circle, the prompt and
    the Depot Pistol HUD row; guards turned to chase/search after the noise.
  - Two tabs (PvPvE, slots 0 and 1, team A): default inside-team friendly fire OFF made the host's shot
    `block` and the guest stayed at 100 HP. After the host turned inside-team friendly fire ON, the host shot
    took the guest 100 -> 88 (`hit`). The guest's fire request took the host down by a shot (`hit` on both
    tabs, host health fell). Seven host hits were logged and the guest ended `lost`, and the guest tab showed
    `lost`. No console errors on either tab.
- Limits: shots only hit humans (guards have no health yet, so shooting does not hurt them; it only makes
  noise). A guest's shot is applied by the host on the next host frame; tracers for a guest appear on the
  next snapshot. The Unity scene has no weapon or network yet.

## Guards for all players and the raid after the host leaves

- `tickGuardsMulti(rs, dt, humans)` in `src/game/raid.ts` replaces the one-player guard tick. A shared
  raid passes every active human (host and guests). Each human wakes the closest `maxActive` guards inside
  `activeRadius`; a guard takes the nearest human it can see (vision range by that human's mode, sight
  cone, clear line of sight), chases the last spot it saw, attacks the human in contact range, and goes back
  to investigate or patrol as before. It returns how many chasing guards are in attack range per human id.
  The solo tick now calls the same function with one human, so solo behaves as before.
- `hostStepRaid(rs, dt, players, hostId)` in `src/game/net.ts` is the one shared tick on the host server:
  clock, noise and tracer fade, storm call reset, timer loss for everyone still inside, movement noise for
  the host and each moving guest, one guard tick over all active humans, and guard contact damage to the
  host (`rs.health`) or to a guest's record. The host record (`me`) stays in step with `rs`; its `moving`
  flag now drives host step noise.
- After the host's own character leaves or goes down: `rs.phase` keeps the host's own outcome (`escaped`,
  `lost`), the host record copies it once, and the shared tick keeps running while at least one guest is
  active. Timer at 0 loses the active guests and leaves the host's escaped state alone. `RaidState` has a
  `sharedRunning` flag: while it is on, `raidMakeNoise` and `raidStartOld` still work, so guests can pick
  up loot, start the old mecha and call exits with the host as a spectator. The clock stops only when no
  human is active.
- Host escape now goes through `hostApplyRequest(rs, me, { type: 'exit', exitId })` and is mirrored into
  `rs`, so the host's `escaped` result is recorded without ending the guest raid. `stepRaid` no longer runs
  `tickRaid` for the host in a session (the shared tick does it once). `hostDamagePlayer` and
  `hostTimeoutPlayer` are no longer used by the host loop.
- Checked:
  - Engine-free rule test (esbuild + node): 23 checks, `ALL PASS` — solo guard sight/damage; a guard chases
    a guest 60 m from the host while the host takes no damage; a guard near the guest hears guest noise;
    guards chase the nearer human; host escape -> clock, guards, noise, old-mecha start and guard damage all
    keep working for the guest; host downed -> guest not ended, clock and guards go on; timer at 0 loses a
    guest still inside, keeps an escaped guest's result and does not overwrite an escaped host; clock stops
    when nobody is active.
  - Live two-tab run over the free PeerJS broker (PvPvE, depot): guest at a guard post with the host 34 m+
    away -> guard chased the guest, guest 100 -> 83.5 HP, host stayed 100. Host escaped through the west
    small exit (`escaped` on both the state and the host record); the next 1.5 s advanced the host clock by
    1.48 s and the guest's snapshot clock by 1.40 s with the guest still `active`. Guest then went to
    another guard post: chased again, 67.9 HP. Guest escaped through the east small exit; the host record
    showed `escaped`; the clock then stopped (0 s advance once both were out). No console errors.
- Limits: if the host closes the tab or leaves the session, the server is gone and the guest goes back to
  solo (existing P2P limit; there is no dedicated server). The HUD "guards chasing you" count shows guards
  chasing any human in the session, not only you.

### Not done (step 6 limits)

- The Unity scene has no weapons or PvP, no camp or Garage UI, and no audio.
- No shared-session network code in Unity yet (the host/guest protocol is TypeScript in `src/net/session.ts`).
- The HUD uses Unity IMGUI (`OnGUI`), not a Unity UI canvas.

## How to run

Three.js game (unchanged):

```bash
npm run dev            # http://localhost:3000
```

Unity side (from the project root):

```bash
export PATH="$HOME/AppData/Local/omg/bin:$PATH"
omg unity check        # compile check without a window
omg unity open         # open the Unity Editor (Assets/Scenes/Depot.unity)
omg unity export       # WebGL build into .ohmygame/build/web
./node_modules/.bin/esbuild scripts/export-unity-data.ts --bundle --platform=node --format=esm --outfile=.ohmygame/export-unity-data.mjs && node .ohmygame/export-unity-data.mjs
```

Note: because the Unity project now sits at the project root, OhMyGame's `omg play` targets the Unity WebGL
build. The Three.js version runs with `npm run dev`.
