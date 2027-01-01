# Mech kit data conventions

Plain data only: `mech-components.mjs` and the `mech-parts-*.mjs` modules must
stay free of three.js and Node imports.

## Mega menu

- The bottom bar has one `☰ Menu` label that opens the mega menu. The left
  column lists body parts (Legs, Torso / cockpit, ...); pick a body part, then
  pick one object to show that part alone, or `All <body part>` to show the
  whole group. Mouse over a body part on the mech outline next to the tabs to
  switch parts (click works too, and the tabs stay for keyboard use). A filter
  box above the object list narrows it by part name, note or set. Assemblies,
  battles, part sets and build tools sit under their own headings in the other
  columns. Each section shows only its heading until mouse over or keyboard
  focus (Tab to a heading to open it). The search box next to `☰ Menu` searches
  every part (name, note, set, body part, skill) and every menu view, and opens
  the chosen result. Escape clears the search or the part filter.
- 3D labels are hidden by default. Hold `L` to show them while the key is
  down; the `Labels` button in the bottom bar lights up with the key and a
  click on it keeps the labels on.
- View hashes still work: `#g:<groupId>` for a body part, `#p:<partId>` for one
  part, and the old keys (`#range`, `#refit`, `#config`, set keys, ...).

## Gallery icon strip

- When a body part group opens (for example **All hand weapons**), a row of
  small part icons shows along the bottom. One icon for each part in the group;
  the images are rendered from the part meshes (`iconBuild`) and cached.
- The chosen icon is in the middle, larger and clear. The icons away from the
  middle are smaller and more see-through. Mouse wheel over the row, Left /
  Right arrow keys, or a click on an icon move the choice and show that part
  alone. `galleryStripShow`, `galleryStripLayout`, `galleryStripSelect`
  hold the state, and `window.__galleryStrip()` returns it.

## Frames and units

- Units are metres. Forward is **+Z**, up is **+Y**, right is **+X**.
- Legs parts: origin on the ground under the mech, feet at `y = 0`, facing +Z.
  `mountY` is the top of the leg mount collar where the torso sits.
- Every other part: torso frame. Origin at the hip mount seam, +Y up, +Z front.
  `assembleMech` lifts these parts by `legs.mountY`.
- Pair parts are built for the right side (+X). `assembleMech` mirrors them to
  the left. Single-side parts take `side` (-1 shields, +1 weapons).
- Box coordinates are the **bottom centre** of the box. Cylinder coordinates
  are `x, z`, radius, then `y0..y1`.

## Muzzle points

- A muzzle is a fire/swing point in the part build frame. X is mirrored by
  `PartBuilder.side`, like a box.
- Add points with `p.muzzle(x, y, z, delay)` or leave the frozen point in
  `mech-muzzles.mjs`. `mech-muzzles.mjs` holds one explicit point for every part
  so box edits cannot silently move a fire point.
- `delay` (seconds, default 0) staggers multi-muzzle weapons. The training range
  reads it per point and cycles through the muzzle list for guns and rockets.
- Rules for a valid muzzle: it must be finite, sit at the front of the part
  (`z >= maxZ - 0.05`), and must not sit strictly inside a box.
- `window.__focusRange(id)` and the select box in the training range focus one
  class. `m` or the checkbox toggles muzzle markers.

## Mocap arm motion

- The source clips are from the CMU Graphics Lab Motion Capture Database
  (mocap.cs.cmu.edu, BVH conversion by Bruce Hahne, mirror
  `una-dinosauria/cmu-mocap`). CMU data is free for all uses; do not resell the
  data itself. Only the baked `mech-mocap-arms.mjs` is kept in the repo; the
  raw BVH files (about 24 MB) are not tracked.
- `mech-mocap-build.mjs` looks in `mocap/` first (ignored by git, used as a
  cache), so a complete cache builds with no network. Missing BVH files come
  from the public mirror. Pass `--offline` (or set `MOCAP_OFFLINE=1`) to stop
  with an error instead of fetching. The script parses the BVH files and writes
  `mech-mocap-arms.mjs`. It samples both arms at 30 fps in the chest frame
  (`Spine1`) and stores unit upper arm and forearm directions in the mech torso
  frame (x right, y up, z forward), plus the `hit` time of peak hand speed. Run
  `node mech-mocap-build.mjs build [--offline]` after changing clip windows, or
  `node mech-mocap-build.mjs scan <file.bvh>` to find hand speed peaks.
- In `mech-kit.html`, `buildArmRig` splits each side into an upper arm group
  (shoulder pivot) and a forearm group (elbow pivot). The hand weapon sits on a
  weapon group that pivots on the weapon grip; shields and arm muzzles ride on
  the forearm group, and hand weapon muzzles ride on the weapon group. During
  an `aim` idle, a gun or a flame attack, `aimArmWeapon` holds the weapon level
  and points its barrel at the range target (or straight forward when there is
  no target) while the arm keeps the mocap pose. Strike and rocket clips let
  the weapon follow the forearm again. `ARM_PLAN` picks the idle loop (`guard`,
  `sword_guard`, `aim`) and a list of real strike clips for each class. Every
  attack takes the next clip in the list, so consecutive attacks use different
  motion (`slash`, `slash2`, `slash3`, `slam`, `jab`, `cross`, `hook`,
  `uppercut`, `point`). Attack clips are time-warped so their fast frame lands
  on the hit.
- Arm rigs are on by default for any mech with arms, a hand weapon or a shield,
  so the range, arena, classes and sample views all use the mocap clips.

## Named sockets

- `p.socket(name, x, y, z)` adds a named anchor point; `mech-muzzles.mjs` stores
  frozen sockets too, exposed as `mech.sockets[partId]` entries.
- Current names: `grip` (hand weapons), `mount` (shields, arms), `exhaust`
  (backpacks), `feet` (legs).

## Legendary parts and skills

- Legendary parts live in `mech-parts-legendary.mjs` (`lr_*`, set `legendary`).
  Each part has `rarity: 'legendary'` and a `skill` object: `id`, `name`, `desc`,
  `kind`, `slot`, and attack values (`dmg`, `strikes`, `rounds`, `rockets`,
  `flame`, `interval`, `lunge`, `color`, `arc`, `both`).
- Skill kinds: `melee`, `gun`, `rocket`, `flame`, `beam`, `nova`, `barrier`.
  `slot` is the range muzzle key: `hand`, `shoulder`, `arms`, `legs`,
  `shoulders`, `back`, `torso`, `shield`, `extra`.
- `assembleMech(spec)` returns `mech.skills` for every equipped skill part.
  `specSkills(spec)` gives the same list without baking, and
  `skillRangeConfig(spec)` builds the range config that fires each skill in turn.
- `LEGENDARY_CLASSES` in `mech-components.mjs` holds the 10 range demo mechs
  (all 33 legendary parts fire their skill in the demo). The kit page shows them in **Legendary skills**, and all parts appear under
  the **Legendary armory** set button and in the part catalog.

## Hexapod tanks and speed walkers

- **Hexapod tanks**: `hex_legs` is a six-leg `hexapod` gait part. The kit page
  builds a live Moveen-style IK rig from its `hexJoints` and bone tags. The six
  legs walk in an alternating tripod gait. Two tank bodies sit on the legs:
  `hex_tank_body` (turret cannon, glass driver canopy) and `hex_carrier_body`
  (glass wrap cab, twin cab guns, cargo bay). Classes: **Hex Tank** (`hex_tank`)
  and **Hex Carrier** (`hex_carrier`).
- **Speed walkers**: `dart_legs` is a long-legged fast biped chassis. Two
  cockpit bodies have large glass canopies: `dart_canopy` (bubble canopy and
  nose blaster) and `kestrel_canopy` (wide twin-seat canopy and twin nose
  blasters). `dart_thruster` is their compact finned thruster pack. Classes:
  **Dart** (`dart`, 1.90 m/s) and **Kestrel** (`kestrel`, 1.70 m/s).
- Parts are in `mech-parts-hexapod.mjs` and `mech-parts-speedwalkers.mjs`, with
  gallery sets **Hexapod tanks** and **Speed walkers**.

## Refit bay: walk-around, owned mechs and Exit Repair Bay

- The Refit bay opens on foot: a pilot (the unmounted pilot figure) stands in the
  yard near the truck and his mech. The truck is parked outside the open roll-up
  door (x = 11, z = 14.5); the mech starts beside it and walks on its own to the
  pad in bay 1 (path: truck -> door -> pad, 2.4 m/s), then turns to face the door.
- Walk with W A S D (or the arrow keys), Shift runs. Drag turns the chase camera
  round the pilot; the wheel changes its distance. The camera stays inside the
  bay or the yard (it pulls in toward the pilot when a wall is in the way), and
  its height is capped at 8.6 m under the door header. The pilot stays inside
  the garage walls and the yard, and cannot walk through the truck.
- When the pilot is near the bay (7.2 m from the pad centre), the Refit bay
  panel opens. Before a mech is picked it shows **Mechs you own**: one button
  per owned mech (SandPiper, Hex Tank, Kestrel; list `REFIT_OWNED`). Press a
  button and that mech loads itself into bay 1 (its spec replaces the pad mech);
  the panel then shows the rack controls. When the mech is back at the truck,
  picking a mech walks it in from the truck first.
- The orange **Exit Repair Bay** button (bottom of the bay panel) sends the mech
  back: it turns, walks from the pad through the door to the truck and parks
  there facing the truck cab (stage `turnTruck` before `away`). The bay panel
  then shows the owned-mechs buttons again.
- The **Start ▸** button is no longer in the bay panel. It is a button in the
  yard HUD (`#walkHud`) that shows only when the pilot is within 5 m of the
  truck. It starts the deploy-and-fire test yard with the mech on the pad.
- The walk-around uses `walk` state; `window.__walk()` shows it (pilot x/z,
  stage: incoming / turnIn / atBay / working / turnOut / leaving / turnTruck /
  away, camYaw, camDist, camH, cam position, mech position, nearBay, nearTruck,
  panelOn, hudOn, pickShown, workShown). Other
  hooks: `window.__walkStep(dt, n)`, `window.__walkKeys({ w: true })`,
  `window.__walkSet(x, z)`, `window.__refitPick(mechId)`,
  `window.__refitExit()`.

## Test yard launch from the Refit bay

- The Refit bay uses the SandPiper storage. Open `mech-kit.html#refit` or press
  **Refit bay**. Press **Load SandPiper** to load its 4 parts on the pad
  (or open `mech-kit.html#sandpiper`, which opens the bay with the preset).
- Walk to the truck and press **Start ▸** (it shows only near the truck) to
  enter the deploy-and-fire test yard with the loaded mech (any spec, not only
  the SandPiper preset). The **◂ Refit bay** button in the HUD returns to the
  bay: the walk-around starts again and the mech walks back to the pad. The SandPiper class
  is `sandpiper` in `MECH_CLASSES`; its parts are in
  `mech-parts-sandpiper.mjs`.
- The yard uses the SandPiper transform for every mech: all upper-body parts sit
  in the lifting pod, the shoulder weapon (or hand weapon) sits in the aiming
  group and fires from its own muzzle point. Only the SandPiper rail folds down
  in compact mode. The HUD name is the class name, or `CUSTOM MECH`.
- `B` or the Deploy pod button toggles the platform. The change takes
  `transform.deployTime` seconds (1.15 s). Movement, turning and firing are locked
  during the change. The pod lifts, the focus rail levels out and two outriggers
  fold down to the ground.
- Compact mode walks at 2.60 m/s and aims slowly. Platform mode walks at
  0.36 m/s and aims quickly. The view zooms to 1.8x on the platform; hold right
  mouse or Shift for the scope at 5.7x zoom. Left mouse fires the focus rail.
- W/S walk, A/D turn the legs, and the mouse or arrow keys aim. The HUD shows
  mode, speed, zoom, aim rate and hits.

## Legs line: shop row of legs

- Open `mech-kit.html#legsline` or press **Legs line** in the menu. All 45
  leg parts stand in a row on round pads in front of a dark wall. The chosen
  leg sits in the middle and turns slowly, with a lit ring on its pad. The
  cards under the row show name, set and price.
- Left / Right arrow keys (or the ◀ ▶ buttons, or a click on a card) scrub the
  line. `Enter`, the **Buy** button, or a click on the lit leg buys it: the
  credits go down and the card gets an **Owned** tag. A legendary leg costs
  420 cr, heavy 220, medium 150, standard 120, light 90. Credits and owned legs
  stay in memory for the browser session. `LEGS_SHOP` holds both.

## Refit bay: storage racks and a ceiling ring robot

- Open `mech-kit.html#refit` or press **Refit bay**. The garage has a back wall
  with a roller door, side walls, wall lamps, a raised bay floor slab with
  hazard edges, a painted bay outline and a mech on a round service pad. The
  front edge has an open roll-up door: two corner posts with guide rails, a
  header beam and the shutter rolled up under it, over a steel threshold. Two
  component cabinets stand against the side walls on floor plinths (Cabinet A
  left, Cabinet B right, 3 shelves x 2 bays = 12 bays, at x = ±8.8), plus the
  ceiling ring robot (ring track, trolley, two IK arms), and two salvage
  pallets at the front corners.
- Hover the mouse over a part on the mech: the part under the cursor gets
  orange flashes that fade in and out, with a fast flicker that shifts from
  mesh to mesh (`refitPrepGlow`, `updateRefitGlow`). Each mech part has its
  own material copies so the glow touches only that part. The cursor turns to a
  pointer while a part is hovered. Hover is off during a refit job.
- The cabinets show one kit group at a time, 12 parts per page (`REFIT.perPage`).
  The panel has a group select and Prev/Next page buttons on one row, one row
  of Cut off / Auto / Reset, one row of SandPiper buttons, and a one line
  summary. The parts and skills list sits in a folded "Parts & skills" line.
  Small parts sit full size; big parts are scaled down to fit a bay
  (`refitBayScale`). In the bay the two cabinet name labels always show.
  Up / Down arrow keys change the kit group and Left / Right arrow keys change
  the page. A banner at the top of the bay (`#shelfToast`) names the group and
  page on each change for about 2.5 s. The shelf bays that hold the parts of
  the current page are marked with a pulsing amber glow: a plate on the shelf
  floor, a bar on the front hazard lip and a glow on the back panel
  (`refitBayHighlight`, material `refit.hiMat`).
- The robot is a ring track hung from the ceiling over the bay by roof beams and
  four hanger rods (`RING` in `mech-kit.html`). A trolley runs around the ring
  and carries two long IK arms: the left arm has a gripper claw, the right arm a
  saw disc. It is idle at the front right of the ring (`RING.home`). At rest
  the gripper hand tucks in and up (`RING.restIn`, `RING.restDrop`) and both
  elbows swing along the ring track, clear of the cabinets. When an arm gets a
  target, the elbow eases back out beside it (`RING.restEase`). Each arm
  target is clamped to the arm reach (`(RING.l1 + RING.l2) * 0.985`, about
  9.5 m); if a point is out of reach, the job goes on once the trolley is in
  place and the tip sits at the closest point it can reach (`handAt`).
- The elbows stay out of the cabinets during a job. The guard `ringElbow` tests
  the upper arm, forearm and hand head against the rack solids
  (`REFIT_RACK_BOXES`, built from `refitCabinetParts`, the same part list
  that builds the cabinet meshes, so the guard follows any shelf or panel
  change; exact segment-to-box distance, with pads
  `RING.armPad`, `RING.forePad`, `RING.headPad` for the gripper and
  `RING.sawPad` for the saw). The elbow stays out of the rack footprint unless
  it is in front of or above the racks (`RING.zoneX`, `zoneZ`, `zoneY`) or
  outside the room. When the natural IK elbow pose is not clear, the elbow turns
  round its IK circle to the nearest clear angle, holds that angle while it stays
  clear, and eases back to the natural pose (`RING.elbowEase`) when it is clear
  again. The hand also enters and leaves a bay in line with its opening: it goes
  to a point in front of the bay (`REFIT.holdX`) first, then straight in, and
  backs out the same way.
- Click a shelf part in 3D (or use Auto refit / Cut off) to refit the mech. The
  trolley swings to the part, the saw arm cuts it off (sparks, 0.8 s) and the
  part drops to the floor (phase `fall`). Then the gripper takes the new part
  from the cabinet, carries it to the mount and welds it on (0.6 s, phase
  `install`); the spec updates and the mech rebuilds. Last, the gripper picks
  the fallen old part up from the floor (phase `pick`) and parks it in the rack
  bay the new part came from (phase `park`). Click a mech part to cut it off
  only: cut, fall, pick, then park it on a salvage pallet (also `park`). An
  empty mount skips the cut and fetches the new part straight away.
- The **Configurator** is hidden by default. Open it from the menu or with
  `#config`; the default view (no hash) is the 1v1 arena. It uses the same bay
  scene and ring robot: when a part select changes, the ring robot cuts the old
  part off, fetches the new part from the rack and installs it. The spec
  is synced to `CONFIG` when the ring robot finishes. Preset changes rebuild the
  scene at once. Clicking a shelf part or a mech part works here too.
- `REFIT_DEFAULT_SPEC` is the starting mech and `REFIT_SANDPIPER_SPEC` is the
  SandPiper preset. `window.__refit()` shows the bay state,
  `window.__refitSwap(slotKey, partId)` starts a swap,
  `window.__refitPresetSandpiper()` loads the SandPiper preset,
  `window.__refitStartSandpiper()` starts the deploy-and-fire test yard with
  the mech on the pad (same as the Start button near the truck),
  `window.__refitShelf(group, page)` sets the racks and
  `window.__stepRefit(dt, n)` steps the ring robot and job animation. The
  `__refit()` readout also has `bot` (ring angle, trolley) and `arms`
  (tips, elbows, targets, holds).

## Checks

Run from the project root:

```
node mech-kit-check.mjs
```

It checks materials, finite values, positive sizes, one explicit muzzle per
part, muzzle safety, frozen weapon values, sockets, class and runner slots, and
the roster data. `validateKit()` runs the same part checks in the browser and is
exposed as `window.__kitCheck`.

## Class and roster data

`MECH_CLASSES`, `RUNNER_CLASSES`, `CLASS_RANGE`, and `RUNNER_RANGE` in
`mech-components.mjs` are the single source for the kit page and the range.
`mech-roster-40.mjs` is the separate 46-mech mocap/attack roster; `validateRoster`
checks it, and the check script runs it too.
