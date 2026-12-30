# Sci-Fi Frontier catalog + Salvage Union chassis 3D viewer — reference copy

Reference only. Not part of the Sable-Wake Unity build. Do not copy this code or art into
`Assets/`, `src/` or `public/` without a merge decision and a licence review.

## Source

- Chat: `Sci-Fi Frontier Catalog + Salvage Union Mechs`, thread `5b82d81f78d2af66d231e644`.
- Older handoff of the same viewer: thread `62b283d4aa459d893f12f156`, serviced by the preview site.
- GitHub repo: `teretzdev/sci-fi-frontier-and-salvage-union-handoff` @ `main` (partial; large files
  not committed there).
- Full 51-chassis viewer and its 51 illustrations: `salvage-union-mechs-handoff.zip` (12,538,332
  bytes) from
  https://salvage-union-mechs-41c7cb-preview.freebuff.site/files/salvage-union-mechs-handoff.zip.
- Full Sci-Fi Frontier catalog: public site https://sci-fi-frontier-catalog-5hh7d3-preview.freebuff.site
  and public ZIP
  https://sci-fi-frontier-catalog-5hh7d3-preview.freebuff.site/files/sci-fi-frontier-catalog.zip
  (14,888,325 bytes, SHA-256 `b015d2e0cb9112522eff1de274f2e52651423626b532dcbbf71fdef252aab50b`,
  87 files).
- Collected: 2026-12-30; catalog ZIP pulled 2026-12-30.

## What is here (102 files, about 18 MB)

- `salvage-union-mechs/` — 51-chassis viewer code and docs from the ZIP (7 files):
  - `site/` — `index.html`, `app.js`, `data.js`, `mech.js`, `style.css`. Three.js 0.160.0 loads
    from unpkg, so the page needs internet.
  - `HANDOFF.md` — handoff for chat `62b283d4aa459d893f12f156` (51 chassis).
  - `build_data.py` — makes `data.js` from the Salvage Union SRD API data; it reads
    `/tmp/chassis.json`, which is not here.
- `sci-fi-frontier-catalog/` — full catalog from the public ZIP (87 files):
  - `index.html`, `styles.css`, `app.js` — static viewer. `index.html` is the live page with the
    "Download full ZIP" button and footer link; both point to the public ZIP URL.
  - `README.md`, `CATALOG.md` (660 entries), `CONVERSATION.md`.
  - `data/catalog.json`, `data/catalog.js`, 45 `data/parts/*.json` source files.
  - `assets/images/P01.jpg` to `P33.jpg` — 33 reference plates.
  - `scripts/build_catalog.mjs` — merge, validate and export script.
- `github-handoff-repo/` — the GitHub repo snapshot on 2026-12-30 (7 files): the combined
  `HANDOFF.md` (53 chassis state, refreshed with the public catalog links), `CONVERSATION.md`,
  `.gitignore`, and `salvage-union-mechs/site/` with the newer partial snapshot. In that snapshot
  `app.js` is base64 text, `data.js` is a 75-byte stub and `mech.js` is missing. It does not run.

## Public links

- Sci-Fi catalog viewer: https://sci-fi-frontier-catalog-5hh7d3-preview.freebuff.site
- Sci-Fi catalog ZIP: https://sci-fi-frontier-catalog-5hh7d3-preview.freebuff.site/files/sci-fi-frontier-catalog.zip
- Salvage Union 51-chassis viewer: https://salvage-union-mechs-41c7cb-preview.freebuff.site/
- Salvage Union 51-chassis ZIP: https://salvage-union-mechs-41c7cb-preview.freebuff.site/files/salvage-union-mechs-handoff.zip

## Official illustrations (links only)

The 51 Salvage Union illustrations are official art, © Leyline Press. They were removed from
this repo on 2026-12-30 (decision row 90). They stay on the preview site until Leyline Press
agrees to more. Do not commit them, and do not put them in the game.

- One illustration: `https://salvage-union-mechs-41c7cb-preview.freebuff.site/art/<slug>.webp`
  (example: https://salvage-union-mechs-41c7cb-preview.freebuff.site/art/mule.webp).
  Slugs are the `slug` values in `salvage-union-mechs/site/data.js`.
- Contact sheets: https://salvage-union-mechs-41c7cb-preview.freebuff.site/art/sheets/sheet1.png
  to `sheet5.png`.

## What is not here

- Salvage Union 53-chassis code: the full `data.js`, `mech.js` and `app.js` with the two new
  chassis (Strider, Raptor) and the `gunpod` gear. The GitHub copy is incomplete (see above).
  The preview site serves the 51-chassis state.
- `shots/` (review screenshots) — local only in the other chat folder.

## How to run

Sci-Fi catalog (works offline from `file://`; no server needed):

```bash
# open in a browser
docs/reference/sci-fi-frontier-salvage-union/sci-fi-frontier-catalog/index.html
```

Or serve it:

```bash
cd docs/reference/sci-fi-frontier-salvage-union/sci-fi-frontier-catalog
python -m http.server 8000
```

Salvage Union 51-chassis viewer:

```bash
cd docs/reference/sci-fi-frontier-salvage-union/salvage-union-mechs/site
python -m http.server 8000
```

Then open `http://localhost:8000/`. Internet access is needed for three.js from unpkg.

## Checks

- Catalog ZIP: downloaded 14,888,325 bytes, HTTP 200, SHA-256 matches the published copy above,
  87 files, 33 images, 45 part files, `catalog.json` has 660 entries.
- `node --check` on `app.js` and `scripts/build_catalog.mjs`: pass. Earlier checks on
  `mech.js`, `data.js` and the 51-chassis `app.js`: pass.
- Not opened in a browser from this copy; the 53-chassis snapshot is not runnable.

## Rights

- Salvage Union rules and chassis text: Salvage Union SRD, © Leyline Press, under the Salvage
  Union Open Game Licence 1.0b. Keep the attribution if any of it is reused.
- The 51 Salvage Union illustrations are official illustrations © Leyline Press. Only links
  stay in this repo. Ask Leyline Press before you publish the art or add it back. See T51.
- Polygon Sci-Fi Frontier catalog: unofficial fan reference. Original art belongs to Synty
  Studios. The 33 plate JPGs are local copies of the reference plates and stay reference only.
  Do not ship them in the game. See T51.
