# Sable-Wake — Unity graphics pass evidence (26 Dec 2026)

Skills loaded for this pass: `threejs-game-director`, `threejs-aaa-graphics-builder`
(`SKILL.md`, `references/authoring-recipes.md`, `references/technical-art.md`,
`references/shader-cookbook.md`, `references/visual-scorecard.md`). The principles were applied
to the Unity Built-in project; no Three.js dependency was added to Unity.

## What changed in this pass

- `Assets/Shaders/SableSurface.shader`: removed the tangent-space normal bump that caused rock-like
  blotches and streaked shading on floors and walls (the cube mesh had no tangents). Panel seams,
  rivets, chips and scratches now live in albedo and smoothness only, with softer contrast.
- `Assets/Shaders/SableGrade.shader`: added `_Exposure`; softer bloom (0.38, threshold 0.85).
- `Assets/Scripts/World/SablePalette.cs`: darker cool ambient/sky/fog, warmer key light.
- `Assets/Editor/SableLookBuilder.cs`: shadow bias 0.02 / normalBias 0.15, and a fixed shadow
  window (distance 45 m, 2 cascades, High resolution). The project's Ultra quality used a 150 m
  shadow distance, which caused long shadow banding on the big ground planes.
- `Assets/Scripts/World/SableAtmosphere.cs` (new): applies that shadow window at runtime; attached
  to the camera by `SableLookBuilder.AddGrade`.
- `Assets/Editor/GarageSceneBuilder.cs`: warmer key, practical lamps over the bay.
- `Assets/Editor/JunkyardSceneBuilder.cs`: sun moved to the front (+z) so the sky shows a warm
  horizon; section pads get coloured edge strips and corner pillars with lit caps; wreck hulls,
  cable reels, pipe coils along the container line; player capsule gets pilot gear (shoulder pads,
  pack, pack lamp, belt, chest lamp); scavengers get shoulder pads, pack, pack lamp, antenna.
- `Assets/Editor/UIMainMenuBuilder.cs`: lower dark bay wall with roll-up door, wall lamps and teal
  status strip; taller skyline, roof beacons, crane against the sky; mech moved right and closer,
  with chest core, trims and a front practical light.
- `Assets/Editor/SceneCaptureTool.cs` (new): renders MainMenu, Garage (with runtime UI in
  ScreenSpaceCamera), Junkyard spawn, mid-yard and deep-yard to PNG for review.

## Captures (artifacts/unity-graphics/)

- `mainmenu.jpg` — Sable dusk skyline behind the menu panel, service mech on the hazard pad.
- `garage.jpg` — Garage bay with the runtime SableUi screen.
- `junkyard.jpg` — spawn view: truck, section 1 frame, first nodes, pilot gear.
- `junkyard-mid.jpg` — mid-yard: deep section frames, gantry, containers, scavengers.
- `junkyard-deep.jpg` — wreck section: colour frames, scavengers, far skyline.

## Visual scorecard (anchors: scene-1 = 1, scene-2 = 2, scene-3 = 2.5–3)

| Category | Before capture | After capture | Evidence |
| --- | --- | --- | --- |
| Art direction | 1 | 2 | Dusk scrapyard theme now drives sky, warm/cool light, section colour frames, amber bay lines, SableUi |
| Hero / player | 1 | 2 | Pilot capsule now carries packs, pads, lamp and visor; scavengers carry packs and antenna; mech has chest core and trims |
| Obstacles / enemies | 1 | 2 | Distinct scavenger gear and eye lamp, crusher teeth and beacon, section edge markers |
| Rewards / interactables | 1 | 2 | Node crates have straps and lit tags; section frames read at a distance; amber bay ring |
| World / environment | 1 | 2 | Garage bay kit, Junkyard skyline/cranes/containers/wreck hulks/gantries, layered MainMenu backdrop |
| Materials / textures | 1 | 2 | Clean painted metal: panel seams, rivets, wear, rim and emission; no noise blotches |
| Lighting / render | 1 | 2 | Warm key, cool fill/rim, practical lamps, bloom, vignette; shadow banding removed |
| VFX / motion | 1 | 1 | Static captures only; crusher colour flash exists at runtime, no new particles or animation |
| UI / HUD | 2 | 2 | Garage screen captured; main and Junkyard HUDs not captured this pass |
| Performance evidence | 1 | 1 | Scene captures exist, but no renderer counters or build QA (disk full blocked WebGL) |

Average before 1.1, after 1.8. Still under the 2.3 premium bar; VFX/motion and measured performance
evidence are the next gaps.

## Checks run

- `UIMainMenuBuilder.Build`, `GarageSceneBuilder.Build`, `JunkyardSceneBuilder.Build`: scene built,
  log ends with `Exiting batchmode successfully`.
- `SceneCaptureTool.CaptureAll`: five PNG captures written and viewed.
- `GarageSelfTest.Run`: `GARAGE ALL PASS`; `JunkyardSelfTest.Run`: `JUNKYARD ALL PASS`;
  `UISelfTest.Run`: `UI ALL PASS`.

## Not checked

- WebGL rebuild: not run (C: had about 0.3 GB free; the last full build needed more than 0.7 GB).
  `Builds/WebGL/` is absent until a build is run on a drive with free space.
- The new `SableAtmosphere` shadow window was seen in the editor capture path (set statically by
  `SableLookBuilder`), not in a play-mode run.
- Junkyard HUD and MainMenu UI were not in the captures; only Garage UI was.
- No motion or runtime playtest of the new props; no draw-call or frame-rate measurement.

## Follow-up pass: lighting, materials, shaders, sky, post (26 Dec 2026)

- `Sable/Sky`: three-stop dusk gradient (zenith, mid sky, horizon), four-octave cloud bands
  with sun-lit undersides, sun core + ring + halo, stars, gradient dither.
- `Sable/Grade`: exposure + ACES filmic tone map, dual-scale bloom (tight + wide taps), edge
  chromatic aberration, cooler vignette, contrast/saturation, grain.
- `Sable/Surface`: added `_Pulse` emission shimmer on lamps and beacons.
- `Sable/Hazard` (new): world-space diagonal warning stripes with worn-paint noise, seams and
  pulsing emission. Used for Garage bay lines and hooks, Junkyard truck bay and crusher teeth,
  and the MainMenu bay ring.
- `SableLookBuilder`: generates a 16 px procedural sky cubemap (`SableReflection.cubemap`) and
  sets it as the custom reflection for metal specular; new `Hazard` and `SpotLight` helpers;
  sky now gets `_MidColor` and stronger clouds.
- `GarageSceneBuilder`: warm shadow-casting spot over the mech bay.
- Captures `artifacts/unity-graphics/*.jpg` were refreshed after the change and viewed.

Checks: scenes rebuilt with `Exiting batchmode successfully`; `GarageSelfTest`, `JunkyardSelfTest`
and `UISelfTest` all print ALL PASS. Not checked: WebGL build (C: has about 250 MB free), play-mode
run, frame rate.
