# Handoff — Sable-Wake (26 Dec 2026)

## Links and ids

- Repo: https://github.com/teretzdev/sable-wake
- Branch: `agent/t41-hud-menus` — https://github.com/teretzdev/sable-wake/tree/agent/t41-hud-menus
- Main: https://github.com/teretzdev/sable-wake/tree/main (merge commit `5af8060`)
- Chat id: `653e47ef-87a6-422e-a5ee-21c323a37863`
- Main work commit: `d720961` — Add graphics pass, Junkyard cover layout and cover collision checks
- Unity: 6000.3.22f1, Built-in pipeline, Unity CLI 1.4.0

Merge `5af8060` joins this work with the older GitHub `main` history (Unity 6 raid slice).
Old-only files (`docs/reference`, `planning/chats`, `raw/`, `unity/Breachline`, `src/`) are kept;
shared files (`README.md`, `LICENSE`, `.gitignore`) use the branch version.
Backup of the old `main`: branch `backup/main-2026-12-26` (commit `d925f7d`).

## What was done in this chat

1. Graphics pass 1 and 2: new `Sable/Sky`, `Sable/Grade`, `Sable/Surface` and `Sable/Hazard`
   shaders, `SableLookBuilder` helpers, `SableAtmosphere`, a procedural reflection cubemap, and
   new dressing and lights in Garage, Junkyard and MainMenu. Reference web page rebuilt too.
2. Junkyard cover with the `sable-map-layout` skill: 5 gap walls and 6 pad blocks in
   `JunkyardLayout.BuildCover()`.
3. Truck cab trim fixed in `JunkyardSceneBuilder`: cab on the ground at the body rear, glass and
   bumper on the cab west face.
4. Cover collision: `JunkyardModel.MovePlayer` blocks the player (radius 0.4) against the truck
   and 11 cover boxes, one axis at a time so the player slides. Normal play now stops at cover.
5. `JunkyardSelfTest` gained 4 cover movement checks. `JunkyardLayoutSelfTest` added for the
   real scene colliders.
6. Earlier in the branch: UI restyle, main menu, pause menu, confirm dialog, top nav bar,
   keyboard focus, Junkyard mech mount and save fix (decisions 31, 32, 44-53).

## Checks run

| Check | Command | Result |
|---|---|---|
| All 6 self-tests re-run after the `main` merge (26 Dec 2026) | `-executeMethod Breachline.EditorTools.<X>SelfTest.Run` | pass, 0 FAIL, exit 0: Rules 172, Data 78, Garage 100, Junkyard 104, Layout 10, UI 116 PASS |
| Junkyard self-test | `NODE_OPTIONS= unity run . -- -nographics -executeMethod Breachline.EditorTools.JunkyardSelfTest.Run -logFile Temp/junkyard.log` | `JUNKYARD ALL PASS`, exit 0 |
| Layout self-test | `NODE_OPTIONS= unity run . -- -nographics -executeMethod Breachline.EditorTools.JunkyardLayoutSelfTest.Run -logFile Temp/junkyard-layout.log` | `JUNKYARD LAYOUT ALL PASS` (10 checks) |
| Play-mode walk | live Editor, `script eval` on Junkyard scene | stops at (21.42, 0.00) on straight east; pad block 0 at (10.00, -8.58); gate to section 6 in 53.0 s |
| Garage / UI / rules / data self-tests | `-executeMethod Breachline.EditorTools.<X>SelfTest.Run` | `ALL PASS` (run earlier in this branch; not re-run in the last step) |
| Web reference build | `npm run build` in `reference/web-starter/` | passed earlier |

Not checked: real key-press input for the cover stop; player death or scavenger hits while
pressed against cover; WebGL build (earlier disk-full failure, not retried); the UI and graphics
look were viewed through captures only, not played by hand.

## Resources

- Decisions: `planning/32-decisions-log.md` rows 33-53 (graphics, cover, truck, collision,
  nav bar, confirm, mount, keyboard focus, mech save).
- Layout audit and walk evidence: `artifacts/unity-graphics/map-audit.md`.
- Graphics evidence: `artifacts/unity-graphics/final-evidence.md` and the 4 JPG captures.
- Junkyard rules: `Assets/Scripts/Junkyard/JunkyardLayout.cs`, `JunkyardModel.cs`,
  `JunkyardRunController.cs`.
- Builders: `Assets/Editor/JunkyardSceneBuilder.cs`, `GarageSceneBuilder.cs`,
  `UIMainMenuBuilder.cs`.
- Self-tests: `Assets/Editor/JunkyardSelfTest.cs`, `JunkyardLayoutSelfTest.cs`,
  `UISelfTest.cs`, `GarageSelfTest.cs`, `SceneCaptureTool.cs`.
- Project rules: `AGENTS.md`, `TASKS.md`, account skill `sable-map-layout`.

## Open items

- WebGL build and browser smoke check (T40).
- Mecha Depot and the other six raid maps have data only, no scenes (T23).
- Save file write/load integration (T14).
- Arena scene and match (T13).
- Truck wheels C/D still sit outside the body on the east side; left as-is.
