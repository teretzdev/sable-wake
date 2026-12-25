CHAT: Sablewake — cyberpunk island city, GLB, Worldsmith sync, Scrapyard Circuit
THREAD: b23831e86f64296d9beac1ea
ONE LINE: Sablewake, a 2089 cyberpunk island city: city plan and data, 23 Worldsmith generators and 6 maps, a 17 MB GLB city model with a Three.js viewer, and the user's Scrapyard Circuit design doc.
STATUS: working build

CONVERSATION EXPORT:
- Link: https://github.com/teretzdev/sablewake/blob/main/docs/HANDOFF_CONVERSATION.md
- Format: md
- Covers: 2026-12-23 04:56 UTC to 16:25 UTC
- Includes attachments or tool output? yes (key tool output and decisions; the pasted Scrapyard doc is saved as `docs/SCRAPYARD_CIRCUIT.md`)

WHAT THIS CHAT MADE (3 bullets max)
- Sablewake city kit: 7 districts, 50 sites, 18 NPCs, 9 threats, 22 events, bridges, Metro, mecha bay; data in `data/city.json`, `data/lore.json`, `data/sites.json`.
- 3D city: `public/models/Sablewake.glb` (123,752 triangles) and Vite + Three.js viewer (`index.html`, `src/main.js`); `npm run build` passed.
- Worldsmith: folder `Sablewake` with 11 subfolders, 23 generator docs, 6 maps, and the Scrapyard Circuit doc; saved copies in `worldsmith/items/`, maps in `docs/maps/worldsmith/`.

MUST-KEEP (names, ideas, numbers, rules, or look that the merged game must keep)
- Sablewake, 2089. Districts: Meridian Core, Neon Row, The Stack, Foundry Flats, Glasswater, Undertow, Rustline Yard.
- Chrome Jackals (Vex Alder, The Kennel) vs Tideborn (Nyx Marlow, The Anchor). Player crew The Tally at Warehouse 13, 13 Quay Street.
- Mechs banned in town without a Class-M license (Municipal Code 44-B); civvies park at Rustline Mecha Bay (pads P1–P6).
- The Nine fuel/liquor/dispensary sites. Quest "The Fourth Crate" / "The Sablewake Split"; Bogey-9; Tidefall Festival, Sep 30.
- Palette: #070b14 #13e0ff #ff2e88 #ffb020 #9dff5a #7a5cff #ff6a3d.

KEY DATA (mechanics, formulas, content lists, or design values worth copying)
- `data/city.json`: districts with bounds, gangs, mecha rules (license 4,000 credits; fines from 1,500), 3 bridges, Cyan Loop (6 stations) + Causeway Spur, fares.
- `data/sites.json`: 50 sites with x/z/w/d/h and text. `data/lore.json`: 18 NPCs, 9 threats, 22 dated + 4 weekly events, 8 rumors.
- `worldsmith/plan.json`: all 23 prompts and doc ids. `docs/WORLDSMITH_SYNC.md`: doc ids for all 30 items.

ASSETS (for each: type, name, where it is, a picture of it, and its licence if known)
- GitHub: https://github.com/teretzdev/sablewake @ main, commit 92a9f5f — `README.md`, `docs/HANDOFF_CONVERSATION.md`, `docs/WORLDSMITH_SYNC.md`, `data/`, `worldsmith/plan.json`, `worldsmith/folders.json`.
- Drive: https://drive.google.com/drive/folders/1FzRSV6nScWqm1jWeQvkAh7fy1i7q3R_D — `HANDOFF_CONVERSATION.md` and `README.md`.
- Style notes: neon cyan/magenta/amber on navy; GLB 17 MB; PNG maps 637×590 (Worldsmith) and plan maps in `docs/maps/`.

HOW TO RUN OR BUILD (exact commands; or "not code")
- `npm ci` then `npm run dev` (viewer on port 3000); `npm run build`; GLB rebuild: `python3 -m venv .venv && .venv/bin/pip install -r requirements.txt` then `.venv/bin/python scripts/build_city.py`.

WHAT TO PULL INTO THE MERGED GAME (what you want the build chat to take from your links)
- All of the GitHub files (city data, prompts, sync report, chat export). Copy the LOCAL ONLY folder for the GLB, viewer, scripts, maps, fonts, Worldsmith item texts and Scrapyard design.

GAPS / RISKS (broken, unfinished, private, out of date, or "LOCAL ONLY")
- GitHub Actions did not run on the account, and Drive could not take a zip from a temp host. So these are LOCAL ONLY at `/workspace/chats/b23831e86f64296d9beac1ea` (git commit 4b72aac, also zipped at `handoff/sablewake-handoff.zip`): `docs/CITY_PLAN.md`, `docs/SCRAPYARD_CIRCUIT.md`, `worldsmith/items/`, `scripts/`, `src/`, `public/`, `docs/maps/`, `output/view-*.png`, fonts.
- Worldsmith maps are unprompted procedural floorplans; use `docs/maps/*.png` for real layouts. Scrapyard Worldsmith doc was not viewed in the editor.
