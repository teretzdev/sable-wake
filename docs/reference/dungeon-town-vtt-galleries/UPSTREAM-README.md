# The town square — Blender build export

Everything needed to rebuild, re-render and inspect the walled town-square diorama,
including the colossal founder statue whose head is a photogrammetry scan and whose
body is modelled procedurally.

## What is here

- `blender_town.py` — the whole scene: walls, gates, paving, fountain, houses, ruins,
  lights, camera and the pedestal. Run it to build the scene from nothing.
- `statue_body.py` — the founder's body (torso, legs, feet, arms, fists) and the cape.
- `statue_face.py` — puts the scanned head, beard and moustache on the body.
- `town_shots.py` — the two hero renders (Cycles).
- `town_plan.py` — the straight-down orthographic plan render.
- `face_shot.py` — the close-up of the statue.
- `town_glb.py` — exports the scene to glTF.
- `test_body.py`, `test_face.py` — quick four-shot harnesses used while sculpting.
- `blender_build.py`, `knot_layout.py`, `knot_v2.py`, `build_board.py`, `compare.py` —
  the earlier dungeon/level layout work.
- `assets/LeePerrySmith.glb` — the head scan (required by `statue_face.py`).
- `files/` — the finished models (`dungeon-town.blend`, `dungeon-town.glb`,
  `arena-diorama.blend`, `arena-diorama.glb`, `quarry-diorama.blend`), every
  render as PNG and JPEG, and `index.html`, the gallery page that shows them all,
  with links at the top to `arena.html` (the ring court) and `quarry.html` (the
  quarry court). `arena-3d.html` is the ring court model viewer and
  `level-3d.html` the main interactive model viewer.
- `worldsmith/` — the level as WorldSmith parts (`parts.json`), a saved generator
  copy per part under `generators/`, and `ATTRACTIONS.md`, the list of every
  attraction and everything going on. `npm run worldsmith` rewrites them from
  `src/worldsmith.js`.

## Setup

Run `./setup.sh` once on a fresh machine. It installs Blender 4.2.3 into
`/tmp/blender` with a `bl` wrapper, plus the X libraries Blender needs in
`/tmp/sysroot`. It needs no root rights and stops early if the install works.
Use `bl` in place of `blender` in every command below.

## The ring court — battle map in 3D

A hand-drawn arena battle map rebuilt as a 3D diorama: a sunken amphitheatre of
thirteen stepped rows inside a walled precinct, with store wings, a garden and pool
suite, a north plaza and a gatehouse whose passage steps down into the bowl.

- `arena_lib.py` — material library (procedural limestone with ashlar joints, polar UV
  for the ring, cavity darkening, erosion displacement) and the mesh kit (walls with
  coping, seat bowl, stairs, columns, urns, barrels, crates, trees, rocks, puddles).
- `arena_scene.py` — the whole layout, lighting rig, cameras and materials.
  Run it to build the scene from nothing; it writes `files/arena-diorama.blend`.
- `arena_shots.py` — the renders. `-- quick` for 560 px previews, `-- full` for the
  finals, then name any of `hero bowl gate plan`. `-- hero2k` renders the single
  presentation hero (2048 px, 112 samples) to `arena-hero-2k.png`; `ARENA_RES` and
  `ARENA_SAMPLES` override its size and sample count.
- `arena_shots.py -- vtt` renders the tabletop map: straight down, framed on the
  precinct, 4096 px, denoised and 8-bit, so one 5 ft square is exactly 100 px.
  Cycles skips the denoiser on border crops and OpenImageDenoise fails on a full
  4096 px frame here, so the map renders as four quarters; each quarter is a
  whole 2048 px frame with a half-size orthographic camera moved onto it.
- `arena_grid.py` — draws a uniform mid-grey grid over a top-down render, centred
  with equal margins (`arena-vtt.png` becomes `arena-vtt-grid.png`).
- `arena_jpeg.py` — turns a rendered PNG into a chat-sized JPEG (long edge 1400 px).
- `arena_compress.py` — writes a compressed JPEG copy of a tabletop PNG at the same
  4096 px, quality 92 without colour subsampling, so the 100 px grid stays lined up
  and the file fits upload caps (`arena-vtt.png` becomes `arena-vtt.jpg`). It needs
  Pillow: `python3 -m venv /tmp/vtools && /tmp/vtools/bin/pip install pillow`.
- `arena_glb.py` — exports `files/arena-diorama.glb` (flat palette, Draco).

    ./setup.sh
    bl -b -P arena_scene.py
    bl -b files/arena-diorama.blend -P arena_shots.py -- full hero bowl gate plan
    bl -b files/arena-diorama.blend -P arena_shots.py -- hero2k
    bl -b files/arena-diorama.blend -P arena_shots.py -- vtt
    bl -b -P arena_grid.py -- files/arena-vtt.png
    bl -b -P arena_jpeg.py -- files/arena-hero-2k.png files/arena-vtt.png files/arena-vtt-grid.png
    /tmp/vtools/bin/python arena_compress.py files/arena-vtt.png files/arena-vtt-grid.png
    bl -b files/arena-diorama.blend -P arena_glb.py

Open `files/arena.html` for the stills, or `files/arena-3d.html` for the interactive
model viewer (`model-viewer`; serve the folder over HTTP so the GLB loads).

## The quarry court — second battle map in 3D

A long walled precinct cut into a hillside: a sunken ring arena at the centre, a west
wing of rooms with a spiral stair, a gallery round the north of the ring, a hall along
the south, and a terraced quarry with two cave mouths on the east. It is a separate
build from the ring court and does not touch it.

- `quarry_scene.py` — the whole layout on the same kit (`arena_lib.py`); it writes
  `files/quarry-diorama.blend`. The site is 60 m by 30 m, the ring is 5.6 m to 9.8 m
  in radius and 2.9 m deep.
- `quarry_shots.py` — the renders, same modes as `arena_shots.py`: `-- quick`,
  `-- full`, `-- hero2k`, and `-- vtt` for the tabletop map. `vtt` writes 4096 by 2048
  at 48 samples, denoised, so one 5 ft square is exactly 100 px; it renders the same
  four saved quarter-frames as the ring court and joins them, so a stopped run resumes.
- `arena_grid.py`, `arena_jpeg.py` and `arena_compress.py` serve both scenes: the grid
  and the JPEG copies are made from the PNG, not from a second render.

    bl -b -P quarry_scene.py
    bl -b files/quarry-diorama.blend -P quarry_shots.py -- full hero bowl hall quarry plan
    bl -b files/quarry-diorama.blend -P quarry_shots.py -- hero2k
    bl -b files/quarry-diorama.blend -P quarry_shots.py -- vtt
    bl -b -P arena_grid.py -- files/quarry-vtt.png
    bl -b -P arena_jpeg.py -- files/quarry-vtt.png files/quarry-vtt-grid.png
    /tmp/vtools/bin/python arena_compress.py files/quarry-vtt.png files/quarry-vtt-grid.png

Open `files/quarry.html` for the stills and both tabletop maps.

## Riverwatch — the Scrapring (web scene)

The town wall from the Riverwatch map rebuilt as a junkyard rampart of crushed
cars, and the yard inside it rebuilt as a settlement round a fighting bowl:
`index.html` at the repo root and the `src/` modules. `npm install` then
`npm run dev`. The same scene exports to `files/riverwatch-junkyard.glb` — open
`/export.html` on the dev server, or call `exportSiteGlb()` from `src/exportGlb.js`.
Both the gallery and the model viewer (`level-3d.html`, entry VI) show it.

### The settlement

Everything inside the walls is now cut into seven pieces. `src/plan.js` holds the
whole plan as plain numbers in metres — the bowl, six territories, the gate road
and the alley — and the tests check that every piece stands on the ground with
room to the wall and no overlaps.

- **The bowl** (centre 7, −16). A sunken sand pit 3.1 m down, ten tiers of welded
  benches, a scrap barrier, a champion gate on the gate-road side, four floodlight
  masts, bunting, braziers and a chalk odds tower. `src/arena.js`.
- **Bookmaker's Row** (south). Six payout windows under striped awnings, a barred
  cage, a chalk odds wall and queue rails.
- **The Exchange** (west). Five stalls: water and fuel, armoury, cookshop, parts
  trader and a clinic.
- **The Camp** (north-east). Tarps, cook fires and a water tower for the crews.
- **The Sump** (far south-west). A chained pump house at the end of the alley.
  These four are `src/market.js`.
- **The Thrill Yard** (east). A wheel of car rims, a shooting gallery, a dunk tank,
  a strength test and a small cage pit. `src/fair.js`.
- **The Crooked House** (north-west). A leaning shack of mirrors, a wonky tower
  and a slide, `src/funhouse.js`.
- **The showground** (south-east). A striped big top and a sideshow tent with a
  band of blacklight murals, a mirror tunnel with neon rings from Bookmaker's Row
  into the big top, and a crooked high bridge from the Crooked House over the
  gate road to the Camp. `src/showground.js`.

The funhouse is also the glue. A crooked covered midway runs all the way round the
bowl at 18.2 m, every bay leaning its own way, with mirrors, bunting, bare bulbs
and neon tubes; each territory opens onto it through a bent frame, and a long
crooked alley runs off it to the Sump. `src/settlement.js` lays the walkways and
the loose salvage, then calls the four builders and the showground, so no crane,
watchtower or spoil mound stands on the settlement. The showground is in
`src/showground.js`; the blacklight paint is `blacklightTexture` in
`src/textures.js`, and it stays bright because it is unlit.

### Blacklight and spooks

The funhouse end is dark on purpose. A black canopy of near-black board and a
near-black floor run over that stretch of the midway. The Crooked House itself is
painted black with neon checks, its roof is a night-striped tent, and the frames
and roofs of its door run are dark too. The clowns under it are unlit UV paint,
so they are the only bright thing in the shade. New art: `klownTexture` (a pale
klown face on black with rays), `klownSuitTexture` (striped costume cloth),
`cocoonTexture` (pink spun sugar) and `darkHarlequinTexture` (neon checks on
black). Cocoons hang from the canopy, and two big klown heads hang over the walk.

`src/spooks.js` stands a crew of
clowns round the bowl: nine figures in near-black suits with UV paint on them,
each with hollow eye sockets, a pin of cyan light in each eye, angry brows, drips
down the cheeks and a grin with fangs. Four more clowns are in front of the Crooked House, four walk
the midway, one waits at the gate arch, one is at the big top porch and the rest
are down the alley. Above the midway hang blacklit clown-face boards, and scrap
hoods hold violet tubes with a haze cone under them. Splashes of UV paint lie on
the boards below. The clown face over the Crooked House door is painted the same
way, and two bone boards with skulls stand where the alley meets the Sump. All of
it is unlit, so it keeps its colour in shade, and none of it casts a shadow. The
Tour button "blacklight" frames it.

### The Dark Carnival

Three big tents in neon stripes stand on the open ground between the plots:
`src/carnival.js` builds them from `CARNIVAL` in `src/plan.js`. Each has a neon
ring round the eave and the foot, a crown of light at the peak, a band of
blacklight murals at the foot, a klown face over the porch and a painted sign
beside the door. The klown tent and the blacklight tent carry the same kit.

Round them: three fake fronts, flat painted walls on legs with neon windows and a
jagged skyline, the way a cheap show is dressed; a giant klown mouth that the
crowd walks into, with a black throat, painted lips, big teeth and a neon rim; and
four blacklight signs on posts, painted words on black that glow in the dark.

New art: `neonTentTexture` (neon stripes on black), `signTexture` (painted words
and an icon), and `facadeTexture` (a fake front with neon windows). The tents and
fronts take the sun; the paint and the signs are unlit, so they glow and cast no
shadow. The Tour button "carnival" frames it.

Round the three big tents, `src/rides.js` fills the rest of the ground: twelve
small neon tents, twelve more fake fronts, sixteen blacklight signs, eight klown
heads on poles with strings of bulbs between them, three ticket booths and three
neon arches over the roads. `src/wrecks.js` adds the wreck belt: twenty-six rusted
cars, twelve spiked buggies, tankers, walls of tyres, welded spike barricades,
burning drums and scrap lookouts, all out in the open grit. Both file their
placements in plain data first (`rideLayout`, `wreckLayout`), and the tests check
every piece against the bowl, the plots as real rectangles, the roads and the
wall, and against each other. `openGround` in `src/plan.js` does that check, so
loose ground is measured by shape and not by a circle drawn round a plot.

### The cartoon corner

The north gate has a corner painted in the flat ink of Cool World: a cut-out
city front, a checkerboard floor and doodle cards. `COOL` in `src/plan.js` holds
the sites, and `src/coolworld.js` builds them.

- **The city front**: a 6.4 m board painted as a backlot flat, with wobbly
  buildings in flat neon paint, a heavy black outline, a big moon, a road and
  comic speed lines. A blacklit sign on it reads COOL WORLD / DOODLES ONLY.
- **Doodle cards**: three painted cut-outs on posts, each a girl on a black card
  with flat skin, long lashes, a red pout and a neon rim.
- **The floor**: a 9 m checkerboard patch with a neon border, under the front.

New art: `cartoonCityTexture`, `doodleTexture`, `checkerTexture` and
`cartoonPanelTexture`, all drawn flat with a heavy black line. The boards take the
sun; the cards and the sign are unlit, so they stay bright.

### The three big rides

Three rides stand out past the midway, tall enough to be seen from the walkway
over the plots. Their sites are fixed in `BIG_RIDES` (`src/plan.js`), and
`src/bigrides.js` builds them. They take their ground first, so the small rides
and the wreck belt keep clear of them.

- **Big wheel**: two A-frames of scaffold, a 6.2 m rim in two planes with zigzag
  bracing, two rings of neon, and a scrap car hanging from every other spoke.
- **Helter-skelter**: a 10 m mast with a striped cap, a klown face over the
  mouth, and a chute that works like the local service: one turn round the mast,
  then the board drops onto the ring walkway and runs a full lap of the bowl,
  calling at four stops (carnival, fair, funhouse, gate) with a platform, a rail,
  a ladder and a named sign. It ends at a mat with a LOCAL SERVICE board. The
  walkway is shut in four places: hoarding, scaffold rail and a wrecked hull
  stand across its full width between the stops, each under a NO WAY ROUND
  board, so the slide is the only way round the ring. The route and its shuts
  are `HELTER_ROUTE` in `src/plan.js`, so the test can check that the line keeps
  to the walkway, runs downhill, and that every stretch between two stops is
  shut exactly once with room to reach the stop. Every shut also keeps
  `gateClear` (5 m) of walkway between it and any gate opening on the bowl
  (`BOWL_GATES`: the six plot portals and the north gate), so no shut seals the
  entrance. The slide can be ridden: a click on the ride, or the Ride the
  helter-skelter button under the views, sets the camera on the top of the
  chute and carries it round the mast, out onto the walkway, round the full lap
  and down onto the mat, where the orbit controls take over level. Escape or
  any view button stops the ride. `src/ride.js` builds that camera course from
  the same `HELTER_ROUTE` numbers as the built chute, so the ride follows the
  board. The mirror tunnel ride uses the same course code and camera pose
  (`tunnelRideCourse` in `src/ride.js`): it starts at the tunnel mouth, follows
  the bent mirrors into the big top, laps inside the tent and stops on the
  centre ring. Click the tunnel, use the Ride the mirror tunnel button or press
  `M`.
- **The plot doors are shut too**: each territory opens onto the ring by a
  crooked door run, so a shut stands at its front where that run ends
  (`PORTAL_SHUTS` in `src/plan.js`). These are timber hoarding and steel rail
  with a pasted bill, a wrecked hull or scaffold rail and a rag flag, and a NO
  WAY ROUND board. No plot gives a way round the ring. The gate avenue stays
  open: it is the way in from outside, not a way round the bowl.
- **Wall of death**: a 24-panel drum of neon stripes and black, a blacklit mural
  inside, neon rings, a gate with a ramp, a rail round the top, two stunt bikes
  that circle the top rim, and a pylon with a klown face so the ride shows above
  the camp. Click the drum and the bikes speed up for a while.

Each has a sawdust floor, tyre or rag dressing, and its name on a blacklit sign
facing the bowl (`signWheel`, `signHelter`, `signWall`). `signTexture` now shrinks
long names to fit the board, so no name is cut off at the edge.

### The Grand Top

One tent roofs the fighting bowl: a single cone of vortex cloth 20.6 m in radius
at the eave and 40 m at the peak, on eight masts stood on the fence round the
tiers (`GRAND_TOP` in `src/plan.js`, built in `src/grandtop.js`). It is twice
as wide and twice as high as any other tent in the yard, and it reaches out past
the ring walkway, so the bowl sits under it.

- The roof cloth is `vortexTexture` (spinning arms and warped rings in hot
  carnival colour), tiled six times round the cone, on a standard material that
  takes the sun.
- The lining under it is `psycheTexture` on an unlit material: neon spirals on
  near-black cloth and a ringed eye at the peak, so the ceiling glows from below.
- Inside hang three rings of neon at the pitch of the roof, eighteen spiralling
  ribbons off them, and a mirrored orb on a cable over the middle of the bowl
  with three tilted neon hoops.
- A fringe of cloth hangs round the eave between two neon rings, with a THE
  GRAND TOP board over the north gate side. Sixteen steel ribs run from the peak
  to the eave; the masts and ribs cast shadow, the cloth does not, so the bowl,
  the tiers and the walkway keep their light.
- The test checks the size against every other tent, that the roof passes the
  walkway edge, that the eave clears the helter chute, and that the masts stand
  clear of the slide and its stops.

### The Klown Keep and the outer coasters

Added on top of the finished park in `src/expansion.js` — nothing already built
is moved or replaced. These parts are drafts for approval (`status:
"draft-unapproved"` in `src/worldsmith.js`).

- **The Klown Keep** (`WARD` in `src/plan.js`): a hoarding pen 10 m x 11 m at
  (-18.5, 43) in the south-west, walls 3.2 m tall, poster boards in a steel frame
  with a UV strip. A giant pink klown head about 12 m tall crowns the north gate;
  a lime warden head stands at the back.
- **One locked gate, two open doors**: the Klown Gate on the north face is shut
  and padlocked. The east stage door and the south back door stand open.
- **The gate riddle (from the WorldSmith puzzle)**: clicking the locked gate
  opens a riddle panel: “I laugh without lungs, bite without hunger, and open
  only for the one who carries me home.” A wrong answer (“A klown”, “A padlock”)
  or “Pick the lock” trips the teeth trap: the gate bites, honks and sulks for a
  minute (60 s). The right answer is “The key”, but it only opens while you carry
  the oversized key.
- **The big-top key**: an oversized glowing key (about 2.3 m) turns slowly on a
  crate inside the Showground Big Top at (34.1, 23.2), beside the tunnel ride
  stop. Click it to take it. Answer “The key” at the gate and it swings open, the
  padlock disappears and a 300 gp neon stash shows in the threshold (junk
  jewellery, bottled fuel, a sealed ticket tin). Click the open gate again and
  the hidden mechanism snaps it shut behind barred teeth for 10 minutes, then it
  opens again. The HUD shows the key count and the gate state.
- **Killer klowns**: six Junkyard Carnival Klowns from the WorldSmith monster
  block stand inside the keep, 14–17 ft tall (4.3–5.2 m): gaunt with whiplike
  limbs, UV-white faces, black socket hollows, cyan eye pins, pink, orange, cyan
  or lime hats, striped suits with stitched patches and caution tape, and
  cleavers or mallets. They sway and stomp in place. The lime warden head at
  the back is an object (AC 12, 24 hp, 8 damage a hit, so it breaks on the third
  hit). Each click rolls a d20 attack against AC 12: 12 or more hits, a natural
  1 misses and a natural 20 hits. A miss deals no damage and triggers no
  Warden Morale save. The head leans and jolts with each hit and falls when it
  breaks. Every hit and the breaking hit trigger Warden Morale from the stat
  block: each klown that
  can see or hear it (within 18 m) makes a DC 13 Wisdom save (+1) or panics for
  1 minute. A panicked klown uses its turn (6 s) to move toward the nearest exit
  (the east stage door or the south back door); if no exit is open, it runs at
  the nearest non-klown creature (the viewer) and attacks with reckless abandon.
  It repeats the DC 13 Wisdom save at the end of each of its turns. The note
  line reports the hp left and how many klowns fail the save; the HUD shows
  “Warden hurt” and “Warden broken”.
- **The Tilted Teacup Exchange** (`TEACUP`): the draft shop from the WorldSmith
  shop generator, built at (-42, 43) west of the keep. A cracked 30 ft porcelain
  teacup on its side on a chipped saucer: gilt rim, chain-ladder to the mouth,
  tilted shelves of paint bottles, a 12 ft (3.66 m) counter with a bucket and
  pulley, 4 ft teaspoon door bars, neon fungus and violet lanterns. Outside,
  rusted ride-cars, busted mannequins, signs and wind-up klown heads make narrow
  aisles. Click the shop for Mags “Teeth” Volgrin’s stock line.
- **Spiked pits** (`PITS`): five black holes with UV orange rims, bone spikes and
  warning boards close the west and east corridors, the gate flank and the two
  back-door approaches.
- **Outer coasters** (`COASTERS`): two neon blacklight figure-eight coasters on
  the grit outside the moat — The Bone Rattler (east, 13 m tall, pink and cyan)
  and The Violet Comet (south-west, 15 m tall, lime and violet). Each runs two
  three-car trains with skull noses and has a billboard facing the yard.
- **Tests**: the keep, key, pits and coaster tracks are checked against the wall,
  moat, gates, plots and tents in `test/plan.test.js`.

### WorldSmith parts

`src/worldsmith.js` maps every part of the park to a worldsmith.io generator
(world, encounter, shop, monster, NPC, treasure, trap, puzzle, dungeon), with its
anchor, size, strange-scale note, a prompt and a status. `npm run worldsmith`
writes `worldsmith/parts.json`, one saved generator copy per part under
`worldsmith/generators/`, and `worldsmith/ATTRACTIONS.md` — the list of every
attraction and everything going on. The baseline template in each generator
copy points at the current stills (`files/riverwatch-junkyard-3d.webp`,
`files/riverwatch-dusk-3d.webp`, `files/riverwatch-dusk-spook.webp`,
`files/riverwatch-junkyard-plan.webp`) and the GLB. WorldSmith custom generators
are marked coming soon and no public API was found, so the copies hold the
prompts and settings. Draft parts are marked `draft-unapproved` and wait for
approval before they join the base park.

### The new draft level from WorldSmith

`/new-level.html` is a new draft level assembled from two live WorldSmith outputs saved under `worldsmith/`:

- the Session "Riverwatch Scrapring: Big-Top Key, Small-Time Terror" with all five scenes (`worldsmith/sessions/riverwatch-big-top-key.md`), and
- the 10-room procgen map (`worldsmith/maps/riverwatch-scrapring-klown-keep-run.png`, settings and room links in `worldsmith/maps/README.md`).

`src/newLevel.js` holds the level data: the 10 rooms in map pixels, their links, the five scenes and the 18-step walk through the map (route 1 → 3 → 6 → 3 → 1 → 2 → 4 → 8 → 4 → 2 → 5 → 2 → 1 → 3 → 7 → 10 → 7 → 9). `status: "draft-unapproved"`; it is added beside the built park, which is unchanged. The HUD of the park has a "New level draft (WorldSmith)" link to it, and `levelData.draftLevel` carries the same summary.

`src/newLevelBuild.js` builds the level in 3D. Each room is a group of 3–5 buildings on an island in a spiked pit, with a neon rim, a fence round the island and a door frame, lintel and room sign at every crossing. A player cannot walk from one island to the next: every map link is its own crossing — boards over the pit (`plank`), spring launch pads (`spring`), a striped funhouse tube (`slide`), a ribbed service chute (`chute`), or a short neon coaster track (`coaster`). The page also shows the WorldSmith map PNG with the room markers and scene colours, the room details, the walk, and the five scene cards with the read-aloud text, features, monsters, NPCs, traps, puzzles and loot from the session. Click a room or building in 3D, a marker on the map, or a step of the walk to select it.

Each island is built round one landmark from the session, so the groups read at a glance: room 1 the north gate arch with ticket booths and a weapon-rack turnstile; room 2 three dark carnival tents; room 3 the fighting bowl tiers under the striped Grand Top; room 4 the leaning Crooked House with a clown face and slide; room 5 the big cracked teacup on its saucer; room 6 the painted spiked pits; room 7 the Klownlock Gate mouth with teeth and padlock; room 8 the striped Showground Big Top and the big key on a crate under a spotlight; room 9 the Keep exit hatch and ribbed service chute; room 10 the Klown Keep towers, the lime warden head and four klowns. Four of these are the built park's own models, reused and not rebuilt: room 3 calls `buildGrandTop` (`src/grandtop.js`), room 4 `buildCrookedHouse` (`src/funhouse.js`), room 5 `buildTeacupShop` and `klownHead` (`src/expansion.js`), and room 8 `buildShowTent` (`src/showground.js`). Those builders now build round a local origin and take a position or scale option, so the park and the islands share one model each. The islands use the park materials from `makeMaterials()` (`src/materials.js`). Room 3 scales the Grand Top to 0.34, room 4 the Crooked House to 0.72, room 5 the teacup shop to 1.15, and room 8 the big top to 0.9. `addLandmarks` in `src/newLevelBuild.js` places them and builds the other landmarks.

Every island carries a scene board in 3D (6.8 x 3.4 m) with its room number, scene number, scene name and objective, on two posts at its outward edge with a face on each side. The board sits at 13.6 m, just above the landmark roofs, so it never hides the landmark and never towers over the island. `roomViews()` in `src/newLevelBuild.js` picks the outward line of each island: the inward-to-outward line from the centre of the cluster, turned up to 90 degrees to the side with the most clear pit beside the island, so the room camera never lands on a neighbour island. Landmarks, door signs and boards face along that line, and the camera frames a selected room from it, 11 to 26 m out and 2.4 m + 0.56 x that distance up. Every crossing also has a floating badge over it with the crossing type, its name and the two room numbers (`PLANKS · Ticket Plank · 1–2`), sized 4.8 x 1.8 m and set a little above its own crossing. When a room is selected, the badges of its own crossings shrink to 55% and stay bright, and the other badges fade to 10%, so they stay clickable without hiding the landmark; Overview makes them full size and solid again. The overview camera stands at `[8, 82, 116]` and looks at `[0, 2, 10]`, so the whole level is in frame.

Graphics: the scene uses the park's dusk sky as the backdrop, the fog colour and the reflection map (`scene.environment` from `duskSkyTexture`), a shadow-casting sun with a cool rim light, and `PCFShadowMap` shadows; every lit mesh casts and takes shadows, while boards, neon, badges and the pit floor do not. Island platforms and the pit floor use the park's grit texture, the non-park landmarks use the park's textured steel (`parkMats.steel`) and tinted canvas cloth, and the pixel ratio goes up to 2. On the WorldSmith map, coloured lines join the room markers with the crossing type written at the midpoint, and each marker has a small tag listing the crossing types that leave that room. `roomSign(id)` in `src/newLevel.js` gives the board text for any room.

Every crossing can be used. Selecting a room makes the guide dots of its crossings glow in 3D. Click a crossing in 3D, or a "Cross to room N" button in the room card, and the camera rides the crossing path: over the planks, along the spring launch arc, inside the funhouse tube or service chute, or in a seat on the coaster. When the ride ends, the far room is selected. "Walk the route (ride crossings)" rides the full 18-step map walk, pausing at each room; click again to stop. The crossing chips under the 3D view also start a ride from the first end.

The session says the Warden Morale save repeats at the start of each klown turn; the built park repeats it at the end of each 6 s turn. This difference is noted in the draft.

### Slow motion

Park motion runs on the same 24 s loop (`src/motion.js`), with whole turns or a
whole number of flaps per loop so it repeats clean:

- **Grand Top.** The roof turns once a loop about the mast ring: cloth, lining,
  fringe, both eave neon rims and the 28 bulbs round the fringe. Under it, the
  outer ribbon ring turns one way, the inner ring the other, the small lime ring
  carries sixteen violet bulbs, and the three tilted hoops round the orb turn
  like a gyroscope.
- **Big wheel.** The scrap big wheel turns once a loop on its axle, with rim
  bulbs riding round with it. Its seven scrap cars turn back by the same angle
  on their own pivots, so they stay upright as they ride round.
- **Flags.** Peak flags on the three carnival tents and the small tents, the
  streamers on the gate-road poles, the four rim banners and the Crooked House
  tower flag flap about their poles, each on its own pivot and phase.
- **Bulbs.** Every bulb and violet tube on `mats.lamp` / `mats.uvLamp` chases:
  a shader on those materials moves a slow brightness wave through the yard by
  world position, four sweeps a loop. The chase is a material effect, so it is
  live-only and not in the baked GLB clip; the turning parts and the flags are
  node motion and bake into the clip like the cranes and jets.

### Dusk and blacklight switch

Press `N`, the Dusk button, or open `/?dusk=1` to start at night. The switch
blends every light, the fog, the reflections and the sky over about 1.5 s
(`DUSK_FADE` in `src/main.js`): the sun dims to a cool violet moon, the
hemisphere and rim fill drop, the fog darkens, the reflections swap from the
day sky to the dusk sky, and six violet blacklight lamps come up: two under the
midway canopy over the funhouse stretch, one over the UV clowns at the Crooked
House front, one inside the blacklight tent, one at the gate arch face and one
down the alley. The UV tubes and haze cones brighten and the warm bulbs rise a
step, so all the unlit neon, signs and UV paint show at full strength against
the dark. The backdrop is one blended canvas (`drawSky`): the day sky under the
dusk sky (`duskSkyTexture` in `src/textures.js`), which adds a pale moon with a
halo and 520 stars. The canvas is drawn on a sky dome round the yard, so it
redraws as night falls. The lamps sit in the scene at zero by day, so the
switch only changes light strengths and textures, with no rebuild. Press `N`
or the button again for daylight. With reduced motion the change is instant.

### Clicking the park

The pointer picks the nearest tagged piece under the cursor and the piece
answers:

- **Big wheel** — the wheel and its scrap cars speed up for a while.
- **Wall of death** — the two bikes on the rim speed up for a while.
- **Grand Top** — the roof, rings and hoops speed up for a while.
- **Big tents** — a warm lamp inside the tent turns on or off.
- **Helter-skelter and mirror tunnel** — the matching camera ride starts.

A click runs only when the pointer moves less than 6 px, so a drag does not
fire it. The kicks are node motion (`Motion.kick` in `src/motion.js`), so the
baked GLB clip is unchanged.

### The guided tour

The Tour button, or `T`, flies the camera through nine views — big tops,
mirror tunnel, blacklight, funhouse, carnival, high bridge, midway, ring and
3D — and pauses 5.2 s at each. A drag, a view button, a ride or `Escape` stops
the tour where it is. With reduced motion the tour jump-cuts between views.

### Visitors

`src/visitors.js` adds live-only figures: twelve walking the midway, twelve
waiting in queues at the four slide stops and sixteen in small groups round
the bowl. They move on the 24 s loop through `motion.addLive`, so they cast no
shadow and are not in the baked clip.

### Keys and reduced motion

- `1`–`5` — 3D, Ring, Midway, Show, Plan
- `N` — dusk and blacklight
- `T` — guided tour
- `R` — helter-skelter ride, `M` — mirror tunnel ride
- `S` — sound on or off
- `Escape` — stop the ride or tour

When the system asks for reduced motion (`prefers-reduced-motion: reduce`), view
changes, the dusk switch and the tour jump straight to their end state instead
of gliding.

### Phone layout and weak graphics

On a screen 640 px wide or less the panel starts folded to the title bar with a
Menu button; Menu opens the full panel and Hide folds it again. On a slow draw
the pixel ratio steps down from 1 to 0.8 and then 0.65 after half a second of
slow frames (`adaptQuality` in `src/main.js`); shadows stay on.

### Sound

Sound is off until the visitor presses Sound or `S`. `src/sound.js` builds it
with WebAudio only: a quiet filtered-noise crowd, a sixteen-note calliope loop,
a bass line and a klaxon every 32 steps.

### The two scenes

`/` is the base stronghold. `/?variant=war` is the war-party variant on the same
circuit: a .50 cal on every bastion, gun trucks in a laager and across three
gates, flamethrower trailers firing over the North Gate and the Old Bridge, and
three extra cranes. It has its own camera framing (42 m off the North Gate), its
own GLB and viewer entry VII. The base scene is untouched by the variant.

    /export.html?variant=war     # downloads riverwatch-warparty.glb
    /export.html?level=1         # downloads riverwatch-level.json
    /export.html?level=1&variant=war

The level file is the same place as plain data: the 44 wall corners, the gates
and towers in metres, every gun, flamer, truck and crane with its position and
facing, and the settlement plan under `settlement` — the bowl, each territory's
plot and yaw, and the doorway where it meets the midway.
`window.riverwatch.levelData` holds the same object in the live app.

### Views

Five camera presets: `3D` over the south-east corner, `Ring` from the sand,
`Midway` along the crooked walkway, `Show` over the tents and `Plan` straight
down. They also answer to keys `1`–`5`. Six tour chips under them jump to one
attraction each: the big tops, the mirror tunnel, the high bridge, the
funhouse, the blacklight and the carnival.

### Assets

Stills are WebP at 2048×1536, about 1.8 MB for all eight, plus two 1600×1200
night stills (`riverwatch-dusk-3d.webp`, `riverwatch-dusk-spook.webp`) in the
gallery. Both GLBs are texture-
and meshopt-compressed (`gltf-transform webp` then `meshopt`): 963 kB and 1.09 MB
against 5.2 MB and 7.0 MB raw. Each carries one 24 s loop, `riverwatch-loop`:
the flamethrower jets flicker, the crane jibs slew, and the baled cars on the
hooks swing. The live scene plays that loop from `src/motion.js` and adds the
park motion (Grand Top roof and rings, flapping flags, the turning big wheel)
in the same loop; rebuild the GLB to bake those channels in. The 3D viewer plays
the baked clip with an `AnimationMixer`. The viewer registers `MeshoptDecoder` for that
reason; a plain `GLTFLoader` cannot open them. Blender needs 5.2 or later to
import a meshopt GLB, or the Compressed GLB Importer add-on on 4.2.

The build is seeded (`BaleField(seed)` plus a fixed stream per builder), so a
rebuild puts the same bales in the same colours, the same stalls in the same
plots and the same trucks in the same slots. `npm test` checks the circuit, the
gates, the moat offsets and the settlement plan.

## Rebuilding

Blender 4.2.3 was used. From this folder:

    blender -b -P blender_town.py
    blender -b files/dungeon-town.blend -P town_shots.py
    blender -b files/dungeon-town.blend -P town_plan.py
    blender -b files/dungeon-town.blend -P face_shot.py
    blender -b files/dungeon-town.blend -P town_glb.py

The first command writes `files/dungeon-town.blend`; the rest render or export from it.
Cycles CPU rendering; the hero renders take a couple of minutes each.

## Viewing the gallery

Open `files/index.html` in a browser (it links to the ring court and the quarry court
at the top). Serve the folder over HTTP if the GLB download or the model viewer
misbehaves from a local file:

    cd files && python3 -m http.server 3000

The galleries are public at https://dungeon-town-galleries-9p311o.freebuff.site
(the index page, both courts, the 3D viewer and the downloads). It is a Freebuff
site: the deploy manifest is `site/manifest.json`, the site id is in
`site/site-id.txt`, and `site/assets` holds links to the files the pages use.
The preview build is at https://dungeon-town-galleries-9p311o-preview.freebuff.site.

## Conventions

Wet carved limestone, stalactites, torchlight and haze; roofed houses, roofless ruins;
the statue is twice human scale on its plinth, facing local +Y.

## Credit

The founder's head is built on a head scan by Lee Perry-Smith (Infinite-Realities),
CC BY 3.0.
