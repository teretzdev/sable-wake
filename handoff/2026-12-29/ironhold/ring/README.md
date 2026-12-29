# 3D: ring level

The model and renders in this folder are built from the WorldSmith generated map "IRONHOLD MECHA DEPOT - Ring Floorplan (WorldSmith Generated)" (item 54):

- Map file: `../maps/54_procgenMap_ironhold-mecha-depot-ring-floorplan-worldsmith-generated.map.json`
- Map image: `../images/54_procgenMap_ironhold-mecha-depot-ring-floorplan-worldsmith-generated.png`
- Raw API JSON: `../raw/54_procgenMap_ironhold-mecha-depot-ring-floorplan-worldsmith-generated.json`

The map was made with the WorldSmith map generator (algorithm `worldsmith-dungeon-v1`, seed 1837835159; presets: classic layout, medium map 64x46, 10 rooms). Room numbers match the depot key in the root `README.md`:

| Map room | Area |
| --- | --- |
| 1 | THE PIT (hub, entrance stairs at the south side) |
| 2 | BAY RING & BELT (round hall) |
| 3 | ARENA DOORS |
| 4 | GALLERY & MECH DISPLAY |
| 5 | CONSTRUCTION WORK AREA |
| 6 | MAINTENANCE WORK AREA |
| 7 | STAGING HALL & CRANES |
| 8 | PRACTICE LANE |
| 9 | ARMORY WORKSHOP & VAULT |
| 10 | WAREHOUSE |

`build-ring3d.mjs` reads the raw map JSON and builds the level from it: the 10 rooms (`room-0`..`room-9`), the doors `door-1`..`door-8`, `hall-1` and the entrance stairs. Grid scale is 5.0 m per cell; the map origin sits at the hub centre. Room floors, walls, door openings with jambs and headers, the round hall, stairs, props and mechs are all placed from the map shapes. Mechs come from the component kit (`mech-components.mjs`, `MECH_ROSTER`) as in pass 7. The old hand-placed ring floorplan is no longer the source of the 3D level.

## Contents

- `ironhold-mecha-depot-ring.glb` — the model, in metres, Y-up: 150,432 vertices, 75,216 triangles, 4 materials, 5,447,436 bytes. Footprint 234 m by 104 m (x -107..127, z -72..32).
- `ring-collision.json` — 203 boxes, 1,353 oriented boxes, 58 cylinders and 3 arcs, 18 mechs with sizes and door-header clearance for gameplay.
- `renders/` — 1600x1000 stills: `topdown`, `overview`, `overview2`, `eye-pit`, `eye-ring`, `eye-gallery`, `eye-construction`, `eye-maintenance`, `eye-staging`, `eye-practice`, `eye-armory`, `eye-warehouse`. `manifest.json` lists them.

## Passes

| Pass | What it added |
| --- | --- |
| 1-3 | Geometry for the ring plan, signs and nameplates, six procedural textures with world-space UVs (tile sizes: floor and wall 4.0 m, mech armour 1.7 m, crates 1.5 m, hazard 1.15 m) |
| 4 | Normal and roughness maps for the six textures, surface atlas and emissive atlas, 71 materials merged to 4 draw calls, per-vertex tangents, collision export, viewer camera buttons, load bar and texture switch, softer fill lights |
| 5 | Smaller GLB: base, normal and roughness atlases embedded as JPEG (quality 90, 4:4:4) while the emissive atlas stays PNG, `COLOR_0` stored as normalized bytes, 16-bit indices. Size drops from 10.8 MB to 5.5 MB; renders stay the same |
| 6 | Quantized mesh attributes (`KHR_mesh_quantization`: normalized 16-bit positions, 8-bit normals and tangents) and the shared viewer module with walk-through, labels, orbit, maps, quality panel, collision overlay and deep links. Size drops from 5.5 MB to 4.0 MB |
| 7 | Mechs rebuilt from the component kit (`mech-components.mjs`, `mech-part-helpers.mjs`, `mech-parts-*.mjs`): each mech is a `MECH_ROSTER` spec assembled by `assembleMech`, and the `mech()` helper scales it under its height limit. The kit page `mech-kit.html` shows the 8 mech classes walking and fighting. Size grows from 4.0 MB to 5.5 MB (5,459,504 bytes), 151,328 vertices, 75,664 triangles. The kit now has 367 parts (27 hero, 4 Simian), 17 `MECH_ROSTER` specs (including `simian`), and 14 kit samples. Pass 8 reuses the kit with 18 mechs and lowers the GLB to 5,447,436 bytes |
| 8 | Rebuilt from the WorldSmith generated map (item 54): walls, floors, door openings, the round hall, stairs and props all come from the map rooms and doors; 18 kit mechs placed from the map; new viewer config with map rooms, doors, walkable shapes, cameras and 10 area lights (30 lamps); collision export rebuilt |

## Materials

| Material | Source materials | Maps |
| --- | --- | --- |
| `ring_world` | 10 floors, corridor floor, 2 walls, 3 crates, hazard, 7 mech armours | base + normal + roughness atlas |
| `ring_emissive` | 10 zone trims, `trim_2_glow`, `screen`, `lamp`, `spark`, `door_red`, 10 signs, 13 nameplates | emissive atlas |
| `ring_solids` | `ground`, `concrete`, `metal`, `metal_dark`, `hazard_dark`, `rock`, `panel`, `pipe`, `belt` | none (vertex colour only) |
| `glass` | display-case glass, kept separate because it is translucent | none (alpha blend) |

Base textures and colours are stored as per-vertex colour (`COLOR_0`, normalized bytes) that multiplies the base atlas. The surface atlas is 2048x1024 (six 504 px cells at 512 px pitch with a 4 px wrapped gutter); the emissive atlas is 4096x2048. The PNG files in `assets/ring/tex/` are the source images; `ring-glb.mjs` embeds each atlas as whichever is smaller: the PNG or a JPEG at quality 90 with 4:4:4 colour. That keeps the base, normal and roughness maps as JPEG and the flat emissive map as PNG. Primitive indices use 16 bits when a primitive has at most 65,535 vertices. The Khronos validator reports 0 errors, 0 warnings, 0 infos, 0 hints.

## Collision export

`ring-collision.json` is written by `build-ring3d.mjs` on every build. Units are metres; +Y is up; the floor is y = 0.

| Field | Content |
| --- | --- |
| `doorHeaderY` | 5.3 m, the underside of every door header |
| `clearance` | Tallest and widest mech, height margin, `mechsPassDoorHeaders` |
| `mechs` | Every mech: centre, height, max radius, width (turning circle), part count |
| `collision` | Blockers that cross the walking band y = 0.45..2.6 m: axis-aligned boxes, oriented boxes (OBBs), cylinders, round-wall arcs. Low floor trim under 0.45 m (step-over height, such as the bay decks in the round hall) and overhead parts (headers, trusses, lights) are left out |

Current export: 18 mechs. Tallest mech 4.96 m (0.34 m margin under the 5.3 m door headers); widest mech 7.12 m (full turning circle).

Walkable areas and room-to-room links are not exported; take them from the map rooms and doors in item 54, or use the wall and portal collision shapes.

## Commands

From the repo root:

```
npm install
npm run ring:build      # textures, atlases, GLB, ring-collision.json
npm run ring:validate   # Khronos glTF validator on the GLB
npm run ring:render     # 12 stills into renders/ (starts serve.mjs itself)
npm run ring:all        # build + validate + render
npm run serve           # then open http://127.0.0.1:4180/ring-3d.html
```

`CHROME_PATH` picks a browser for the renders. `RENDER_BASE` overrides the server URL.

## Viewer

`ring-3d.html` uses the shared viewer module `level-viewer.mjs` with the config `ring-viewer.config.mjs` (cameras, lights, room and door labels, walkable shapes, spawn point, all from map item 54). It shows 30 lights (one main lamp and two softer fill lamps per area, 10 areas).

- Camera preset buttons along the bottom switch between the 12 cameras (`[` and `]` cycle).
- `Free orbit` (`o`): drag to rotate, wheel or pinch to zoom, shift-drag or right-drag to pan.
- `Walk-through` (`w`): first-person at 1.7 m eye height; WASD or arrows move, Shift runs, drag or click to lock the mouse to look, Esc exits. Movement uses the collision shapes in `ring-collision.json` and the walkable shapes in the config (10 rooms, 8 doors, hall 1 and the 5 steps of the entrance stairs, which go down to y = -0.55 m).
- `Labels: on/off` (`l`): room, door and mech labels over the level. Click one to jump the camera to it and open an info card (area, centre, ceiling, size; door clear width and header height; mech height, width and radius).
- `Surface textures: on/off` (`t`) and the Surface maps panel: base colour, normal, roughness and emissive maps switch separately, with a normal-strength slider (0 to 2).
- Quality & speed panel: FPS, draw calls, triangles, and High / Medium / Low presets (shadows, pixel ratio, fill lamps).
- `Collision: on/off` (`c`): wireframe overlay of collision boxes, oriented boxes, cylinders, arcs, walkable floor, door openings and mech clearance volumes.
- A load bar shows progress while the GLB loads.
- `?render=1` hides all overlays for headless stills; `?ui=1` forces them on. Deep links: `?cam=`, `?mode=walk|orbit`, `?labels=0|1`, `?maps=base,normal,rough,emissive`, `?normal=1.5`, `?quality=high|medium|low`, `?collision=1`. The page updates the URL as state changes.
- Keyboard: `h` hides or shows the HUD, `Esc` returns to the preset cameras.
- Script hooks: `window.__setCam(name)`, `window.__setTextures(on)`, `window.__setMode('walk'|'orbit'|'cam')`, `window.__setLabels(on)`, `window.__setQuality(q)`, `window.__setCollision(on)`, `window.__state()`, `window.__walkState()`, `window.__ready`, `window.__error`, `window.__camNames`.
