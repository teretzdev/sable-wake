# 03 — Breach map

One city, three layers. Same layout, same street names, new meaning.

- **Modern:** Grayhaven
- **Sci-fi:** Neon Grid
- **Fantasy:** Marrowhold

## Rough layout (not to scale)

```
                          [L8 Harbor Light]
   [L2 Grand Central Tower]        [L3 The Docks]

              [L5 Market] -- [L1 Old Bridge]

   [L4 The Vault]        [L7 The Glasshouse]

                    [L6 The Undercroft] (under all)
```

## The 8 landmarks

| ID | Landmark | Modern | Sci-fi | Fantasy | Main use |
|---|---|---|---|---|---|
| L1 | Old Bridge | Road bridge | Skybridge | Stone arch | Main crossing, hand-offs |
| L2 | Grand Central Tower | Office tower | Data spire | Wizard spire | Vertical content, top-floor gates |
| L3 | The Docks | Cargo docks | Drone docks | Airship docks | Smuggling, timed gates |
| L4 | The Vault | Bank | Data vault | Guild treasury | High-value loot, keyed gates |
| L5 | Market | Night market | Synth market | Bazaar | Breacher shops, meeting point |
| L6 | The Undercroft | Subway and sewers | Server tunnels | Catacombs | Low, dark routes, unstable gates |
| L7 | The Glasshouse | City park and greenhouse | Bio dome | Enchanted grove | Calm spot, healing, unstable gate |
| L8 | Harbor Light | Lighthouse | Signal tower | Watchtower | Far edge, views, timed gate |

## The 12 breaches

Legend: **M** = Modern, **S** = Sci-fi, **F** = Fantasy.

| ID | Landmark | Link | Type | How it opens | Gear needed |
|---|---|---|---|---|---|
| B01 | Old Bridge (L1) | M ↔ S | Timed | Every 12 min; open 90 s | Stabilizer |
| B02 | The Vault (L4) | M ↔ F | Keyed | Modern key card; recharges in 10 min | Key card + stabilizer |
| B03 | The Docks (L3) | M ↔ F | Timed | Every 20 min; open 2 min | Stabilizer |
| B04 | Grand Central Tower roof (L2) | M ↔ S | Timed | Every 30 min; open 60 s | Stabilizer |
| B05 | The Undercroft, server hall (L6) | M ↔ S | Keyed | Sci-fi cipher; recharges in 10 min | Cipher + stabilizer |
| B06 | The Docks, pier 4 (L3) | S ↔ F | Keyed | Fantasy rune; recharges in 10 min | Rune + stabilizer |
| B07 | Market back alley (L5) | M ↔ S | Unstable | Always open. Hazard: cold static. | Stabilizer + thermal coat |
| B08 | The Glasshouse (L7) | M ↔ F | Unstable | Always open. Hazard: rune heat. | Stabilizer + rune ward |
| B09 | The Undercroft, old line (L6) | M ↔ F | Unstable | Always open. Hazard: glass dust. | Stabilizer + filter mask |
| B10 | Harbor Light top (L8) | S ↔ F | Timed | Every 15 min; open 45 s | Stabilizer |
| B11 | Market cellar (L5) | M ↔ S | Crew | Three anchors (one per zone); open 3 min | 3 anchors + stabilizer each |
| B12 | The Vault, deep door (L4) | All three ↔ The Crossing | Crew | Three anchors; story unlock | 3 anchors + stabilizer + 1 ward each |

## Mix check

- Timed: 4 (B01, B03, B04, B10)
- Keyed: 3 (B02, B05, B06)
- Unstable: 3 (B07, B08, B09)
- Crew: 2 (B11, B12)

## Key cycle

Each zone holds the key to a door in another zone. This forces travel.

| Key item | Found in | Opens | Source |
|---|---|---|---|
| Modern key card | Modern | B02 (Vault, M ↔ F) | Vault security office, or a job reward |
| Sci-fi cipher | Sci-fi | B05 (Undercroft steel room, M ↔ S) | Tower data core, or a job reward |
| Fantasy rune | Fantasy | B06 (Docks pier 4, S ↔ F) | Guild ledger, or a job reward |

## Breach schedule (first pass)

| Gate | Every | Window | First window |
|---|---|---|---|
| B01 | 12 min | 90 s | 00:00 |
| B03 | 20 min | 2 min | 00:06 |
| B04 | 30 min | 60 s | 00:12 |
| B10 | 15 min | 45 s | 00:09 |

The start times are set so a 3-player party can chain hand-offs: B01, then B03, then B10. **Guess:** tune the clock in the test.

## What is fixed, what is not

- **Fixed (decision):** 8 landmarks, 12 breaches, the 4 types, and the key cycle.
- **Can change:** names, exact times, counts, and spot choices.
- **Blocked later:** gates can close after story events. The map still stays readable.
