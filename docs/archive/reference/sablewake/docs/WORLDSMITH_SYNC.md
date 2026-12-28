# Worldsmith Sync — Sablewake

**Status: synced.** Account: `JasonJames` (worldsmith.io). Date: 2026-12-23.

Worldsmith folder: **Sablewake** (`6b2bd26cb14e42e43f1ea84f`), with 11 subfolders.

Note: Worldsmith has no plain file upload. Every creation is a rich-text document (boxes). The Scrapyard Circuit design doc is saved as a Worldsmith document in `Sablewake/11 Design Docs`, built from `docs/SCRAPYARD_CIRCUIT.md`.

## Generators (23 of 23 done)

| # | Generator | Folder | Title | Status | Worldsmith doc id |
|---|---|---|---|---|---|
| 1 | World | Sablewake/01 World Overview | Sablewake — Island City Overview | done | `6b2bd3482a5ddb2982b112ff` |
| 2 | Maps | Sablewake/02 Maps | Sablewake — City and Bridges Map | done | `6b2bd6aa2a5ddb2982b11332` |
| 3 | Maps | Sablewake/02 Maps | Meridian Square — Street Level | done | `6b2bd6dc2a5ddb2982b11337` |
| 4 | Maps | Sablewake/02 Maps | Neon Row — Street Level | done | `6b2bd6f82a5ddb2982b11341` |
| 5 | Maps | Sablewake/02 Maps | Foundry Docks — Street Level | done | `6b2bd7172a5ddb2982b11348` |
| 6 | Maps | Sablewake/02 Maps | Rustline Mecha Bay — Street Level | done | `6b2bd7342a5ddb2982b1134d` |
| 7 | Maps | Sablewake/02 Maps | Sablewake — Road and Metrolink Diagram | done | `6b2bd7502a5ddb2982b11355` |
| 8 | Group | Sablewake/03 Groups & Factions | The Chrome Jackals | done | `6b2bd5352a5ddb2982b1130a` |
| 9 | Group | Sablewake/03 Groups & Factions | The Tideborn | done | `6b2bd54b2a5ddb2982b11310` |
| 10 | Group | Sablewake/03 Groups & Factions | The Tally (Player Crew) | done | `6b2bd5702a5ddb2982b11313` |
| 11 | Calendar | Sablewake/04 Calendar | Sablewake 2089 Calendar of Events | done | `6b2bd58e2a5ddb2982b11318` |
| 12 | Encounter | Sablewake/05 Encounters | Sablewake Gang Flashpoints | done | `6b2bd6162a5ddb2982b11324` |
| 13 | Quest | Sablewake/06 Quests & Story | The Fourth Crate | done | `6b2bd6242a5ddb2982b11327` |
| 14 | NPC | Sablewake/08 NPCs | Sablewake NPCs — Decision Makers | done | `6b2bd6292a5ddb2982b1132a` |
| 15 | NPC | Sablewake/08 NPCs | Sablewake NPCs — Street Level | done | `6b2bd62f2a5ddb2982b1132d` |
| 16 | Shop | Sablewake/09 Shops | Neon Row Shops and Nightlife | done | `6b2bd6f02a5ddb2982b1133e` |
| 17 | Shop | Sablewake/09 Shops | The Nine: Fuel, Liquor and Dispensaries | done | `6b2bd73a2a5ddb2982b11350` |
| 18 | Shop | Sablewake/09 Shops | Foundry and Glasswater Shops | done | `6b2bd77c2a5ddb2982b1135a` |
| 19 | Shop | Sablewake/09 Shops | Sablewake Services and Necessities | done | `6b2bd7d62a5ddb2982b1135d` |
| 20 | Story | Sablewake/06 Quests & Story | Sablewake — Story and Rumors | done | `6b2bd80a2a5ddb2982b11365` |
| 21 | Session | Sablewake/07 Sessions | Session 1 — Last Train to Rustline | done | `6b2bd83b2a5ddb2982b11368` |
| 22 | Treasure | Sablewake/10 Loot & Tables | Neural Core Crate and Gang Loot | done | `6b2bd8552a5ddb2982b1136b` |
| 23 | Roll Table | Sablewake/10 Loot & Tables | Nightlife Rumors Table | done | `6b2bd8642a5ddb2982b1136e` |

## Maps (6 of 6 done)

| # | Title | Worldsmith doc id | Local PNG |
|---|---|---|---|
| 2 | Sablewake — City and Bridges Map | `6b2bd6aa2a5ddb2982b11332` | `docs/maps/worldsmith/02-sablewake-city-bridges-map.png` |
| 3 | Meridian Square — Street Level | `6b2bd6dc2a5ddb2982b11337` | `docs/maps/worldsmith/03-meridian-square-street.png` |
| 4 | Neon Row — Street Level | `6b2bd6f82a5ddb2982b11341` | `docs/maps/worldsmith/04-neon-row-street.png` |
| 5 | Foundry Docks — Street Level | `6b2bd7172a5ddb2982b11348` | `docs/maps/worldsmith/05-foundry-docks-street.png` |
| 6 | Rustline Mecha Bay — Street Level | `6b2bd7342a5ddb2982b1134d` | `docs/maps/worldsmith/06-rustline-mecha-bay.png` |
| 7 | Sablewake — Road and Metrolink Diagram | `6b2bd7502a5ddb2982b11355` | `docs/maps/worldsmith/07-sablewake-roads-metro.png` |

## Documents

| Title | Folder | Source | Worldsmith doc id | Saved copy |
|---|---|---|---|---|
| Scrapyard Circuit — Game and Raid Design | Sablewake/11 Design Docs | `docs/SCRAPYARD_CIRCUIT.md` | `6b2bd7de2a5ddb2982b11360` | `worldsmith/items/scrapyard-circuit/content.md` |

## Local output

- `worldsmith/items/<key>/` — one folder per Worldsmith item: `meta.json`, `prompt.txt`, `completion.json`, `worldsmith-doc.json`, `content.md`.
- `worldsmith/plan.json` — all 23 items marked `done` with Worldsmith doc ids.
- `worldsmith/folders.json` — Worldsmith folder ids, including `11 Design Docs`.
- `docs/maps/worldsmith/` — 6 map PNGs exported from the Worldsmith map generator (same 6 maps as the Worldsmith `02 Maps` folder).

## How the sync works

1. Text generators run through `POST https://api.worldsmith.io/api/content/generate` with the saved Worldsmith session; the completion JSON is converted to Worldsmith box items and saved with `POST https://www.worldsmith.io/api/content`.
2. Maps run in the Worldsmith map generator UI (Generate, Save As New). Each saved map is renamed to its title and moved to `02 Maps` with `PUT /api/folder/move-item`.
3. Generated items are filed into their subfolders with `POST /api/folder/add-item/:folderId`.
4. Map PNGs are captured from the rendered map canvas in the generator and saved to `docs/maps/worldsmith/`.
