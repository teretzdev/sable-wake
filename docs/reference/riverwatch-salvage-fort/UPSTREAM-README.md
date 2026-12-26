# Riverwatch and the town square

Two finished 3D scenes and the earlier layout experiments behind them. Riverwatch
is the current scene: a scrap fort built in the browser with three.js, exported to
glTF. The town square and the Royal Manor are Blender builds with Cycles renders.
The dungeon layouts are where the work started.

Everything is in this folder, and `files/index.html` is the gallery. It opens with
what Riverwatch is and the two level files as the main action, then takes the reader
through the fort, the war party and the data, with the older work last.

## Riverwatch salvage (current)

A scrap fort at the river crossing, designed rather than copied: `index.html` at the
repo root and the `src/` modules. `npm install` then `npm run dev`. The same scene
exports to `files/riverwatch-junkyard.glb` — open `/export.html` on the dev server,
or call `exportSiteGlb()` from `src/exportGlb.js`. Both the gallery and the model
viewer (`files/level-3d.html`, entry VI) show it.

### The plan

The circuit is a drawn bastioned trace, not a copy of an old map. Six bastions push
the parapet out past the curtains between them, so each face can be swept from its
neighbours: the prow at the north, two over the river on the east, one at the south,
the west bastion on the high shoulder, one at the north-west. The five gates sit
mid-curtain, which is the last place an attacker wants to reach. Corners are metres
in `ANCHORS` at the top of `src/mapWall.js`; `trace()` adds a few seeded kinks to
each span so no face is dead straight. About 440 m of wall in 46 corners, on a
raised pad inside a moat.

### The yard

Inside the wall, the plan is drawn too. A ring road follows the wall, with a short
spur from every gate, and one main street runs from the North Gate to the rectangular
muster yard at the middle. Each quarter of the yard is given to a trade: baled cars
stack in straight rows in the north-east, drums and tyres stand in racks in the
north-west, the works with its cranes, crates and open shed lies south-west, and the
scrap yard with its heaps is south-east. Three fixed works mark the plan: a chain-link
fuel compound in the stores holds the fuel drums (and the spare flamethrowers in the
war party), Jersey barriers close the last stretch of the main street either side of
the muster yard, and two concrete strongpoints — a store bunker in the works and a
pillbox by the muster — watch the yard. Stock stands in rows on one grid in `src/yard.js`, so nothing is placed by
chance and no rack blocks a road. The plan view is pinned north-up, so every visit and every still
shows the same plan.

### The two scenes

`/` is the base stronghold. `/?variant=war` is the war-party variant on the same
circuit: a .50 cal on every bastion, a motor pool of gun trucks on the works apron,
gun trucks across three gates, flamethrower trailers firing over the North Gate and
the Old Bridge, and three extra cranes. It has its own camera framing (42 m off the
North Gate), its own GLB and viewer entry VII. The base scene is untouched by the
variant.

    /export.html?variant=war     # downloads riverwatch-warparty.glb
    /export.html?level=1         # downloads riverwatch-level.json
    /export.html?level=1&variant=war

The level file is the same place as plain data: the 46 wall corners, the gates and
towers in metres with a role for each tower, the yard plan (ring road, gate spurs,
main street, muster yard, four quarters and the fixed works: compound, barriers and
bunkers), and every vehicle with its position and
facing; the war file also carries every gun and flamethrower. Both files ship beside
the GLBs —
`files/riverwatch-level.json` and `files/riverwatch-warparty-level.json` — and the
export links above regenerate them. They are data only; nothing in this repository
reads them yet. `window.riverwatch.levelData` holds the same object in the live app.

### Assets

The eight gallery stills are WebP at 1280×960, under 900 kB in total. Both GLBs are
texture- and meshopt-compressed (`gltf-transform webp` then `meshopt`): 832 kB and
958 kB against 5.87 MB and 7.67 MB raw. Each GLB carries one 24 s loop,
`riverwatch-loop`: the flamethrower jets flicker, the crane jibs slew, and the baled
cars on the hooks swing. The live scene plays the same loop from `src/motion.js`,
and the 3D viewer plays the baked clip with an `AnimationMixer`. The viewer
registers `MeshoptDecoder` for that reason; a plain `GLTFLoader` cannot open them.
Blender needs 5.2 or later to import a meshopt GLB, or the Compressed GLB Importer
add-on on 4.2. The two level files are 10.0 kB and 14.7 kB.

The build is seeded (`BaleField(seed)` plus a fixed stream per war-kit pass), so a
rebuild puts the same bales and the same trucks in the same places; the paint on
each bale varies. `npm test` checks the circuit, the gates, the towers, the moat
offsets and the yard plan.

## The town square (Blender)

A walled town square with the colossal founder statue: his head is a photogrammetry
scan, his body is modelled procedurally. The scripts are all in `blender/`:

- `blender_town.py` — the whole scene: walls, gates, paving, fountain, houses, ruins,
  lights, camera and the pedestal. Run it to build the scene from nothing.
- `statue_body.py` — the founder's body (torso, legs, feet, arms, fists) and the cape.
- `statue_face.py` — puts the scanned head, beard and moustache on the body.
- `town_shots.py` — the two hero renders (Cycles).
- `town_plan.py` — the straight-down orthographic plan render.
- `face_shot.py` — the close-up of the statue.
- `town_glb.py` — exports the scene to glTF.
- `test_body.py`, `test_face.py` — quick four-shot harnesses used while sculpting.
- `assets/LeePerrySmith.glb` — the head scan (required by `statue_face.py`).

## Earlier work

Older scenes kept for context; they are not part of this release and are not
maintained with it.

- `blender/blender_build.py`, `blender/knot_layout.py`, `blender/knot_v2.py`,
  `blender/build_board.py` — the dungeon and level layout scripts, including the
  three-dungeon knot plan.
- The five dungeon layouts and the cavern and maze dioramas appear at the end of the
  gallery.

## Repository map

- `index.html`, `src/`, `test/`, `export.html` — the Riverwatch scene and its tests.
- `blender/` — every Blender and image script for the town square, the Royal Manor and
  the earlier dungeon work.
- `files/` — the gallery (`index.html`), the model viewer (`level-3d.html`), both
  Riverwatch GLBs with their eight WebP stills and two level files, the Blender
  `.blend` and `.glb` files, and the Blender renders shown in the gallery.
- `shots/` — the eight source PNGs the gallery stills were made from (not part of the
  gallery itself).

## Rebuilding

Blender 4.2.3 was used. From this folder:

    blender -b -P blender/blender_town.py
    blender -b files/dungeon-town.blend -P blender/town_shots.py
    blender -b files/dungeon-town.blend -P blender/town_plan.py
    blender -b files/dungeon-town.blend -P blender/face_shot.py
    blender -b files/dungeon-town.blend -P blender/town_glb.py

The first command writes `files/dungeon-town.blend`; the rest render or export from
it. The render scripts write PNGs; the gallery uses the JPEG copies of those renders
(and WebP for Riverwatch). Cycles CPU rendering; the hero renders take a couple of
minutes each.

## Viewing the gallery

Open `files/index.html` in a browser. Serve the folder over HTTP if the GLB download
or the model viewer misbehaves from a local file:

    cd files && python3 -m http.server 3000

## Conventions

Wet carved limestone, stalactites, torchlight and haze for the town square; roofed
houses, roofless ruins; the statue is twice human scale on its plinth, facing local
+Y. Riverwatch is crushed cars, scrap steel and bare dirt, with the yard ordered by
trade and its muster yard kept clear.

## Credit

The founder's head is built on a head scan by Lee Perry-Smith (Infinite-Realities),
CC BY 3.0.
