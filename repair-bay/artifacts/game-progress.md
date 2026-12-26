# Repair Bay — progress note (director pass)

Updated: 26 Dec 2026. Project: `repair-bay/` (three.js r187 vendored, kit copy in `mech-kit/`).

## Intent and constraints

- The user asked to install https://github.com/majidmanzarpour/threejs-game-skills and then use
  `threejs-game-director` on this project.
- Constraints kept: kit files are read-only (not edited), art stays procedural (no downloaded models,
  images or audio), server stays on 127.0.0.1 (port 4181), single-page app with no bundler.

## Where the skills live

- Installed with the pack's own `install.sh --all --agents` into `~/.codex/skills`,
  `~/.claude/skills` and `~/.agents/skills` (10 skills each).
- Freebuff account skill library refused the upload: "This skill would take your library past its
  2.5 MB limit." No existing account skill was removed.

## Decisions made in this pass

- Added a real loop ("Shift Rush") instead of only restyling: pure rules in `src/shift-core.mjs`,
  HUD + 3D markers in `src/shift.mjs`, procedural WebAudio cues in `src/sfx.mjs`.
- Score: 100 × streak (×1..×5), +500 per order, −10 s and streak reset on a wrong fit or a needless
  cut-off, clock 2:00, grades S ≥ 45 s / A ≥ 25 s / B ≥ 10 s left.
- Orders are seeded (mulberry32); "Run shift again" restores the start spec and replays the seed.
- Order rows jump the racks to the part's group and page but do not reveal the item; the player still
  has to find and click the right part (list or 3D).
- Free play stays as it was (presets, reset, racks, cut off) and is locked only while a shift runs.
- Camera framing follows the viewport: base framing ≥ 761 px, bottom-sheet framing ≤ 760 px.
- Shadow map lowered 4096 → 2048 to meet the desktop shadow-map budget.

## Completed

- Shift loop, HUD, work order card, result card, sound toggle, responsive layout, 3D order markers.
- Rules tests: `npm test` → 10/10 pass. Syntax check: `npm run check` → OK.
- Browser checks through the Freebuff preview tab (real clicks + scripted runs), captures in
  `artifacts/pass-1/`.

## Second pass (26 Dec 2026): buttons

- User report: quite a few buttons were not working. Added `tests/buttons-selftest.mjs` (in-page: hit
  test + full pointer sequence on every control; 3D bay via real pointerdown/up on the canvas).
  Result: 40 / 40 checks pass at 1280×720, 731×711 and 390×844 (see `pass-1/button-selftest.md`).
- Root cause found: the QA pause `setPausedForScreenshot(true)` froze the simulation with no visible
  sign. While it was on, Start shift showed a clock that never ticked and the first rack click left a
  robot job that never moved, so the rack list, page arrows, group select and Cut off stayed disabled.
  The pause now expires by itself after 15 s (`setPausedForScreenshot(true, maxMs)` defaults to 15000).
- Also fixed: Bay mech select now follows the mech after Reset bay / hand swaps (adds a disabled
  "Custom mech (edited)" entry); locked controls carry a title that says why; the frame loop calls
  `fitView()` so hidden-tab resizes are applied on the next frame; `npm run check` covers both test files.
- Note: the preview tab reported `visibilityState: hidden` during this pass (Freebuff window not in
  front), so the preview tool's real mouse clicks were dropped. Verification used elementFromPoint +
  dispatched pointer/mouse/click events instead.

## Third pass (26 Dec 2026): panel minimize

- User asked for a minimize or close button for the Repair Bay panel. Added a ghost **Hide / Show**
  button (`#panelToggle`) in the panel header; the body moved into `#panelBody`. Minimized, the
  panel folds to its header bar (title, sound toggle, Show), so the bay under it is clear and the
  button stays in reach. Desktop: 336 × 696 → 295 × 43.
- Self-test check 20 added; 42 / 42 pass at 1280×720, 731×711 and 390×844. `npm test` 10/10,
  `npm run check` OK, console empty.

## Known gaps / next actions

- Draw calls are over the skill budget (845–1319 vs ≤ 300 desktop): each kit part is one mesh per kit
  box and the shadow pass draws them again. Next step: merge kit-part boxes per material in `kit3d.mjs`.
- Geometry cache (`boxGeo`/`cylGeo`) grows as new part sizes are baked (302 → 469 after a full shift).
- Playwright is not installed, so the pack's `inspect-threejs-canvas.mjs`, `check_evidence.py --manifest`
  and bot playtest were not run; metrics come from the in-page `window.__diag()`.
- No music or sampled SFX (procedural beeps only); no animated mech poses during swaps.
