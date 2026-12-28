# IRONHOLD session log — 2026-12-23

Repo: https://github.com/teretzdev/ironhold (public), branch `main`.
This log covers the session on 2026-12-23. Times are UTC.

## Session scope

1. Rebuild the IRONHOLD 3D ring level from the WorldSmith.io 2D map (item 54).
2. Test walk-through mode in the ring viewer: collision, doors, the round hall
   and the entrance stairs. Fix anything that blocks movement.

## User messages

- Ask to build the ring 3D level from the WorldSmith generated map (item 54),
  working on worldsmith.io under the user's login, never handling the password.
- "Test walk-through mode in the ring viewer: check collision, doors, the round
  hall and the entrance stairs, and fix anything that blocks movement."
- Ask for this session record, a push to GitHub and a handoff summary for the
  developer who will combine the "WS - ..." and "1 - ..." project modules into
  one unified game build.

## Actions and outputs

### 1. Map-driven ring rebuild

- Map item 54 on WorldSmith.io (`6b2b10dcb1086f459281a858`). Raw JSON and map
  files are in `raw/54_*`, `md/54_*`, `maps/54_*`, `images/54_*.png`.
- Commits: `4550b42` (Build the ring 3D level from the WorldSmith generated map),
  `1b35193` (merge of `origin/main`).
- 3D scale S=5, origin at map cell (23,16). Layout:
  - Room 1 pit `x[-20,20] z[-20,20]`
  - Room 2 round hall, centre `(2.5,-47.5)`, radius 22.5; openings at 0° (door-5),
    90° (door-1, +z toward the pit) and 180° (door-6)
  - Room 4 gallery `x[-55,-25] z[-10,15]`
  - Room 7 staging hall `x[75,115] z[-15,20]`
  - Entrance stairs `x[-5,5] z[20,30]`
- Total: 10 rooms, 8 doors (door-1..8), 1 hall link (hall-1), spawn at
  `(0,12)`, yaw 0.

### 2. Walk-through test and fixes

Problems found:

- Bay deck cylinders at 0.24..0.30 m height hit the collision band (bottom
  0.05 m) and blocked mech bays.
- Gallery display cases stood on the door-3 to door-7 axis (z=0..5) and blocked
  the route.
- Entrance stairs had a flat walkable floor at y=0; no real steps.

Fixes (`addbd16`):

- `build-ring3d.mjs`: collision band bottom raised from 0.05 m to 0.45 m
  (`BAND_Y0 = 0.45`; band now 0.45..2.6 m). Low floor trim (0.3 m bay decks) is
  now step-over height.
- `build-ring3d.mjs`: `buildGallery()` rewritten. Display cases on the south
  wall (z = cz - hd + 4.2 = -5.8; x = cx -10.5, -3.5, 3.5, 10.5). Shelves on
  the north wall (z = cz + hd - 1.4). Kiosks at z = cz + 4.2 and cz + 7.6,
  north of the walk line. Door-3 to door-7 axis (z=0..5) is clear.
- `ring-viewer.config.mjs`: stairs are 5 walkable step strips over
  x[-5..5] z[20..30] with floor heights -0.11, -0.22, -0.33, -0.44, -0.55 m.
- Docs updated: `README.md` and `worldsmith/mecha-depot/3d-ring/README.md`.

Verification (all passed, commit `addbd16`):

- `node build-ring3d.mjs`: GLB 150,432 vertices / 75,216 triangles / 4 materials
  / 5,447,436 bytes. Collision: 203 boxes, 1,353 obbs, 58 cyls, 3 arcs.
  Mech fit: max height 4.96 m, max width 7.12 m, pass door headers = true.
- `node validate-glb.mjs ...`: 0 errors, 0 warnings, 0 infos, 0 hints.
- `node render-ring.mjs`: 12 stills and `manifest.json` regenerated. Checked
  `eye-gallery.png` (clear centre path to door 7) and `eye-ring.png`.
- Offline flood fill on a 0.2 m grid: all 10 rooms and all 9 links reachable
  from spawn.
- Headless Chrome walk test with real WASD keys and mouse drags (GPU,
  `?quality=low`, 56 fps, 4 m/s). All routes passed:
  - spawn -> door-1 -> ring -> door-6 -> maintenance (11 legs)
  - maintenance -> ring (past vanguard bay, z about -49.3) -> door-5 ->
    construction -> door-8 -> armory (21 legs)
  - spawn -> door-2 -> arena -> door-4 -> staging (12 legs, around the skid)
  - spawn -> door-3 -> gallery -> door-7 -> practice -> hall-1 -> warehouse
    (16 legs)
  - Stairs down reached y = -0.55, stopped at z = 29.97.
  - Wall stop at x = 19.35 (limit 19.4); display-case glass stop at z = -3.17
    (glass at -3.55); round-hall wall stop at radius 21.83 (inner face 22.28).
  - Page error null.

### 3. Known small sidesteps (not blockers)

- Control terminal near door 6 inside the ring: `(-16.6,-46.6)`, 1.8 x 0.9 m.
- Low skid 5 m inside the staging hall: about `(80, 2.9)`.
- Door-4 is still passable.

## Decisions and rules

- Hard tech only ("No Magic, Only Systems"). Ring/concept layout is canon;
  Hub & Spoke is superseded.
- Repo changes go to `teretzdev/ironhold` `main`.
- Walk band y = 0.45..2.6 m. `canStand` uses `fy+0.28..fy+1.75`. Walk eye
  1.7 m, radius 0.38 m, speed 4 m/s, run speed 8 m/s.
- Door clear walk rectangles:
  - door-1 `[0,-30,5,-15]`, door-2 `[15,0,30,5]`, door-3 `[-30,0,-15,5]`,
    door-4 `[65,0,80,5]`
  - door-5 `[20,-50,35,-45]`, door-6 `[-30,-50,-15,-45]`,
    door-7 `[-65,0,-50,5]`, door-8 `[70,-50,85,-45]`
  - hall-1 `[-85,-25,-80,-15]`
- Ring bays at r=15.6 every 45°: 0° vanguard `(18.1,-47.5)`, 45° bulwark
  `(13.53,-36.47)`, 135° ironclad `(-8.53,-36.47)`, 225° specter
  `(-8.53,-58.53)`; 90°/180°/270° empty; riser with rack at 315°
  `(13.67,-58.67)`.
- Gallery display cases: east side open by design; north/south/west glass solid
  from 0.4 to 5.0 m.
- Do not commit or push unless asked; keep untracked workspace files.

## Files in this repo (main paths)

- `build-ring3d.mjs`, `ring-viewer.config.mjs`, `level-viewer.mjs`,
  `ring-3d.html`, `serve.mjs`, `validate-glb.mjs`, `render-ring.mjs`
- `worldsmith/mecha-depot/3d-ring/ironhold-mecha-depot-ring.glb`
- `worldsmith/mecha-depot/3d-ring/ring-collision.json`
- `worldsmith/mecha-depot/3d-ring/renders/*.png` and `manifest.json`
- `worldsmith/mecha-depot/3d-ring/README.md`, root `README.md`

## How to run

```
node serve.mjs
# open http://127.0.0.1:4180/ring-3d.html?ui=1
# add &mode=walk for walk-through mode
node build-ring3d.mjs
node validate-glb.mjs worldsmith/mecha-depot/3d-ring/ironhold-mecha-depot-ring.glb
node render-ring.mjs
```

## Gaps and risks

- Headless walk test used `?quality=low`. High quality was not walked.
- The preview browser tab was hidden during the session, so
  requestAnimationFrame did not run there. A temp CDP script with GPU was used.
  SwiftShader was too slow (1-2 fps).
- No unified "WS - ..." + "1 - ..." build exists yet. The next developer must
  merge the "WS - ..." modules (WorldSmith map content, e.g. item 54) with the
  "1 - ..." modules (IRONHOLD base game). The ring level stays in this repo.
- The temp clone and local viewer server are LOCAL ONLY and not part of the
  repo:
  - `C:/Users/Owner/AppData/Local/Temp/ironhold_view` (temp clone, same content
    as `addbd16` plus this log)
  - Local server `http://127.0.0.1:4180`
- WorldSmith API key and site login are session secrets and were not stored in
  the repo.
