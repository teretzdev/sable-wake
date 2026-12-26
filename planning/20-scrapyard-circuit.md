# 20 — Scrapyard Circuit: blockers and finish-planning notes

Status: **Reference only**. The chat `Scrapyard Circuit` (id `1c2dda8e002b2b4b411d3fb4`) has no `WS - ` or `1 - ` prefix, so it does not feed the Breachline merge (decision row 16 and row 29 in `18-merge-decisions.md`). It is a separate game design in another engine (Unity) and has no code.

Source copy: `docs/reference/scrapyard-circuit/` (README, HANDOFF, SESSION_LOG, `design/` parts 1–8 and the assemble script), from `teretzdev/scrapyard-circuit` @ `3a12379`. Design doc v0.2 covers sections 1–10; section 11 (work record) is only in the chat artifact.

## What the design already closes

These points were settled in the design doc itself (section 10 and steps 1–14):

- Arena is against rival pilots only. No player-against-player matches.
- Hot exfil ships in the first raid build (Step 9) with standard and quiet.
- A blueprint unlocks its part on exfil, and crafting costs scrap (Uncommon 200, Rare 250, Epic 500).
- Head start fits a 90 × 90 m map: raiders spawn 50 m or more from the primary vault door.
- Raid room roll, key cards, vault alarm, exfil types, map traits, and 13 rivals.

## Blockers (open, with a proposed answer)

| # | Blocker | Proposed answer | Who closes it |
|---|---|---|---|
| C1 | Section 1 says the raid is "player against player", but the plan has no network code and every build step uses NPC raiders. | Reword section 1: the raid is a **contest against rival raiders**; the single-player build uses NPC raiders. Player-against-player raids are a possible later mode and would need network code (in Breachline the choice is a free browser-built option, decision row 28). | User confirms; edit section 1 in the source repo. |
| C2 | Home of the project: separate game or part of Breachline? | Keep it a separate Unity project in `teretzdev/scrapyard-circuit` (recommended). Do not port into Breachline: different engine, different loops. Use Breachline only for shared lessons (save file, raid timers, map spots). | User confirms. |
| C3 | Rule clash: Variant 3 says the hot exfil opens only at 15:00 and ignores the vault alarm. Cyberpunk City opens hot at 10:00 and Klown Funhouse opens hot at 06:00. No priority is given. | Variant 3 wins on the hot-exfil opening time: hot opens at 15:00 on every map, and the vault alarm never opens it. The Klown twist still closes standard and quiet at 06:00; hot stays locked until 15:00. | User confirms; add a line to section 4.5 and Step 10. |
| C4 | No rule for leaving a run early (quit, window close, Esc to menu). | Same as losing the run: quitting a raid loses the haul (like death); quitting an arena fight counts as a loss (mech wrecked, wager lost); quitting the junkyard loses the haul. The save is written on every change, so the state is already saved. | User confirms; add a row to section 8. |
| C5 | Repair kit "assumed to work in every league" (untested). | Keep "1 kit covers 1 repair in any league" as a guess. Test in Step 11: lose in Championship, repair with 1 kit instead of 350 scrap. | Build test in Step 11. |
| C6 | Save file has no version field. Old saves are patched by filling missing fields, but a wrong or old layout has no marker. | Add `saveVersion: 1` to the save. A save with a missing or unknown version starts a new save, as a bad file does. | User confirms; add to the Step 1 setup and Phase C setup. |
| C7 | Pause menu is mentioned only in Phase B (debug Leave). No pause, controls list, or audio plan. | Add a simple pause menu from Step 2 (Esc): Resume and Quit to Garage (with the C4 loss rule). The debug Leave button sits in it until Step 9. Audio and control remap are out of scope for the prototype. | User confirms; add to Step 2 and section 9 setup. |
| C8 | Section 11 work record is only in the Freebuff artifact (`01a2a254-0259-76de-b774-d714502c565a`). | Leave it in the artifact. The design doc (sections 1–10) is complete without it; the session log is in the repo. | No action unless the user wants the text saved. |
| C9 | Numbers are starting points (fuel income, payout vs repair, rival skill, wagers). | Tune after playtests. Minimum bar in the doc: one junkyard run covers a 60 scrap repair; a good run gives 0.8–1.2 fuel cells. | Playtest (Phase A gate). |
| C10 | Variant 2 (three vaults 40 m apart) on Klown Funhouse (10 spots, 90 × 90 m) may not fit. | Test the roll 100 times per map (F10 in Step 10). If Klown Funhouse cannot hold three vaults 40 m apart, allow 30 m on that map only. | Build test in Step 10. |

## Finish-planning checklist

The planning of the circuit is nearly complete (three loops, numbers, 7 maps, 14 steps, three phase gates). What is left:

1. User confirms C1, C2, C3, C4, C6, C7. (C5, C9, C10 are build tests; C8 needs no action.)
2. Apply the wording fixes to the source repo `teretzdev/scrapyard-circuit`: section 1 raid line, section 4.5 variant 3 priority, section 8 quit row, save version line, pause menu line. Rebuild the single doc with `design/assemble-design-doc.sh` and update the sha256 in HANDOFF.
3. Then start the build with Phase A (Steps 1–4) in a new Unity project, using boxes only.

## Overlaps with other chats (names only)

- **Mecha Depot Looter Shooter** and **IRONHOLD ring** also use a mecha depot. Scrapyard Circuit's Mecha Depot map is its own 90 × 90 m box map with 12 spots; it does not use the IRONHOLD ring level or the Unity avatar script.
- **Breachline** has an arena-less town game; nothing in Scrapyard Circuit replaces a Breachline system.
