# Salvage Union — play table

A crawler hub and real-time Salvage Union fights in one full screen, plus the two
3D scenes that share this repo: the Union Walker site and the Riverwatch
crushed-car ramparts.

## Run it

```
npm ci
npm run dev      # http://localhost:3000
npm test         # rules engine tests (vitest)
npm run build    # typecheck + production build
```

## Layout

- `src/engine/` — the rules engine. Pure, no React, seedable.
- `src/ui/`, `src/world/`, `src/three/` — the game screens and the 3D battle.
- `vendor/walker-src/` — the Union Walker site. Open `index.html`; the legs are
  in `vendor/walker-src/src/crawler.js`. It reads three from `vendor/three`.
- `vendor/riverwatch/` — the Riverwatch salvage scene, moved here from the old
  repo root so the game could keep it. It has its own `index.html`,
  `package.json`, `export.html` and `src/`; run `npm install` in that folder to
  view it.
- `files/` — the dungeon-town renders and GLB exports. `files/index.html` is the
  gallery, `files/level-3d.html` the model viewer. The build copies this folder
  to `dist/files/`, so a production build ships both pages and their assets.
- The Blender scripts (`blender_town.py`, `statue_*.py`, `town_*.py`, …) build
  and render the town diorama. `assets/LeePerrySmith.glb` is the head scan.

## Rules and licence

The game follows the Salvage Union quickstart with the OGL 1.0b. The attribution
stays in the game footer. No Leyline artwork or logos are used. All graphics are
made in code; the audio is generated too.

## Source of truth

GitHub, `teretzdev/dungeon-town`, branch `freebuff/aaf759821fc893c1cc62798d`.
Each chat works in its own copy on its own branch. A change is not part of the
project until it is pushed.
