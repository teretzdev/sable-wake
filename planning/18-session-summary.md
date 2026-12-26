# 18 — Session summary: lab work, Capers 1–2, Suspicion, back doors, Room Dial Lock

Status: done on branch `freebuff/ws-mad-scientist-lair-with-interdimensional-capers` (commit `4c9f56a`); copied into the merge working tree on Dec 23, 2026. Date: Dec 22, 2026.

This file sums up the work done in this chat on the Hinge lab. The work follows the ranked plan: pacing fixes, Caper 2, Suspicion, then back doors and the Room Dial Lock. Steps 5–9 are still open.

## 1. What was added

### Step 1 — Pacing fixes (from `17-proposed-fixes-open-findings.md`)

- `planning/15-solo-tune-capers-1-3.md`: the Suspicion row is corrected (item 14b).
- Day 1 now starts at **30:00** (`state.elapsed = 30`), not 00:00 (item 16).
- The Wait button at a shop offers two waits:
  - **Next storm window** (`nextStormWindow` in `src/game/clock.ts`).
  - **Next dusk** (`nextDusk` in `src/game/clock.ts`).
- `src/ui/shop.ts` and `src/main.ts` hold the new Wait buttons and actions.

### Step 2 — Caper 2: The Family Recipe

- `CaperDef` in `src/data/lab.ts` gained `tagline`, `markerTag`, `doneLine`, and `rewardLine`, so each caper draws its own Map Room board and job markers.
- Caper 2 jobs (all at Glasshouse Green):
  - Modern: pour the Night Jar and cut Marrow Bloom.
  - Sci-fi: start the jammer and turn the bio-core crank.
  - Fantasy: swap the relic vial and collect alms.
- Prep happens when the Doctor plans Caper 2 at the Map Room table (no Bench room yet):
  - Uses copper wire + the Kestrel static voucher from Caper 1 to build the Null Choir jammer.
  - A clone fills the Night Jar with 1 storm charge (one empty jar is used).
  - If a part is missing, the table gives the reason and the caper does not start.
- Rewards on finish: Marrow Tonic recipe, 3 tonic bottles, the three-part Kestrel patent (3 / 3), and the **Glasshouse Shed** and **Market Cellar** back doors.
- The Modern job logs the sweet answer to the gardener's child: no Suspicion, no Applause (item 8).
- Marrow Tonic (shop section "Marrow Tonic"):
  - Brew 3 bottles for 30 local money.
  - Sell 1 bottle for 20 local money in any layer.
  - The 10th bottle sold or given, in any layer, hums the Doctor's laugh. Auditor Halden Vex hears it through her Kestrel monitoring contract (Caper 4 hook).
  - Constants in `src/data/shops.ts`: `TONIC_BATCH = 3`, `TONIC_BATCH_COST = 30`, `TONIC_PRICE = 20`, `TONIC_HUM_AT = 10`.
- Map Room caper board and cover board redraw when the state changes.

### Step 3 — Suspicion (the cover meter)

- One track per layer, 0–6. Constants in `src/data/lab.ts`: `SUSPICION_MAX = 6`, `CHARITY_COST = 60`, `suspicionTitle(n)`.
- Titles:

| Pips | Title |
|---|---|
| 0–1 | Saint |
| 2 | Whispers |
| 3 | Watched |
| 4 | Warrant talk |
| 5 | One step from a raid |
| 6 | Raid! |

- **Whispers (2+):** when the Doctor enters that layer during an active caper, a local asks a question and the Doctor answers in his public face. This happens once per caper per layer. Log only for now.
- **Loud caper (4+):** a job with Applause in a layer at Warrant talk adds +1 Suspicion.
- **Watched (3):** the first earned back door in that layer is watched; using it adds +1 Suspicion.
- **Warrant talk (4+):** every earned back door in that layer is watched; using one adds +1 Suspicion.
- **Charity day:** a shop button spends 60 local money or 3 Marrow Tonic bottles to lower Suspicion in that layer by 1.
- **Raid (6):** a log warning only. The Raid encounter (prompt 14) is not playable yet.
- HUD shows one Suspicion line (M / S / F) and the worst title.

### Step 4 — Back doors and the Room Dial Lock

**Back doors (H5)**

- `BACK_DOORS` in `src/data/lab.ts` lists 8 tags with one town spot each: Docks, Glasshouse Shed, Market Cellar, Vault Tunnel, Tower Lift, Harbor Lamp Room, Undercroft Chapel, Old Bridge Alcove. All 8 spots pass `canStand`.
- Caper 1 now gives the **Docks** tag. Caper 2 gives **Glasshouse Shed** and **Market Cellar**.
- A Back Doors door is on the north-west diagonal wall of the Hinge Hall (brass plate shows the selected tag and layer).
- At the door, **E** cycles through the earned tags. Walking into the doorway takes the Doctor to that tag's spot in the layer set on the Room Dial (`state.dialZone`).
- HUD "Hinge doors" list adds a Back Doors row; the Hall prompt shows the selected tag.
- No town map marker: back doors stay hidden, as H5 says.

**Room Dial Lock (prompt 12, planning/13)**

- The dial pedestal has three socket orbs: copper wire (Modern, amber), coolant cell (Sci-fi, cyan), mana dust (Fantasy, gold). Three phase keys lie on the Hall floor in the same colours.
- **Load sockets:** stand at the Room Dial in the Hall and press **R**. It takes 1 of each resource from the bag (10 local money in its own layer's shop).
- **Turn keys:** with all three sockets loaded, stand at the Hinge front in a layer and press **R** to turn that layer's phase key. The first turn starts a **30-second** clock.
- **Win:** all three keys turned within 30 s. The lock opens, the plaque line is spoken ("No one gets downstairs until all three agree on the same moment."), and the deep passage below the Hall is marked open. The Vault Tunnel and Harbor Lamp Room tags light up once they are earned (Capers 3 and 5).
- **Lose:** a late key resets all three keys, starts a **2 game minute** cooldown, and adds +1 Suspicion in the layer of the last turned key.
- HUD adds a "Dial Lock" row (sockets x / 3, keys x / 3, timer or cooldown, selected back door).
- Prompts show the lock status at the dial and the `R — Turn the … phase key` hint at the Hinge front.

## 2. Controls added

| Key | Where | What it does |
|---|---|---|
| **E** | Hall back door | Pick the next earned back-door tag |
| **R** | At the Room Dial in the Hall | Load the next missing socket resource |
| **R** | At the Hinge front in a layer | Turn that layer's phase key |

Existing controls stay the same: E interact, F hand-off, WASD move, mouse drag camera, wheel zoom.

## 3. Files changed

| File | Changes |
|---|---|
| `planning/15-solo-tune-capers-1-3.md` | Suspicion row correction; caper notes. |
| `src/data/lab.ts` | Caper 2, `CaperDef` fields, Suspicion constants, `BACK_DOORS`, lock constants and socket list. |
| `src/data/shops.ts` | Marrow Tonic constants. |
| `src/game/clock.ts` | `nextStormWindow`, `nextDusk`. |
| `src/scene/hinge.ts` | Hall back door with dynamic board, socket orbs, floor phase keys, `setBackDoor`, `setLock`. |
| `src/scene/lab.ts` | Map Room board and cover board draw from live state; job markers carry the caper tag. |
| `src/ui/shop.ts` | Marrow Tonic section, Cover/Suspicion section, Wait buttons; new view-model fields. |
| `src/main.ts` | State fields, caper and tonic logic, Suspicion logic, back-door travel, Room Dial Lock logic, prompts, HUD rows, key `R`, dev hook. |
| `planning/18-session-summary.md` | This file. |

## 4. Checks run

- `npm run build` passes (tsc strict + vite build).
- Browser smoke test on the dev server (`127.0.0.1:5199`) with the `window.__breachline` dev hook:
  - Caper 1 → Caper 2 handoff, prep consumption (copper wire, voucher, 1 jar), Caper 2 loot.
  - Tonic sell and brew, 10th-bottle hum log.
  - Shop Marrow Tonic section and sell button.
  - Whisper log on zone entry, loud-caper +1, Raid log at 6, charity day −1 for 60 money.
  - Back door tags from Capers 1 and 2, tag cycle, travel to tag spot in the dial layer; doorway trigger check; all 8 spots pass `canStand`.
  - Lock sockets loaded from the bag; first key starts the 30 s clock; late key resets, cools 2 game minutes, and adds +1 Suspicion; solve after cooldown with three keys across layers.
  - No console errors.
- Not checked: no manual walk-through of the Hall visuals (new back door, board, sockets, phase keys were not viewed); no full playthrough from Day 1; no test of the game on mobile or with audio.

## 5. Not done yet (ranked steps 5–9)

1. Step 5 — other monsters: only the Stitched Colossus exists (Theatre vat). The Gloaming, Drowned Gentleman, Iron Bride, and Uncle Cerebrum are not built.
2. Step 6 — Capers 3–6: The Iron Bride, The Ghost in Ward Nine, The Patron Saint of Lost Things, The Three-Faced Trial. Only Capers 1 and 2 exist.
3. Step 7 — WorldSmith batch 2 and licence.
4. Step 8 — real network multiplayer (the game still uses a same-browser two-tab BroadcastChannel link).
5. Step 9 — audio, minimap, labels, mobile polish.
6. Also open: the Raid at Suspicion 6 is a log warning only; only 4 of the 12 lab rooms exist (Hall, Map Room, Theatre, and the front); the Bench and other rooms are not built.

## 6. Dev hook for tests (dev builds only)

`window.__breachline` exposes `state`, `player`, `tick(seconds)`, `canStand`, `hinge`, and `lab`. New in this session:

- `lab.backDoor.cycle()`, `lab.backDoor.travel(tag)`, `lab.backDoor.list()`
- `lab.lock.load()`, `lab.lock.turn()`, `lab.lock.action()`, `lab.lock.prompt()`, `lab.lock.sockets()`, `lab.lock.keys()`
- `lab.backDoorWorld`, `lab.backDoorInside`
