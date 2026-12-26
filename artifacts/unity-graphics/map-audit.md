# Map layout audit (sable-map-layout) — 26 Dec 2026

Scope: the layouts that exist in this repo. Junkyard is the only playable level scene.
Mecha Depot has candidate spot data but no scene. The other six raid maps have counts only.
Garage and MainMenu are menu backdrops with no player movement, so they are not scored.

## Junkyard

| Axis | Score | Notes |
|---|---|---|
| Flow | 4 | Open yard, no locked doors. Every pad is reachable from the gate and back to the truck. |
| Cover | 3 | Added 5 gap walls between pads (alternating north/south opening) and 6 low blocks on pad edges. Straight lanes are now 9 m (gap) or 16 m (pad), under 25 m. Barrier spacing is 25 m; junk crates and pad blocks fill the gaps. |
| Spacing | 3 | Sections at x = 10..135 (doc). Pads 16 x 24 m with 9 m gaps. Cover keeps 4.0 m clear at every node (rule: 2 m). Passage beside each wall is 15 m. |
| Risk/reward | 3 | Common sections 1-3 near the gate, deep 4-5 further, wreck section 6 at 135 m. Truck at the gate (x = -5). |
| Readability | 4 | Common = grey-brown, deep = blue, wreck = amber. Pad tint, edge glow and corner caps share the section colour. Exit has hazard bay lines and a gate lamp. |
| Clock | 4 | 10:00 clock at 5 m/s. Gate to wreck pad is 135 m = 27 s; full salvage loop with cover weave is well under 600 s. |

Changes: `Assets/Scripts/Junkyard/JunkyardLayout.cs` (JunkyardCover, BuildCover),
`Assets/Editor/JunkyardSceneBuilder.cs` (cover boxes with hazard cap),
`Assets/Editor/JunkyardSelfTest.cs` (cover check).

## Mecha Depot (data only, `Assets/StreamingAssets/data/raid-maps.json`)

| Axis | Score | Notes |
|---|---|---|
| Flow | 1 | No raid scene, rooms, doors or spawn yet. Not checked. |
| Cover | 1 | No floor geometry yet. Not checked. |
| Spacing | 3 | 12 spots on a 36 m ring, 18.6 m apart (>= 15 m), all inside the 90 x 90 floor. Every spot has one spot >= 40 m away and 6 spots >= 50 m away for raider spawns. |
| Risk/reward | 1 | No spawn or exfil positions yet. |
| Readability | 1 | No room markers yet. |
| Clock | 1 | No route to walk yet. |

## Checks

- `JunkyardSelfTest.Run`: JUNKYARD ALL PASS (new cover check passes, nearest node 4.0 m).
- Junkyard scene rebuilt and captured; cover walls and low blocks seen in the captures.

## Not checked

- No play-mode walk of the Junkyard with the CharacterController.
- Mecha Depot and the six other raid maps have no scene to audit (flow, cover, risk/reward, readability, clock unbuilt).

## Play-mode walk of the Junkyard (26 Dec 2026)

Run in play mode on `Assets/Scenes/Junkyard.unity` through the live Editor
(`unity open . --batchmode`, `scene open`, `editor.playmode start`, `script eval`).
The walk used the real `CharacterController` (jump disabled, X/Z driven by `cc.Move` at 5 m/s)
after disabling `JunkyardRunController`, with scavengers hidden. Collision tests used the
player capsule (radius 0.4, height 1.8) against solid layers Wall / Cover / Door / Mech.

- Gap openings (capsule centre / physical): gap 0 = 13.2 / 14.0 m, gap 1 = 14.2 / 15.0 m,
  gap 2 = 14.2 / 15.0 m, gap 3 = 11.6 / 12.4 m (shipping container and hulk narrow it),
  gap 4 = 14.2 / 15.0 m. All are over 8 m. The CharacterController walked through all 5 cleanly.
- Nodes: all 48 nodes have a reachable standing cell within 2.5 m (worst nearest cell 0.10 m).
- Route gate -> section 6: BFS path over the physics grid, 161.8 m walked by the CharacterController
  in 32.4 s at 5 m/s, no stuck steps.
- Return section 6 -> truck reach: 175.2 m walked, ends at (-7.5, 0.1), 2.5 m from the truck.
- Cover blocks: 5 gap walls and 6 pad blocks are solid to the CharacterController.

### Collision problems found

1. **Cover has no effect in normal play.** `JunkyardRunController.Update` moves the player by
   setting `transform.position` from `JunkyardModel` every frame (`ApplyModel`). The
   CharacterController is only used for vertical gravity, so the physics wall colliders are
   bypassed. Check in play mode: `model.Warp(22.5, 0)` + `ApplyModel()` placed the player at
   (22.5, 0.08, 0) inside `Cover Barrier 0` (overlap count 1). A real key press moves the model
   forward with no cover check, so the player walks through every cover wall and pad block.
2. **Truck Cab collider is offset and floats.** `Truck Cab` bounds are x -3.45..-1.55,
   y 1.15..2.95, z -2..2 (truck body spans x -6.5..-3.5). It sticks 1.9 m east of the truck and
   starts 1.15 m above the ground, so a straight approach to the truck at (-2.5, 0) is blocked.
   The reach zone is still reachable from the side/behind (cell at -7.5, 0.1).

## Repeatable layout check: `JunkyardLayoutSelfTest`

`Assets/Editor/JunkyardLayoutSelfTest.cs` opens the built Junkyard scene and tests the real
colliders with the player capsule (radius 0.4, height 1.8, solid layers Wall/Cover/Door/Mech):

```bash
NODE_OPTIONS= unity run . -- -nographics \
  -executeMethod Breachline.EditorTools.JunkyardLayoutSelfTest.Run -logFile Temp/junkyard-layout.log
```

It prints `JUNKYARD LAYOUT ALL PASS` and exits 0 when all checks pass. Checks:
- 5 gap walls and 6 pad cover blocks exist on Wall with solid box colliders and overlap the capsule.
- Each gap wall has a capsule passable opening of at least 8 m (14.0 / 15.0 / 15.0 / 12.4 / 15.0 m).
- The spawn cell is free.
- All 48 nodes have a reachable standing cell within 2.5 m salvage reach (worst 0.10 m).
- Gate -> section 6 wreck pad centre is reachable and the path fits the clock budget
  (162.5 m, 32.5 s at 5 m/s; limit 200 m).
- The exit truck reach zone has a reachable standing cell (-7.5, 0.1, 2.5 m from the truck).

Last run: all 8 checks pass, `JUNKYARD LAYOUT ALL PASS`.

## Truck cab fix (26 Dec 2026)

`Truck Cab` moved from the east side (floating at y 1.15..2.95, x -3.45..-1.55) to the rear/west
face of the body, resting on the ground: cab bounds x -8.40..-6.50, y 0.00..1.80 (body x
-6.50..-3.50). `Truck Cab Glass` and `Truck Bumper` moved onto the cab's west face. The straight
approach along z = 0 is now free; the reach cell nearest the truck is (-3.0, 0.1), 2.0 m from the
truck. `JunkyardLayoutSelfTest` gained two checks for the cab trim and the straight approach;
last run all 10 checks pass.

## Cover collision in normal play (26 Dec 2026)

`JunkyardModel` now blocks the player body (radius 0.4) against the truck and the 11 cover boxes
(circle vs box, one axis at a time so the player slides along a face). `JunkyardRunController`
still copies the model position to the transform, so normal play now stops at cover walls and
pad blocks. Before, the controller teleported the player through them.

Self-test (`JunkyardSelfTest.Run`): 4 new movement checks, all pass; `JUNKYARD ALL PASS`.
- All 5 gap walls and 6 pad blocks stop the player at their face.
- Straight walk along z = 0 stops at gap wall 0, x = 21.50.
- Gap 0 north opening (z = 20) lets the player walk from pad 1 to pad 2.
- A diagonal step into gap wall 0 slides along the face (x = 21.48, z = -7.07).

Play-mode walk (live Editor, play mode on Junkyard, controller enabled, model input ticked as
Update does then ApplyModel):
- Straight east along z = 0 for 8 s: player stops at (21.42, 0.00), 0 capsule overlaps with cover.
- Pad block 0: walk south on pad 1 stops at (10.00, -8.58), 0 capsule overlaps.
- Gate -> section 6 route with steering through cover gaps: all 16 waypoints reached,
  end (134.88, -0.27) in 53.0 s, HP 57.5 (scavenger damage), run not ended.
- CharacterController capsule (controller disabled): straight into gap wall 0 stops at
  (21.42, 0.00); through gap 0 north opening reaches (31.92, 20.00).
