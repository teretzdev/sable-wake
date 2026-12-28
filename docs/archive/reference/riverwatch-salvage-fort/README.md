# Riverwatch salvage fort — reference copy

Reference only. Not part of the Breachline build. Do not import these files into `src/` or `public/` until a merge decision says "port" and the licence is settled.

## Source

- Chat: `Riverwatch salvage fort — yard plan, gallery and level data` (thread `aaf759821fc893c1cc62798d`). No `WS - ` or `1 - ` prefix.
- Repo: `teretzdev/dungeon-town` (public) @ branch `freebuff/aaf759821fc893c1cc62798d`, commit `901ead31ce538ec5a71b040dbb65e9bad8ad974d` (merge of yard commit `07f8e22` onto `d1e4fcf`).
- Branch layout: the base moved 34 commits ahead, so the root app on this branch is the Salvage Union play table. Riverwatch sits under `vendor/riverwatch/` and the gallery stays in `files/`. `main` @ `453545c` does not have this work; the branch README names this branch as the source of truth for Riverwatch.
- Intake: `planning/chats/riverwatch-salvage-fort/` (reply, full session log, manifest).

## What is here (34 files, 1.05 MB, plus this README)

- `vendor/riverwatch/src/` — scene code: `yard.js` (the yard plan), `dressing.js` (variety set), `stronghold.js`, `warMachines.js`, `mapWall.js`, `props.js`, `carBale.js`, `main.js`, `buildScene.js`, `levelData.js`, `exportGlb.js`, `materials.js`, `motion.js`, `parts.js`, `textures.js`, `style.css`.
- `vendor/riverwatch/test/` — `yard.test.js`, `mapWall.test.js`.
- `vendor/riverwatch/index.html`, `export.html`, `package.json`.
- `UPSTREAM-README.md` — the Riverwatch README from `vendor/riverwatch/README.md` (plan, yard, gallery, run commands).
- `files/index.html` — the gallery page (first screen states what Riverwatch is; the two level JSON downloads are the primary action; sections: The fort → The war party → The level → Earlier work).
- `files/level-3d.html` — the model viewer page that loads both GLBs (registers `MeshoptDecoder`).
- `files/riverwatch-level.json`, `files/riverwatch-warparty-level.json` — level data.
- `files/riverwatch-{junkyard,warparty}-*.webp` — 8 WebP stills, 1280×960, q90, 889,354 bytes total.

## What is not here

- The 2 GLBs: `files/riverwatch-junkyard.glb` (832,104 bytes, sha256 `2f7680cf…`) and `files/riverwatch-warparty.glb` (957,968 bytes, sha256 `c49573ab…`). Together they are 1.79 MB and would push the copy over the 2 MB rule; they stay on GitHub. The gallery and viewer pages refer to them by name.
- The 8 source PNGs in `vendor/riverwatch/shots/` (about 9.2 MB); the smaller WebP copies are here.
- The play-table app at the branch root and the rest of `files/`.
- LOCAL ONLY: `node_modules/` under `/workspace/chats/aaf759821fc893c1cc62798d/vendor/riverwatch/` (ignored deps), and pre-existing unrelated workspace edits (`blender_*.py` → `blender/*.py`, `compare.py` deleted, old `files/*.png|jpg` deleted), uncommitted and untouched.

## Key data

- **Wall circuit:** drawn six-bastion star fort — north prow, two east bastions over the river, south bastion, west bastion on the high shoulder, north-west bastion. Five gates mid-curtain. About 440 m of wall in 46 corners on a raised pad inside a moat; plan view pinned north-up. Corners are metres in `ANCHORS` at the top of `src/mapWall.js`; `trace()` adds seeded kinks.
- **Yard plan (`src/yard.js`):** 4 m ring road inside the wall, a spur from every gate, one 6.2 m main street from the North Gate to a 22×16 m muster yard with the cairn at its middle. Four trade quarters: baled cars (NE), drums and tyres in racks (NW), works with open shed and cranes (SW), scrap heaps (SE). Stock sits on one 6.8×6.0 grid and never blocks a road.
- **Variety set (`src/dressing.js`):** chain-link fuel compound at x −14..−4, z −16..−7 (east gate at z −11, 3.2 m wide; concrete pad; 6 fuel drums; spare flamethrowers in the war variant only); 10 Jersey barriers on both street kerbs; works bunker 6.0×4.2×2.4 m at (−6, 16); muster pillbox 3.8×3.8×1.8 m at (15.2, 6).
- **Two scenes:** base stronghold, and `?variant=war` (a .50 cal on every round bastion, four gun trucks in two rows on the works apron, gun trucks across three gates, flamethrowers at the North Gate and Old Bridge, five cranes). The base scene is untouched by the variant.
- **Animation:** one clip `riverwatch-loop`, 24 s, `LoopRepeat` (flame flicker, crane slew, swinging bales). Viewer check: salvage scene 200 meshes, war scene 381 meshes; playback wraps (23.85 s → 0.35 s).
- **Level data:** `window.riverwatch.levelData` is the source object. Both JSONs carry `format, name, variant, units, groundY, wall, gates, yard, towers, objects, counts`, with `yard = { centre, muster, roads, zones, structures }`. Base: 5 gates, 9 towers, 12 objects. War: 5 gates, 9 towers, 46 objects. `export.html?level=1[&variant=war]` downloads it; `export.html?variant=war` exports the war GLB.
- **Shipped sizes:** GLBs 832,104 B and 957,968 B; JSONs 9,973 B and 14,689 B; 8 WebP stills 889,354 B total; stills WebP q90 1280×960.

## How to run (on a machine with the full branch checkout)

```bash
cd vendor/riverwatch
npm install && npm run dev      # port 3000
npm test                        # reply: 14 pass, 0 fail (13 yard, 1 mapWall)
npm run build                   # reply: exit 0 (pre-existing chunk-size warning only)
```

## Licence

No LICENSE file in `teretzdev/dungeon-town`. The reply says Riverwatch is made in-repo and has no separate asset licence. The branch root is the Salvage Union play table, under the Open Game Licence 1.0b (Leyline Press attribution and "Powered by Salvage" footer; see the `salvage-union-play-table` chat). Riverwatch itself is the project's own three.js scene. Reference only.

## Gaps and risks from the reply

- One-time `favicon.ico` 404 in the viewer (`files/level-3d.html` has no favicon link).
- `main` is not updated; the branch README names branch `freebuff/aaf759821fc893c1cc62798d` as the source of truth.
- Browser check of the viewer ran before the files moved into `vendor/riverwatch/` and was not re-run after the move. Tests and build ran in the merged location.
- Earlier build turns (2026-12-04 onward) are summarised in the session log; recorded user messages start 2026-12-09.

## Open decision

See `planning/18-merge-decisions.md`, section 6: whether the Riverwatch fort, its yard plan or the level-data export format belongs in Breachline (for example as a layer area or a fort level), whether this chat counts in the merge at all (the title has no `WS - ` / `1 - ` prefix), and how to treat the split across `dungeon-town` branches.
