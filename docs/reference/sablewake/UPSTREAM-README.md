# Sablewake — Cyberpunk Island City (handoff kit)

> The city that never sleeps, because the tide won't let it.

Small-to-medium cyberpunk island city, year 2089: a plan, a Worldsmith generator set and maps, a 3D GLB model, and a Three.js viewer. Built for a merged game that joins every "WS - ..." and "1 - ..." chat into ONE game.

## Where the files are

- **GitHub repo:** https://github.com/teretzdev/sablewake (public, branch `main`) — README, full chat export, Worldsmith sync report, city data JSON (`data/`), generator plan (`worldsmith/plan.json`), folder ids, requirements, package.json.
- **Google Drive folder "Sablewake Handoff":** https://drive.google.com/drive/folders/1FzRSV6nScWqm1jWeQvkAh7fy1i7q3R_D (anyone with the link) — README, the chat export, and the full bundle `sablewake-handoff.zip` (16.8 MB, 243 files, no login needed: https://drive.google.com/file/d/16kUXt8siOMGNoQcfbIvC5XAZVLOFQNdx/view).
- **Workspace copy:** `/workspace/chats/b23831e86f64296d9beac1ea` — the working folder. Everything marked "Drive zip + local" below is in `sablewake-handoff.zip` on Drive and in this folder. The zip leaves out `node_modules/`, `dist/`, `.git/`, the duplicate `assets/fonts/` and `output/Sablewake.glb` (same as `public/models/Sablewake.glb`).

| Path | What it is | Where |
|---|---|---|
| `README.md` | This file | GitHub + Drive + local |
| `docs/HANDOFF_CONVERSATION.md` | Full chat export (all user messages, assistant replies, key tool results) | GitHub + Drive + local |
| `docs/CITY_PLAN.md` | City plan: 7 districts, sites, factions, mecha law, metro, events | Drive zip + local |
| `data/city.json`, `data/lore.json`, `data/sites.json` | Machine-readable city data (also in `public/data/`) | GitHub + local |
| `docs/SCRAPYARD_CIRCUIT.md` | Scrapyard Circuit — Game and Raid Design (user-supplied, 1,392 lines) | Drive zip + local |
| `docs/WORLDSMITH_SYNC.md` | Worldsmith sync report: folder, 23 generator docs, 6 maps, 1 document | GitHub + local |
| `worldsmith/plan.json`, `worldsmith/folders.json` | 23 generator prompts + Worldsmith doc ids; folder ids | GitHub + local |
| `worldsmith/items/<key>/` | 24 saved Worldsmith items: `content.md`, `worldsmith-doc.json`, `meta.json`, `prompt.txt`, `completion.json` | Drive zip + local |
| `docs/maps/*.png` | 9 hand-drawn plan maps (city, roads + metro, 7 street maps) | Drive zip + local |
| `docs/maps/worldsmith/*.png` | 6 map PNGs from the Worldsmith map generator (637×590) | Drive zip + local |
| `public/models/Sablewake.glb` | City model: 123,752 triangles, 77 nodes, 203 materials, ~17 MB | Drive zip + local (rebuildable) |
| `index.html`, `src/`, `public/` | Three.js viewer (orbit, day/night, bloom, district views, site panel, events) | Drive zip + local |
| `scripts/` | Python builders for the GLB, maps and docs; `ws_client.js` / `ws_collect.py` for Worldsmith | Drive zip + local |
| `output/view-*.png` | Viewer screenshots (overview, square, neon, mecha, foundry, redline) | Drive zip + local |
| `assets/fonts/`, `public/fonts/` | Orbitron, Rajdhani, Share Tech Mono (SIL Open Font License) | `public/fonts/` in zip; both local |

## Must-keep names and rules

- City **Sablewake**, year **2089**; tagline above.
- 7 districts: **Meridian Core** (civic), **Neon Row** (nightlife), **The Stack** (towers), **Foundry Flats** (docks, Warehouse 13), **Glasswater** (corporate marina), **Undertow** (night market, canals), **Rustline Yard** (mecha bay outside city limits).
- Gangs: **Chrome Jackals** (leader Vex Alder, HQ The Kennel, 88 Neon Row, yellow/chrome/black) vs **Tideborn** (leader Nyx Marlow, HQ The Anchor, 4 Dockside Walk, teal/coral/navy).
- Player crew: **The Tally**, base **Warehouse 13**, 13 Quay Street, Foundry Flats (three loading bays, mech-height freight door, hidden armory).
- **Mecha law:** mechs are banned in town without a Class-M license (**Municipal Code 44-B**). Civilians park at **Rustline Mecha Bay** (pads P1–P6) and ride the Metrolink or walk through the Mecha License Checkpoint.
- **The Nine** (fuel/liquor/dispensary): Ember 24 Fuel, Redline Gas & Charge, Last Stop Fuel; QuayMart Liquor (burned in the gang war), Salt & Sin Liquor, Blackwater Bottle Shop; Green Hour Dispensary, Cloud Nine Dispensary, Ninth Leaf Dispensary.
- Core quest **"The Fourth Crate"** / **The Sablewake Split**: a cargo sub with six crates of military-grade neural cores sank off Foundry Docks; one crate is missing; the crew has the manifest, not the crate; the crate is in a sealed Tideborn skiff at the bottom of the Foundry slip; Old Brass knows; cores can wake **Bogey-9**, a dormant defense frame in Rustline Yard.
- Flashpoint: **Tidefall Festival**, Sep 30, Meridian Square. Opening session: **"Last Train to Rustline"**.
- Bridges: Eastgate Causeway (east, road), Tideway Bridge (southwest, road), Metrolink Rail Span (west, rail).
- Metrolink: **Cyan Loop** (Stack Central, Neon Row, Glasswater, Undertow, Foundry Flats, Meridian Exchange) + **Causeway Spur** (Neon Row → Causeway Gate).

## Key data

- 50 named sites, 46 filler blocks, 18 NPCs (Mara Voss, Juno Vale, Vex Alder, Nyx Marlow, Elias Wren, Rina Sato, Kaito Moreno, Mama Osei, Doc Kwan, Old Brass, Tink Okafor, Bram Holt, Lila Chen, Silas Grey, Sister Halo, Ezra Flint, Nia Quill, Rook Calloway), 9 threats, 22 dated events + 4 weekly events, 8 rumors, a d12 nightlife rumors table.
- Worldsmith: folder `Sablewake` (11 subfolders), 23 generator docs, 6 maps, Scrapyard Circuit doc — every doc id is in `docs/WORLDSMITH_SYNC.md`.
- Palette: `#070b14` `#13e0ff` `#ff2e88` `#ffb020` `#9dff5a` `#7a5cff` `#ff6a3d`.
- **Scrapyard Circuit** (`docs/SCRAPYARD_CIRCUIT.md`): scavenge parts → build a mech → win the arena; three loops (Junkyard, Raid 18 min / 1 fuel cell, Arena ladder: Junkyard Bouts, Circuit, Prime Circuit, Championship); keep the 14-step structure and Phase A/B/C gates.

## How to run or build

```bash
npm ci                                   # three 0.188.0 + vite 8.4.5
npm run dev                              # Vite on 0.0.0.0:3000 -> viewer
npm run build                            # production bundle in dist/
python3 -m venv .venv && .venv/bin/pip install -r requirements.txt   # numpy + pillow
.venv/bin/python scripts/build_city.py   # rewrites output/Sablewake.glb, public/models/Sablewake.glb, public/scene.json
.venv/bin/python scripts/make_maps.py    # rewrites docs/maps/*.png
.venv/bin/python scripts/make_docs.py    # rewrites docs/CITY_PLAN.md
```

The GitHub copy holds only the text/data subset. Download `sablewake-handoff.zip` from the Drive folder (or copy the workspace folder) to get the code, GLB, maps and fonts, then run the commands above inside it.

## What to pull into the merged game

- City data: `data/city.json` (districts, factions, mecha law, bridges, metro), `data/sites.json` (50 sites with coordinates, sizes, descriptions), `data/lore.json` (18 NPCs, 9 threats, 22 events, weekly events, necessities, rumors).
- The GLB model and viewer if the merged game shows the city in 3D: `public/models/Sablewake.glb`, `src/main.js`, `public/scene.json`.
- The 24 Worldsmith item texts as quest/shop/NPC/lore content: `worldsmith/items/<key>/content.md`.
- The Scrapyard Circuit design if the merged game uses its mech arena loop: `docs/SCRAPYARD_CIRCUIT.md`.

## Gaps and risks

- GitHub has only the text/docs/data subset. Code, GLB, maps, fonts, doc JSONs and the Scrapyard design are in `sablewake-handoff.zip` on Drive (and in `/workspace/chats/b23831e86f64296d9beac1ea`). The zip was uploaded through the Drive web page because the Drive upload tool could not read a local file.
- GitHub Actions did not run on this account (jobs failed with no runner), so a workflow import could not be used. Google Drive upload from a URL worked only for direct URLs (GitHub raw); temporary file hosts returned HTML pages to Drive.
- Worldsmith map generator is client-side procedural floorplans with no prompt field. Its 6 maps are generic room maps; use `docs/maps/*.png` for the real layout.
- The 6 PNGs in `docs/maps/worldsmith/` are canvas captures at 637×590, because the Worldsmith Download button failed ("Network Error").
- The Scrapyard Circuit Worldsmith doc was not viewed inside the Worldsmith editor.
- `scripts/build_city.py` needs numpy + Pillow (see `requirements.txt`); `.venv` is not in the repo.
- Fonts: Orbitron, Rajdhani and Share Tech Mono are under the SIL Open Font License (Google Fonts). Everything else was generated in this chat.
- Worldsmith docs live in the user's `JasonJames` account; item ids are in `docs/WORLDSMITH_SYNC.md` and `worldsmith/plan.json`.
