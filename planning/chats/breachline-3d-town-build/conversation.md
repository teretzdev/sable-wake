# Session log — Breachline (crossworlds), 2026-12-20 to 2026-12-23

This file is the handoff record for the build session that worked on the 3D
game **Breachline** (repo `crossworlds`). It lists the user requests, the key
decisions, and the checks that were run. The full tool output is not copied
here; each check is summarised and points to the code or screenshot that proves
it.

Repo: https://github.com/teretzdev/crossworlds (public since 2026-12-23)
Working title: **Breachline** (package name `breachline`, repo `crossworlds`)
Party shape: 3 players, one per zone (Modern, Sci-fi, Fantasy)

## 1. Build of the 3D slice 1 (Dec 20, 2026)

User request: build the original 3D game from the planning docs (one town, three
layers, breaching gates, shops, clock, HUD), with high quality 3D, in simple
English.

Key decisions (see `planning/12-build-plan.md`, "Final suggestions"):

- 3D in the browser with Three.js (WebGL 2), Vite, TypeScript. Third-person
  camera, shadows, water, fog, neon, rain.
- One town shape for all three zones (base map as shape source, rule W5):
  Modern = Marrow Bay, Sci-fi = Marrow Grid, Fantasy = Marrowhold.
- Real clock (R29) with test speeds 1x, 2x, 4x and Pause. One game day is 72
  minutes (36 light, 36 dark). Wait button skips to dawn or dusk (R30).
- Test grant: $150, 150 chips, 150 crowns per player. **Guess** — remove when
  the mission economy starts.
- Prices and rules as written in `planning/04-breacher-shops.md`: stabilizers
  100, gate finders 60, consumables 30, resources 10, other-zone resources 20,
  exchange 1:1 with 10% fee.
- Shops in L5 Market: Rift & Co. (Modern), The Gateworks (Sci-fi), The
  Threshold (Fantasy). Bag: 8 shared slots.
- Timed gates in slice 1: B01 Old Bridge (L1, Modern–Sci-fi, every 12 min, open
  90 s, first 00:00), B03 The Docks (L3, Modern–Fantasy, every 20 min, open
  2 min, first 00:06), B10 Harbor Light (L8, Sci-fi–Fantasy, every 15 min, open
  45 s, first 00:09).
- Crossing (R11, R13): stand at the gate, press E during an open window, stand
  still 4 s (CHANNEL_SECONDS). Needs any zone's stabilizer.

Checks: `npm run build` passes (tsc + vite). Control checks in the cloud browser
(shop buy/sell/exchange, Wait, camera drag and zoom, B01/B03/B10 crossings,
night lighting). Fixed: B10 spot moved out of the lighthouse model (map point
1322, 858 -> world 52.2, 29.8); sky/fog now follow night; log list scrolls.

Files added: `src/main.ts`, `src/style.css`, `src/data/*`, `src/game/clock.ts`,
`src/scene/*`, `src/ui/shop.ts`, `index.html`, config files; drawn base maps in
`raw/output/01-town-map-*.png` (1600 x 1150) from `raw/output/01-town-map-base.svg`.
Screenshots: `docs/screenshots/slice1-*.png` (1440 x 900).

## 2. Slice 1b — keyed and unstable gates (Dec 20, 2026)

Done on `main` (commit `6ba7071`) by a parallel session; this chat's parallel
slice 2 attempt was not merged (see section 7).

- Keyed gates (R15): B02 The Vault (Modern–Fantasy), B05 Undercroft server hall
  (Modern–Sci-fi), B06 Docks pier 4 (Sci-fi–Fantasy). Need the zone key item in
  the bag; after a crossing the key recharges for 10 game minutes
  (KEY_RECHARGE_MINUTES = 10).
- Key pickups: one per zone at the landmark from `03-breach-map.md` (Modern key
  card at the Vault office, Sci-fi cipher at the Tower data core, Fantasy rune
  at the Guild ledger at the Market). Press E near the floating crystal.
- Unstable gates (R16): B07 Market back alley (Modern–Sci-fi, cold static),
  B08 The Glasshouse (Modern–Fantasy, rune heat), B09 Undercroft old line
  (Modern–Fantasy, glass dust). Always open; need the matching ward (Thermal
  Coat, Rune Ward, Filter Mask).
- 3D markers in `src/scene/markers.ts`: gold rings for keyed gates, purple rings
  for unstable gates; bright when ready, dim when not.
- Wards opened at Rank 1 as a test-build choice (later moved back to Rank 3 in
  slice 3).

Checks: bought wards, took all three keys, crossed B02, B05, B06, B07, B08, B09;
recharge line and no-ward block messages. `npm run build` passes.
Screenshots: `slice1b-keyed-gate.png`, `slice1b-shop-wards.png`.

## 3. Slice 1b, part 2 — hazards, downed, fall (Dec 21, 2026)

Commit `732570a`.

- Health: 100 max (MAX_HEALTH), bar in HUD, orange at 30 or less. Opening a
  breacher shop restores health to full (test-build choice, safe spot R22).
- Unstable hazards (R16): without the matching ward, the gate's local hazard
  hurts only in its own zone within 5.5 world units (HAZARD_RADIUS), 10 health
  per second (HAZARD_DPS). **Guess** values. A ward blocks all damage from its
  hazard.
- Damage cancels a crossing (R13). You can cross from the safe side without a
  ward and land in the hazard.
- Downed (R19): at 0 health, downed for 30 s (DOWNED_SECONDS) with a banner and
  countdown. No teammate revive in single-player yet (R19 needs two players).
- Fall (R20): wake at the zone's breacher shop with full health; keep the bag;
  lose 10% (FALL_CURRENCY_LOSS = 0.1, rounded down) of that zone's currency.
- Dev test hook: `window.__breachline.tick(seconds)`.

Checks: B07 damage 100 -> 88 in 1.2 s; crossing cancelled by hazard; crossing
into hazard took health to 98; with Thermal Coat no damage; downed 30 s and wake
at The Gateworks with 150 -> 135 chips; B09 glass dust; shop heals 42 -> 100.
`npm run build` passes. Screenshot: `slice1b-hazard-downed.png` (1280 x 720).

## 4. Hand-off test R12 — two tabs on one PC (Dec 21, 2026)

Commit `3240fa5`; files `src/ui/handoff.ts`, `src/main.ts` party link.

- Party link uses `BroadcastChannel('breachline-party-v1')`. Same browser
  profile only. No server, no real network play.
- Presence every 200 ms; fresh presence gets a marked reply; partner dropped
  after 4 s silence. Shared clock (R14, R29): a visible tab leads; else the
  oldest tab (`joinedAt` in `sessionStorage`) leads; followers copy `elapsed`,
  `speed`, `paused`.
- Hand-off (R12): stand at an open timed gate (B01, B03, B10), press F. Panel
  lists small items only (resources and consumables; SMALL_KINDS). Stabilizers,
  wards, gate finders, keys, anchors cannot pass (test-build choice).
- Receiver checks: timed gate; receiver in the other linked zone; not downed;
  not crossing; at the gate; window open; sender present at the same gate; bag
  has room (8 slots). Sender removes the item only on success. One offer at a
  time; 2.5 s timeout.
- Dev hooks: `__breachline.handoff` (`open`, `close`, `pass`, `vm`),
  `__breachline.party` (`clientId`, `joinedAt`, `leader`, `list`,
  `sendPresence`).

Checks with two tabs: paired as `2 tabs`, clock sync, B01/B03/B10 passes in both
directions, closed-window refusal, partner-away refusal, non-small item refused,
full bag refused, real F/Esc keys. `npm run build` passes.
Screenshot: `slice2-handoff.png` (327 x 897).

## 5. Graphics passes (Dec 21, 2026)

Commit `2d86f22`. Five passes, no rule values changed:

1. Sky dome shader with sun/moon, halo, clouds, stars, horizon glow; day and
   night looks per zone; environment map from the sky; color grade and vignette
   pass (`GradeShader` in `src/main.ts`); softer shadows.
2. Generated ground and road textures, curbs, lane lines, Sci-fi edge neon,
   crosswalks, trees, lamps with halos and light pools, animated water, rain,
   fireflies (Fantasy), pollen (Modern), torch flicker.
3. Facade textures for low and tall buildings per zone, lit windows at night,
   roof props (parapets, AC boxes, water tanks, chimneys).
4. Tuning: brighter moonlit nights, rain glow in Sci-fi, warmer Modern day,
   calmer water, player details.
5. Starting camera lower (pitch 0.5, distance 12.5).

Checks: `npm run build` passes; no console errors or warnings; renders checked
at 1280 x 720 for all zones day/night plus harbor and low-angle views.
Screenshots: `docs/screenshots/graphics-*.png` (5 files, 1280 x 720).

## 6. Later work on `main` by parallel session (Dec 21, 2026)

Commits `3d070c7`, `847b822`, `f987bd4` (fetched during this handoff).

- **Shop jobs and ranks 2–3** (`3d070c7`; `src/data/jobs.ts`, `src/ui/shop.ts`,
  `src/main.ts`): per-shop job board with three jobs (one timed, one keyed, one
  unstable), one active job at a time per shop, Drop returns it. Rewards in the
  shop's local money: timed 30, keyed 40, unstable 50 (build guess). Ranks per
  shop: Rank 1 Known face at 0 jobs, Rank 2 Regular at 3 jobs (key copies 400,
  hints 25 each), Rank 3 Trusted at 8 jobs (ward 50, anchor 250, key recharge
  100). Wards moved back to Rank 3. Jobs turn over each game day.
  Dev hooks: `__breachline.jobs`, `__breachline.hints`,
  `__breachline.rechargeKey`.
- **Hinge Hall start** (`847b822`; `src/scene/hinge.ts`, `src/scene/player.ts`,
  `src/data/world.ts`, `src/main.ts`): game now starts as Doctor Lazarus Marrow
  in the Hinge Hall at its own space (0, -230). Three-Faced Bust, Applause
  board, lab bench with five jars, furnace, Room Dial (H4), three front doors
  (Brass, Glass, Rune) to the three zones, Hinge front on Foundry Row at world
  (18.5, -9.8). New scientist look. `?zone=modern|scifi|fantasy` still starts
  in that town (keeps the R12 test working).
- **Hinge lab and Caper 1** (`f987bd4`; `src/scene/lab.ts`, `src/data/lab.ts`,
  `src/scene/hinge.ts`, `src/main.ts`): Map Room at (60, -230) with the town
  model, Theatre at (-60, -230) with Mother the First Vat, lightning frame,
  six Chorus vats, the Stitched Colossus; inner door and ROOMS board. Caper 1
  "The Borrowed Thunder": plan at the town model (+1 Applause), three town jobs
  (Modern 18.5/-13.6, Sci-fi 38.6/25.2, Fantasy 13.8/-9.4), then +2 storm
  charges (cap 3), +1 Applause, Room Dial spins to Sci-fi. Mother's vat: pour 2
  charges, brew 12 game minutes, wake the Stitched Colossus (+1 Applause).
  Applause scale 1 Chuckle to 5 The Marrow Laugh. Dev hooks:
  `__breachline.hinge.*`, `__breachline.lab.*`.

## 7. This chat's own work and decisions

- **Parallel slice 2 attempt (Dec 20–21):** this chat wrote a slice 2 design
  (keyed B02/B05/B06, unstable B07–B09, key pickups, wards, health, zone-wide
  exposure hazard at 4 HP/s, heal near shop) against an older `main`. Meanwhile
  another session pushed slice 1b to `origin/main` with a different design
  (hazard near the gate, 5.5 units at 10 HP/s, 30 s downed). This chat chose
  not to force-push and not to hand-resolve 9 conflicted files. It aborted the
  rebase, kept its commit `f455501` on local branch `backup-slice2-local`, and
  reset the local branch to `origin/main`. That commit was never pushed or
  merged and is superseded; it exists only on this PC (see LOCAL ONLY below).
- **Ranked next steps (no code started):** the user asked what to do next.
  The answer ranked: 1) first playable "The Quiet Ledger" mission, 2) shop jobs
  + ranks 2–3, 3) B04 + crew gates B11/B12 + pocket slots/revive/foreign gear,
  4) heat/guards/chases, 5) Echo rule, 6) town life (NPCs, sound, map with gate
  finder job, mobile), 7) real network play, 8) villain mode capers, 9) licence
  check + WorldSmith batch 2. Items 2 and part of 8 were done later by the
  parallel session (section 6).
- **Made the repo public (Dec 23, 2026):** user asked "need crossworld reppo
  public". Via the GitHub tool: read the repo (was private), set
  `private: false` / `visibility: public`, read it again to confirm
  `"private": false, "visibility": "public"`. Both connected GitHub accounts map
  to the same `teretzdev/crossworlds`. Scanned tracked files for `.env`,
  secret/key/credential file names and common key patterns (`sk-`, `ghp_`,
  `AKIA`, `AIza`): none found. No licence file yet.
- **Handoff (Dec 23, 2026):** fetched `origin/main` (now `f987bd4`, three
  commits newer than the local branch), reset the local branch to
  `origin/main` so no newer remote work is overwritten, wrote this log, and
  pushed it to `main`.

## 8. Current state at handoff

- `origin/main` = `f987bd4` "Add the Hinge lab rooms and the first caper, The
  Borrowed Thunder". Repo is public. Default branch `main`.
- `npm run build` (tsc + vite) passed on every slice above; last confirmed on
  `2d86f22` and reported by the parallel session on the later commits.
- Also on `origin`: branch `freebuff/ws-mad-scientist-lair-with-interdimensional-capers`.
- Not built yet: B04 (Tower roof, every 30 min, open 60 s), crew gates B11/B12
  (3 anchors), pocket slots (R7), teammate revive with a consumable (R19), real
  network multiplayer, heat/guards/warrants (R8), "The Quiet Ledger" mission
  beats and the Broker, NPCs, sound, minimap, mobile touch controls, Echo rule
  (R4), gate finder items have no effect, automated tests.
- Not checked: frame rate on a real GPU, mobile touch, widths under 900 px.
- Local only: git branch `backup-slice2-local` at `f455501` (superseded slice
  2 attempt, not pushed); untracked 4.3 MB `crossworlds.bundle` in the project
  root (leftover, not needed); `dist/` and `node_modules/` (ignored build and
  dependency folders, rebuild with `npm install` and `npm run build`).
