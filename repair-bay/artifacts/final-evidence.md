# Repair Bay — Shift Rush: evidence for the director pass (26 Dec 2026)

Skills used (from the installed `majidmanzarpour/threejs-game-skills` pack, in `~/.claude/skills`):

- `threejs-game-director` — SKILL.md + `references/evidence-manifest.md`
- `threejs-gameplay-systems` — SKILL.md + `references/game-feel.md` (design brief, loop contract, feedback tuning)
- `threejs-aaa-graphics-builder` — SKILL.md + `references/visual-scorecard.md`, `references/technical-art.md`
- `threejs-game-ui-designer` — SKILL.md + `references/ui-patterns.md`
- `threejs-qa-release` — SKILL.md (check list; Playwright inspector not run, see below)

Not loaded: `threejs-aaa-vfx-builder` (no new multi-phase VFX), `threejs-debug-profiler` (no deep
defects; the two layout/camera bugs found were fixed directly), the 3D/image/audio generators
(procedural-only project, no API keys, no external assets).

## What changed

| File | Change |
| --- | --- |
| `src/shift-core.mjs` (new) | Shift rules: seeded order builder, streak scoring, wrong-fit penalty, order/win/timeout flow, grades |
| `src/shift.mjs` (new) | HUD binding, work order rows, banners, 3D amber order markers, sound toggle, bay lock notifies |
| `src/sfx.mjs` (new) | Procedural WebAudio cues (click, start, ok, bad, order, win, lose, tick, job); no audio files |
| `index.html` | New HUD cluster, work order / result card, restyled dock panel, responsive bottom sheet (≤ 760 px), reduced-motion rules |
| `src/app.mjs` | Shift wiring, viewport framing (`frameView`/`fitView` + ResizeObserver), shadow map 4096 → 2048, hooks (`__shift*`, `__diag`, `setState`, `setPausedForScreenshot`) |
| `tests/shift-core.test.mjs` (new) | 10 rules tests (`node --test`) |
| `tests/buttons-selftest.mjs` (new, second pass) | In-page check of every button, select and 3D pick: hit test + full pointer sequence + deterministic job stepping |
| `package.json` (new) | `npm start`, `npm test`, `npm run check` (no dependencies) |

Kit files in `mech-kit/` are untouched (`node mech-kit/mech-kit-check.mjs` → MECH KIT CHECK OK).

## Controls

- **Start shift** (panel, primary button) → 3 orders, 2:00 clock.
- Click a work order row → racks jump to that slot's group and page. Click the matching rack item in
  the list or in 3D → the ring robot saws, fetches, welds, parks.
- Cut off buttons / clicking a mech part in 3D → park the part on the salvage pallet.
- ← → rack page, ↑ ↓ kit group, drag to orbit, wheel to zoom. Sound on/off and Hide / Show
  (minimize the panel to its header bar) in the panel header.
- Result card: **Run shift again** (same seed and start mech), **Free play**.

## Checks run and what I saw

| Check | Result |
| --- | --- |
| `npm run check` (node --check on 7 modules) | OK |
| `npm test` (`tests/shift-core.test.mjs`) | 10 tests, 10 pass, 0 fail |
| In-page button self-test | 42 / 42 checks pass at 1280×720, 731×711 and 390×844 — see `pass-1/button-selftest.md` |
| `node mech-kit/mech-kit-check.mjs` | MECH KIT CHECK OK: 425 parts, 33 legendary, 12 materials, 425 muzzle sets, 13 classes, 6 runners, 46 roster mechs |
| Kit copy vs source (`cmp`) | identical (from the earlier pass; not touched now) |
| Console + network in the preview tab | 0 console errors; all module requests 200 |

Browser runs (Freebuff preview tab, http://127.0.0.1:4181/):

- Real click on **Start shift**: mode `playing`, HUD appears (clock 2:00, score 0, streak ×1, order 1/3),
  two order rows, two amber markers over the requested slots.
- Real click on order row 2 ("Grenade launcher 02"): racks jump to Hand weapons page 6/11, the part is
  on that page. Real click on the rack item: job starts; stepped to weld (`phase install`, `weld 0.3`,
  status "Welding Grenade launcher 02 on the mech…", rows disabled, preset/reset disabled, clock 1:56.5).
  After finish: score 100, streak ×2, row shows `FITTED ✓`, banner "+100 · STREAK ×2".
- Scripted full shift, seed 7 (`__shiftStart(7)`, jump + fit 8 parts): phase `won`, score 4500,
  8 right fits, 0 wrong, grade S, 68.6 s left; result card "Shift complete · Grade S"; best saved 4500.
- Real click **Run shift again**: same seed 7, same order list, mech back to start (`lr_glaive`),
  score 0, clock 2:00, presets locked.
- Wrong fit (fit `hv_rockets_03` when order wants `hv_rockets_05`): score 0, streak ×1, wrongs 1,
  clock 120 → 102 (10 s penalty + 8 s job), banner "WRONG PART · −10 s".
- Timeout (`setState('shift-over')`): phase `lost`, "Clock ran out", best stays 4500.
- `setState('shift-won')` right after `setState('shift-mid-job')`: won, 4500, S (settle step drains the job).
- Live loop while the tab was visible: clock moved 2:00 → 1:38 between two calls (rAF runs).
- Resize 1280×720 → 390×844 without reload: canvas buffer followed to 390×844 (ResizeObserver).
- Resizing while the tab is hidden is applied on the next rendered frame: the frame loop also calls
  `fitView()` (which early-returns when the size is unchanged).

Layout checks (DOM rects):

| Viewport | Result |
| --- | --- |
| 1280×720 | canvas 1280×720; panel [12,12,348,708]; HUD [959,12,1268,90]; no overlap; order names wrap, not clipped |
| 721×711 | bottom sheet; panel [0,327,721,711]; rows not clipped; bay visible above sheet (captures `tablet-*.png`) |
| 390×844 | HUD [115,8,382,78]; panel [0,388,390,844]; rows 30–40 px high, names not clipped |

## Renderer diagnostics (`window.__diag()`, local readback)

| View | Calls | Triangles | Geometries | Textures | Shadow map | Entropy (bits) | Dominant share | Edge density | Contrast | Mean luma |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1280×720 shift order (fresh load) | 1179 | 342,922 | 302 | 5 | 2048 | 3.45 | 0.20 | 0.165 | 103.8 | 52.3 |
| 721×711 shift order (fresh load) | 1177 | 342,322 | 302 | 5 | 2048 | 3.60 | 0.167 | 0.188 | 121.4 | 70.4 |
| 390×844 free play (fresh load) | 845 | 250,382 | 302 | 5 | 2048 | 3.44 | 0.179 | 0.129 | 140.2 | 59.6 |
| 721×711 free play after a full shift | 1319 | 385,474 | 469 | 5 | 2048 | 3.66 | 0.150 | 0.190 | 122.9 | 70.1 |

Budget notes (`technical-art.md`): 1 shadow-casting light ✓; shadow map 2048 meets desktop (mobile
target 1024 — over); triangles within desktop and mobile budgets; textures 5 ✓; geometries ~302
(302 desktop budget, over the 200 mobile figure); DPR cap 2 ✓; no post passes.
**Draw calls are over budget** (845–1319 vs ≤ 300 desktop / ≤ 150 mobile). Cause: the read-only kit
bakes every part as one mesh per kit box/cylinder, and the shadow pass draws each again. Tradeoff:
the kit format is kept as-is; next step is merging kit-part boxes per material in `kit3d.mjs`.
Geometries grow after a shift (302 → 469) because `boxGeo`/`cylGeo` cache every distinct part size.

## Visual scorecard (anchors: scene-1 = 1, scene-2 = 2, scene-3 = 2.5–3)

| Category | Before | After | Evidence |
| --- | --- | --- | --- |
| Art direction | 1 | 2 | Workshop theme now drives UI (work order card, amber objective cues, HUD clock bar) and world markers; see `tablet-shift-order.png` |
| Hero (the kit mech) | 2 | 2 | Authored kit mech, shelf parts and robot unchanged; mech is static during swaps |
| Obstacles / pressure | 1 | 2 | Order rows, 2:00 clock, −10 s wrong-fit penalty, streak reset |
| Rewards / interactables | 1 | 2 | 3D hover glow + picking, amber order markers, +score banner, score punch, SFX |
| World / environment | 2 | 2 | Bay room, cabinets, hazard strips, ring robot from the kit; unchanged |
| Materials / textures | 2 | 2 | Kit material finishes, glass, procedural floor plates; unchanged |
| Lighting / render | 2 | 2 | ACES, IBL, key/fill/rim, soft shadows; shadow map lowered to 2048 |
| VFX / motion | 1 | 2 | Robot job + sparks existed; now event banners, bobbing markers, CSS punches, procedural cues |
| UI / HUD | 1 | 2 | Form panel → HUD cluster, order card with states, result card with retry, responsive sheet, focus-visible, reduced motion |
| Performance evidence | 1 | 2 | Diagnostics + pixel readback measured at 3 viewports; over-budget rows documented |

Average 1.3 → 2.0. No category below 2 after the pass; average stays under the premium bar (2.3), so
this pass does **not** claim premium status. Automatic-failure scan: no placeholder-dominated hero,
HUD is not a stat-card dashboard, real input drives the loop, diagnostics reported.

## Captures (`artifacts/pass-1/`)

- `desktop-1280-shift-order.png` — 1280×720 desktop layout (the preview harness scales >720 px pages
  into a 720 px capture, so the page fills the top ~405 px and the rest is black padding).
- `tablet-shift-order.png`, `tablet-mid-job.png`, `tablet-won.png`, `tablet-free-play.png` — 721×711
  (the panel's own size): bottom-sheet layout, bay visible above the sheet.
- `mobile-shift-order.png`, `mobile-free-play.png` — 390×844 phone layout.

## Second pass: button self-test (26 Dec 2026, after the user report "quite a few buttons weren't working")

Full report: `pass-1/button-selftest.md`. Summary of what was wrong and what is now fixed:

1. **Frozen page from my QA captures.** `setPausedForScreenshot(true)` froze the simulation with no
   visible sign. During that window (used for the still captures in pass 1) Start shift showed a
   clock that never ticked and the first rack click started a robot job that never moved, so the
   rack list, page arrows, group select and Cut off buttons stayed disabled. The pause now expires
   by itself after 15 s by default (`setPausedForScreenshot(true, maxMs)`), and the self-test
   releases it in `finally`. The preview tab was reloaded so the page is live again.
2. **Bay mech select out of step.** After choosing a preset and pressing Reset bay, the select still
   showed the old preset. `refreshPanel` now syncs it to the mech (preset id, or a disabled
   "Custom mech (edited)" entry after hand swaps).
3. **Silent disabled buttons.** Locked controls now carry a title that says why ("Ring robot is
   working. It takes a few seconds." / "Locked during a shift. Leave the shift to change the bay mech.").
4. **Resize while hidden.** The frame loop now calls `fitView()` on every frame (instant return when
   the size did not change).

The self-test presses every control through `document.elementFromPoint` + pointerdown, mousedown,
pointerup, mouseup, click on the element really on top; the 3D bay tests use real pointerdown/up
on the canvas. In pass 1 the same controls were only partly tested, with direct `.click()` calls
for most of them; that gap is closed.

## Not checked

- Real OS-level mouse clicks through the preview tool were not delivered in the second pass: the
  Freebuff window was not in front, the preview tab reported `visibilityState: hidden`, and injected
  clicks produced no pointer events on the page. The first pass did verify real clicks on Start
  shift, an order row, a rack part and Run shift again while the tab was visible.
- Pack scripts that need Playwright: `inspect-threejs-canvas.mjs`, `check_evidence.py --manifest`,
  bot playtest. Playwright is not installed here; metrics come from the in-page `window.__diag()`.
- No unpaused motion video of the robot job (captures freeze the job with `setPausedForScreenshot`).
  Real-time motion was seen only as the clock advancing between calls.
- Touch input and screen readers were not tested; only pointer/mouse clicks and keyboard shortcuts.
- No production bundler exists (plain ES modules served by `serve.mjs`); "build" = syntax check + static serve.
- Audio was not listened to (procedural WebAudio cues only; `AudioContext` was created without errors).
- External asset generation (Tripo / Gemini / ElevenLabs) was not used: procedural-only project, no keys.
