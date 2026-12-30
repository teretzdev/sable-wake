# Sci-Fi Frontier catalog + Salvage Union chassis 3D viewer — reference copy

Reference only. Not part of the Sable-Wake Unity build. Do not copy this code or art into
`Assets/`, `src/` or `public/` without a merge decision and a licence review.

## Source

- Chat: `Sci-Fi Frontier Catalog + Salvage Union Mechs`, thread `5b82d81f78d2af66d231e644`.
- Older handoff of the same viewer: thread `62b283d4aa459d893f12f156`, served by the preview site.
- GitHub repo: `teretzdev/sci-fi-frontier-and-salvage-union-handoff` @ `main` (partial; large files
  not committed there).
- Full 51-chassis viewer: `salvage-union-mechs-handoff.zip` (12,538,332 bytes) from
  https://salvage-union-mechs-41c7cb-preview.freebuff.site/files/salvage-union-mechs-handoff.zip.
- Collected: 2026-12-30.

## What is here (16 files, about 0.3 MB)

- `salvage-union-mechs/` — 51-chassis viewer code and docs from the ZIP (7 files):
  - `site/` — `index.html`, `app.js`, `data.js`, `mech.js`, `style.css`. Three.js 0.160.0 loads
    from unpkg, so the page needs internet.
  - `HANDOFF.md` — handoff for chat `62b283d4aa459d893f12f156` (51 chassis).
  - `build_data.py` — makes `data.js` from the Salvage Union SRD API data; it reads
    `/tmp/chassis.json`, which is not here.
- `sci-fi-frontier-catalog/` — from the GitHub repo:
  - `UPSTREAM-README.md` — the catalog README.
  - `scripts/build_catalog.mjs` — merge, validate and export script for the catalog source entries.
- `github-handoff-repo/` — the GitHub repo as cloned (7 files): the combined `HANDOFF.md` (53
  chassis state), `CONVERSATION.md`, `.gitignore`, and `salvage-union-mechs/site/` with the newer
  partial snapshot. In that snapshot `app.js` is base64 text, `data.js` is a 75-byte stub and
  `mech.js` is missing. It does not run.

## Official illustrations (links only)

The 51 illustrations are official art, © Leyline Press. They were removed from this repo on
2026-12-30 (decision row 90). They stay on the preview site until Leyline Press agrees to more.
Do not commit them, and do not put them in the game.

- One illustration: `https://salvage-union-mechs-41c7cb-preview.freebuff.site/art/<slug>.webp`
  (example: https://salvage-union-mechs-41c7cb-preview.freebuff.site/art/mule.webp).
  Slugs are the `slug` values in `salvage-union-mechs/site/data.js`.
- Contact sheets: https://salvage-union-mechs-41c7cb-preview.freebuff.site/art/sheets/sheet1.png
  to `sheet5.png`.
- All 51 illustrations and the 51-chassis viewer in one zip:
  https://salvage-union-mechs-41c7cb-preview.freebuff.site/files/salvage-union-mechs-handoff.zip

## What is not here

- Sci-Fi Frontier catalog viewer and data: `index.html`, `app.js`, `styles.css`, `CATALOG.md`
  (925 KB, 660 entries), `data/catalog.json` (1.1 MB), `data/catalog.js`, `data/parts/*.json`
  (45 files), `assets/images/P01.jpg` to `P33.jpg`, and `dist/sci-fi-frontier-catalog.zip`
  (87 files, 14.9 MB). These are not in the GitHub repo. The preview site
  https://sbi6upvfe2-3000.agent37.app is owner-only, and the old workspace
  `/workspace/chats/5b82d81f78d2af66d231e644/` is not on this PC.
- Salvage Union 53-chassis code: the full `data.js`, `mech.js` and `app.js` with the two new
  chassis (Strider, Raptor) and the `gunpod` gear. The GitHub copy is incomplete (see above).
  The old preview site serves the 51-chassis state.
- `shots/` (review screenshots) — local only in the other chat folder.

## How to run the 51-chassis viewer

```bash
cd docs/reference/sci-fi-frontier-salvage-union/salvage-union-mechs/site
python -m http.server 8000
```

Then open `http://localhost:8000/`. Internet access is needed for three.js from unpkg.

## Checks

- `node --input-type=module --check` on `mech.js`, `app.js` and `data.js`: pass.
- `node --check scripts/build_catalog.mjs`: pass.
- Not run in a browser from this copy; the 53-chassis snapshot is not runnable.

## Rights

- Salvage Union rules and chassis text: Salvage Union SRD, © Leyline Press, under the Salvage
  Union Open Game Licence 1.0b. Keep the attribution if any of it is reused.
- The 51 illustrations are official illustrations © Leyline Press. Only links stay in this repo.
  Ask Leyline Press before you publish the art or add it back. See T51.
- Polygon Sci-Fi Frontier catalog: unofficial fan reference. Original art belongs to Synty
  Studios. Prompts help approximate the look; they do not copy the assets.
