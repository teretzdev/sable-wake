# WorldSmith log (rule W3)

What we generated in WorldSmith, the prompt we used, the settings, and where the raw result went. Raw files stay unchanged in `raw/output/`. Rewrite them before they go into a design doc (W2).

Campaign: **Breachline** (W1). Account: the user's WorldSmith login, used in the Cloud browser.

## Batch 1 — town and three shops (Dec 20, 2026)

| # | What we generated | Generator | Prompt used | Settings | Raw file | Status |
|---|---|---|---|---|---|---|
| 1 | Town: Marrow Bay (text world, not a map image) | World | `raw/prompts/01-town-map.md`: world note + town note | World Size: Tiny. Number of Continents: 1. Other fields: blank. | `raw/output/01-town-map.md` | Done with a change. See note 1. |
| 2 | Rift & Co. (Modern shop) | Shop | `raw/prompts/02-shop-rift-and-co.md`: world note + shop note | Type: Adventuring Gear. Inventory Size: Medium (6-15). Price Range: Moderate. | `raw/output/02-shop-rift-and-co.md` | Done |
| 3 | The Gateworks (Sci-fi shop) | Shop | `raw/prompts/03-shop-the-gateworks.md`: world note + shop note | Type: Adventuring Gear. Inventory Size: Medium (6-15). Price Range: Moderate. | `raw/output/03-shop-the-gateworks.md` | Done |
| 4 | The Threshold (Fantasy shop) | Shop | `raw/prompts/04-shop-the-threshold.md`: world note + shop note | Type: Alchemist. Inventory Size: Medium (6-15). Price Range: Moderate. | `raw/output/04-shop-the-threshold.md` | Done |

### Notes

1. **Town map not drawn.** The prompt asked for the Maps generator. That generator has no prompt field. It only makes room-and-corridor layouts from presets. So we ran the same note in the World generator (model: balanced). The result is text, not a map image. A drawn base map was made later, outside WorldSmith. See the next section.
2. All raw output includes 5e stats, hit points, and its own prices. Ignore these parts (W4). Use `04-breacher-shops.md` for stock and prices.
3. The shop generator put our 8 asked items under "Magic Items" and added its own filler items under "Standard Items".
4. Each shop took one try. Failures: 2 server errors (code 422) from the first shop tab when a second prompt was sent on the same tab. Fix: open a new Shop tab for each prompt.

## Drawn base map — made outside WorldSmith (Dec 20, 2026)

| What | Tool | Source | Settings | Result | Status |
|---|---|---|---|---|---|
| Marrow Bay base map (Modern layer) | None in WorldSmith. Maps = room-and-corridor layout only. Map Library = pre-made images. `/generator/image/aimaps` redirects to Map Library. | `planning/10-town-plan.md`, `planning/03-breach-map.md`, `planning/02-zone-rules.md` (R18) | SVG, 1600 x 1150. 10 districts, 8 landmarks, river and bay, Lantern Ring, 8 street names, 12 breach badges, 3 under-construction tags. | `raw/output/01-town-map-base.svg` (source), `raw/output/01-town-map-base.png` (render) | Done |
| Marrow Grid reskin (Sci-fi layer) | None in WorldSmith. Copy of the base map (W5). | `raw/output/01-town-map-base.svg` | SVG, 1600 x 1150. Same shapes and labels as the base map. New look: dark blue night, neon glow, rain, lit cyan roads, dark blue-green water. Text changed for this zone only: L6 undersea line now says server tunnels, static conduits, dead stations. | `raw/output/01-town-map-marrow-grid.svg` (source), `raw/output/01-town-map-marrow-grid.png` (render) | Done |
| Marrowhold reskin (Fantasy layer) | None in WorldSmith. Copy of the base map (W5), made by `scripts/make-marrowhold-map.py`. | `raw/output/01-town-map-base.svg` | SVG, 1600 x 1150. Same shapes and labels as the base map. New look: green-gold dusk, stone and timber tones, torches, rune motes, warm halo. Text changed for this zone only: L6 undercroft line now says catacombs, flood drains, sealed vaultways; Foundry Row says forge row. | `raw/output/01-town-map-marrowhold.svg` (source), `raw/output/01-town-map-marrowhold.png` (render) | Done |

This file is not WorldSmith output. It is the base shape to copy twice and reskin (W5). Copy 1 (Marrow Grid, Sci-fi) and copy 2 (Marrowhold, Fantasy) are both done. All three maps render to 1600 x 1150 PNG with `node scripts/render-maps.mjs`.

## Batch 3 — the evil lab (Dec 20, 2026)

Prompts are numbered 05–14 so they do not collide with batch 1 prompts 01–04. The number matches the raw output file. Settings for all 10 runs: WorldSmith default fields for that generator, with each task's specific asks (sizes, room counts, themes, twists, counters) put in the Custom note. Raw `.json` files for 06–14 are field dumps of the rendered output.

| # | Generator | Prompt (Custom note carries the ask) | Settings used | Raw file | Status |
|---|---|---|---|---|
| 05 | World | `raw/prompts/05-world-the-hinge.md`: the Hinge as a small world, three layers, charity, bogeymen, daily life, 5-part timeline | Defaults (model: balanced) | `raw/output/05-world-the-hinge.md` | Done. Manually extracted from the page fields. |
| 06 | Dungeon | `raw/prompts/06-dungeon-the-hinge.md`: 12-room lab, octagonal hub, vertical Theatre spine, hazards, boss | Defaults | `raw/output/06-dungeon-the-hinge.md` + `.json` | Done, thin: 2,028 chars, room names and objectives only, no room descriptions. |
| 07 | Story | `raw/prompts/07-story-three-faced-saint.md`: the Three-Faced Saint, cover, bogeymen, Three Acts, capers, twists, endings | Defaults | `raw/output/07-story-three-faced-saint.md` + `.json` | Done. Raw story is written for a hero party against the Doctor; our rewrite flips the viewpoint. |
| 08 | Quest | `raw/prompts/08-quest-the-three-faced-trial.md`: three courts, three jobs, 30-second sync, evidence swap, echo twist, rewards | Defaults | `raw/output/08-quest-the-three-faced-trial.md` + `.json` | Done. |
| 09 | NPC | `raw/prompts/09-npc-doctor-lazarus-marrow.md`: Doctor Lazarus Marrow, three faces, inner circle, flaws, hooks | Defaults | `raw/output/09-npc-doctor-lazarus-marrow.md` + `.json` | Done. 5e stats ignored (W4). |
| 10 | Monster | `raw/prompts/10-monster-stitched-colossus.md`: Stitched Colossus, storm-born giant, gentle, bell-counting flaw | Defaults | `raw/output/10-monster-stitched-colossus.md` + `.json` | Done. 5e stats ignored (W4). |
| 11 | Magic Item | `raw/prompts/11-magic-item-hinge-key.md`: Hinge Key, room doors, tagged back doors, storm sense, recorded laugh, gossip flaw | Defaults | `raw/output/11-magic-item-hinge-key.md` + `.json` | Done. |
| 12 | Puzzle | `raw/prompts/12-puzzle-room-dial-lock.md`: Room Dial Lock, three sockets, three keys, three layers, 30 seconds, solo and 3-player | Defaults | `raw/output/12-puzzle-room-dial-lock.md` + `.json` | Done. |
| 13 | Trap | `raw/prompts/13-trap-the-encore.md`: The Encore, clapping seats, organ, storm-crown lightning, counters, funny flaw | Defaults | `raw/output/13-trap-the-encore.md` + `.json` | Done. |
| 14 | Encounter | `raw/prompts/14-encounter-raid-on-marrow-house.md`: Raid on Marrow House, three waves, storm surges, Colossus, Encore, Twelve's choice, outcomes | Defaults | `raw/output/14-encounter-raid-on-marrow-house.md` + `.json` | Done. |

### Notes on batch 3

1. All 10 generators ran on Dec 20, 2026 with the account signed in to the Cloud browser. The browser downloads did not save to the workspace, so the rendered page fields were read and written into the raw files. The `.json` files are field dumps, not downloads.
2. **Dungeon is thin.** If we want one line per room, rerun with a shorter note or a higher tier.
3. **Story viewpoint.** The raw story assumes a party fighting the Doctor. Our campaign is from the Doctor's side. Use the raw material, keep our viewpoint.
4. **5e numbers.** Monster and NPC outputs include full 5e stat blocks. Ignore them (W4).
5. **Trap vs Encounter.** Raw outputs disagree on where the Encore sits. Our plan puts it in the Gallery and the stage, with the Hinge Hall as the sounding board.
6. **Rewrite.** Lab and rules go to `planning/13-evil-lab.md`; capers go to `planning/14-capers.md`. Batch 3 mapping table is in `planning/08-worldsmith-plan.md`.

## Batch 2 — not run yet

From `08-worldsmith-plan.md`:

- Maps: The Vault, Old Bridge, Market, Grand Central Tower.
- Items: Phase Band, Stabilizer Suit, Ward Charm, Phase Watch, Breach Scanner, Riftglass, Filter Mask, Thermal Coat, Rune Ward, the 3 anchors, the 3 key items, the 3 resources.
- NPCs: the Broker, Mara Voss, CLERK-7, Old Brannoc, the modern clerk, the fantasy scribe.
- Story and quest: "The Quiet Ledger" pitch and clues.
- Roll tables: breach schedule, patrol gaps, camera gaps, exit chase events.

## Open

- Review the three map skins: base map (Modern), Marrow Grid (Sci-fi), and Marrowhold (Fantasy).
- Licence check before shipping any generated text or art (W6).
