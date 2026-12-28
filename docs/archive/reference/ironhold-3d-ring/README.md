# IRONHOLD MECHA DEPOT

WorldSmith world and 3D level work for IRONHOLD MECHA DEPOT.

## Layout of record

The depot layout of record is the concept floorplan: a ring of bays round THE PIT, the mecha construction and maintenance work areas on the left, the gallery on the far left, staging, cranes, the practice lane and the armory on the right, the warehouse in the corners, and two opposing arena doors at the top and bottom.

![IRONHOLD MECHA DEPOT top-down floorplan](worldsmith/mecha-depot/layout/ironhold-floorplan-topdown.png)

- Full-size plan with the numbered key: `worldsmith/mecha-depot/layout/ironhold-floorplan-topdown.png`
- Same plan without numbers or key strip: `worldsmith/mecha-depot/layout/ironhold-floorplan-topdown-plain.png`
- Key art: `worldsmith/mecha-depot/layout/ironhold-key-art.png`

What the plan shows:

- A ring of eight maintenance bays around THE PIT at the centre. A belt transport runs the ring.
- Two construction and maintenance work areas on the left of the ring.
- The gallery and the mech display cases on the far left.
- The crane bay, staging hall, practice lane, armory workshop and armory vault on the right.
- Warehouse stores in the top-right and bottom-right corners.
- Two opposing arena blast doors, one at the top and one at the bottom, that open onto THE PIT.

## Key to the plan

The numbers on the plan match this key. The plan has no printed labels. All key text is drawn by hand.

| No. | Area | What is there |
| --- | --- | --- |
| 1 | THE PIT | Central duel arena. |
| 2 | BAY RING & BELT | Eight bays round THE PIT; belt transport runs the ring. |
| 3 | ARENA DOORS | Two red blast doors, top and bottom, open onto THE PIT. |
| 4 | GALLERY & MECH DISPLAY | Left hall; mechs in glass display cases. |
| 5 | CONSTRUCTION WORK AREA | Upper-left room; mechs on stands, parts, tool benches. |
| 6 | MAINTENANCE WORK AREA | Lower-left room; mechs in repair, gear and crates. |
| 7 | STAGING HALL & CRANES | Upper right; crane bay and open staging hall. |
| 8 | PRACTICE LANE | Long striped lane from the ring to the armory. |
| 9 | ARMORY WORKSHOP & VAULT | Lower right; workbenches, loader arm, weapon racks. |
| 10 | WAREHOUSE | Bottom-right store room; stacked crates. |

An earlier, simplified plan from the clean pass is kept in `worldsmith/mecha-depot/layout/ironhold-floorplan-alt-clean.png`. It is an alternate only; the concept plan above is the one to use.

The original concept image had garbled AI text labels. The plan above is the same image with the AI text removed and the key drawn by hand. The live WorldSmith map image (`worldsmith/mecha-depot/images/36_aimaps_ironhold-mecha-depot-top-down-floorplan-bays-belt-arena.png`) is this keyed plan.

This plan is the same layout as:

- the world sheet, section "Highlights", entry "Layout" (`worldsmith/mecha-depot/md/01_world_ironhold-mecha-depot.md`)
- the saved WorldSmith AI map "IRONHOLD MECHA DEPOT - Top-Down Floorplan: Bays, Belt & Arena", item 36
- the start session "The Jammed Vault", item 51 (ring of bays and belt transport)

All lore, maps, sessions and 3D work must follow this layout.

The 3D level in `worldsmith/mecha-depot/3d-ring/` is built from the WorldSmith generated map "IRONHOLD MECHA DEPOT - Ring Floorplan (WorldSmith Generated)" (item 54):

- Map file: `worldsmith/mecha-depot/maps/54_procgenMap_ironhold-mecha-depot-ring-floorplan-worldsmith-generated.map.json`
- Map image: `worldsmith/mecha-depot/images/54_procgenMap_ironhold-mecha-depot-ring-floorplan-worldsmith-generated.png`
- Raw API JSON: `worldsmith/mecha-depot/raw/54_procgenMap_ironhold-mecha-depot-ring-floorplan-worldsmith-generated.json`
- Text export: `worldsmith/mecha-depot/md/54_procgenMap_ironhold-mecha-depot-ring-floorplan-worldsmith-generated.md`

The map was made with the WorldSmith map generator (algorithm `worldsmith-dungeon-v1`, seed 1837835159, 10 rooms). `build-ring3d.mjs` reads the raw JSON and builds the level from it: the 10 rooms (`room-0`..`room-9`, the round room is room 2), the doors `door-1`..`door-8`, `hall-1` and the entrance stairs. Grid scale is 5.0 m per cell; the map room labels 1..10 are the same numbers as the key above.

## 3D level: the ring layout

The 3D level is built from the WorldSmith generated map (item 54, see above): 10 rooms and one entrance stair. Room 1 is THE PIT (hub) with the stair at its south side; room 2 is the round bay hall with the belt transport and bays; room 3 is the arena door area; room 4 the gallery; rooms 5 and 6 the construction and maintenance work areas; room 7 the staging hall with three cranes; room 8 the practice lane; room 9 the armory workshop and vault; room 10 the warehouse. Walls, door openings, floors, stairs and props are placed from the map shapes.

- Model: `worldsmith/mecha-depot/3d-ring/ironhold-mecha-depot-ring.glb` — metres, Y-up, 75k triangles, footprint 234 m by 104 m, 4 materials from 70 source materials (about 5.4 MB), 18 mechs from the component kit (`mech-components.mjs`). Textures, normal maps and roughness maps sit in base, normal, roughness and emissive atlases. The GLB embeds the base, normal and roughness atlases as JPEG and the flat emissive atlas as PNG; mesh attributes are quantized with `KHR_mesh_quantization`.
- Renders: `worldsmith/mecha-depot/3d-ring/renders/` — 1600x1000 stills (`topdown`, `overview`, `overview2`, and nine eye-level views); `manifest.json` lists them.
- Collision data: `worldsmith/mecha-depot/3d-ring/ring-collision.json` — 203 boxes, 1,353 oriented boxes, 58 cylinders and 3 round-wall arcs in the walking band (y = 0.45..2.6 m, so low floor trim such as the bay decks is walk-over), 18 mechs with size, and door-header clearance (tallest mech 4.96 m, widest turning circle 7.12 m, under the 5.3 m headers). Walk-through mode reaches all 10 rooms: the gallery display cases now line the south wall, so door 7 is clear, and the entrance stairs step down to y = -0.55 m.
- Viewer: `ring-3d.html` — 12 camera presets, free orbit and zoom, first-person walk-through with collision, room / door / mech labels with click-to-jump info cards, per-map texture switches and normal strength, quality and speed panel, collision debug overlay, deep links. Both levels share one module (`level-viewer.mjs`) and one small config each (`ring-viewer.config.mjs`, `hubspoke-viewer.config.mjs`); `index.html` is the start page. Run `npm run serve`, then open `http://127.0.0.1:4180/` or `http://127.0.0.1:4180/ring-3d.html` (`?cam=eye-pit` picks a camera, `?mode=walk` starts in walk-through).
- Signs and nameplates in `assets/ring/` carry the numbers and names from the floorplan key.

Rebuild, validate and render with one command: `npm run ring:all`. The render step starts the local server itself. The same steps with bun:

    bun build-ring3d.mjs
    PORT=4180 bun serve.mjs          # in another terminal, only if you want to render by hand
    bun render-ring.mjs
    bun validate-glb.mjs worldsmith/mecha-depot/3d-ring/ironhold-mecha-depot-ring.glb

Details are in `worldsmith/mecha-depot/3d-ring/README.md`.

## Superseded: the hub-and-spoke layout

Map 52 (`worldsmith/mecha-depot/maps/52_procgenMap_ironhold-mecha-depot-floorplan-eight-areas-hub-spoke.map.json` and its copies in `md/` and `raw/`) and the "Hub & Spoke" 3D level built from it (`worldsmith/mecha-depot/3d/`, `hubspoke-3d.html`, `assets/hubspoke/`, the `.mjs` scripts) use a different layout: THE PIT as a square hall with seven separate rooms on spokes.

That layout is superseded and is not canon. Do not use it as the depot layout. Do not build new work from it. The files are kept for reference only.

Map 52's labeled picture (`worldsmith/mecha-depot/images/52_procgenMap_ironhold-mecha-depot-floorplan-eight-areas-hub-spoke-labeled.png`) is drawn from the current map file by `draw-hubspoke-map.mjs`. It shows the 9 m doors and halls and a superseded badge. The 3D pipeline, commands, texture sizes and gameplay export are in `worldsmith/mecha-depot/3d/PIPELINE.md`.

## Mech key art

One key art image per mech entry. The images are in `worldsmith/mecha-depot/keyart/`. Each mech Markdown file in `worldsmith/mecha-depot/md/` embeds its own image.

| Mech | Entry | Key art |
| --- | --- | --- |
| Vanguard-7 | `md/23_monster_vanguard-7.md` | `keyart/vanguard-7.jpg` |
| IRONCLAD HEAVY ASSAULT | `md/28_monster_ironclad-heavy-assault.md` | `keyart/ironclad-heavy-assault.jpg` |
| SPECTER RECON SCOUT | `md/29_monster_specter-recon-scout.md` | `keyart/specter-recon-scout.jpg` |
| BULWARK DEFENSE FRAME | `md/30_monster_bulwark-defense-frame.md` | `keyart/bulwark-defense-frame.jpg` |
| PROJECT CHIMERA | `md/31_monster_project-chimera.md` | `keyart/project-chimera.jpg` |
| COLOSSUS FRAME | `md/32_monster_colossus-frame.md` | `keyart/colossus-frame.jpg` |
| PHANTOM STEALTH UNIT | `md/33_monster_phantom-stealth-unit.md` | `keyart/phantom-stealth-unit.jpg` |
| TX-9 Twin Rail Lance | `md/05_magicItem_tx-9-twin-rail-lance.md` | `keyart/tx-9-twin-rail-lance.jpg` |

Status: the images are attached to both the live WorldSmith entries and the matching Markdown files in this repo.

## Repo contents

| Path | What it is |
| --- | --- |
| `worldsmith/mecha-depot/layout/` | Layout of record: top-down floorplan and key art |
| `worldsmith/mecha-depot/md/` | WorldSmith docs as Markdown (items 1-54) |
| `worldsmith/mecha-depot/raw/` | WorldSmith docs as raw API JSON |
| `worldsmith/mecha-depot/maps/` | Map files (item 54 is the source of the ring 3D level; item 52 is superseded) |
| `worldsmith/mecha-depot/images/` | Images saved in WorldSmith |
| `worldsmith/mecha-depot/index.json`, `manifest.json` | Export index: item ids, types, file names |
| `worldsmith/mecha-depot/3d-ring/` | Ring 3D level (layout of record): GLB and renders |
| `ring-3d.html`, `hubspoke-3d.html`, `level-viewer.mjs`, `ring-viewer.config.mjs`, `hubspoke-viewer.config.mjs`, `index.html`, `serve.mjs` | Shared level viewer, per-level configs, start page (run `npm run serve`, then open `http://127.0.0.1:4180/`) |
| `build-ring3d.mjs`, `render-ring.mjs`, `ring-glb.mjs`, `ring-textures.mjs`, `yard3d-geom.mjs`, `validate-glb.mjs` | Scripts that build, render and check the ring 3D level |
| `assets/ring/` | Area signs, mech nameplates and textures for the ring 3D level |
| `worldsmith/mecha-depot/3d/` | Superseded Hub & Spoke 3D level: GLB, gameplay data (`hubspoke-gameplay.json`), renders, `PIPELINE.md` (reference only) |
| `hubspoke-3d.html`, `build-hubspoke-3d.mjs`, `render-hubspoke.mjs`, `hubspoke-glb.mjs`, `hubspoke-textures.mjs`, `hubspoke-atlas.mjs`, `draw-hubspoke-map.mjs`, `assets/hubspoke/` | Superseded Hub & Spoke level viewer, scripts and assets (reference only); run with `npm run serve` or `npm run all`, see `worldsmith/mecha-depot/3d/PIPELINE.md` |

## Mega Funhouse: KILLER CLOWN TOWN

The Mega Funhouse work is also on WorldSmith as a separate project: 42 entries with added lore, cast, monsters, items, quests, tables, and art. The 146-room show floor and the 20-chamber Backstage Snake are kept as built. The 3D level and its source files at the project root are untouched.

- Details and entry list: `worldsmith/killer-clown-town/README.md`
- Live project: 42 entries in 21 folders named "Funhouse - <type>" under My Creations > Saved Items (ids in `worldsmith/killer-clown-town/index.json` and `folders.json`)
- Markdown mirror: `worldsmith/killer-clown-town/md/` (42 files)
- Images: `worldsmith/killer-clown-town/images/` (28 files)
- Build and export scripts: `worldsmith/automation/` (`build_funhouse.py`, `convert.py`, `fh_refetch.py`)
