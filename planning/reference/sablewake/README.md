# Sablewake — cyberpunk island city (reference copy)

Reference only. Not part of the Breachline build. Do not import these files into `src/` or `public/` until a merge decision says "port" and the licence is settled.

## Source

- Chat: `Sablewake — cyberpunk island city, GLB, Worldsmith sync, Scrapyard Circuit` (thread `b23831e86f64296d9beac1ea`). No `WS - ` or `1 - ` prefix.
- Repo: `teretzdev/sablewake` (public, only branch `main`). Data/docs were fetched at `92a9f5f`; the README here is from `main` @ `42ffe3f` (now points to the Drive zip). Commit `42ffe3f` changed only the README; the chat export is unchanged.
- Full bundle: Google Drive file `sablewake-handoff.zip`, https://drive.google.com/file/d/16kUXt8siOMGNoQcfbIvC5XAZVLOFQNdx/view (folder: https://drive.google.com/drive/folders/1FzRSV6nScWqm1jWeQvkAh7fy1i7q3R_D). Downloaded without login on Dec 23, 2026: 16,840,139 bytes, SHA-256 `e01869db312c1a1de6ba992b87289ac18c4e2cfe6cf40c006576af5448cb0923` matched the published hash. Archive: 243 entries, 201 files; zip test passed. The zip leaves out `node_modules/`, `dist/`, `.git/`, the duplicate `assets/fonts/` and the duplicate `output/Sablewake.glb`.
- Worldsmith: account `JasonJames`, folder `Sablewake` (`6b2bd26cb14e42e43f1ea84f`), 11 subfolders, 30 docs (23 generators, 6 maps, 1 document).
- Intake: `planning/chats/sablewake/` (reply, full conversation export, manifest).

## What is here (126 files, 1.47 MB, plus this README)

Curated from GitHub and the Drive zip to stay under the 2 MB rule:

- `UPSTREAM-README.md` — repo README at `main` @ `42ffe3f` (where the files are, Drive zip link, must-keep names and rules, build commands, gaps).
- `data/city.json` (16,781), `data/lore.json` (17,392), `data/sites.json` (15,646; 49 sites in the file, reply says 50).
- `docs/WORLDSMITH_SYNC.md` (5,228), `worldsmith/plan.json` (21,253), `worldsmith/folders.json` (631).
- `docs/CITY_PLAN.md` (44,185; 471 lines) — city plan: 7 districts, sites, factions, mecha law, metro, events.
- `docs/SCRAPYARD_CIRCUIT.md` (100,769; 1,392 lines) — the user-supplied Scrapyard Circuit game and raid design.
- `docs/maps/sablewake-city-map.png` (282,253) and `docs/maps/sablewake-roads-metro.png` (158,451) — two of the 9 hand-drawn plan maps.
- `index.html` (6,766), `src/main.js` (35,600), `src/style.css` (22,681) — the Vite + Three.js viewer.
- `public/scene.json` (10,072) — city scene data for the viewer.
- `scripts/` (14 files, 287,818) — `build_city.py`, `build_env.py`, `build_sites.py`, `city_context.py`, `glb_core.py`, `make_docs.py`, `make_maps.py`, `sites_civic.py`, `sites_common.py`, `sites_foundry.py`, `sites_retail.py`, `textures.py`, `ws_client.js`, `ws_collect.py`.
- `worldsmith/plan.json` and `worldsmith/folders.json` (see above), `worldsmith/prompts/` (23 prompt text files, 15,264), `worldsmith/items/<key>/` (24 item folders; `content.md`, `meta.json`, `prompt.txt`; 71 files, 490,508 bytes — `scrapyard-circuit` has no `prompt.txt`, its `content.md` is the 1,392-line Scrapyard design).
- `package.json` (488), `requirements.txt` (13), `.gitignore` (83).

## What is not here (still in the Drive zip / on GitHub)

- `public/models/Sablewake.glb` — city model, 17,007,660 bytes (123,752 triangles, 77 nodes, 203 materials). Over the 2 MB rule.
- `public/fonts/` — Orbitron.ttf (38,576), Rajdhani-Bold.ttf (400,680), Rajdhani-SemiBold.ttf (390,340), ShareTechMono.ttf (43,272); SIL Open Font License (872,868 bytes total).
- 7 more hand-drawn plan maps in `docs/maps/` (foundry-docks-street, glasswater-street, meridian-square-street, neon-row-street, rustline-mecha-bay, the-stack-street, undertow-street; 73–142 KB each) and 6 Worldsmith maps in `docs/maps/worldsmith/` (637×590; 88–152 KB each).
- `output/view-*.png` — 6 viewer screenshots (view-square 985,665; view-foundry 954,750; view-overview 828,420; view-mecha 816,081; view-redline 770,150; view-neon 768,441).
- The rest of `worldsmith/items/` (3,972,819 bytes total): `worldsmith-doc.json` and `completion.json` per item were not copied (for example `scrapyard-circuit/worldsmith-doc.json` is 331,043 bytes).
- `public/data/` (49,825; copies of city, lore and sites), `package-lock.json` (26,903).
- The zip's own older text copies: `README.md` (8,027, before the zip link was added), `docs/HANDOFF_CONVERSATION.md` (13,059), `data/sites.json` (15,652), `public/data/sites.json`, `worldsmith/plan.json` (22,956). This copy follows GitHub `main` for those files; the conversations match ours. Re-extract from the zip if you need the exact zip versions.

## Must-keep names and rules

- **Sablewake, 2089.** Districts: Meridian Core, Neon Row, The Stack, Foundry Flats, Glasswater, Undertow, Rustline Yard.
- **Chrome Jackals** (Vex Alder, The Kennel) vs **Tideborn** (Nyx Marlow, The Anchor). Player crew **The Tally** at Warehouse 13, 13 Quay Street.
- **Mecha law:** mechs are banned in town without a Class-M license (**Municipal Code 44-B**). Checkpoint barrier arms and a scanner arch guard the Rustline checkpoint. A license needs a sponsor, a full chassis scan, 30 days of review, insurance and a 4,000-credit fee (fines from 1,500). Civilians park at **Rustline Mecha Bay** (pads P1–P6) and ride the Metrolink or walk through the Mecha License Checkpoint.
- **The Nine** — fuel, liquor and dispensary sites.
- **Quest:** "The Fourth Crate" / "The Sablewake Split". A cargo sub with six crates of military-grade neural cores sank off Foundry Docks; one crate is missing; a crate stencil points to Warehouse 13. **Bogey-9**; **Tidefall Festival**, Sep 30.
- **Palette:** `#070b14` `#13e0ff` `#ff2e88` `#ffb020` `#9dff5a` `#7a5cff` `#ff6a3d`.
- **Bridges:** Eastgate Causeway, Tideway Bridge, Metrolink Rail Span.
- **Metro:** Sablewake Metro Authority (SMA); 2 lines (Cyan Loop with 6 stations + Causeway Spur); 7 stations listed; fares 2.50 credits, 6-credit day pass, free with Class-M mecha parking validation.

## How to run (from the full Drive zip folder)

```bash
npm ci
npm run dev            # viewer on port 3000 (vite --host 0.0.0.0 --port 3000)
npm run build          # reply says this passed
python3 -m venv .venv && .venv/bin/pip install -r requirements.txt
.venv/bin/python scripts/build_city.py   # rebuilds public/models/Sablewake.glb
```

## Licence

No LICENSE file in the repo; no licence stated in the tracked files. The README says the fonts are under the SIL Open Font License (Google Fonts) and everything else was generated in this chat. The Scrapyard Circuit design doc is user-supplied. Reference only.

## Gaps and risks from the reply

- Worldsmith maps are unprompted procedural floorplans; use `docs/maps/*.png` (hand-drawn) for real layouts.
- The Scrapyard Worldsmith doc was not viewed in the editor.
- `data/sites.json` has 49 sites; the reply says 50. Check this before using the count.
- The zip has 201 files in 243 archive entries; the reply calls it "243 files".
- The zip intentionally leaves out `node_modules/`, `dist/`, `.git/`, the duplicate `assets/fonts/` and the duplicate `output/Sablewake.glb` (same model as `public/models/Sablewake.glb`). The original local folder is not available in this workspace.

## Open decision

See `planning/18-merge-decisions.md`, section 6: whether Sablewake (city data, GLB/viewer, maps, Scrapyard design) belongs in Breachline and whether this chat counts in the merge at all (the title has no `WS - ` / `1 - ` prefix). The bundle is now fetched; nothing was ported.
