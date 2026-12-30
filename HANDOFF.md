# Handoff — Sable-Wake (26 Dec 2026)

Start here. This file tells the next person or agent where the work is and how to pick it up.

## Scrapyard Circuit build pass (27 Dec 2026, chat `7f2dd0103870ed9a7877df8a`)

- Design doc gaps closed in `docs/reference/scrapyard-circuit/design` (parts 1-8 + assembled, 1,396 lines): raid wording, quit rule, Variant 3 priority, `saveVersion: 1`, Esc pause menu.
- New code: Arena (T13), Save store (T14), Raid loop (T21), Raid enemies (T22), 7 raid maps (T23), content depth T30-T34. See `planning/33-scrapyard-build-pass.md`.
- Checks: dotnet 8 harness - RulesSelfTest 172 PASS, ArenaSelfTest 64 PASS, RaidLoopSelfTest 75 PASS, RaidMap and Content harness pass; economy simulation numbers recorded (decision row 61).
- NOT compiled or run in Unity (no Editor here). Open gaps are listed in `planning/33-scrapyard-build-pass.md`.
- Decisions rows 56-62.
- Follow-up (same day): loose crates, exfil pad colours (rolled types) and Goblin Town trader stalls are wired in `RaidMission.cs` / `RaidActions.cs` / `TraderStall.cs` / `RaidBootstrap.cs`. Set `RaidBootstrap.mapKey = "goblin-town"` on the Raid scene to run the 2 trader stalls. Still not compiled or run in Unity.
- Follow-up (28 Dec 2026): no-wager arena option (decision row 63). `CanEnter`, `TryEnterArena` and `ApplyArenaResult` take `wager = false`; `LeagueUI` passes its wager toggle into the entry; `ArenaSession.WagerOn` carries the choice to `ArenaMatch`; `GarageModel` takes the option. Harness: RulesSelfTest 177 PASS, ArenaSelfTest 74 PASS. Still not compiled or run in Unity; `LeagueUI` is not wired into a scene yet.
- Follow-up (28 Dec 2026): Garage screens wired (decision row 64): `LeagueUI` (league buttons), `LoadoutUI` and `CraftUI` open over the Garage; `TraderUI` stays raid-only from Goblin Town stalls. New Garage raid button (`GarageModel.RaidBlock`, loads `Raid`); New Game adds Pistol C + Armor Plate C (`SaveRules.StarterGear`); the raid brings the loadout's picked cards (`RaidBringIn.BringLoadoutCards`). Harness: RulesSelfTest 179 PASS, ArenaSelfTest 74 PASS. Still not compiled or run in Unity.
- Review (28 Dec 2026): the four Garage screens were checked against `SableUi`/`SableMenu`/`SableNav` and compiled outside Unity against a stub UnityEngine (24 scripts, 0 errors). Fixed: `LoadoutUI` was missing `using Breachline.Garage`; `CraftUI` called `.gameObject` on the `GameObject` that `SableUi.Panel` returns. `LeagueUI`, `CraftUI` and `LoadoutUI` now each have their own `SableMenu`, a dim backdrop that blocks clicks to the Garage, and a keyboard list built in `Refresh`; `GarageUI` lost `SelectFirstButton`/`LockGarageNavigation`; the Craft empty note toggles with the row list; dead code in `LeagueUI` and `LoadoutUI` removed. Not run in Unity.
- Economy tuning (28 Dec 2026, decision row 65): deep node rolls are now 1 fuel cell at 25% and Uncommon part at 20% (was 2 fuel cells at 20% and Uncommon part at 25%). 200,000-run simulation: 4 deep nodes = 504.1 scrap + 1.001 fuel (target 0.8-1.2); 4 common nodes = 339.6 scrap + 0.803 fuel; 1 wreck node = 147.6 scrap. `junkyard.json`, `planning/Junkyard.md` and the design doc table changed with the code; `RulesSelfTest` and `JunkyardSelfTest` updated but not run in Unity.
- Step 14 raid effects (30 Dec 2026, decision row 66): `RaidMission.Start` calls `RaidBringIn.BeginRaid(save, inventory)` — armor sets max HP, rig sets bag slots, the picked weapon and attachment go in hand as a `RaidWeapon`, and worn gear, brought items and picked cards leave the stash. Exfil returns them; death loses them. `RaidHud` shows HP and the weapon name, magazine and reserve. `RaidLoopSelfTest` gained 12 loadout-start checks and passed in the dotnet 8 harness (`RAID LOOP ALL PASS`); `ContentSelfTest` gained 2. `RaidMission` / `RaidHud` compile against stub UnityEngine (0 errors). Not run in Unity.

## Links and ids

- Repo: https://github.com/teretzdev/sable-wake
- Main: https://github.com/teretzdev/sable-wake/tree/main — local `main` = `origin/main`; last handoff update `1812da4`
- Chat id: `653e47ef-87a6-422e-a5ee-21c323a37863`
- Session note: `.session/sessions/s-20261226-1422-b7e4.md`
- Unity: 6000.3.22f1, Built-in pipeline, Unity CLI 1.4.0

## This conversation (26 Dec 2026)

1. Saved account skill `sable-map-layout` and made it the default map layout skill for this
   project (`AGENTS.md` section 2, decision row 38, commit `6dbe71a`).
2. Planned the Mecha Depot raid (T20) with that skill and gave the six-axis scorecard:
   Flow 4, Cover 4, Spacing 5, Risk/reward 3, Readability 4, Clock 5. Worst paper route about
   2:11 inside 18:00. Plan is decision row 39 (`b703c96`).
3. Built the T20 scene from the plan: `Assets/Editor/RaidSceneBuilder.cs`,
   `Assets/Scripts/Raid/RaidBootstrap.cs`, `Assets/Scenes/Raid.unity`, 34 `Raid*Mat` materials,
   runtime NavMesh with the built-in AI module (commit `8865c6b`).
   - Headless rebuild check: `RAID SCENE CHECKS PASS bays=12 skins=60 minSpotGap=18.6 exfils=3
     spawns=12 crates=10 gapCover=12 innerCover=12 wallCover=40`, then `RAID SCENE BUILT`,
     then `Exiting batchmode successfully`.
   - T20 set to `done` in `TASKS.md`; result logged as row 40.
4. Switched back to `main`, rewrote this handoff, saved the handoff fields as a default for
   every project (account skill `session-handoff`, rule row 55).

## Earlier in this chat (same session)

- Graphics pass 1 and 2: `Sable/Sky`, `Sable/Grade`, `Sable/Surface`, `Sable/Hazard` shaders,
  `SableLookBuilder` helpers, `SableAtmosphere`, reflection cubemap, new dressing in Garage,
  Junkyard and MainMenu.
- Junkyard cover layout with `sable-map-layout` (5 gap walls, 6 pad blocks), truck cab trim
  fix, cover collision in `JunkyardModel.MovePlayer`, `JunkyardLayoutSelfTest`.
- UI restyle, main menu, pause menu, confirm dialog, top nav bar, keyboard focus, Junkyard mech
  mount, save fix (rows 31, 32, 44-53).
- WebGL walk in headless Chrome (34 shots, 0 console exceptions); evidence in
  `artifacts/unity-graphics/walk3/`.
- `teretzdev/worldsmith-planner` copied in as reference only (row 54).

## Task list (`TASKS.md`)

Done: T00 baseline, T01 data, T02 core rules, T11 Garage, T12 Junkyard, T20 Mecha Depot scene,
T41 HUD and menus.

Next open tasks, in the order of the phases:

- **T21** raid loop: mission roll, doors and cards, holds, vault alarm, loot tables, 8-slot bag,
  3 exfil types, clock events, briefing, HUD. Owns `RaidMission.cs`, `RaidActions.cs`, `RaidHud.cs`.
- **T22** raid enemies, AI and weapons (needs Emerald AI copied in after user confirm).
- **T23** the other six raid maps and traits.
- **T03** collider helpers and physics self-test (`WorldBuild` `Cyl`/`Mesh`/`Part`, `WorldPhysics`).
- **T10** player controller and camera; **T13** Arena; **T14** save and load integration.
- **T24** network and session flow; **T30-T34** content depth; **T40** WebGL build; **T42**
  audio and minimap; **T50** playtests; **T51** licence check.

## Resources

- Rules and spec: `AGENTS.md`, `TASKS.md`, `planning/` (`Game_Overview.md`,
  `Game Design Document.md`, `Raid.md`, `Maps.md`, `LootTables.md`, `SaveSystem.md`, ...).
- Decisions: `planning/32-decisions-log.md` rows 1-55.
- Raid scene: `Assets/Editor/RaidSceneBuilder.cs`, `Assets/Scripts/Raid/RaidBootstrap.cs`,
  `Assets/Scenes/Raid.unity`, `Assets/StreamingAssets/data/raid-maps.json`.
  Rebuild: `NODE_OPTIONS= unity run . -- -nographics -executeMethod
  Breachline.EditorTools.RaidSceneBuilder.Build -logFile Temp/raid-build.log`.
- Layout audit and walk evidence: `artifacts/unity-graphics/map-audit.md`,
  `artifacts/unity-graphics/walk3/`, `artifacts/unity-graphics/final-evidence.md`.
- Reference copies (reference only, no code used): `planning/reference/` including
  `worldsmith-planner/` (upstream https://github.com/teretzdev/worldsmith-planner @ `a2166c30`).
- Account skills: `sable-map-layout` (default map layout), `session-handoff` (default handoff
  fields for every project).
- Self-tests: `Assets/Editor/RulesSelfTest.cs`, `DataSelfTest.cs`, `GarageSelfTest.cs`,
  `JunkyardSelfTest.cs`, `JunkyardLayoutSelfTest.cs`, `UISelfTest.cs`.

## Checks run

| Check | Command | Result |
|---|---|---|
| T20 scene rebuild | `NODE_OPTIONS= unity run . -- -nographics -executeMethod Breachline.EditorTools.RaidSceneBuilder.Build -logFile Temp/raid-build.log` | pass: `RAID SCENE CHECKS PASS ...`, `RAID SCENE BUILT`, `Exiting batchmode successfully`, exit 0 |
| Self-tests after the `main` merge | `-executeMethod Breachline.EditorTools.<X>SelfTest.Run` | pass, 0 FAIL: Rules 172, Data 78, Garage 100, Junkyard 104, Layout 10, UI 116 PASS |
| WebGL build (before merge) | `unity build --target WebGL --execute-method Breachline.EditorTools.BuildScript.BuildWebGL` | OK |
| WebGL walk | `node walk3.mjs` | 34 shots, 0 console exceptions; open items below |
| worldsmith-planner reference copy | `python -m pytest -q planning/reference/worldsmith-planner/tests` | 7 passed |

## Not checked (open)

- T20: not run in play mode or browser; runtime NavMesh bake (`RaidBootstrap.BakeNavMesh`) has
  not run; no guards AI (T22), no raid loop (T21), no raycast cover check; `Raid.unity` is not
  in Build Settings; player has no movement script (T10); camera is a fixed overview.
- WebGL walk open items: mount not completed (pilot undershot the mech), New Game confirm not
  reached, Garage pause / Quit confirm / leave confirm not tested, nav-confirm Enter-on-Cancel
  bug not fixed (cause is a guess).
- Rebuild WebGL from current HEAD before the next walk (T40).
- Truck wheels C/D sit outside the body on the east side (left as-is).
- Licence check for reference copies and Emerald AI (T51).
- Not played by hand: UI and graphics looked at through captures only.

## How to continue

1. Read `AGENTS.md`, `TASKS.md`, and this file.
2. Pick one open task (T21 is the suggested next step) and branch `agent/<task-id>-<short-name>`.
3. After the work, update `TASKS.md`, add a decision row for any new choice, update this
   handoff, and commit on the branch (do not push unless asked).
