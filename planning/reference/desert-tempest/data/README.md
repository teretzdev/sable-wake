# DesertTempest

World structure for **DesertTempest**, a desert region built from 8 labeled maps and the **Motorhog Subsystem** rules. This folder holds the sources, the world brief, the WorldSmith run sheet, **72 generated WorldSmith entries** (`raw/`, three waves) and the readable guide (`desert-tempest.md`). Canon rulings and all 14 continuity rulings are confirmed (see `canon.md`); locations are still **draft** and more may be added.

Wave 2 (20 Dec 2026, entries 57–64) fills thin sites: the Grave of the Cavern Worm gets its own guide, scavenger and pavilion shop, and B5, B7 and the open dunes get new monsters and hazards.
Wave 3 (20 Dec 2026, entries 65–72) fills the last empty cells: open dunes (Rustcart scout, Broken Axle waystation, Lost Convoy quest, Sunken Caravan treasure), a Festival trap and a Sandwalkers trap, an oasis monster and a Battledream monster.

## Folder map

| Path | What it is |
| --- | --- |
| `source/maps/` | 8 labeled maps (webp), 128 px per grid square |
| `source/maps.json` | Pixel size, cell size and key list for each map |
| `source/Info.txt` | "Each map has a grid size of 128px" |
| `source/Motorhog Subsystem - Final v1.0 (extracted text).txt` | Full extracted text of the Motorhog PDF |
| `source/motorhog-subsystem.md` | Short rules index: modes, actions, weapons, vehicles |
| `world.md` | World brief: region, location registry, map reads, cast, story skeleton, open questions |
| `canon.md` | Canon register (confirmed): rulings on the open questions, the cast, 14 continuity fixes, stock gaps |
| `run-sheet.md` | Campaign run sheet: the main line in 8 legs, clocks, side lines, faction cheat sheet, rewards |
| `race-night.md` | Motorhog race night run sheet: Tempest Cup events, zones, hazards, rivals, score sheet, payout, simple 5e-style version |
| `site-sheets.md` | GM quick reference for the 6 sites: read-aloud, who is there, map keys, hooks |
| `session-01.md` | Ready-to-run prep for session 1 (leg 0, Akkoro's Oasis): scenes, read-aloud, NPCs, DCs, stat blocks, handout map |
| `session-01-handouts.md` | Player-facing handouts H1–H6 for session 1 |
| `session-02.md` | Ready-to-run prep for session 2: rest of 49 at A5 + leg 1 the dune road (scenes, read-aloud, NPCs, DCs, stat blocks, handouts) |
| `session-02-handouts.md` | Player-facing handouts H1–H6 for session 2 |
| `worldsmith-plan.json` | Run sheet: sources, generator fields, locations (draft), 72 entries with fields and custom notes |
| `worldsmith-plan.md` | The same run sheet in readable form |
| `tools/` | Rebuild scripts kept in the repo: `analyze.cjs`, `compile.cjs`, `build-viewer-data.cjs`, `run-all.cjs` + `tools/README.md` |
| `raw/` | 72 untouched WorldSmith entries (`NN_*.json`) and `_index.json` |
| `desert-tempest.md` | Readable guide with all 72 generated entries |
| `desert-tempest.json` | Compiled data for the viewer page |

The viewer page is `VerdantAI/demo/desert-tempest.html` (CSS and JS sit beside it). From the `VerdantAI` folder run `node tools/serve.mjs 5174` and open `http://127.0.0.1:5174/demo/desert-tempest.html`. It is also linked from the Verdant AI demo index as **DesertTempest**.

Note on the PDF: the chat saved the PDF as extracted text only, so the folder has the `.txt` and not the PDF file.

## Locations (draft)

| id | Name | Maps |
| --- | --- | --- |
| `akkoro-oasis` | Akkoro's Oasis | 1 map (A1–A6, MT/MH) |
| `battledream` | Battledream | 2 maps (Outside, Inside: D1–D4, Votam-Z) |
| `festival` | Festival | 1 map (same crater as Battledream, in festival dress) |
| `cavern-worm` | Grave of the Cavern Worm | 3 maps (Entrance, caves B2–B6, Subsurface B7–B8) |
| `sandwalkers` | Sandwalkers of Perfect Breath | 1 map (C1–C4) |
| `region` | DesertTempest (open dunes) | no map |

## Run sheet at a glance (72 entries)

| Generator | Count | Entries |
| --- | --- | --- |
| npc | 14 | 01–11, 57–58, 65 |
| shop | 6 | 12–15, 59, 66 |
| group | 6 | 16–21 |
| encounter (events) | 13 | 22–34 |
| dungeon | 2 | 35–36 |
| treasure | 7 | 37–42, 68 |
| trap | 9 | 43–47, 62, 64, 69–70 |
| quest | 7 | 48–53, 67 |
| story | 1 | 54 |
| monster | 7 | 55–56, 60–61, 63, 71–72 |

Wave 3 entries by site: `65_npc_rustcart_scout`, `66_shop_waystation`, `67_quest_lost_convoy` and `68_treasure_sunken_caravan` (open dunes, `region`); `69_trap_festival_stage_rig` (Festival); `70_trap_sandwalker_salt_crust` (Sandwalkers); `71_monster_akkoro_siphon_lurker` (Akkoro's Oasis, A2); `72_monster_battledream_glow_shade` (Battledream crater).

Wave 2 entries by site: `57_npc_grave_guide`, `58_npc_sinkhole_scavenger` and `59_shop_pavilion_outfitters` (Grave of the Cavern Worm, B1 pavilion); `60_monster_green_pool_lurker` (B5); `61_monster_crystal_brood` and `62_trap_b7_spore_bulbs` (B7); `63_monster_dune_strider` and `64_trap_dune_glass_crust` (open dunes, `region`).

## How to add a location

1. Add a row to `locations[]` in `worldsmith-plan.json` with an `id`, `name`, `status: "draft"`, `role`, `maps` and `keys`.
2. Add the new map to `source/maps/` and to `source/maps.json`.
3. Add a section to `world.md`.
4. Add entries that use the new `location` id, using the next free numbers.

## How to run the WorldSmith pass

1. Open the WorldSmith generator for the entry type (`https://www.worldsmith.io/generator/content/<type>`).
2. Set the structured fields from `entry.fields` where the form accepts them.
3. Paste `entry.note` into "Custom note...".
4. Generate, then capture the raw output to `raw/<file>.json` with `name`, `generator`, `url`, `capturedAt` and `text` (same shape as `VerdantAI/data/bandit-base/raw/`).
5. After all runs, run `node tools/run-all.cjs` from this folder. It checks `raw/` against the plan, then rebuilds `raw/_index.json`, `desert-tempest.md` (guide) and `desert-tempest.json` (viewer data). The scripts stay in `tools/`; see `tools/README.md` for what each one does.
