# 12 — Build plan (3D slice 1)

This file records the build choices and the first 3D build. It follows `10-town-plan.md` (build order) and `02-zone-rules.md` (R1–R30).

## Final suggestions (decision for this build)

1. **Make it 3D with Three.js, in the browser.** One shared town in real 3D: tall buildings, third-person camera, shadows, water, fog, neon and rain. A browser build runs on any test PC and can be shown in the preview panel. We move to a desktop engine only if the test asks for it.
2. **Use the base map as the shape source (R1).** All three zones use the same district rects, roads, bridge, river, bay, building footprints, and heights. Only the skin changes. This is rule W5 in 3D.
3. **Build all three zone skins now.** The base map makes the skins cheap. The player starts in Modern, and the first shop is Rift & Co. (Modern). B03 and B10 let a tester reach Fantasy and Sci-fi before the keyed and unstable gates exist.
4. **Keep the real clock (R29) but add test speeds.** At 1x, one game day is 72 minutes (36 light, 36 dark): one real minute is one game minute. Use 2x or 4x to test windows faster. A 4x window is still longer than the 4-second crossing (B10: 45 s / 4 = 11 s). The Wait button skips to dawn or dusk at a shop. This is a test tool, not a rule change.
5. **Start money is a test grant.** Each player starts with $150, 150 chips, and 150 crowns. This lets a tester buy one stabilizer (100) and one local resource (10) in each zone. Remove it when the mission economy starts. **Guess.**
6. **Use the agreed prices and rules as written.** Stabilizers at 100, gate finders at 60, consumables at 30, resources at 10, other zones' resources buy at 20, exchange at 1:1 with a 10% fee.
7. **Open shop ranks stay locked for now.** Rank 1 stock is open: stabilizer, gate finder, consumable, resource. Rank 2 (key copies, hints) and Rank 3 (wards, anchors, key recharge) show as locked until shop jobs exist.
8. **Do not block on the open questions.** Name, party size, and shared currency do not block the 3D loop. Keep "Breachline" as the working title (confirmed for now, Dec 23, 2026). Party shape is now two teams of 3 (Dec 23, 2026). Money stays open: the build keeps three currencies at 1:1 as a guess.
9. **Check the licence (W6) before shipping.** WorldSmith text is not in this build. All game text is written from our planning docs.

## What is in the first 3D build

- **Town:** one 3D town from the base map: river, bay, Old Bridge (L1), 8 districts, landmark models (Vault, Tower, Glasshouse, Market, Docks, Harbor Light), roads, Lantern Ring, trees, and generated buildings.
- **Three zone skins:**
  - Modern — Grayhaven: warm greys, stone, daylight, blue water, warm windows at night.
  - Sci-fi — Neon Grid: dark blue night, neon signs, rain, glowing roads, dark water, bright tower and lighthouse beams.
  - Fantasy — Marrowhold: green-gold dusk, stone and timber, peaked roofs, torches and warm lantern lights.
- **Player:** third-person character. Move with W A S D. Drag the mouse to turn the camera. Use the wheel to zoom. Buildings block movement.
- **Clock:** 72-minute day, 36 light and 36 dark. Night shades the Modern and Fantasy maps. Test speeds 1x, 2x, 4x, and Pause.
- **Gates (timed):**
  - B01 Old Bridge (L1), Modern ↔ Sci-fi. Every 12 min, open 90 s. First window at 00:00.
  - B03 The Docks (L3), Modern ↔ Fantasy. Every 20 min, open 2 min. First window at 00:06.
  - B10 Harbor Light (L8), Sci-fi ↔ Fantasy. Every 15 min, open 45 s. First window at 00:09.
- **Crossing (R11, R13):** stand at the gate spot, press E during an open window, and stand still for 4 seconds. The player needs a stabilizer (any zone's stabilizer). A closed window or movement cancels the crossing.
- **Shops (L5 Market):** Rift & Co. (Modern), The Gateworks (Sci-fi), The Threshold (Fantasy). Buy rank 1 stock, sell other zones' resources for 20, exchange currency at 1:1 with a 10% fee, and use Wait (R30) at the shop.
- **Bag:** 8 shared slots.

## Not in this build yet

- Keyed gates (B02, B05, B06), unstable gates (B07–B09), crew gates (B11, B12), and the key cycle.
- Hand-off between two players over a network (R12) and real multiplayer. A local two-tab hand-off test is in the hand-off section below.
- Stash and party board. (Shop jobs, ranks 2–3, hints and key recharge are in the Dec 21, 2026 section below.)
- Heat, guards, chases, warrants (R8), teammate revive with a consumable (R19), and disconnect handling (R21).
- "The Quiet Ledger" mission beats, NPCs, and the Broker.
- Sound, minimap, 3D labels, and mobile controls.

## Slice 1b — keyed and unstable gates (Dec 20, 2026)

Started the next 3D level step after the maps and renders. Same town shape and three skins. Added:

- **Keyed gates (R15):** B02 The Vault (Modern ↔ Fantasy), B05 Undercroft server hall (Modern ↔ Sci-fi), B06 Docks pier 4 (Sci-fi ↔ Fantasy). Each gate needs its key item in the bag. After a crossing, the key recharges for 10 game minutes.
- **Key pickups:** one per zone, at the landmark named in `03-breach-map.md`. Modern key card at the Vault office, Sci-fi cipher at the Tower data core, Fantasy rune at the Guild ledger at the Market. Press E near a floating crystal to take it.
- **Unstable gates (R16):** B07 Market back alley (Modern ↔ Sci-fi, cold static), B08 The Glasshouse (Modern ↔ Fantasy, rune heat), B09 Undercroft old line (Modern ↔ Fantasy, glass dust). They are always open and need the matching ward: Thermal Coat, Rune Ward, Filter Mask.
- **Wards open in shops:** the three zone wards are now Rank 1 stock (50 in local money) so B07–B09 can be tested. Anchors, key copies and hints stay locked. This is a test-build choice; revisit when shop jobs and ranks 2–3 are built.
- **3D markers:** gold portal rings for keyed gates, purple rings for unstable gates. Each ring is bright when its key/ward condition is met and dim when not. Timed gates keep the slice 1 look.
- **HUD:** gates list shows all gates in the zone, with state lines such as `sealed · needs Modern key card`, `key recharging · 09:59`, `ALWAYS OPEN · hazard: cold static · needs Thermal Coat`, or `READY`.
- **Health:** unstable gates still block the crossing without the ward. Damage-per-second and downed rules (R16, R19–R21) are not built yet.

Checks in the cloud browser (Dec 20, 2026):

- Bought Thermal Coat and Stabilizer Suit at The Gateworks; bought Rune Ward at The Threshold and Filter Mask at Rift & Co.
- Took all three key items at their landmark pickups.
- Crossed B07, B02, B06, B05, B08, B09. Checked the key recharge line after keyed crossings and the block message without a ward.
- `npm run build` passes (tsc + vite).

Renders:

- Map skins (1600 x 1150 PNG): `raw/output/01-town-map-base.png`, `01-town-map-marrow-grid.png`, `01-town-map-marrowhold.png` (via `node scripts/render-maps.mjs`).
- 3D level (1440 x 900 PNG): `docs/screenshots/slice1-modern.png`, `slice1-night-modern.png`, `slice1-scifi.png`, `slice1-fantasy.png`, `slice1b-keyed-gate.png`, `slice1b-shop-wards.png`.

## Slice 1b, part 2 — hazards, downed, and fall (Dec 21, 2026)

Finished the rules left open in slice 1b: R16 hazard damage, R19 downed, and R20 fall.

- **Health:** 100 max, shown as a bar in the HUD. The bar turns orange at 30 health or less. Opening a breacher shop (safe spot, R22) restores health to full. This heal is a test-build choice; the rules do not name a heal yet.
- **Unstable hazards (R16):** unstable gates are always open and only need a stabilizer to cross. Without the matching ward, the gate's local hazard hurts in its own zone near the gate (5.5 world units): B07 cold static in Sci-fi, B08 rune heat in Fantasy, B09 glass dust in Modern. Damage is 10 health per second. A ward blocks all damage from its hazard. The HUD gate line shows `needs Thermal Coat (10 health/s)` when the ward is missing.
- **Damage cancels a crossing (R13):** if the hazard hurts you while you channel, the crossing cancels. You can cross an unstable gate from the safe side without its ward and land in the hazard; you cannot channel out of the hazard until you walk clear or carry the ward.
- **Downed (R19):** at 0 health you are downed for 30 seconds. You cannot move, use gates, or open the shop. A DOWNED banner and the prompt show the countdown. Teammate revive with a consumable needs the two-player client, so in this single-player build the 30-second timer always runs.
- **Fall (R20):** after 30 seconds you wake at the breacher shop of the zone where you fell, with full health. You keep the bag and lose 10% of that zone's currency (rounded down). Pocket items do not exist in this build yet, so there is nothing else to lose.
- **Changes from slice 1b:** the no-ward crossing block on unstable gates is gone. Missing stabilizer still blocks crossing. The unstable-gate marker stays dim without the ward.
- **Dev test hook:** `window.__breachline.tick(seconds)` advances the game logic and draws one frame. Browser checks can use it while the tab is hidden and animation frames are paused.

Checks in the local browser (Dec 21, 2026):

- B07 in Sci-fi without Thermal Coat: health 100 → 88 in 1.2 s; hazard log line; gate line shows `needs Thermal Coat (10 health/s)`.
- Cross attempt from the hazard side: channel started, then cancelled by cold static damage (R13).
- Cross from Modern to Sci-fi without Thermal Coat: crossing finished, health fell to 98 after arrival.
- With Thermal Coat: no damage over 1 s; prompt and gate line show the ward ready.
- Downed: health 0, 30 s timer, banner, prompt, bag kept; wake at The Gateworks with 150 → 135 chips (10%), full health, player at the shop.
- B09 in Modern: glass dust exposure and damage. No stabilizer: crossing blocked with the buy message.
- Shop open restores health from 42 to 100.
- `npm run build` passes (tsc + vite).

Screenshot: `docs/screenshots/slice1b-hazard-downed.png` (1280 x 720 PNG).

## Hand-off test (R12) — two tabs on one PC (Dec 21, 2026)

Started the two-client hand-off test as two tabs in one browser. The tabs use a local link (`BroadcastChannel('breachline-party-v1')`), so no server or real network play is needed. It works in one browser profile only.

- **Party link:** each tab has a random client id. Tabs send presence every 200 ms and answer each fresh presence with a marked reply, so a hidden tab with paused timers stays paired. A partner is dropped after 4 s with no presence. The HUD has a Party section: zone, timed gate, and `hand-off ready` when both players stand at the same timed gate in linked zones.
- **Shared clock (R14, R29):** a visible tab leads. If no tab is visible or several are, the oldest tab (`joinedAt` in `sessionStorage`) leads. Followers copy `elapsed`, `speed`, and `paused` from the leader. Advancing the clock still needs the visible game loop, so with the browser hidden, tests use `__breachline.tick(seconds)`.
- **Hand-off (R12):** stand at an open timed gate (B01, B03, B10) and press F. The panel lists small items in the bag. `Pass 1` sends an offer. The other tab checks the rule and, if valid, adds the item and replies. The sender removes the item only on success. No stabilizer is needed and no player crosses.
- **Small items (test-build choice):** resources and consumables. Stabilizers, wards, gate finders, keys, and anchors cannot pass. Revisit when the item list is final.
- **Receiver checks:** timed gate; receiver in the other linked zone; not downed; not crossing; at the gate; window open; sender present at the same gate; bag has room (8 slots). A failure keeps the item in the sender's bag and shows the reason in both logs. One offer at a time; 2.5 s timeout.
- **Panel:** closes with Esc, the X button, on window close, or when going downed. Movement is blocked while it is open.
- **Dev hooks:** `__breachline.handoff` (`open`, `close`, `pass`, `vm`) and `__breachline.party` (`clientId`, `joinedAt`, `leader`, `list`, `sendPresence`).

Checks with two tabs in the local browser (Dec 21, 2026):

- Tabs in Modern and Sci-fi pair; both show `2 tabs`; the clock syncs to the leader (elapsed 0.5003 on both). Presence stays paired while the other tab is hidden and its timers are paused.
- B01 at 00:00 (window open): prompt shows `F — Hand off an item (partner ready at B01)`; panel shows `Window open · 01:00 left` and the partner at B01. Passed Copper wire Modern → Sci-fi by clicking `Pass 1`: Sci-fi bag gained it, Modern bag lost it, both logs show R12, both players stayed at the gate.
- Reverse pass Sci-fi → Modern at B01: same result.
- Closed window (00:02): panel closed by itself (`Hand-off window closed for B01`), F prompt hidden, open refused with the next window time.
- Partner away from the gate: panel says the partner must stand at B01, Pass button disabled, forced pass refused, item kept.
- Non-small item (Phase Band): refused; only small items are listed in the panel.
- Receiver bag full (8 items): refused with `bag is full (8 slots)`; item kept in the sender's bag.
- B03 at 00:06 (window open): Modern → Fantasy pass works; both players stayed at B03.
- B10 at 00:09 (window open): Sci-fi → Fantasy pass works; both players stayed at B10.
- Real F key opens the panel at a timed gate and is refused at an unstable gate (B07) with `stand at a timed gate`. Real Esc closes the panel.
- `npm run build` passes (tsc + vite). No console errors in either tab.

Screenshot: `docs/screenshots/slice2-handoff.png` (327 x 897 PNG, narrow preview panel; B10 window open on the Sci-fi side).

## Graphics passes (Dec 21, 2026)

Changed the look of the 3D town in five small passes. No game rule or rule value changed. The town shape, gates, shops, and the R12 hand-off stay as they were.

1. **Sky, light, and grade.** New sky dome shader (`makeSkyDome` in `src/scene/textures.ts`) with a sun or moon disc, halo, clouds, stars, and horizon glow. Each zone has a day look and a night look (`skyDay`, `skyNight`). The sky also makes an environment map for glass, metal, and water. A new shader pass (`GradeShader` in `src/main.ts`) adds a light color grade and a soft vignette. Shadows are softer (`shadow.radius`).
2. **Ground, roads, water, trees, lamps, particles.** Generated textures for ground (`makeGroundTexture`) and roads (`makeRoadTexture`) for each zone. Roads have curbs, dashed center lines (Modern, Sci-fi), Sci-fi edge neon, and crosswalks. Ring roads have curbs. Trees have three leaf blobs (pine layers in Fantasy). Lamps have an arm, a head, a halo sprite, and a warm pool on the ground. Water has moving waves, sky reflection, and sun glint, and is dimmed at night. Rain, fireflies (Fantasy), pollen (Modern), and torch flicker were added.
3. **Facades and roofs.** New facade textures (`makeFacadeTextures`) for low and tall buildings in each zone: wall material, storefront or door at ground level, framed windows with mullions, shutters, blinds or curtains, and lit windows at night. Roofs now have plinths, parapets, AC boxes, and water tanks (Modern, Sci-fi), eaves, steeper cones, and chimneys (Fantasy). Curb colors are darker. The glasshouse inner orb has less glow in Modern and Fantasy. Starting camera moved to a lower pitch (0.5) and shorter distance (12.5).
4. **Tuning.** Brighter moonlit night for Modern and Fantasy, more rain glow in Sci-fi, warmer Modern day sky and fog, softer cobbles in Fantasy, calmer water banding, and player details (visor, shoulder pads, dark boots).

Checks (Dec 21, 2026):

- `npm run build` passes (tsc + vite).
- No console errors or warnings in the preview tab after reload.
- Canvas renders at 1280 x 720 were checked for Modern day, Modern night, Sci-fi, Fantasy day, Fantasy night, plus harbor and low-angle views. The Docks, B01, B03, and B10 are still in place and look correct.

Screenshots (1280 x 720 PNG): `docs/screenshots/graphics-modern.png`, `docs/screenshots/graphics-modern-night.png`, `docs/screenshots/graphics-scifi.png`, `docs/screenshots/graphics-fantasy.png`, `docs/screenshots/graphics-fantasy-night.png`.

## Zone asset folders and organic facade textures (Dec 24, 2026)

- Zone-mirrored asset folders under `raw/output/modern/`, `raw/output/sci-fi/`, and `raw/output/fantasy/`, named `<basename>_<zone>_<variant>` per `Assets/visual-style-guide.md`. The map copies are `modern_town-map-base`, `grid_town-map-marrow-grid`, and `hold_town-map-marrowhold`.
- `Assets/asset-index.md` lists the base maps and the zone-mirrored maps.
- Facade wall patterns in `makeFacadeTextures` (`src/scene/textures.ts`) no longer draw rigid grid lines; walls get organic stain blobs (soft ellipses) per zone, the Fantasy ground floor keeps organic stains instead of the rigid hatch grid, and upper window frames use rounded corners.
- Image generation for the zone maps (rounded/organic per zone style) is pending a Gemini quota top-up; the current zone map files are copies of the base map.

## Shop jobs and ranks 2–3 (Dec 21, 2026)


Built the job board and the two higher shop ranks from `04-breacher-shops.md`.

- **Job board (per shop):** three jobs on the board at a time: one timed, one keyed, one unstable. Each job asks you to cross one gate into that shop's zone: timed = one of the zone's timed gates (rotates each day), keyed = the zone's keyed gate (B02, B05, B06), unstable = the zone's local-hazard gate (B09 Modern, B07 Sci-fi, B08 Fantasy). Take one job at a time per shop; Drop returns it to the board. A crossing finishes any active job for that gate. Jobs and active jobs turn over each game day.
- **Rewards (build guess):** timed 30, keyed 40, unstable 50 in the shop's local money. Each finished job adds 1 to that shop's count.
- **Ranks (per shop, per zone):** Rank 1 Known face at 0 jobs. Rank 2 Regular at 3 jobs: opens key copies (400) and hints (25 each). Rank 3 Trusted at 8 jobs (a crew-gate job also counts when crew gates exist): opens the zone ward (50), the zone anchor (250), and key recharge (100). The shop card shows the rank, job count, and the jobs left to the next rank.
- **Wards moved to Rank 3.** Slice 1b had wards at Rank 1 as a test-build choice. They now follow `04-breacher-shops.md`.
- **Key copies:** a copy works as a spare key for the same gate. The gate key still recharges for 10 min after use. The HUD gate line names the item you hold, e.g. `READY · key: Key card copy`.
- **Hints (Rank 2):** key hint gives one step of three toward the zone's key (district, then landmark, then pickup spot). Gate hint gives the next timed gate to open in the zone. S4 holds: no single hint gives the full answer.
- **Key recharge (Rank 3):** pays 100 local money to clear the 10-minute recharge on the zone's key at once. The button is enabled only while that key is recharging.
- **Dev hooks:** `__breachline.jobs` (`take`, `drop`, `vm`), `__breachline.hints` (`key`, `gate`), `__breachline.rechargeKey`.

Checks in the local browser (Dec 21, 2026):

- Rank 1 shop: three jobs on the board (Modern day 1: Bridge courier B01, Vault clearance B02, Old line sample B09). Ward, anchor and key recharge show `Rank 3`; key copy shows `Rank 2`; hints note says Rank 2.
- Bought Phase Band, took Bridge courier, crossed B01: job done, +$30. Took Vault clearance, took the Modern key card, crossed B02: job done, +$40, key recharging 10 min. Took Old line sample, crossed B08 into Fantasy, then B09 into Modern: job done, +$50, 3 jobs → `Rank 2 — Regular`.
- Rank 2: key copy button unlocked (disabled only for money at $170). Bought 3 key hints (steps 1–3 in order, button then disabled) and 1 gate hint (`B01 Old Bridge is open now: 01:05 left.`).
- Test shortcut: set the Modern purse to $600 and counted 7 jobs to reach Rank 3 without replaying five more days. Bought Key card copy for $400. Removed the key card for the test: B02 HUD line showed `READY · key: Key card copy`; crossed B02 with the copy and the key then recharged.
- With 7 jobs counted, the shop showed `1 more job to Rank 3`. Crossed B03 for the day 2 timed job: 8 jobs → `Rank 3 — Trusted`, rank line `top rank at this shop`. Bought Filter Mask ($50) and Modern Anchor ($250). At B09 in Modern with the Filter Mask, `hazardExposure()` was null and health stayed 100 for 1 s.
- Key recharge: crossed B02 with the copy (recharging 10:00), opened Rift & Co. (Rank 3), clicked Recharge now: paid $100, key ready at once; HUD showed `READY · key: Key card copy`.
- Day turnover: Day 1 jobs turned over to Day 2 at 00:00 (new timed job B03); at Day 3 an active job was dropped and the board reset (log line). Drop job returned the job to the board on the same day.
- Sci-fi and Fantasy shops keep their own boards and Rank 1 (0 jobs): Skybridge relay / Server hall errand / Alley static run, and Wharf errand / Pier 4 run / Glasshouse test.
- `npm run build` passes (tsc + vite). No console errors in the preview tab.

Screenshot: `docs/screenshots/slice3-shop-jobs.png` (1280 x 720 PNG, Rift & Co. at Rank 3, Day 3 board with an active job).

## Hinge Hall start (Dec 21, 2026)

Small first step of the Hinge from `planning/13-evil-lab.md` (H1, H2, H4, and the front at Foundry Row).

- **Start in the Hall.** The game now starts in the Hinge Hall as Doctor Lazarus Marrow. `?zone=modern`, `?zone=scifi` or `?zone=fantasy` still starts in that town (this keeps the R12 two-tab test working).
- **Hinge Hall** (`src/scene/hinge.ts`): an octagon room in its own space at (0, −230), far from the town map. Black-and-white checker floor, worn red carpet runners with a center medallion, wainscot and brass rail, octagon walls and ceiling, oculus ring and light over the center, and dust motes. Three-Faced Bust on the south-west wall (three faces, one for each layer) on a base with the Three-Faced Seal (red drop in a white ring, cut with three notches). Applause board on the south-east wall (1 Chuckle up to 5 The Marrow Laugh). Lab bench with five glowing jars and the old ironworks furnace on the south wall. Sconces and two lamp posts.
- **Room Dial (H4):** brass dial in the center with three colored marks. Press E near it to turn it: Modern, Sci-fi, Fantasy, then back to Modern. The pointer turns, the mark lights up, and the HUD purse highlight follows the dial.
- **Three front doors (H2):** Brass Door (west) to Marrow House Free Clinic (Grayhaven), Glass Door (north) to Marrow Reclamation · Ward Nine (Neon Grid), Rune Door (east) to The Hospice of Saint Lazarus (Marrowhold). Each door has a label above it and its own glow. Walk into a doorway (or press E near it) to step out into that zone's town at the Hinge front. While you are in the Hall, the HUD gate panel lists the three doors.
- **Hinge front in town:** one building on Foundry Row, world (18.5, −9.8), one block from the north bank. It has one footprint and three skins by zone (clinic, Ward Nine, hospice). The public door is on the front; the staff door is right of center with the Three-Faced Seal and a SUPPLY plate. Stand at the staff door in town and press E to go back into the Hall at that layer's door. A keepout stops random town buildings from overlapping it, and its box blocks walking.
- **Scientist look** (`src/scene/player.ts`): wild white hair with tufts, brass goggles with lit lenses pushed up on the forehead, white lab coat over a dark tailcoat, dark red bow tie, brass buttons, dark green rubber gloves, dark trousers and brown shoes. He is used in all zones; only the ground ring color changes with the zone.
- **Hall camera:** the Hall uses a shorter camera (pitch 0.34, distance 6.8) and keeps the camera inside the octagon walls and under the ceiling. This stops the furnace and walls from blocking the view of the player. The town camera is unchanged (pitch 0.5, distance 12.5).
- **Build guesses:** Hall start at (0, 2.6) local, just south of the Room Dial; E near the dial turns it, and the dial sets the current layer focus and the HUD purse highlight (back rooms are not built); the three front names; Hinge front size 6.2 × 5.6 × 4.2 with the staff door at x + 1.95.
- **Dev hooks:** `__breachline.hinge` (`enter`, `exitTo`, `dial`, `doors`, `dialWorld`, `start`), `__breachline.HINGE_STAND`, `__breachline.canStand`.

Checks in the local browser (Dec 21, 2026):

- Clean reload starts in the Hall: banner THE HINGE, zone line `Hinge Hall · old Marrow Ironworks`, gate panel `Hinge doors` with the three doors, and no console errors.
- Walked from the start around the Room Dial to the Glass Door with real key events: prompt `Walk through the Glass Door to …`, then the game switched to NEON GRID with the player at the Hinge front and prompt `E — Enter the staff door (The Hinge)`.
- Walked out the Brass Door (GRAYHAVEN), Rune Door (MARROWHOLD) and Glass Door (NEON GRID). Pressed E at the staff door each time: the player came back into the Hall at that layer's door, with the Room Dial set to that layer.
- Pressed E at the Room Dial three times: Modern, Sci-fi, Fantasy, with the prompt and the purse highlight following.
- Pressed E near a door inside the Hall: steps out through that door.
- Hazard damage is off in the Hall (`hazardExposure()` is null).
- `?zone=scifi` starts in NEON GRID town, the HUD gate list is back, and a BFS over `canStand` found a walkable path from SPAWN to the staff door (HINGE_STAND).
- `npm run build` passes (tsc + vite).

Screenshot: `docs/screenshots/hinge-hall.png` (1280 x 720 PNG: Hall start view with Doctor Marrow, the Room Dial, the Glass Door, and the HUD door list).

## Hinge lab: Map Room, Theatre, and The Borrowed Thunder (Dec 21, 2026)

Next step of `planning/13-evil-lab.md` (H3, H5, H7) and the first plan-and-run loop from `planning/14-capers.md` (Caper 1). The lab rooms sit in their own spaces, far from the Hall and the town map.

- **Room Dial, five marks** (`src/scene/hinge.ts`, `src/data/lab.ts`): the dial now has three layer marks on the outer ring (Modern, Sci-fi, Fantasy) and two room marks on the inner ring (Map Room, Theatre). Press E to turn it: Modern, Sci-fi, Fantasy, Map Room, Theatre. Layer marks set the purse highlight and keep the inner door closed. Room marks open the inner door and keep the layer focus.
- **Inner door** on the north-east diagonal wall of the Hall: iron frame, two leaves that swing open on a room mark, warm light behind them, a ROOMS board, and a point light. The old north-east sconce is removed. Walk into the open inner door (or press E near it) to enter the room set on the dial. Each room has a south door back to the Hall; you come back out at the inner door. The Hall door panel lists the inner door and its state.
- **Map Room** (`src/scene/lab.ts`, space at (60, −230)): round room with a red rug ring, dark teal walls with wainscot and brass rail, oculus light, ladder, globe, lamp stands and a side table with rolled maps. In the center is a turntable with the town model: districts, river, bay, landmark pegs, gate dots and the Hinge marker (red drop in a white ring). Three boards: **Caper board** (north wall, redrawn as the caper changes), **Gate clocks** (east wall, live countdowns for the three timed gates), and **Cover board** (west wall, the three charity fronts and their bogeymen).
- **Theatre** (`src/scene/lab.ts`, space at (−60, −230)): box room with stone tile floor, wainscot and brass rail, gallery ledges, chandelier and lectern. On the dais is **Mother, the First Vat** (glass, green fluid, name plate, glow, silhouette while brewing). A bronze lightning frame (two coil posts, arch, spark zigzags) stands over it. Six small **Chorus vats** line the east wall. A chalkboard lists the recipes. The **Stitched Colossus** (about 3.8 tall, stitched skin, dark iron belt and boots, brass shoulder plate, cyan storm heart) is hidden until the vat is woken; then he stands before the dais and sways a little.
- **Caper 1, The Borrowed Thunder:** stand at the town model in the Map Room and press E to plan aloud (+1 Applause). Three jobs appear as glowing marks in the town: Modern (18.5, −13.6) at the clinic substation — Throw the substation feed; Sci-fi (38.6, 25.2) at the Docklands static yard — Sign for the static draw; Fantasy (13.8, −9.4) at the old forge on Foundry Row — Bless the copper rod (+1 Applause). With all three done the caper is complete: +2 storm charges (jars hold 3), +1 Applause, and the Room Dial spins to Sci-fi.
- **Mother's vat:** with 2 storm charges, press E before the vat to pour them in. The vat brews for 12 game minutes with the silhouette inside. When it is ready, press E again to wake the Stitched Colossus (+1 Applause).
- **Applause and storm jars:** new HUD section **Evil plans** with Applause pips (1 Chuckle, 2 Cackle, 3 Peal, 4 Ovation, 5 The Marrow Laugh), storm jar pips (n / 3), the three **Caper 1** job letters (M, S, F), and Mother's vat state.
- **Build guesses:** room spaces at (60, −230) and (−60, −230); room walk rules (Map Room: round wall, table keepout; Theatre: dais edge, Chorus vat row, lectern); room cameras; job spot positions; the 12-minute vat time; a cap of 3 storm jars; a vat cap of one Colossus.
- **Dev hooks:** `__breachline.hinge.setDial`, `__breachline.hinge.innerDoor`, `__breachline.lab` (`enter`, `hall`, `plan`, `job`, `vat`, `mapTable`, `vatStand`, `roomStart`, `jobSpots`).

Checks in the local browser (Dec 21, 2026):

- Clean reload starts in the Hall as before; the Hall view shows the inner door at the north-east wall with the ROOMS board, closed on a layer mark and open on a room mark. `npm run build` passes (tsc + vite), no console errors.
- Full loop with the game hooks: turn the dial to Map Room, walk through the inner door, plan the caper (+1 Applause, caper active), walk out the south door back to the Hall, then do the three town jobs in Modern, Sci-fi and Fantasy. After the third job: caper done, jars 2 / 3, Applause 3, Room Dial on Sci-fi.
- In the Theatre: pour 2 charges (jars 0, 12:00 countdown), skip time with the clock, wake the Colossus (+1 Applause) and see him before the dais.
- Screenshots: `docs/screenshots/hinge-map-room.png` (Map Room with the caper board at 1 / 3 jobs and the town model), `docs/screenshots/hinge-theatre.png` (Theatre with the woken Stitched Colossus, Mother's vat, the lightning posts and the Chorus vats), both 1280 x 720 PNG.
- Not checked with real key presses: walking the rooms and town by hand (movement uses the same code as the Hall, checked with `placeAt` + `tick`).

## Hinge lab steps 1–4: pacing, Caper 2, Suspicion, back doors, Room Dial Lock (Dec 22, 2026)

Merged from branch `freebuff/ws-mad-scientist-lair-with-interdimensional-capers` (commit `0d036cc`). Full details are in `planning/18-session-summary.md`.

- **Pacing fixes:** Day 1 starts at **30:00**; Wait at a shop offers **Next storm window** and **Next dusk** (`nextStormWindow`, `nextDusk` in `src/game/clock.ts`).
- **Caper 2, The Family Recipe** (`src/data/lab.ts`, `src/main.ts`, `src/scene/lab.ts`, `src/ui/shop.ts`, `src/data/shops.ts`): three jobs at Glasshouse Green (Marrow Bloom, bio-core crank, relic vial). Prep happens at the Map Room table: copper wire + the Kestrel static voucher → Null Choir jammer; 1 empty jar + 1 storm charge → filled Night Jar. Missing parts block the caper with a reason. Reward: Marrow Tonic recipe, 3 bottles, the 3/3 Kestrel patent, and the Glasshouse Shed and Market Cellar back doors.
- **Marrow Tonic** (new shop section): brew 3 bottles for 30 local money; sell 1 for 20 in any layer; the 10th bottle sold or given (any layer) hums the Doctor's laugh and Auditor Vex hears it. Constants: `TONIC_BATCH`, `TONIC_BATCH_COST`, `TONIC_PRICE`, `TONIC_HUM_AT`.
- **Suspicion:** one 0–6 track per layer (Saint, Whispers, Watched, Warrant talk, One step from a raid, Raid!). Entry question at 2+ (log only), loud caper +1 at 4+, watched back door +1 at 3+, every back door watched at 4+. Charity day costs 60 local money or 3 tonic bottles for −1. Raid at 6 is a log warning only.
- **Back doors (H5):** 8 tags in `BACK_DOORS`. A doorway on the Hall's north-west wall shows the selected tag and layer. E at the door cycles earned tags; walking through travels to the tag spot in the layer set on the Room Dial. No town map marker.
- **Room Dial Lock:** three sockets (copper wire, coolant cell, mana dust). R at the Hall dial loads a socket from the bag; R at the Hinge front in a layer turns that layer's phase key. All three keys within 30 s opens the deep passage. A late key resets the keys, cools 2 game minutes, and adds +1 Suspicion in the layer of the last key.
- **Controls added:** E at the Hall back door cycles tags; R loads a socket or turns a phase key.
- **Dev hooks:** `lab.backDoor.cycle/travel/list`, `lab.lock.load/turn/action/prompt/sockets/keys`, `lab.backDoorWorld`, `lab.backDoorInside`.
- **Checks in the branch (Dec 22):** `npm run build` passes; browser smoke test with `__breachline` covered the Caper 1 → 2 handoff, prep consumption, Caper 2 loot, tonic brew/sell/hum, Suspicion and charity day, back-door cycle and travel, and the lock (load, solve, late-key reset). No console errors.
- **Not checked:** Hall visuals with the new back door, sockets, and phase keys; a full playthrough from Day 1; audio and mobile. In this merge, `npm run build` passes and the dev server starts; the page itself was not inspected.
- **Open (steps 5–9):** other monsters (Gloaming, Drowned Gentleman, Iron Bride, Uncle Cerebrum); Capers 3–6; WorldSmith batch 2 and licence; real network multiplayer; audio, minimap, labels, mobile. Only 4 of 12 lab rooms exist (the front, Hall, Map Room, Theatre).

## Thread 1: 1st/3rd person view toggle (Dec 23, 2026)

Merged by hand from the thread `1 — slice 1 build, playtest, 1st/3rd person view` in `teretzdev/crossworlds-thread-1-view` @ `39b330c` (decision row 14 in `18-merge-decisions.md`).

- **Toggle:** press `V` or click the new HUD chip `#viewBtn` (`3rd` / `1st`). Default is third person. The log line says `Camera: first person. Press V to switch.` or `Camera: third person. Press V to switch.`
- **First person** (`src/scene/player.ts`): the player model is hidden, the camera sits at eye height `y + 1.7`, wheel zoom is off, and the view has its own pitch limits (first −1.05..1.05, third 0.22..1.15). Each view keeps its own pitch; default first-person pitch 0.05, default third-person pitch 0.5.
- **Room camera clamps** (Hinge Hall, Map Room, Theatre) are applied to the first-person eye too, so the view stays inside the walls.
- **Dev hook:** `__breachline.toggleView`.
- **Controls hint:** the HUD footer adds `V 1st/3rd view`.
- **Check:** `npm run build` passes. The page was not opened in a browser for this merge; the first-person view is not visually verified. The optional text fix ("Rift & Co..") does not apply: that string is not in this working tree.

## Heat and guards (R8) — first slice (Dec 23, 2026)

Started the next base gap (build order step 4): local heat, patrol guards, chases and the cross-zone warrant. Rules: R8, R9, R22, R29, R30 in `planning/02-zone-rules.md`; "Town life rules" in `planning/10-town-plan.md`.

- **Heat per zone (R8):** the rules live in `src/game/heat.ts`; `state.heat` keeps a 0–5 level for each zone. Titles: 0 Calm, 1 Noticed, 2 Watched, 3 Wanted, 4 Hunted, 5 Crackdown. The HUD header shows the current zone's heat as a bar and text. The row is hidden in the Hinge.
- **What raises heat (guess):** four town actions raise heat, so a player can reach Wanted with normal play and no test hooks. (1) Taking a zone key from its landmark (theft) adds 2 in that zone. (2) Crossing an unstable gate in the open adds 1 in the arrival zone. (3) Crossing a timed gate inside its public window (R14) adds 1 in the arrival zone. (4) A hand-off through a timed gate (R12) adds 1 in each player's own zone. Timed-gate crossings and hand-offs repeat, so the path is always open: steal a key (+2) and cross one timed gate back into that zone (+1) gives Wanted; or cross timed gates back and forth. Keyed gates are quiet: no heat. Caper jobs stay on the lab's own Suspicion track and add no heat.
- **Cooling:** 1 heat level cools per 4 minutes of play (1x) when you are in the town, not chased and not in a safe spot. Other zones cool while you are elsewhere. Heat pauses inside a breacher shop (R22).
- **Cross-zone warrant (R8):** at heat 5 the law posts a warrant for 8 game hours = 24 minutes of play at 1x (`WARRANT_MINUTES = 24`). A red HUD line shows the time left (`CROSS-ZONE WARRANT · mm:ss left`). During a warrant guards chase you in all three zones. Another offence at heat 5 after the warrant ends posts a new warrant.
- **Guards (R8, R9, R29):** `src/scene/guards.ts` builds one law look per layer: City Police (Modern, navy coat and cap), Grid Security (Sci-fi, hovering bot with a visor), Town Watch (Fantasy, helm and spear). Two patrol routes near Old Bridge, the start and Rift & Co. Two guards by day, one at night (R29). Guards are added to the scene at start and shown only in the town of the current layer.
- **Chase:** starts in the town at heat 3 (Wanted) or while a warrant is active, when you are not in a safe spot and not downed. The nearest active guard walks toward you (guard speed 5.2, player 7) with a red cone alert marker and a red ground ring. Within 1.8 units you are caught: fine 20% of that zone's money (guess), heat −1, and you are put at the shop door.
- **Safe shop (R22):** the breacher shop and its doorstep (3.0 units) are safe. A chase there waits for 8 seconds and then gives up. You cannot Wait while a chase is on (R30); Wait stays blocked during that wait.
- **Chase ends:** caught; safe shop gives up; crossing to another zone ends the chase there (heat stays local, a warrant starts a new chase on arrival); entering the Hinge; or the warrant runs out while local heat is under Wanted.
- **Build guesses:** heat amounts (2 for a key theft; 1 for an unstable crossing, a public timed crossing, or a hand-off), 4-minute cooling, guard speeds, 1.8 catch radius, 20% fine, 8-second linger, 3.0 safe radius.
- **Not built yet:** guards in "The Quiet Ledger" and the Vault alarm; guards in the lab (Suspicion is the lab's own track); cars, bots and patrols on roads; path-finding (guards slide around walls with a few test angles and can stall behind a large block); arrests or jail; hiding and line of sight; Echo alarm (R4); caper jobs adding heat (they stay on Suspicion).
- **Dev hook:** `__breachline.heat` (`get`, `add`, `set`, `clear`, `endChase`, `guards`, `constants`). The hook also shows where each guard is.

Checks in the cloud browser with `__breachline` and `__breachline.tick` (Dec 23, 2026):

- Start in the Hinge: heat row hidden. Exit to Grayhaven: `0 / 5 · Calm`, two active guards (day).
- Took the Modern key card with `interact`: heat 2, log line `Heat in GRAYHAVEN: 2 / 5 (Watched) — you took the zone key from its landmark.`
- Heat 3 at the shop doorstep: no chase. Step out: chase starts, guard alert on. Back at the doorstep: chase lingers; a Wait click logs `You cannot wait during a chase (R30).`; after 8 s the chase ends (`The law gives up and goes back to patrol.`); heat stays 3 inside the shop.
- Catch: a guard reaches the player in 2 s at spawn and in 7 s in Neon Grid (from 20 units). Money 150 → 120 (20% fine), heat 3 → 2, player placed at the shop door.
- Cooling at 4x: heat 2 stays after 2 minutes and drops to 1 after 4 minutes, with a log line.
- No heat hooks (normal actions only): bought the Phase Band from the Rift & Co. panel, took the Modern key card (`interact`), waited to the 36:00 B01 window, crossed B01 to Neon Grid (heat Sci-fi 1, log `you crossed B01 in its public window`), crossed B01 back to Grayhaven (heat Modern 3 = Wanted, chase starts).
- Warrant: heat 5 posts a 24:00 warrant and a chase. Cross to Neon Grid: new chase there, heat 0 in that zone, line `CROSS-ZONE WARRANT · 24:00 left`. After the warrant ends, the Neon Grid chase stops (`The law loses interest.`); the zone with local heat 5 keeps its own chase. A second offence at heat 5 posts a new warrant.
- Night: at 40:00 the phase is `DARK` and one guard is active.
- `npm run build` passes (tsc + vite). Screenshot: `docs/screenshots/slice4-heat-guards.png` (City Police guard on patrol near Old Bridge, heat row in the HUD).
- Not checked: real key presses for a full chase; the Sci-fi and Fantasy guard looks (only the Modern guard was seen); a guard stalling behind a building on purpose; frame rate with guards on screen.

## Build order after this

1. ~~Keyed and unstable gates + wards + key items (B02, B05, B06, B07–B09).~~ Done in slice 1b (without unstable-gate damage).
2. ~~Two-client test for hand-off (R12). First try two browser tabs on one PC.~~ Done as a local two-tab test (see the hand-off section above). Real network multiplayer is still open.
3. ~~Shop jobs and ranks 2–3.~~ Done (see the shop jobs section above).
3b. ~~Hinge start: Hall, three front doors, scientist look, Hinge front in town.~~ Done (see the Hinge Hall start section above).
3c. ~~Hinge lab: Map Room, Theatre, Room Dial room marks, inner door, Caper 1 The Borrowed Thunder, storm jars, Applause, Mother's vat and the Stitched Colossus.~~ Done (see the Hinge lab section above).
3d. ~~Hinge lab steps 1–4: pacing fixes, Caper 2 The Family Recipe, Marrow Tonic, Suspicion, back doors, Room Dial Lock.~~ Done (see the section above).
4. ~~Heat and guards.~~ Started (first slice, see the heat and guards section above): local heat per zone, patrol guards, chases, cross-zone warrant, safe-shop pause. Open: Quiet Ledger and Vault alarm guards, path-finding, hiding, jail, Echo alarm, caper jobs adding heat.
5. "The Quiet Ledger" mission steps.
6. WorldSmith batch 2 and licence check (W6).
7. Remaining Marrow Saint steps 5–9: other monsters, Capers 3–6, real network, audio, minimap, labels, mobile. Real network choice (Dec 23, 2026): a free option built into the browser; no paid service.

## How to run

```bash
npm install
npm run dev
```

Open the local URL that Vite prints. `npm run build` makes the static site in `dist/`.

Add `?zone=scifi` or `?zone=fantasy` to the URL to start in that zone skin. This is a test tool to check the three looks. For the R12 hand-off test, open a second tab of the same dev server in another zone. Both tabs in the same browser profile find each other and share one clock.

On a PC without a graphics card (software WebGL), the game lowers its own quality: no extra smoothing, a smaller shadow map, and no high-DPI scaling.

## Tech

- Three.js (WebGL 2), Vite, TypeScript.
- Bloom by `UnrealBloomPass` with an `OutputPass` for tone mapping.
- Canvas-generated facade and sign textures. No downloaded art.
- Shapes come from `raw/output/01-town-map-base.svg` via `src/data/town.ts` and `src/data/world.ts`.

## Slice 1 control check (Dec 20, 2026)

Checked in the cloud browser:

- Shop buy, sell (Copper wire sold for 20 chips at The Gateworks), and exchange (50 chips → 45 dollars, 10% fee).
- Wait at the shop: light → 36:00 dusk (dark), then dark → next day 00:00 (light).
- Camera drag (yaw turns, pitch stops at 1.15) and wheel zoom (stops at 7 and 24).
- B01, B03, and B10 timed crossings: closed prompt, open prompt, 4-second crossing, zone change, and log line.
- Night lighting in Modern and Fantasy (dark sky, bright windows, torches).

Fixed in this check:

- B10 Harbor Light crossing spot sat inside the lighthouse model. Moved to map point 1322, 858 (world 52.2, 29.8), 3.3 units from the lighthouse center.
- Sky dome, background, and fog stayed daylight-bright at night. They now follow the dark half in Modern and Fantasy. Sci-fi stays dark blue all day (fixed night).
- The log list overlapped the HUD footer controls at short window heights. The log now scrolls in its own area.

Not checked: frame rate on a real graphics card, mobile touch controls, and screen sizes under 900 px wide beyond the stacked layout.
