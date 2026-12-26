# DesertTempest — world brief

> **Status: WorldSmith pass done (72 of 72 entries, 20 Dec 2026, three waves).** The locations below come from the 8 attached maps; **they are still draft and more locations may be added.** Everything marked *(draft)* was a suggestion fed to the generators, not fixed canon. Hard facts from the maps and the Motorhog PDF are marked as such. Raw output: `raw/`; readable guide: `desert-tempest.md`; run sheet: `worldsmith-plan.json`.

## Sources in this folder

- `source/maps/` — 8 labeled maps (grid: 128 px per square, per `source/Info.txt`). Key list: `source/maps.json`.
- `source/Motorhog Subsystem - Final v1.0 (extracted text).txt` — full text of the attached PDF. (The chat gave the extracted text only, not the PDF binary.)
- `source/motorhog-subsystem.md` — short index of the rules above.
- `source/Info.txt` — "Each map has a grid size of 128px".
- `source/maps.json` — pixel size, cell size and key list for each map.

## The region at a glance *(draft)*

**DesertTempest** is a desert region on the edge of a seasonal sandstorm (the Tempest). Five places hold it together:

1. **Akkoro's Oasis** — the only sweet water for a hundred miles: a hub of water politics, caravans and diggers.
2. **Battledream** — a crater with a hidden bunker below it and the machine **Votam-Z** at its heart; a combustion pit garage.
3. **Festival** — the same crater dressed for the yearly fair and the Tempest Circuit's **Motorhog** races (Race, Death Rally, Demolition Arena).
4. **Grave of the Cavern Worm** — tunnels around the grave of a colossal worm, with a web chamber, a green pool, a crystal geode and a sealed vault gate.
5. **Sandwalkers of Perfect Breath** — a canyon order who hold one perfect breath and distrust engines.

Tone *(draft)*: swashbuckling desert adventure with a dangerous edge — loud engines, scarce water, old gods under the sand. Tech level *(draft)*: ordinary fantasy gear plus **combustion vehicles** (diesel), mounted siege weapons and one strange machine (Votam-Z). The Motorhog PDF's own flavour text mentions "the star sea" and "DUMSTER-001"; treat that as background colour, not as the map's setting.

## Location registry (draft — add new rows freely)

| id | Name | Maps | Keys | Draft role |
| --- | --- | --- | --- | --- |
| `akkoro-oasis` | Akkoro's Oasis | `Akkoro Oasis - Labeled.webp` (1600x1600, 12.5x12.5 cells) | A1 lake, A2 dark pool, A3 rock outcrop, A4 pit, A5 dashed square, A6 open dunes, MT and MH markers | Hub, water politics, start of the region |
| `battledream` | Battledream | `BATTLEDREAM - Outside (Labeled).webp` (1600x1600), `BATTLEDREAM - Inside - Labeled.webp` (1524x1600) | Outside: A (x3 zones), east hatch. Inside: D1 hall, D2 workshop, D3 bunks, D4 lounge, Votam-Z pit | Hidden bunker, garage, dungeon |
| `festival` | Festival | `Festival - Labeled.webp` (1600x1600) | NW and NE stalls, banner poles, lit stage over the east hatch, crater bowl | Event overlay on the Battledream crater: fair + Motorhog races |
| `cavern-worm` | Grave of the Cavern Worm | `Grave of the Cavern Worm - Entrance - Labeled.webp` (1344x1600), `Grave of the Cavern Worm - Labeled.webp` (1481x1600), `Grave of the Cavern Worm - Subsurface - Labeled.webp` (1600x1067) | B1 pavilion + sinkhole; B2 sandfall chamber + W; B3 junction; B4 web chamber; B5 green pool; B6 north shrine; B7 crystal geode; B8 vault hatch | Dungeon delve, boss, big rewards |
| `sandwalkers` | Sandwalkers of Perfect Breath | `Sandwalkers of Perfect Breath - Labeled - With FG.webp` (1600x1600) | C1 hex pavilion, C2 cobble ring with 8 tethers, C3 tents, C4 cave/shaft in the north wall | Faction site, trials, lore |
| `region` | DesertTempest (open dunes and the Tempest) | — (no map) | Dune road between A6 and the crater | Ties the sites together: story, chases, raids |

### Akkoro's Oasis — what the map shows

Sand basin with cliffs at the upper-left, left and lower-left. Oasis lake in the upper-right half (A1) with palms and reeds on the north, west and south shores and a palm-covered spit curling in. In the mid-left sits a rounded rock outcrop (A3). A deep layered pit cuts the west edge (A4). In the north-west open sand a dashed white square holds the labels MT, H and A5; an older faint ground outline sits just west of it. In the lower-right corner a black-rimmed rock basin holds a dark sunken pool (A2). The top-right corner is open dune (A6).

- **A1** — the lake. Draft use: the pump-house and water market; the heart of the oasis.
- **A2** — dark pool in a rock basin. Draft use: something wrong. It drains at night; the water smells of oil and iron.
- **A3** — rock outcrop with an MH marker. Draft use: lookout, nest or cache.
- **A4** — deep pit. Draft use: the well-diggers' pit; a collapse hazard and a working site.
- **A5** — dashed square (with labels MT, H). Draft use: a sealed cistern under an old paving grid.
- **A6** — open dunes. Draft use: trail head and caravan camp toward Battledream.
- **MT / MH** — recurring small icons (MT near A2, A4, A5, A6; MH near A3, A5, A6, the lake's south-east shore and A2). **Open question:** the labeled map gives no legend for them. Do not build on them until their meaning is set.

### Battledream — what the maps show

**Outside:** a sandy crater bowl ringed by dunes, with a dark overhang at the north rim, ruined low stone walls, patches of grey paving, dead trees, green glow-fungi pads, a black hatch in the east wall/passage, and three dashed zones marked **A** (top center, mid-left, lower right).

**Inside:** a dug-out stone bunker. **D1** is a large tiled hall full of crates, carts and a round floor grate. **D2** is a workshop with benches, tools, a desk and a green crystal lamp. **D3** is a bunk room with four beds. **D4** is a lounge with two couches and a rug. In the center, the machine **Votam-Z** hangs in an excavated pit spanned by a looping teal glass walkway and held by two gantry arms.

Draft use: D1 store hall and garage; D2 engineer's workshop; D3 crew bunks; D4 pit chief's lounge; Votam-Z the machine that powers Battledream and the races; the east hatch is the only door.

### Festival — what the map shows

The same crater as Battledream - Outside, dressed for an event: stalls and tables at the upper left; tents, tables and goods at the upper right; poles with green-teal ribbon banners on the rim and pennant strings across the north rim; a lit booth in the east passage with a bright spotlight beam over the dark hatch. The crater bowl is open ground.

Draft use: the yearly fair and race night. The hatch is the stage door. The crater bowl is the demolition arena. The **Festival is a state of the Battledream site**, not a separate place — keep it as its own id so events can point at it.

### Grave of the Cavern Worm — what the maps show

- **Entrance map:** **B1** is a large square blue-grey pavilion on round footings, center-right, with a cart and crate nearby and a faint spiral traced in the sand. At the lower left a dark collapsed sinkhole holds bones and broken gear, with a spiral ornament on its rim.
- **Main map (red-brown caves):** **B2** is a large east chamber with rock pillars, swept sand and a glowing pale sandfall pouring in from the lower right; a dashed box **W** sits on its east side. **B3** is the junction passage. **B4** is a south-central chamber choked with white spider web, cocoons and a dark gap. **B5** is a south-west chamber with a green-glowing pool and small purple crystals. **B6** is a small oval chamber at the far north with a tiny pool/stone. A big spiral-ridged central cavern joins the tunnels.
- **Subsurface map:** **B7** is an upper-right cavern glowing purple-pink, full of blue-purple crystals/spores and big blue bulbs. **B8** is a large lower cavern with boulders and a round dark metal hatch with radial spokes set in the floor.

Draft use: the delve. B1 pavilion and sinkhole as the way in; B2 the worm's sandfall and boss chamber; B4 web stalkers; B5 toxic pool; B6 the Wormbound shrine; B7 crystal hoard; B8 sealed vault gate.

### Sandwalkers of Perfect Breath — what the map shows

A white cracked salt flat in a winding canyon with orange-brown walls on the north-west, east and south. **C1** is a large dark hexagonal pavilion in the center. **C2** is a ring of blue-grey cobbles around it, with 8 radial tethers running to posts. **C3** marks the scattered small square tents. **C4** is a small dark cave/shaft in the north canyon wall. Two small round fire pits sit at the upper left.

Draft use: the canyon order. C1 the elder's pavilion and relic; C2 the trial ring; C3 the tents and apothecary; C4 the trial cave.

## Motorhog in DesertTempest *(draft)*

- The PDF gives the **rules** (modes, actions, obstacles, bonus items, siege weapons, vehicles, licence). The world gives the **places**.
- **Festival / crater:** Grand Race (Race mode), Tempest Death Rally (Death Race, 7 zones), Crater Skull Hunt (Demolition Derby).
- **Battledream Pit Garage:** the shop for diesel, parts, the Junkel Dieselrat, Junk Rocketbeettle and Rampart Motored Lifter, and the Spinning Pop-Shooter, Firespitter, Whack-a-Man and Zoom-Boom.
- **Dune road:** the Rustcart Clans use the Death Rally rules for ambushes.
- **Vehicle generator gap:** WorldSmith has no vehicle generator. Vehicles and weapons go in through shop stock, treasure, or encounter notes.

## Cast and factions *(draft names, to be generated)*

| Entry | Name | Site |
| --- | --- | --- |
| 01 npc | Water-warden of Akkoro's Oasis | akkoro-oasis |
| 02 npc | Caravan master and diesel runner | akkoro-oasis |
| 03 npc | Well-digging foreman | akkoro-oasis |
| 04 npc | Votam-Z engineer | battledream |
| 05 npc | Pit chief of Battledream | battledream |
| 06 npc | Festival promoter | festival |
| 07 npc | Champion racer | festival |
| 08 npc | Wormbound keeper | cavern-worm |
| 09 npc | Lost delver | cavern-worm |
| 10 npc | Sandwalker elder | sandwalkers |
| 11 npc | Sandwalker scout | sandwalkers |
| 16 group | The Well-Wardens of Akkoro | akkoro-oasis |
| 17 group | The Battledream Crew | battledream |
| 18 group | The Tempest Circuit | festival |
| 19 group | The Rustcart Clans | region |
| 20 group | The Wormbound | cavern-worm |
| 21 group | The Sandwalkers of Perfect Breath | sandwalkers |

## Story skeleton *(draft — let the Story generator build the full version)*

- The Tempest is coming early; lake A1 is dropping; the well crew's blasting at A5 has woken something; Votam-Z is surging; and the Festival races are the one thing every faction in the desert agrees on.
- **Main quest line:** win the Tempest Cup → keep the Circuit's favour → find out why Votam-Z needs a rare part → follow the part to the Grave vault → decide who holds the water, the machine and the vault.
- **Side lines:** the water debt (48), the buried square at A5 (49), the breath trial (53), the lost delver (52).
- **Motorhog events:** 26, 27, 28, 34.

## Open questions — confirmed rulings (20 Dec 2026)

All seven questions are answered and the 14 continuity rulings are confirmed by the user. Full text in [`canon.md`](canon.md) (sections 2–6), which also holds the cast list. Short form:

1. **Locations are not final.** The user may add more. New sites go in `worldsmith-plan.json` → `locations` and in the table above.
2. **MT = Motor Track waypoint; MH = Motorhog Halt (fuel/repair cache)** (draft).
3. **W = the Worm's bolt-hole in B2; H = the cistern hatch in A5.**
4. **Festival = Battledream crater:** yes, one place with two ids.
5. **Akkoro:** the oasis founder, three generations back; Akkoro Tideglass (shop 12) is a namesake descendant.
6. **Level band:** 3–9 for the campaign; quest 48 runs at 1–3.
7. **Tech level:** fantasy gear plus diesel combustion vehicles, mounted black-powder weapons, and Votam-Z as magic built as mechanism.

## Where the content plan lives

- `canon.md` — canon register (confirmed): settled facts, rulings on the open questions, the cast, continuity fixes and stock gaps.
- `run-sheet.md` — campaign run sheet (8 legs, clocks, side lines). `race-night.md` — Motorhog race night run sheet. `site-sheets.md` — GM quick reference for the 6 sites.
- `worldsmith-plan.json` — the full run sheet: locations, generator fields, 72 entries with notes. Source of truth for the WorldSmith pass.
- `worldsmith-plan.md` — the same run sheet in readable form.
- `raw/` — 72 generated WorldSmith entries and `_index.json`.
- `desert-tempest.md` — readable guide with all 72 generated entries.
- `desert-tempest.json` — compiled data for the viewer page `/demo/desert-tempest.html`.
- `README.md` — folder guide and how to run.
