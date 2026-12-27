# WorldSmith draft rooms — reference copy

Reference only. Not part of the Breachline build. Do not import these files into `src/` or `public/` until a merge decision says "port" and the licence is settled.

## Source

- Chat: `WorldSmith draft-room handoff` (no `WS - ` or `1 - ` prefix; the chat did not read the WS/1 threads).
- Repo: `teretzdev/dungeon-town` (public) @ commit `bcd050bdaf69675c8998e83edc09e6beebf1aeb4` (the handoff's reference commit).
- Branch `freebuff/post-apocalyptic-arena-settlement-build` is still at `bcd050b`. Branch `main` has since moved to `453545c` (other workstream commits after the handoff); `bcd050b` is an ancestor on `main` through merge `b7fc223`.
- Intake: `planning/chats/worldsmith-draft-rooms/` (reply, session log, manifest).

## What is here (83 files, about 894 KB, plus this README)

- `src/` — 37 files. The integration files named in the reply: `newLevelBuild.js`, `showground.js`, `expansion.js`, `motion.js`, `main.js`. Also `newLevel.js`, `newLevelPage.js`, `newLevel.css`, `worldsmith.js`, `levelData.js`, `buildScene.js`, and the other park modules at that commit.
- `worldsmith/` — 37 files: `parts.json`, `ATTRACTIONS.md`, `sessions/riverwatch-big-top-key.md`, 33 generator notes under `generators/`, `README.md`, `maps/README.md`.
- `test/` — `mapWall.test.js`, `plan.test.js`.
- `tools/` — `generated-output.mjs`, `worldsmith.mjs`.
- `package.json`, `package-lock.json`, `vite.config.js`, `new-level.html`, `index.html`.

## What is not here

- `shots/` (24 screenshots, 37 MB) and `scratch/` (265 files, 39.5 MB) — stay on GitHub.
- `worldsmith/maps/riverwatch-scrapring-klown-keep-run.png` (610 KB) — stays on GitHub.
- The rest of the repo: Blender/Python scripts, `assets/`, the top-level `README.md`, `SESSION-LOG.md`, `docs/`.
- The doc artifact summary `/#artifact=01a2a034-300d-73cb-b994-0ab200affe2f` — it is a chat artifact, not a repo file.

## How to run (from a full copy of the repo)

```bash
npm install
npm run dev            # home page and /new-level.html
npm test
npx vite build
npm run worldsmith     # regenerate the WorldSmith copies
```

## Rules from the chat (keep if ported)

- Do not delete, move or replace park parts. Draft status stays `draft-unapproved`.
- Motion is opt-in: `buildShowTent(..., { motion })` and `buildTeacupShop(..., { motion })`. Only the draft level passes `motion`, so the park stays still.
- Unique animated node names: `big-top-key`, `big-top-pennant`, `teacup-klown-0`, `teacup-klown-1`.
- Visual style: dark carnival park, neon blacklight, klowns, strange-scale props.

## Key data

- `FOCUS = { aim: 6.6, side: 2.5, maxOut: 40 }`.
- `roomViews()`: `edgeR = extentAlong(r, ux, uz) - 0.6`; `dist = clamp(edgeR + 20, 14, min(clear - 4, 40))`; `up = aim + dist * 0.3`.
- Key spin `{ turns: 1 }`; teacup klown spin `{ turns: ±1, phase: hi * 1.6 }`; pennant flap `{ phase: 0.4, amp: 0.38, lift: 0.1, rate: 12 }`.
- `LOOP_SECONDS = 24`. Big-top key sign at `SX = KX + 2.1`, `SZ = KZ + 0.6`, width 3.8, posts `SX ± 1.5`.
- Rooms 3, 4, 5 and 8 use motion. Room 4 yaw `0`; room 8 `face: 0`.

## Known gaps

- The big-top pennant is hidden behind the scene board from the room camera; it shows only from the overview.
- The park page was not opened after pass 3 (it should be unchanged because it passes no `motion`).
- Tests and build passed before the final commit; they were not re-run after it.

## Licence

No LICENSE file in the repo; GitHub reports no licence. Reference only.

## Open decision

See `planning/18-merge-decisions.md`, section 6: whether this draft-room work belongs in Breachline or stays reference only, and whether the chat belongs in the merge at all (no `WS - ` or `1 - ` prefix).
