# 08 — WorldSmith plan

We will use **worldsmith.io** to generate early maps, stories, items, shops, and NPCs.
It is a tabletop RPG tool (built around D&D 5e), not a video game tool. So we use its output as **raw material**, then rewrite it for Breachline rules.

## What WorldSmith gives us

From its generator list: Maps, Map Library, World, NPC, Shop, Magic Item, Monster, Encounter, Puzzle, Trap, Treasure, Quest, Story, Session, Deity, Mount, Familiar, Roll Table, Species, Class, Feat, Calendar. It also has a campaign manager and a map editor. Sources: https://www.worldsmith.io/generator and https://www.worldsmith.io/about

## Use map: need → generator

| Breachline need | WorldSmith generator | What to feed in "Custom note" | What we rewrite |
|---|---|---|---|
| City district layout | Maps | "One city, 3 layers: modern port city, sci-fi spire city, fantasy guild city. Same streets. 8 landmarks: old bridge, central tower, docks, vault, market, undercroft, glasshouse, lighthouse." | Keep the street shapes. Make 3 skins of one base map. |
| The Vault (3 layers) | Maps / Map Library | "Bank vault turned data vault turned guild treasury. Same walls. Three doors." | One base, three skins. |
| Zone look and lore | World | "Modern Grayhaven, Sci-fi Neon Grid, Fantasy Marrowhold. Same place, three layers. Breaches link them." | Cut 5e races and magic rules. Keep tone, names, and tensions. |
| Keeper Mara Voss, CLERK-7, Old Brannoc | NPC | Short traits: "ex-engineer, dry, busy"; "polite machine, lists"; "slow alchemist, asks questions". | Write our own dialogue lines. |
| Breacher shops | Shop | "Hardware store selling breach gear: stabilizers, gate finders, wards, anchors, key copies." One per zone. | Fit the stock table in `04-breacher-shops.md`. Do not keep 5e gold prices. |
| Gear items | Magic Item | "Stabilizer: lets you cross a breach. Gate finder: shows next window. Ward: protects from one hazard. Anchor: opens crew gates in a set of three." | Keep name and look. Write our own function and price. |
| Zone enemies | Monster | "Police vs security bots vs guards. Same job in three skins. Mirrored stats." | Convert to our mirrored slots. Do not copy 5e stat blocks. |
| Lock puzzles | Puzzle / Trap | "Three locks in three layers. Turn within 30 s. Each needs a resource from another zone." | Convert to the heist rules. |
| Mission text | Story / Quest | "A three-part ledger split across three layers of one vault. Party of three splits by zone." | Rewrite to the brief in `07-mission-brief.md`. |
| Patrol gaps, camera loops, shop stock rotation | Roll Table | "6 patrol gaps; camera loop every 20 s; speed of chase events." | Put the numbers in a data sheet. |
| Payouts and loot | Treasure | "Small heist loot: cash, a data core, a guild contract." | Use our three currencies and prices. |

## Prompts to paste (first pass)

**World note:**
> One city with three layers. Modern: a grey port city called Grayhaven. Sci-fi: the same city as a dark, neon, rain-soaked spire grid called the Neon Grid. Fantasy: the same city as a green-gold guild town with a stone keep called Marrowhold. Every street and landmark has the same shape in all three. Magic in the fantasy layer works by runes and wards. Technology in the sci-fi layer runs on cold static. The three layers are linked by breaches, and big events echo between layers.

**Shop note:**
> A breacher shop. It sells: stabilizers (cross a breach), gate finders (show the next window), zone wards (protect from one hazard), zone anchors (open a three-player gate), local consumables, and key copies for gates in other layers. Give it a name, a keeper, a look, and 8 stock items with short quirks. No gold prices.

**Item note:**
> A small wearable item called a Stabilizer. It lets a person cross between layers for a few seconds. Give it a name, a look, a quirk, and a short description in 40 words or less.

**Mission note:**
> A heist for 3 players, one in each layer of the same city. The goal is a three-part ledger in the same vault in all three layers. Each player opens one lock at the same time. The three vault rooms then join for 60 seconds. Give me the pitch, 3 NPCs, 3 clues, 3 lock items, and 3 twists.

## Workflow rules

- **W1.** Make one WorldSmith campaign called "Breachline". Keep all generated entries in it.
- **W2.** Rewrite every output in our own words before it goes into a design doc.
- **W3.** Keep a log in `planning/worldsmith-log.md`: what we generated, the prompt used, and where it went.
- **W4.** Ignore 5e-only parts: stat blocks, challenge ratings, spell slots, gold prices, feats, classes.
- **W5.** For maps: draw one base map, copy it three times, then reskin. Do not generate three different layouts.
- **W6.** Check the tool's licence before shipping any generated text or art in the game. Do not assume we can use it as-is.
- **W7.** Cost check: its blog lists plans under $5 a month. Confirm current pricing before we buy.

## First batch to generate

1. Maps: Grayhaven base map, then the Vault, Old Bridge, Market, Grand Central Tower.
2. Shops: Rift & Co., The Gateworks, The Threshold, with keepers.
3. Items: Phase Band, Stabilizer Suit, Ward Charm, Phase Watch, Breach Scanner, Riftglass, Filter Mask, Thermal Coat, Rune Ward, the 3 anchors, the 3 key items, the 3 resources.
4. NPCs: the Broker, Mara Voss, CLERK-7, Old Brannoc, the modern clerk, the fantasy scribe.
5. Story and quest: "The Quiet Ledger" pitch and clues.
6. Roll tables: breach schedule, patrol gaps, camera gaps, exit chase events.

## Batch 3 — the evil lab (10 generators, ran Dec 20, 2026)

This batch plans the villain mode "The Marrow Saint" (files 13 and 14). It uses the same campaign **Breachline** (W1).

| # | Generator | Prompt | Raw file | Status |
|---|---|---|---|---|
| 05 | World | `raw/prompts/05-world-the-hinge.md` | `raw/output/05-world-the-hinge.md` | Done |
| 06 | Dungeon | `raw/prompts/06-dungeon-the-hinge.md` | `raw/output/06-dungeon-the-hinge.md` (+ `.json`) | Done, thin (room list only) |
| 07 | Story | `raw/prompts/07-story-three-faced-saint.md` | `raw/output/07-story-three-faced-saint.md` (+ `.json`) | Done. Raw viewpoint is a hero party; flip it to the Doctor in our rewrite. |
| 08 | Quest | `raw/prompts/08-quest-the-three-faced-trial.md` | `raw/output/08-quest-the-three-faced-trial.md` (+ `.json`) | Done |
| 09 | NPC | `raw/prompts/09-npc-doctor-lazarus-marrow.md` | `raw/output/09-npc-doctor-lazarus-marrow.md` (+ `.json`) | Done. Drop 5e stats. |
| 10 | Monster | `raw/prompts/10-monster-stitched-colossus.md` | `raw/output/10-monster-stitched-colossus.md` (+ `.json`) | Done. Drop 5e stats. |
| 11 | Magic Item | `raw/prompts/11-magic-item-hinge-key.md` | `raw/output/11-magic-item-hinge-key.md` (+ `.json`) | Done |
| 12 | Puzzle | `raw/prompts/12-puzzle-room-dial-lock.md` | `raw/output/12-puzzle-room-dial-lock.md` (+ `.json`) | Done |
| 13 | Trap | `raw/prompts/13-trap-the-encore.md` | `raw/output/13-trap-the-encore.md` (+ `.json`) | Done |
| 14 | Encounter | `raw/prompts/14-encounter-raid-on-marrow-house.md` | `raw/output/14-encounter-raid-on-marrow-house.md` (+ `.json`) | Done |

- Settings for all 10: default fields, with the specific asks carried in the Custom note of each prompt. Full table in `worldsmith-log.md`.
- Maps stayed out of this batch. Maps only makes room-and-corridor layouts.
- Prompt files are numbered 05–14 so they do not collide with batch 1 prompts 01–04. The numbers match the raw output files.
- Rewrite: `13-evil-lab.md` (lab, rooms, rules, mechanics) and `14-capers.md` (six capers).
- Still open: licence check (W6); more Dungeon room detail if wanted; batch 2 above is still not run.
