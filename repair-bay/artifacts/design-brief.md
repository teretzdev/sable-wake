# Repair Bay — Shift Rush: design brief and loop contract

Written for the `threejs-game-director` pass on `repair-bay/` (26 Dec 2026). The bay, the ring robot
and the kit came from the earlier build; this pass turns the sandbox into a playable loop and a game HUD.

## Design brief

- **Player promise:** run the service dock's ceiling ring robot and clear rush refit orders before the shift clock runs out.
- **Target feeling:** brisk, hands-on workshop flow: read the work order, spot the part, watch the robot saw, fetch and weld, bank the points.
- **Primary verb:** fit the part an order asks for (click the rack part in the list or in 3D; the robot does the swap).
- **Secondary verbs:** jump the racks to a part's group and page (order row), cut a part off, page the racks, orbit the camera.
- **Every 5–30 s:** an order asks for 2–3 new parts; each swap takes about 7 s of robot time, so a fit is a small committed decision.
- **Across 1–5 minutes:** three orders (2, 3 and 3 parts = 8 fits), 2:00 on the clock, streak grows ×1..×5, wrong fits cost 10 s.
- **Lose, learn, restart:** the clock or wrong fits end the shift as "Clock ran out"; the result card shows the score and one click replays the same seed from the same mech.
- **Rewarded / risk:** the right part pays 100 × streak and +500 per finished order; a wrong part or a needless cut-off costs 10 s and resets the streak.
- **Better player:** reads the whole order first, chains jumps row by row, keeps the streak alive, and never cuts a slot that is already right.
- **Next decision is communicated:** the work order card lists only the slots to change, rows mark FITTED ✓ or FIND ›, amber markers hang over the slots that still need a part, and the clock bar warns in the last 15 s.
- **Non-goals for this slice:** no damage, no mech combat, no currency/meta progression, no downloaded art or audio, no new kit parts.

## Core loop contract

> The player **fits the part a rush order asks for** to **finish three orders (8 fits)** while **the 2:00 shift clock and −10 s wrong-fit penalty create risk**; success gives **score, a streak multiplier, a grade (S/A/B/C) and a saved best**; failure causes **"Clock ran out" and a one-click replay of the same seed**.

Proof in code:

| Clause | Where |
| --- | --- |
| Verb mapped to real input | rack list buttons, 3D shelf click (`clickAt`), order row jump (`shift.jumpTo`), all wired in `src/app.mjs` + `src/shift.mjs` |
| Objective visible in world and HUD | work order rows, amber 3D markers over each slot still needed, "ORDER 1/3" counter |
| Pressure in the first minute | 2:00 clock ticks every frame; wrong fit −10 s; first order asks for 2 parts (~15–20 s of robot work) |
| Reward changes state | score, streak multiplier, order index, best score in `localStorage` |
| Failure teaches what happened | rows stay on the unfinished order; result card shows orders done, wrong fits and score |
| Restart is fast | "Run shift again" restores the start mech and replays the same seed in one click |

## Level / encounter plan (the bay)

- **Format:** one 21 m service dock seen from an orbit camera: pad and mech in the middle, two cabinets of 12 rack bays on the sides (x = ±8.8), ceiling ring track above (y = 8.35) at radius 4.9.
- **Camera:** desktop 1280×720 frames the bay right of the 336 px panel; below 760 px the panel docks to the bottom and the view aims into the open strip above the sheet.
- **Start:** free play shows the "Rush orders" card with one primary action, Start shift. Mech is the default service mech.
- **First decision:** which of the two listed slots to fit first (both rows jump the racks to the right group and page).
- **First threat:** the clock. First reward: +100 and streak ×2 as soon as the first part seats.
- **Landmarks:** amber ceiling ring and arms, two tall cabinets with hazard-striped shelves, white/steel service mech on the yellow-ringed pad.
- **Escalation:** order 1 asks for 2 parts, order 2 for 3 parts, order 3 for 3 parts across different kit groups (weapons, shields, backs, shoulders, arms, legs, torsos, extras).
- **Recovery beat:** a wrong fit costs 10 s and resets only the streak; the order stays open.
- **Telegraphs:** order markers over required slots, row states (FIND › → disabled during a job → FITTED ✓), status strip with the robot's current action, banner for +score / wrong part / order done.
- **Modular pieces:** orders come from a seeded generator (`src/shift-core.mjs`) over the 9 kit slots; timings and score values live in the `SHIFT` table.
