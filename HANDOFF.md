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
7. UI fixes from the WebGL walk (keyboard focus, nav bar keys, Garage top bar, invisible pilot
   mech) and decision rows 50-53 are in commit `d720961` too; the other agent's commit swept
   them in, so there is no separate commit for them.
8. `teretzdev/worldsmith-planner` copied in as a reference only: `planning/reference/worldsmith-planner/`
   (211 files, about 20 MB; README with the index and links). Decision row 54.

## Checks run

| Check | Command | Result |
|---|---|---|
| All 6 self-tests re-run after the `main` merge (26 Dec 2026) | `-executeMethod Breachline.EditorTools.<X>SelfTest.Run` | pass, 0 FAIL, exit 0: Rules 172, Data 78, Garage 100, Junkyard 104, Layout 10, UI 116 PASS |
| Junkyard self-test | `NODE_OPTIONS= unity run . -- -nographics -executeMethod Breachline.EditorTools.JunkyardSelfTest.Run -logFile Temp/junkyard.log` | `JUNKYARD ALL PASS`, exit 0 |
| Layout self-test | `NODE_OPTIONS= unity run . -- -nographics -executeMethod Breachline.EditorTools.JunkyardLayoutSelfTest.Run -logFile Temp/junkyard-layout.log` | `JUNKYARD LAYOUT ALL PASS` (10 checks) |
| Play-mode walk | live Editor, `script eval` on Junkyard scene | stops at (21.42, 0.00) on straight east; pad block 0 at (10.00, -8.58); gate to section 6 in 53.0 s |
| Garage / UI / rules / data self-tests | `-executeMethod Breachline.EditorTools.<X>SelfTest.Run` | `ALL PASS` (run earlier in this branch; not re-run in the last step) |
| UI / Garage / Junkyard self-tests after the walk fixes (before the merge) | `NODE_OPTIONS= unity run . -- -nographics -executeMethod Breachline.EditorTools.<X>SelfTest.Run -logFile <temp>/test-<X>.log` | `UI ALL PASS` (116 PASS, 0 FAIL), `GARAGE ALL PASS` (100), `JUNKYARD ALL PASS` (104), exit 0 |
| WebGL build (before the merge, 16:26 UTC) | `NODE_OPTIONS= unity build --target WebGL --execute-method Breachline.EditorTools.BuildScript.BuildWebGL --log-file <temp>/webgl-build.log --no-tail .` | OK: `WebGL.data` 5,942,074 B, `.framework.js` 430,758 B, `.loader.js` 26,983 B, `.wasm` 30,566,994 B |
| WebGL walk in headless Chrome (17:59-18:02 UTC) | `node walk3.mjs` (real key events over CDP; copy in `artifacts/unity-graphics/walk3/walk3.mjs`) | 34 shots, 0 console exceptions; see "WebGL walk" below |
| worldsmith-planner reference copy | `PYTHONPATH=planning/reference/worldsmith-planner python -m pytest -q planning/reference/worldsmith-planner/tests` | 7 passed |
| Web reference build | `npm run build` in `reference/web-starter/` | passed earlier |

Not checked: real key-press input for the cover stop; player death or scavenger hits while
pressed against cover; the UI and graphics look were viewed through captures only, not played by
hand (the WebGL walk below is the browser check).

## WebGL walk in a real browser (26 Dec 2026)

Build and method: `Builds/WebGL` (local, gitignored) from the worktree before the `main` merge
(the other agent's look pass + the walk fixes; it does not contain the later cover/scene changes
of `d720961`). Headless Chrome with SwiftShader at 1280x720. Real key events over CDP: letters
and arrows via `rawKeyDown`/`keyUp`, Enter with `keyDown` + `text: '\r'`. The software renderer
runs at about 2-4 fps, so arrows are held 380 ms (below the 0.5 s key repeat of the EventSystem)
and Enter / Tab / Esc 600 ms. A first click inside the canvas gives the page keyboard focus and
clears the uGUI selection, so the walk takes shot 01 first, then Tab gives the focus back.

Evidence: `artifacts/unity-graphics/walk3/01-...jpg` to `34-...jpg` (1024 px wide JPG copies of
the PNG shots in `Builds/walk3/`, which stay local), `walk3.mjs` (script) and `walk3-run.log`
(timings, 34 shots; 64 console lines, no exceptions).

### Seen in the shots

| Shot | What it shows |
|---|---|
| 01 | Main menu opens with **Garage** focused (amber bar). |
| 02-03 | Tab keeps Garage focused; Down moves to **Junkyard run** (single step). |
| 04 | Junkyard scene: top bar `SABLE-WAKE / Tab: menu · Enter: choose / Main menu Garage Junkyard` with Junkyard amber; HUD `CLOCK 09:51`, `BAG 0/8`, `HP 100`, `CRUSHER: SECTION 1` below the bar; pilot on foot; parked box mech in view. |
| 05-06 | Pilot walks north then west toward the mech. |
| 10-11 | Esc opens `PAUSED / JUNKYARD RUN`: Resume focused; Down moves to Restart. |
| 12 | Enter opens `Restart the run?` (Cancel focused, amber bar). |
| 13 | Enter on Cancel returns to the pause menu with Restart still focused. |
| 14 | Esc resumes the run. |
| 15-16 | Tab focuses the nav bar on Main menu; Right moves to **Garage** in one step. |
| 17 | Enter opens `Leave the run?` — buttons Cancel / Garage, Cancel focused. |
| 19 | Down moves to Garage; Enter loads the Garage scene. |
| 20 | Garage: nav bar sits above the RATING row (panels moved down); left list with **Junkyard run** focused, locked leagues and `Need 200 scrap`; STASH panel; New Game; garage bay scene. |
| 21-22 | Tab skips disabled rows: Junkyard run -> **New Game** (21) -> **nav Main menu** (22). |
| 23-24 | Enter opens `Leave to the main menu?` (Cancel focused); Down moves to Main menu. |
| 25-26 | Enter loads the main menu again with **Garage** focused. |

### Not seen in the walk (open)

- **Mount not completed.** Shots 07-09 show the pilot still on foot (blue capsule at screen
  centre): the W 2200 ms + A 1400 ms walk undershot the mech at (-5, 8) (reach 3.5 m). In an
  earlier partial run the same timings showed the prompt `Hold E to mount the mech` (shot 06).
  Not yet seen in WebGL: hold E for 1 s, pilot hidden, mech carried, raised camera. The walk
  needs longer or stepped movement toward the mech.
- **New Game confirm not reached.** Tab order is Junkyard run -> New Game -> nav Main menu,
  not the Bouts row (disabled rows are skipped). Use one Tab, then Enter.
- **Garage pause, Quit confirm, Garage nav leave confirm and the last return to main menu were
  not tested in the final run.** The script pressed Enter on "Main menu" in the leave dialog
  and left the Garage at shot 25. Shots 26-34 are the main menu: Down moved Garage -> Junkyard
  run (27) -> Quit (28); Enter on Quit did nothing in the WebGL player, as expected for
  `Application.Quit`; then the shots are identical (Quit focused).
- **Confirm dialog bug in a run (not fixed, cause is a guess).** In the Junkyard with the nav
  bar focused, Enter on **Cancel** in `Leave the run?` does not close the dialog: shots 17 and
  18 are byte-identical. Guess: the EventSystem submits Cancel and calls `SableNav`'s cancel
  callback, which puts the focus back on the nav button (`focused = true`); `SableNav.Update`
  then runs in the same frame, still sees `Input.GetKeyDown(Return)`, and calls `Activate()`,
  which opens the dialog again. Esc cancels. Pause-menu confirms (12 -> 13) cancel with Enter
  correctly. Fix idea: in `SableNav.Ask`'s cancel callback set a frame guard and return early in
  `SableNav.Update` for that frame.
- The WebGL build was made before the `main` merge (`d720961`): rebuild it before the next walk.

## References and links

- Upstream worldsmith-planner: https://github.com/teretzdev/worldsmith-planner @ `a2166c30` —
  local copy `planning/reference/worldsmith-planner/` (start with its `README.md`;
  `UPSTREAM-README.md` is the repo README). Reference only; no licence file (T51).
- Other reference copies in `planning/reference/`: `desert-tempest`, `worldsmith-draft-rooms`,
  `riverwatch-salvage-fort`, `sablewake`, `ironhold-3d-ring`, `dungeon-town-mech-dioramas`,
  `dungeon-town-vtt-galleries`, `mecha-depot-looter-shooter`, `salvage-union-play-table`,
  `scrapyard-circuit`, `thread-1-view-toggle`, `verdant-armory`.
- Walk evidence: `artifacts/unity-graphics/walk3/` (34 JPGs, script, run log). The full-size
  PNGs are in `Builds/walk3/` on this machine only.
- Decisions: `planning/32-decisions-log.md` rows 33-54.
- Layout audit and walk evidence: `artifacts/unity-graphics/map-audit.md`.
- Graphics evidence: `artifacts/unity-graphics/final-evidence.md` and the 4 JPG captures.
- Junkyard rules: `Assets/Scripts/Junkyard/JunkyardLayout.cs`, `JunkyardModel.cs`,
  `JunkyardRunController.cs`.
- Menus: `Assets/Scripts/UI/SableNav.cs`, `SableConfirm.cs`, `SableMenu.cs`, `PauseMenu.cs`,
  `GarageUI.cs`, `MainMenuUI.cs`.
- Builders: `Assets/Editor/JunkyardSceneBuilder.cs`, `GarageSceneBuilder.cs`,
  `UIMainMenuBuilder.cs`.
- Self-tests: `Assets/Editor/JunkyardSelfTest.cs`, `JunkyardLayoutSelfTest.cs`,
  `UISelfTest.cs`, `GarageSelfTest.cs`, `SceneCaptureTool.cs`.
- Tools on this machine: Unity 6000.3.22f1 with the Unity CLI 1.4.0, headless Chrome
  (`--headless=new --enable-unsafe-swiftshader --use-angle=swiftshader`), ffmpeg for the JPG
  copies.
- Project rules: `AGENTS.md`, `TASKS.md`, account skill `sable-map-layout`.

## Open items

- Finish the WebGL walk: mount, New Game confirm, Garage pause (Resume / Main menu / Quit, no
  Restart), Quit confirm, Garage nav leave confirm, and fix the nav-confirm Enter bug above.
- Rebuild WebGL from current HEAD before the next walk (T40).
- Mecha Depot and the other six raid maps have data only, no scenes (T23).
- Save file write/load integration (T14).
- Arena scene and match (T13).
- Truck wheels C/D still sit outside the body on the east side; left as-is.
- Licence check for the reference copies, including worldsmith-planner (T51).
