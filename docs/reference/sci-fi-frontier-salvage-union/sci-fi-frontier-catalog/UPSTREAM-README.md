# Polygon Sci-Fi Frontier — Asset Regeneration Catalog

An unofficial reference catalog for the 33 images on the Synty Store page for **POLYGON Sci-Fi Frontier**. It gives long regeneration prompts for each full plate and for 627 individual asset targets. Plates and the v1.0/v1.1 assets are observed in the gallery images; the 400 assets added in v1.2 are extrapolations beyond those 33 plates.

Original art belongs to Synty Studios. This catalog is a fan reference only. The prompts help you approximate the look; they do not copy the original assets.

## Open the catalog

1. Extract this folder to `D:\\sci-fi-frontier-catalog` (or any folder you like).
2. Double-click `index.html`.
   - It opens in your browser directly from the folder. No server is needed.
   - No internet is needed. Web fonts are optional and fall back to system fonts.
3. For a plain text version, open `CATALOG.md`.

## Folder contents

| Path | What it is |
| --- | --- |
| `index.html`, `styles.css`, `app.js` | The static catalog viewer. |
| `CATALOG.md` | Full Markdown catalog with prompts, palettes, avoid lists and tags. |
| `data/catalog.json` | Full catalog data for tools and scripts. |
| `data/catalog.js` | Same data, preloaded so `index.html` works from `file://`. |
| `data/parts/*.json` | Source entries. Edit these, then rebuild. |
| `assets/images/P01.jpg` … `P33.jpg` | Local 2560 px copies of the 33 reference plates. |
| `scripts/build_catalog.mjs` | Merge, validate and export script. Needs Node.js. |

## Counts

- 33 plates (scene renders, character posters, decal sheet, vehicle sheet, building sheets, environment sheet, prop sheet)
- 627 individual asset targets
- 660 total catalog entries
- 8 categories: scenes, characters, vehicles, weapons, buildings, environment, props, decals

## Rebuild (optional)

If you edit a file in `data/parts/`, run this from the project folder:

```bash
node scripts/build_catalog.mjs
```

The script checks the JSON, writes `data/catalog.json`, `data/catalog.js` and `CATALOG.md`. Then reload `index.html` in your browser.

## Notes

- `index.html` uses `data/catalog.js` when present. If you delete that file, the page fetches `data/catalog.json` instead, which needs a local web server.
- To start a local server instead: `python -m http.server 8000`, then open `http://localhost:8000/`.
