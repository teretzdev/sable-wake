# Sable-Wake — planning folder

Working title: **Sable-Wake**. A 3D mech game built in **Unity 6000.3.22f1**.

Scavenge parts in the **Junkyard**, build a mech in the **Garage**, fight rivals in the **Arena**, and run the **Raid** for rare parts, cards and blueprints. The three loops feed each other: junk pays for repairs and fuel, the arena pays scrap and prizes, and the raid brings rare parts and blueprints.

## Active design docs

| File | What it holds |
|---|---|
| `Game_Overview.md` | The idea, the three loops and the quick numbers. |
| `Game Design Document.md` | Core loops, mech system, leagues, phases and technical plan. |
| `Mechanics_and_Parts.md` | Part tiers, stats, personal weapons, attachments and gear. |
| `Garage.md` | Part slots, stat rules, bench, league gates, repair and stash. |
| `Junkyard.md` | Sections, junk nodes, salvage, scavengers, crusher, exit and payout. |
| `Arena.md` | Match rules, controls, weapons, heat, punch, match flow. |
| `Raid.md` | Raid flow, rooms, cards, exfil, alarm, map roll, enemies and loot. |
| `Maps.md` | The seven raid maps and their traits. |
| `LootTables.md` | Junkyard, vault, armory, motor pool, side room and crate tables. |
| `Blueprints.md` | Blueprint items, sources, carry rules and crafting bench. |
| `SaveSystem.md` | Save file, core state, phase state and transitions. |
| `20-scrapyard-circuit.md` | Scrapyard Circuit design doc (Junkyard → Garage → Arena + raids). |
| `23-raid-basis.md` | Game basis: the Mecha Depot raid loop, rules, modes, locations, adapter; how all parts map into one game. |
| `27-raid-slice-handoff.md` | Handoff for a third party: first playable raid slice — status, rules, proposed map and data, wiring, checks. |
| `29-unity-move.md` | Unity move plan. |
| `32-decisions-log.md` | New decisions made while building in this repo (rows 1–55). |
| `34-action-combat.md` | Action combat doc. |
| `35-mecha-strike-arena-reference.md` | Mecha Strike Arena reference. |
| `36-ai-slot-system.md` | AI slot system design spec — all 9 items spec'd and implemented. |
| `39-ai-slots-designer-docs.md` | AI slot designer documentation — includes Section 9 (AI × Junkyard Integration). |

## Archived docs

`planning/archive/` holds superseded material: Breachline town docs (01–12), villain mode (13–17), chat merge records (18–19), the old Three.js/Unity unified plan (21), old data shapes (22), resource table (24), unattracted attractions (25), OhMyGame/9Router AI setup (26), three-towns doc (33), session logs, chat merges and reference copies. Use `planning/archive/reference/` for earlier prototypes (reference only, no code used here).

The old prototype Unity scenes (Breathline town, Three.js-era dungeons, test maps) were moved out of `Assets/Scenes/` into `planning/archive/scenes/` (with a notes `README.md`). The active Sable-Wake scenes stay in `Assets/Scenes/`: `Main.unity`, `MainMenu.unity`, `Garage.unity`, `Junkyard.unity`, `Raid.unity`.

`screenshots/` holds reference screenshots.

## Rules for this folder

- Write simple English. Short sentences.
- Mark a new guess as **guess**. Mark a fixed choice as **decision**.
- Full paths use `D:/0xx1-mkum8df9/planning/<file>`.
