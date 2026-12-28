# 28 — Playtest report and improvement plan

Written Dec 24, 2026, after the OhMyGame draft turn (enemy AI + camp screen) on top of
commit `810d58d`. Checked in the cloud browser at 1024 × 659 with `npm run dev` on the dev
hook (`window.__breachline`). `npx tsc --noEmit` and `npm run build` pass.

## What was checked

- Raid on foot and in a mecha at the default spawns and all 8 spawn points (idle 14 s each).
- Loot pickup, bag limits, small exit call (10 s) with reset, escape with loot and stash commit.
- Old mecha start (30 s), board (2 s), heavy exit lock before 2:00, 25 s call after 2:00,
  escape with the old mecha, goal "Take the old mecha" done (with AI switched off).
- Timer at 0 gives LOST; `R` restarts; `C` opens camp after a result; `Return to the Hinge`.
- Camp screen, goal and loadout buttons, "Enter the depot", build button, crew list.
- Town: `/` Hinge start, `?zone=scifi`, save hook (`save.text` / `save.parse`), camp from Hinge.

## Bad bugs (fix first)

1. **Raid clock shows seconds as minutes.** Shows `294:29`, `291:43`, `00:00`, "opens in
   `87:06`" instead of `04:54`, `04:51`, "opens in `01:27`". `formatMMSS` takes minutes, but
   the raid code passes seconds (`src/main.ts` `tickRaidHud`, `raidPrompt`; `src/game/raid.ts`
   heavy exit text). The round timer at 0 worked (`00:00`).
2. **Spawn kill.** The default foot spawn (16, -50) and the default mecha spawn (34, 48) sit
   next to small AI patrol routes. An idle player is caught at about 20 s on foot and at
   10.7 s in a mecha (the moment spawn protection ends). Idle checks: foot spawn 2 (-16, -50)
   caught at 11 s, foot spawn 3 (50, -46) caught at 13.5 s, mecha spawn (-34, 48) caught at
   11.1 s. Foot spawn 1, 4, 5 were safe while idle. A new player who reads the screen loses
   in seconds.
3. **The old mecha cannot be started.** Big guard `ai-20` patrols the old bay 6 m from the
   old mecha. The start hold is 30 s; spawn protection is 10 s. Test: holding E at the old
   mecha, caught at 10.7 s. There is no fight or stun, so the goal "Take the old mecha" is
   impossible with AI on.
4. **Being seen means losing.** There is no combat, no stun and no camouflage. Small AI
   chase at 4.7 m/s, the mecha moves at 3.2 m/s, so a mecha cannot outrun a scout. Foot
   (6.5 m/s) can outrun, if the player reacts in time. After a mecha loss `mechas` is 0, but
   the loadout stays `mecha`, so "Enter the depot" is disabled until the player switches
   to foot.

## Problems (next)

5. `?raid=1` starts a raid at once and `C` is blocked during a raid, so the camp can only be
   opened after the raid ends.
6. The raid HUD is too tall. 14 bag slots (10 small + 4 heavy) take half the panel on
   1024 × 659; the Raid board (goal, exits, old mecha) is below the fold. Compact the bag
   (one row, or two bags side by side) and put the Raid board above it.
7. On a first `?raid=1` load the log still shows town lines (R12 hand-off, shop jobs,
   hazard, key gates). Clear or hide the town log in a raid.
8. No direction help: no minimap, compass or marker for exits, old bay, reactor or rooms.
9. An old mecha in the stash (`oldMechas`) cannot be used: Garage and loadout only count
   `mechas`. Escaping with the old mecha is not a reward yet.
10. Camp card is cut off on 1024 × 659: Stash, Garage, crawler crew and Back need scrolling.
11. Technical text in player UI: "Enemy AI 12 / 24 active", "24 AI, 12 active at once",
    "quiet · small AI use vents · big AI wait at mouths".
12. The Camp button stays active in a raid and only logs "Camp is closed during a raid".

## Fix batch 1 (OhMyGame chat `e5e3636f`) — checked Dec 24, 2026

- A. Clock: HUD `04:45`, banner `04:45 left`, heavy exit `opens in 01:45`.
- B. Spawns: idle 22 s at all 8 spawns stays active.
- C. Old mecha: 30 s start completes with AI on (active at 30 s, no catch). Catch warning
  shows for 1.5 s before a catch (0.6 s → 2.1 s) and clears when the player runs.
- D. With 0 mechas the loadout falls back to foot and "Enter the depot" is enabled.
- E. Raid log shows raid lines only.
- `npx tsc --noEmit` and `npm run build` pass.
- Note: moving AI out of the old bay, vent and small rooms leaves those zones without a guard.

## Fix batch 2 (OhMyGame chat `e5e3636f`) — checked Dec 24, 2026

- F. Compact raid HUD: bag is a 5-column grid + one heavy row, Raid board above it; the
  panel fits 1024 × 659 with no scroll (scroll height = client height = 659).
- G. Minimap: 170 × 170 px canvas top-left of the 3D view; walls, exits, reactor, old mecha,
  active AI and player arrow; Raid board shows nearest small exit distance and old mecha
  distance.
- I. Camp card fits 1024 × 659 with no scroll (560 px); two columns for Stash/Garage and
  crawler crew; player text now says "Guards · active: N".
- `npx tsc --noEmit` and `npm run build` pass.
- Seen in screenshots: new HUD and camp card.

## Fix batch 3 (OhMyGame chat `eef371ae`) — checked Dec 24, 2026

- J. Old mecha from the stash is usable: with `mechas` 0 and `oldMechas` 1 the mecha loadout
  starts a mecha raid and takes 1 old mecha (`oldMechas` 1 → 0). M. crew list already lists
  other tabs in friend mode (not tested with two live tabs).
- H. In part: zone floors now show (brown old bay, blue-green reactor), orange beam over the
  old mecha, green beams over exits; reactor and old bay read much better in screenshots.
- `npx tsc --noEmit` and `npm run build` pass.
- Seen problems after batch 3 (next batch):
  1. Raid camera has no wall check. With a wall behind the player the camera sits behind the
     wall and a wide beige band covers the lower half of the 3D view (seen at (0, 28), in the
     old bay and in the reactor room).
  2. Storm look is too weak. At 04:10 the HUD shows STORM and the heavy exit is closed, but
     the picture is only about 12 % darker (sky 153,139,119 → 135,111,94). It must be obvious.
  3. Reactor core glow is blown out: a white blob hides the core and nearby loot.

## Fix batch 4 — done directly (Dec 25, 2026)

OhMyGame was still on the 429 free limit and its home tools do not survive a restore, so
these fixes were made by hand (no OhMyGame turn):

- 1. Raid camera wall clip: `PlayerRig.setCameraBlocked` tests walls along the camera line and
  pulls the camera in front of the first wall behind the player. `enterRaid` passes
  `raidBlocked(x, z, 0.45, 'foot')`; town and Hinge clear it. Checked: wall 2 m behind at
  (29, -10) shortens the camera from 12.5 m to 0.9 m (mecha 16 m to 0.96 m); open spawn 11.0 m
  (12.5 m × cos pitch). No wall band in the old bay, reactor or yard shots
  (`exports/pt-16-camera-wall.png`, `pt-20-oldbay.png`, `pt-21-mecha-wall.png`).
- When the camera is closer than 2.2 m, the raid avatar is hidden so the capsule/mecha cannot
  fill the view (`player.camDistNow`).
- 2. Storm look: background #2a1712, fog #7a3b2c at density 0.022, environment 0.15, grade
  tint RGB(1.0, 0.78, 0.66), vignette 0.5, exposure 1.0; `raidView.setStorm` lowers hemi
  2.2 → 1.2 and sun 3.6 → 1.6 and shifts them red, restoring on day. Checked at the south
  spawn (`exports/pt-17-raid-day.png` vs `pt-18-raid-storm.png`): sky 170,155,133 → 11,0,0,
  ground 47,37,27 → 20,0,0, crate 79,55,27 → 39,6,0.
- 3. Reactor core glow: core colour #5f8fa6 with emissive #3fa8d8 at 0.5 (pulse 0.45 ± 0.15),
  cylinder radius 1.0–1.15 and cap 1.0. Fuel cells no longer blow out to white: pale blue
  #8fbfd8 with emissive #5fa8cc at 0.4. Checked in the reactor room (`pt-19-reactor.png`):
  the core cylinder reads as a blue tower and the loot is clear.
- `npx tsc --noEmit` and `npm run build` pass.
- Seen in screenshots: new camera, storm and reactor look.

## Fix batch 5 — guard in the old bay (Dec 27, 2026)

- `ai-20` (big) is back in the old bay: zone `oldbay`, start (34, -34), route (35.5, -33.5) → (36, -34),
  behind the tank in the south-east corner. The tank hides the old mecha start spot from the guard.
- Checked in the C# rules (CoreCheck, same data in `src/data/raid.ts`): idle 32 s at all 68 stand spots
  around the old mecha → not caught; old mecha start, board and drive out through the wide gate → the
  guard hears the start alarm and chases, but does not catch the old mecha before it leaves the bay; a
  player who stands at (30, -34) in the guard's sight is caught. Fixture regenerated.
- Unity raid now also emits the start alarm noise (parity with the web game).

## Fix batch 8 (OhMyGame chat `4cca9540`) — guards in the small rooms (Dec 27, 2026)

- OhMyGame free lane was restored and retried (see `26-ai-setup.md`).
- `src/data/raid.ts`: in `RAID_AI_SPAWNS`, the outer-yard guards `ai-01` and `ai-04` are replaced by two small
  guards inside the small rooms: `ai-25` in room A (-32.5, 27.5) and `ai-26` in room B (-22.5, 28.5), each with a
  3-point route inside its room. Total stays 24, 12 active at once; room doorways stay clear.
- Mirrored in `unity/Breachline/Assets/Scripts/Core/RaidData.cs`; fixture regenerated.
- Checks: `npx tsc --noEmit` pass; `npm run build` pass; esbuild node check: all 6 new spawn/route points
  `raidBlocked(x, z, 0.45, 'foot')` false; `CoreCheck` 305 / 0 (spawn safety, old bay guard and all five
  goals still pass); `UnityCompileCheck` 0 errors.
- Framework note: an idle player at every spawn is still not caught, and all five camp goals are still
  reachable with the room guards on.
- Vent: no guard is added. The vent is a 1.8 m wide foot-only tunnel next to the foot spawn (16, -50); a
  guard inside blocks the tunnel (catch radius 1.15 m, no way past), a guard at the south mouth is 11-14 m
  from that spawn (inside the 12 m sight), and a guard at the mouth chases a foot player into the old bay
  and breaks the 30 s old mecha start. Decision note: keep the vent unguarded.

## Fix batch 7 — town law in Unity (Dec 27, 2026)

- The Unity town had no guards, no chases, no hazard damage and no downed state. These rules now run in
  `Core/TownLaw.cs` and are checked by `CoreCheck` (`ScenarioTownLaw`, TS fixture group `law`; 305 checks, 0 failed).
- The Unity town screen draws the guards (three layer looks), a health bar, a warrant or chase line, guard
  dots on the minimap, a hazard banner and a downed banner with the 30 s timer.
- Not in the Unity town yet: the Hinge lab rooms and Capers. Not in the Unity raid yet: mecha combat,
  attack loops, the crawler and multiplayer.

## Fix batch 6 — guard and goal balance (Dec 27, 2026)

- Bug 4 ("being seen means losing") and plan item C are fixed for mechas: guards catch only a player on
  foot. A mecha is not caught while the player drives it; guards still see it, chase it and gather at
  its noise. Chase speed against a mecha: small 2.4 m/s, big 2.0 m/s (mecha 3.2 m/s). On foot the
  chase speeds stay 4.7 / 3.45 m/s against 6.5 m/s.
- Checked in the C# rules (CoreCheck `ScenarioGoalsReachable`, same data in `src/data/raid.ts` and
  `src/game/raid.ts`): an autopilot plays all five camp goals with all 24 guards on and escapes each
  one — extract 1 common part on foot, 2 rare parts from the old bay on foot, 1 fuel cell in a mecha,
  2 heavy reactor items in a mecha, and the old mecha from a foot start (30 s start, board, drive to
  the heavy exit, 25 s call).
- With the old catch rule, fuel, heavy and old were caught in the same runs (at about 12 s and 42 s,
  with no alarm). Those three camp goals were dead-ends.
- `planning/32-decisions-log.md` row 56.

Still open: the vent and small rooms have no guards after batch 1 (the old bay has one big guard again);
the crawler friend mode two-tab test; `23-raid-basis.md` step 5 (modes and server switch, location directory)
and step 6 (Unity move; needs a Unity machine). Keep sending OhMyGame one small brief per turn
when the free lane is back, check with `tsc`, `build` and the browser, then commit and push.

## Batch 4 — original queue note (blocked by 429, Dec 24, 2026, 17:20)

All `oc/` free models returned `429 FreeUsageLimitError` again after the batch 3 turn.
Batch 4 was sent to chat `eef371ae` and stopped at the 429 with no file changes. Fixed
directly on Dec 25 (see above).

## Passed checks

- Loot: 1 s hold; foot bag takes small items only; mecha bag takes heavy/fuel only.
- Small exit: 10 s call, escape keeps the bag, stash goes up, escapes count.
- Old mecha rule with AI off: start 30 s, board 2 s, heavy exit blocked before 2:00, opens
  after 2:00, 25 s call, escape keeps the old mecha and marks the goal done, `oldMechas` +1.
- Timer at 300 s gives LOST (timer); result saved to camp once.
- Town `/`, `?zone=scifi`, save hook and Hinge camp still work.

## Plan (priority order)

P0 — make the draft playable (give to OhMyGame first):

- A. Fix the raid clock format everywhere (seconds vs minutes).
- B. Safe spawns: keep AI routes at least 25 m from every spawn, and make the 10 s protection
  count from the start; a resting player at spawn must not be caught.
- C. Fair AI: give a warning before a catch (about 1.5 s, flash/beep/banner), make the old
  bay possible (guard route away from the old mecha, or the noise from the start pulls him
  out of the bay), and let a mecha survive a scout (lower small chase speed or short stun).
  No dead-end: every camp goal must be reachable.
- D. Fall back to foot loadout when no mecha is ready; hide or disable Camp in a raid.
- E. Clear the town log on raid start; hide the Camp button in a raid.

P1 — layout and graphics (OhMyGame, one small turn each):

- F. Compact raid HUD: two bag rows, Raid board first, no scroll on 1024 × 659.
- G. Direction help: minimap (browser canvas) or compass with exit/old bay/reactor markers;
  floor colour per zone; light beam over the old mecha; sign posts.
- H. Art pass: stronger contrast (walls vs ground), sun + shadows, storm tint and rain when
  the storm starts, emissive reactor, exit beams, clearer AI silhouettes; keep flat colours,
  no downloaded art.
- I. Camp card fits one screen; shorter player wording; crew tabs tested with two tabs.

P2 — build what is not built yet:

- J. Old mecha from the stash usable in the Garage / loadout.
- K. Step 5 from `23-raid-basis.md`: modes and server switch (solo, join a friend, PvPvE),
  location directory.
- L. Step 6: Unity move (needs a Unity machine; note only for now).
- M. Crawler friend mode: make two-tab crew real, or label it "coming soon".

## Fix pass — camera and storms (Dec 27, 2026)

Checked in the cloud browser (1024 × 659, dev hook `window.__breachline`); `npx tsc --noEmit`,
`npm run build`, `CoreCheck` (324 passed, 0 failed) and `UnityCompileCheck` (0 warnings, 0 errors)
pass. Unity screens were not viewed (no Editor in the cloud workspace).

- **Town camera wall fill (fixed).** Player at (-13.31, -35.58), `camYaw 0`: the camera sat
  inside the building at (-13.31, -29.54) and the screen filled with a wall
  (`exports/now-town-cam.png`). `cameraBlocked` (`src/data/world.ts`) now stops the town camera
  below the roof of buildings, the Hinge front and the Tower; the camera pulls in to 0.6 m and the
  figure hides (`exports/fix-town-camera.png`).
- **Raid camera over low cover (fixed).** `raidCameraBlocked` (`src/data/raid.ts`) tests the ray
  height against each blocker's top. At (16, -34) facing the wall the camera still pulls in
  (0.92 m); behind a pipe (h 1.1) at (40, 32.5) it stays at full distance (10.97 m).
- **Town storm windows had no weather (fixed).** Modern at 46:35 (`elapsed` 46.5): rain, darker
  sky, thicker fog, HUD chip STORM (`exports/fix-town-storm.png`); at 52:30 the chip returns to
  DARK. Sci-fi keeps its steady rain. Unity uses the same `Clock.StormWindowAt` and a `RainFx`
  mesh (scifi always, other layers in the window).
- **Unity raid storm was weak (fixed, not viewed).** Sky #2a1712, fog #7a3b2c at 0.022, warm red
  sun 0.95, lightning flash, rain mesh that follows the player, HUD pulse. Web storm keeps the
  batch 4 dark-red look; the rain box now follows the player (`exports/fix-raid-storm-spawn.png`).
- **Camera pitch and avatar hide.** Raid: mouse Y or Up/Down tilts 13-66 deg, avatar hidden when
  the horizontal camera distance is under 2.2 m. Town: mouse drag or Up/Down tilts 10-66 deg,
  avatar hidden under 1.4 m or in first person (web already hides the figure in first person).
- **Docs.** Planning doc 32 row 58; `unity/README.md` controls and weather lines.

## Improvement pass — guard paths (Dec 27, 2026)

- **Problem (seen in the cloud browser).** Town guards walked straight at their target and slid with 7
  test angles. In Modern, guard 0 froze at (2.42, 15.19) on its patrol route after 20 s: it sat in the
  0.45 m margin of a block corner, so every step was blocked. A chase could stall the same way.
- **Web.** New `src/game/nav.ts`: A* on a 1 m grid of cells a guard can stand in (`canStand`, radius
  0.45, x -74..74, z -45.5..46.5), 8 steps with no corner cutting, then a straight-line pull (0.25 m
  samples, radius 0.45). `src/scene/guards.ts`: `LawUnit` keeps the path, the next point and its goal;
  `moveGuard` re-plans every 1 s or when the target moves more than 1 m, follows the path, steps out to
  the free path point when wedged, and keeps the old slide angles as a fallback. Guards turn toward the
  waypoint they walk to.
- **Core/Unity.** New `Core/TownNav.cs` (same grid and order, search buffers reused); `TownGuard` path
  fields and `TownLaw.MoveGuard` mirror the web rule. `TownLaw.UpdateGuards` and the Unity guard drawing
  stay as they were, so the Unity town gets the new paths with no view changes.
- **Checked in the cloud browser (1024 × 659).** Both Modern guards walk their patrol for 150 s without a
  pause (362 m and 356 m) and pass all three route points. A heat 3 chase from (2.5, 22): guard 1 comes
  from the shop, catches the player, heat 3 → 2, player at the shop door, purse $150 → $120
  (`exports/next-guard-chase.png`).
- **Checks.** `npx tsc --noEmit` pass; `npm run build` pass; fixture adds `law.nav` (6 sample paths);
  `CoreCheck` 329 passed, 0 failed (adds the wedged guard, both patrol guards visiting all three route
  points without stalling, a chase around a block, and the fixture paths); `UnityCompileCheck` 0
  warnings, 0 errors.
- **Not checked.** The Unity town was not viewed or played (no Unity Editor in this workspace); its
  guard paths are checked by `CoreCheck` and `UnityCompileCheck` only. Grid size, the 1 s re-plan and the
  1 m target move are guesses.

## Improvement pass — reflective puddles (Dec 28, 2026)

- **Problem.** Town puddles were dark `MeshStandardMaterial` planes (opacity 0.42) on a low-detail
  env map. They read as dark oil stains. The old blob mask also kept alpha at the texture edge, so a
  puddle cut off with straight edges.
- **Web.** New `makePuddleMaterial` in `src/scene/textures.ts`: a shader that mirrors the same sky look
  as the sky dome (horizon and top colours, glow, sun or moon disk and halo, night stars), blends it
  with the water tint by fresnel, adds wind ripples (rain rings in Sci-fi and storms), mirrors up to 24
  lamp heads as bright specular streaks, and adds a soft waterline rim. `makePuddleTexture` now draws
  metaball blobs with a wobbly edge and fades alpha to exact zero at the border. `src/scene/world.ts`
  passes the zone sky look, fog, lamp colour and level (day or night) each frame; puddles for Modern,
  Sci-fi and Fantasy share it. Raid puddles in `src/scene/raid.ts` use the same shader with the raid
  sky look, its work lights and storm rain.
- **Checked in the cloud browser (1024 × 659).** Modern day (`exports/puddle-modern-day2.png`), clear
  night (`exports/puddle-modern-night2.png`), storm night (`exports/puddle-modern-night.png`), Sci-fi
  (`exports/puddle-scifi.png`), Fantasy day and clear night (`exports/puddle-fantasy-day.png`,
  `exports/puddle-fantasy-night.png`, `exports/puddle-fantasy-night2.png`). Puddles now show sky colour,
  ripples, lamp streaks and night reflections.
- **Checks.** `npx tsc --noEmit` pass; `npm run build` pass.
- **Not checked.** Unity has no puddles (town and raid), so no Unity change was made. Raid puddles were
  built and type-checked but not viewed in the browser.
