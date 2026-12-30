# Handoff — Salvage Union Chassis 3D viewer

Everything for this project lives in one folder:

`/workspace/chats/62b283d4aa459d893f12f156`

## 1. Conversation

- User asked for a browser 3D viewer of all 51 Salvage Union chassis, based on the official illustrations.
- The viewer was built as a plain web page (no build step, no packages). Each model is generated in code from a hand-written profile for that chassis.
- Later the user asked for better proportions, more armour detail and more distinct silhouettes per maker. This was done in `mech.js`.
- Then the user asked for more layered plating, panel seams and mechanical parts on all models, mostly torsos and shoulders. This was done on all 51 models. Fixed parts are merged per material to keep the page light.
- On December 29, 2026 a "Download all as .zip" button was added to the chassis list. It packs all 51 `.glb` models into one zip file named `salvage-union-chassis-glb.zip`.
- On December 29, 2026 the project was published as a public static site (Freebuff Sites) so other talks can fetch it by URL. See section 3.

## 2. Task list

- Done: all 51 chassis as 3D models, gallery view, focus view, info panel, single `.glb` download.
- Done: extra armour detail on all torsos, shoulders, arms and legs.
- Done: one zip with all 51 `.glb` files.
- Open: only 13 models were checked up close (Colossus, Bobcat, Trooper, Mule, Forge, Scrapper, Paladin, Ravager, Photon, Shaitan, Goliath, Carrier, Iron Wyrm). The other 38 were checked to build and export, not by eye.
- Suggested next task: review the other models up close against `art/`, and fix any weak spots.

## 3. Public links (no repo)

There is no git remote. Instead the whole project is published as a public website on Freebuff Sites:

- Viewer (open in a browser): https://salvage-union-mechs-41c7cb-preview.freebuff.site/
- Handoff note (raw text): https://salvage-union-mechs-41c7cb-preview.freebuff.site/HANDOFF.md
- Everything in one zip (12 MB): https://salvage-union-mechs-41c7cb-preview.freebuff.site/files/salvage-union-mechs-handoff.zip
- Model code: https://salvage-union-mechs-41c7cb-preview.freebuff.site/mech.js
- Viewer code: https://salvage-union-mechs-41c7cb-preview.freebuff.site/app.js
- Chassis data: https://salvage-union-mechs-41c7cb-preview.freebuff.site/data.js
- Styles: https://salvage-union-mechs-41c7cb-preview.freebuff.site/style.css
- Page: https://salvage-union-mechs-41c7cb-preview.freebuff.site/index.html
- Data builder script: https://salvage-union-mechs-41c7cb-preview.freebuff.site/build_data.py
- Official illustration for one chassis: `https://salvage-union-mechs-41c7cb-preview.freebuff.site/art/<slug>.webp` (for example https://salvage-union-mechs-41c7cb-preview.freebuff.site/art/mule.webp)
- Art contact sheets: `https://salvage-union-mechs-41c7cb-preview.freebuff.site/art/sheets/sheet1.png` to `sheet5.png`

The preview site is public but is the preview copy. A production copy at https://salvage-union-mechs-41c7cb.freebuff.site/ is made only after the user approves.

- Site id: `374868d7-a038-429b-ab22-19d6635b550e` (saved in `site-id.txt`).
- Deploy manifest: `deploy.json`; Worker file: `sites-worker.js`; site files: `public/`.
- Workspace copy: the folder is on branch `freebuff/62b283d4aa459d893f12f156` (worktree gitdir `/workspace/repo.git/worktrees/62b283d4aa459d893f12f156`). Nothing is committed.

## 4. Resources

Site files (serve this folder):

The workspace folder is `/workspace/chats/62b283d4aa459d893f12f156`. Paths below are absolute.

- `/workspace/chats/62b283d4aa459d893f12f156/site/index.html` — page and import map (three.js 0.160.0 from unpkg).
- `/workspace/chats/62b283d4aa459d893f12f156/site/app.js` — gallery, focus view, info panel, single `.glb` export, zip download.
- `/workspace/chats/62b283d4aa459d893f12f156/site/mech.js` — all model code: helpers, torso builders, shoulders, arms, legs, rigs, materials, `buildMech()`.
- `/workspace/chats/62b283d4aa459d893f12f156/site/data.js` — the 51 chassis records (name, slug, stats, ability, source).
- `/workspace/chats/62b283d4aa459d893f12f156/site/style.css` — styling.

Reference material:

- `/workspace/chats/62b283d4aa459d893f12f156/art/` — 51 official illustrations, one per chassis, named `<slug>.webp`.
- `/workspace/chats/62b283d4aa459d893f12f156/art/sheets/sheet1.png` to `sheet5.png` — contact sheets of the art.
- `/workspace/chats/62b283d4aa459d893f12f156/shots/` — screenshots from review. Useful ones: `a1-gallery.png`, `a3-colossus.png`, `a3-bobcat.png`, `a3-trooper.png`, `a3-mule.png`, `a4-forge.png`, `a4-scrapper.png`, `a4-paladin.png`, `a4-ravager.png`, `a6-photon.png`, `a6-shaitan.png`, `a7-goliath.png`, `a7-carrier.png`, `a7-iron-wyrm.png`, `dl-all-button.png`.
- `/workspace/chats/62b283d4aa459d893f12f156/build_data.py` — script that made `data.js` from the SRD API data (it reads `/tmp/chassis.json`, which is not kept).

Run the site locally:

```
cd /workspace/chats/62b283d4aa459d893f12f156/site
python3 -m http.server 3000 --bind 0.0.0.0
```

Then open `http://localhost:3000/`. The page also needs internet access to load three.js from unpkg.

Published copy: https://salvage-union-mechs-41c7cb-preview.freebuff.site/ (see section 3).

Testing notes:

- Check the syntax of `mech.js` or `app.js` with `node --input-type=module --check < <file>`.
- In a browser, import `mech.js` again with a fresh query string to build all 51 models and check `errs`.
- `mergeStatic(g, spinners)` merges fixed parts per material. Keep animated parts (spinners, pulsing crystals, drone pods) out of the merge.
- The zip writer is inside `app.js` (`crc32`, `makeZip`, `downloadAll`). It stores files without compression.
- A full zip run in the slow test browser took about 5 minutes and gave a 70.6 MB zip with 51 valid `.glb` entries.

What was checked: all 51 models build with no errors. The gallery lists all 51. A single Colossus `.glb` exported and read back valid. The zip download ran to the end and held 51 different `.glb` files, each with the correct `glTF` version 2 header. The button shows at the top of the left list.

What was not checked: the models were not opened in a separate 3D program, and 38 models were not reviewed by eye.

Rights: the official illustrations belong to Leyline Press. Credits are in the page footer. Ask Leyline Press before publishing the site with the art.

## 5. Chat id

- Chat id: `62b283d4aa459d893f12f156`
- Old preview tab id (not reusable): `31E7E4487D0EE55F9F46A6BE8D54D372`
