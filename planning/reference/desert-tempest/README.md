# DesertTempest — reference copy

Reference only. Not part of the Breachline build. Do not import these files into `src/` or `public/` until a merge decision says "port" and the licence and credit are settled.

## Source

- Chat: `DesertTempest — WorldSmith desert region (72 entries, canon, run books, sessions 1–2)` (no `WS - ` or `1 - ` prefix; the chat did no WS/1 build work).
- Repo: `teretzdev/verdant-ai` (private) @ `master` commit `461b14a11dcbdddf2886acdab36a84e31113011d`.
- Same files in `teretzdev/convergence-arena` (private) @ `master` commit `e9db3f1dd236344d86c7cce81f0b0551638d4b07`, folder `VerdantAI/` (tree `53673503c73f216facfbfc15265060cbf0e8daea` in both).
- Intake: `planning/chats/desert-tempest/` (reply, full session log, manifest).

## What is here (about 3.4 MB)

- `data/raw/` — 72 WorldSmith entries (`01_…` to `72_…`, 3 waves) plus `_index.json`.
- `data/` — `README.md`, `world.md`, `canon.md`, `run-sheet.md` (8 legs), `race-night.md` (Tempest Cup), `site-sheets.md` (6 site cards), `session-01.md`, `session-01-handouts.md`, `session-02.md`, `session-02-handouts.md`.
- `data/desert-tempest.md` (readable guide) and `data/desert-tempest.json` (viewer data); `data/worldsmith-plan.json` and `.md` (the run sheet and generator fields).
- `data/source/` — `motorhog-subsystem.md` (short rules index), the extracted text of the Motorhog PDF, `maps.json`, `Info.txt`.
- `data/source/maps/` — the 8 labelled map images (webp, 2,019,760 bytes, 128 px per grid square). Pulled on Dec 23, 2026 from `teretzdev/convergence-arena` @ `e9db3f1` (folder `VerdantAI/data/DesertTempest/source/maps/`) with the connected GitHub app.
- `data/tools/` — `analyze.cjs`, `compile.cjs`, `build-viewer-data.cjs`, `run-all.cjs`, `README.md` (Node, no dependencies).
- `demo/` — viewer page `desert-tempest.html`, `.css`, `.js`.

## What is not here

- The Motorhog PDF itself. It is missing from the repo too; only the extracted text is here.
- `agent-signup/` (untracked, unrelated).

## Licence and credit

- No LICENSE file in either repo; GitHub reports no licence.
- The rules base is the **Motorhog Subsystem**: ORC License. Credit from the document: `Plogoroid Ancestry, Stellar Ballad, CHAOSANDMAGIC ©, written by Mario Erick Barrera, art by Veronica "@voryloop" Argüello`. Rules based on Pathfinder 2e (Paizo Inc.). Keep this credit on anything published from it.

## How to run (for the original layout)

From a `VerdantAI/`-style folder that holds `demo/`, `tools/`, and `data/DesertTempest/`. The maps are now in `data/source/maps/`; put this copy's `demo/`, `data/source/`, `data/tools/` and `data/` files together in that layout to run it.

```bash
node tools/serve.mjs 5173
# open http://127.0.0.1:5173/demo/desert-tempest.html
node data/DesertTempest/tools/run-all.cjs
```

## Content summary

- Region DesertTempest with 6 draft locations: `akkoro-oasis`, `battledream`, `festival`, `cavern-worm`, `sandwalkers`, `region` (open dunes). Festival and Battledream share one crater. Maps use 128 px per grid square.
- Fixed cast names from the 14 continuity fixes: Kessa Varn, Brakka D4, Sivra Venn, Vexa Torchwhistle.
- Draft only: locations, some session stats, and NPC names Ossa, Nine, Coop, Nasrin/Pip/Sef/Tamm; pay 30/25/50 gp.

## Note for Breachline

The content uses tabletop numbers (CR, AC, HP, DC, gp/pp) and a 5e-style race version. Breachline rules drop 5e numbers (rule W4) and use dollars, chips, and crowns. If any of this is ported, rewrite it as Breachline content. See `planning/18-merge-decisions.md`, section 6.
