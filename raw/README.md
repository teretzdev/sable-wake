# raw/ — WorldSmith raw output

This folder holds raw output from worldsmith.io. Do not edit it. Rewrite it in our own words before it goes into a design doc (W2).

**Status: batch 1 and batch 3 ran on Dec 20, 2026** with the account signed in to the Cloud browser. All WorldSmith text output includes 5e numbers. Ignore those parts (W4). The base town map was drawn outside WorldSmith on Dec 20, 2026.

## Batch 1: town map and three shops

| # | What | Prompt | Output file | Status |
|---|---|---|---|---|
| 1 | Town: Marrow Bay | `prompts/01-town-map.md` | `output/01-town-map.md` (text), `output/01-town-map-base.svg` + `.png` (base map), `output/01-town-map-marrow-grid.svg` + `.png` (Sci-fi reskin), `output/01-town-map-marrowhold.svg` + `.png` (Fantasy reskin) | Done. World generator gave the text; base map drawn in SVG; Marrow Grid and Marrowhold reskins copied from the base map (W5). |
| 2 | Rift & Co. (Modern) | `prompts/02-shop-rift-and-co.md` | `output/02-shop-rift-and-co.md` | Done |
| 3 | The Gateworks (Sci-fi) | `prompts/03-shop-the-gateworks.md` | `output/03-shop-the-gateworks.md` | Done |
| 4 | The Threshold (Fantasy) | `prompts/04-shop-the-threshold.md` | `output/04-shop-the-threshold.md` | Done |

## What we ran

- **Prompt 1 (town):** the **Maps** generator has no prompt or custom note field. It only makes room-and-corridor layouts from presets (Classic, Compact, etc.). It cannot draw a town. So we ran the same note in the **World** generator instead. Settings: World Size Tiny, Number of Continents 1, Custom note = world note + town note. Result: a text world called Marrow Bay with all 10 districts, 8 landmarks, 3 layers, and a 5-part timeline. **Base map (added Dec 20):** WorldSmith has no tool that takes a town prompt for a map. Maps = room layouts; Map Library = pre-made images. So the base map was drawn in SVG from `../planning/10-town-plan.md` and `../planning/03-breach-map.md`. Files: `output/01-town-map-base.svg` (source) and `output/01-town-map-base.png` (render). This is not WorldSmith output.
- **Prompt 2 (Rift & Co.):** Shop generator. Type: Adventuring Gear. Inventory Size: Medium (6-15). Price Range: Moderate. Custom note = world note + shop note.
- **Prompt 3 (The Gateworks):** Shop generator. Type: Adventuring Gear. Inventory Size: Medium (6-15). Price Range: Moderate. Custom note = world note + shop note.
- **Prompt 4 (The Threshold):** Shop generator. Type: Alchemist. Inventory Size: Medium (6-15). Price Range: Moderate. Custom note = world note + shop note.

## What to look at first

- **Base map:** check the 10 districts, 8 landmarks, river and bay, Lantern Ring, street names, and breach badges. Hollow grey badges (B07, B08, B09) are unstable gates; they do not show on the player map (R18).
- **Marrow Grid reskin (Sci-fi):** a copy of the base map with the same shapes, labels, and badges. Check the dark blue night, neon glow, and rain.
- **Marrowhold reskin (Fantasy):** a copy of the base map with the same shapes, labels, and badges. Check the green-gold dusk, old stone, warm halos, and rune motes. All three SVG maps render to 1600 x 1150 PNG with `node scripts/render-maps.mjs`.
- **Names and function:** each shop used the 8 stock names we asked for. The "Magic Items" section holds the breach gear; the "Standard Items" section holds extra filler items WorldSmith added.
- **Prices:** the output has its own prices and 5e rules (hit points, saving throws, spell-style usage). Do not keep them. Use our shop table in `../planning/04-breacher-shops.md`.
- **Keeper details:** each keeper has a look, voice, history, secret, and quest hook. These are useful raw material.
- **Town text:** check the district names and the timeline against `../planning/10-town-plan.md`. WorldSmith added a few things we did not ask for (for example, Old Bridge instability numbers).

## Batch 3: the evil lab (10 generators)

| # | Generator | Prompt | Output file | Status |
|---|---|---|---|---|
| 05 | World | `prompts/05-world-the-hinge.md` | `output/05-world-the-hinge.md` | Done. Extracted from page fields. |
| 06 | Dungeon | `prompts/06-dungeon-the-hinge.md` | `output/06-dungeon-the-hinge.md` + `.json` | Done, thin (room list only) |
| 07 | Story | `prompts/07-story-three-faced-saint.md` | `output/07-story-three-faced-saint.md` + `.json` | Done. Raw viewpoint is a hero party. |
| 08 | Quest | `prompts/08-quest-the-three-faced-trial.md` | `output/08-quest-the-three-faced-trial.md` + `.json` | Done |
| 09 | NPC | `prompts/09-npc-doctor-lazarus-marrow.md` | `output/09-npc-doctor-lazarus-marrow.md` + `.json` | Done |
| 10 | Monster | `prompts/10-monster-stitched-colossus.md` | `output/10-monster-stitched-colossus.md` + `.json` | Done |
| 11 | Magic Item | `prompts/11-magic-item-hinge-key.md` | `output/11-magic-item-hinge-key.md` + `.json` | Done |
| 12 | Puzzle | `prompts/12-puzzle-room-dial-lock.md` | `output/12-puzzle-room-dial-lock.md` + `.json` | Done |
| 13 | Trap | `prompts/13-trap-the-encore.md` | `output/13-trap-the-encore.md` + `.json` | Done |
| 14 | Encounter | `prompts/14-encounter-raid-on-marrow-house.md` | `output/14-encounter-raid-on-marrow-house.md` + `.json` | Done |

### What we ran

- All 10 generators ran with default fields and the task asks in the Custom note. Full prompt, settings, and status table: `../planning/worldsmith-log.md` (Batch 3).
- The browser's Download TXT/PDF buttons did not save files into the workspace. The rendered page fields were read and written to the raw files. Files 06–14 also have a `.json` field dump.
- Maps was left out. It only makes room-and-corridor layouts.
- Rewrite: `../planning/13-evil-lab.md` (lab, rooms, rules) and `../planning/14-capers.md` (capers).

### What to look at first in batch 3

- **05 World:** the five hallmarks and the 5-part timeline. The line "every face seems kind until someone asks the wrong question."
- **06 Dungeon:** the 12-room list. It has no room descriptions. Our room table in `../planning/13-evil-lab.md` fills them in.
- **07 Story:** the Three Acts, the stakes, and the endings. Flip the viewpoint to the Doctor when reading.
- **08 Quest:** the three-phase trial, the 30-second sync, the evidence swap, and Twelve walking out.
- **09 NPC / 10 Monster:** keep the looks, voices, gifts, and flaws. Drop every stat block.
- **11 Item / 12 Puzzle / 13 Trap:** keep the quirks and counters (the Key's doorbell gossip, the Lock's 30-second window, the Encore's applause-vs-panic flaw).
- **14 Encounter:** the three-layer clock, the three clone orders, and the three outcomes.

## Still open

- **Batch 3 review:** read `../planning/13-evil-lab.md` and `../planning/14-capers.md`. Decide if Dungeon needs a rerun for room detail.
- **Review the base map:** check it against `../planning/10-town-plan.md`. Move any district, street, or marker you want changed.
- **Reskin:** all three map skins are done: base (Modern), Marrow Grid (Sci-fi), and Marrowhold (Fantasy). Each SVG and PNG keeps the same shapes and labels (W5).
- **Licence (W6):** check the WorldSmith licence before we ship any generated text or art.

## Notes

- **Map (W5):** one base map for Marrow Bay. Do not generate three layouts.
- **Licence (W6):** raw output here is for review only.
- Plan and rules: `../planning/08-worldsmith-plan.md`. Shop facts: `../planning/04-breacher-shops.md`. Town facts: `../planning/10-town-plan.md`.
