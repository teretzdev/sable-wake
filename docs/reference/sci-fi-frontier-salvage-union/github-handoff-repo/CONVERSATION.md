# Conversation log — Polygon Sci-Fi Frontier Regeneration Catalog

Date: 2026-12-29

## Objective

Build an unofficial regeneration catalog for the 33 images on the Synty Store page for POLYGON Sci-Fi Frontier. Each entry has a long regeneration prompt, must-have details, palette, avoid list and tags.

Source gallery: https://syntystore.com/products/polygon-sci-fi-frontier

## What was built

- Static viewer: `index.html`, `styles.css`, `app.js`.
- Full text catalog: `CATALOG.md`.
- Data: `data/catalog.json`, `data/catalog.js`, `data/parts/*.json` (45 source files).
- Reference plates: `assets/images/P01.jpg` … `P33.jpg`.
- Build script: `scripts/build_catalog.mjs`.
- Package: `dist/sci-fi-frontier-catalog.zip`.

## Counts (v1.2)

- 33 plates (scene renders, character posters, decal sheet, vehicle sheet, building sheets, environment sheet, prop sheet)
- 627 individual asset targets
- 660 total catalog entries
- 8 categories: scenes 22, characters 94, vehicles 77, weapons 77, buildings 87, environment 83, props 117, decals 103

## Versions

- v1.0: plates plus observed assets.
- v1.1: 50 more observed assets (PR-28…PR-40, DX-15…DX-27, WP-21…WP-26, VH-22…VH-26, CH-37…CH-41, BL-32…BL-35, EN-29…EN-32).
- v1.2: 400 more assets. Most are extrapolations beyond the 33 plates. They reuse a plate as a style reference, but the asset is not observed in that plate.

## Notes

- Prompts only approximate the Synty look. Original art belongs to Synty Studios. This catalog is unofficial.
- The viewer works offline from `file://` (for example on a `D:` drive). It uses `data/catalog.js`.
- To rebuild after editing `data/parts/`: `node scripts/build_catalog.mjs`.
- Preview (owner view): https://sbi6upvfe2-3000.agent37.app

## Wording fix (this pass)

README, CATALOG.md intro and the build script said every asset is observed in the plates. That is not true for the v1.2 entries. The wording now marks the v1.2 entries as extrapolations.
