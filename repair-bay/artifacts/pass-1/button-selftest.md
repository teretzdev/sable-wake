# Repair Bay — button self-test report (26 Dec 2026, second pass)

Script: `tests/buttons-selftest.mjs` (in-page, no dependencies).
How to run in the preview console or `preview_debug.evaluate`:

```js
const m = await import('./tests/buttons-selftest.mjs?t=' + Date.now());
JSON.stringify(await m.runButtonSelfTest());
```

How it presses a control: scroll it into view, hit-test its centre with
`document.elementFromPoint`, then send `pointerdown → mousedown → pointerup → mouseup → click`
to the element that is really on top there. A control that is covered, left disabled or wired
to a dead handler fails. Robot jobs are advanced with `window.__stepRefit`, so a run takes
about 2 s. The bay is clicked through real `pointerdown`/`pointerup` events on the canvas.

## Results

| Viewport | Layout | Passed | Failed |
| --- | --- | --- | --- |
| 1280 × 720 | desktop panel left | 42 / 42 | 0 |
| 731 × 711 | bottom sheet (tablet) | 42 / 42 | 0 |
| 390 × 844 | bottom sheet (phone) | 42 / 42 | 0 (3D shelf click skipped: cabinets are out of view at phone width) |

Third pass (26 Dec 2026): added the panel Hide / Show button and check 20; the totals above are
from the re-run with 42 checks.

## What the 42 checks cover

| # | Control / path | Checks |
| --- | --- | --- |
| 01 | Sound on/off button | toggles label and `aria-pressed` both ways |
| 02 | ◀ ▶ rack page buttons | page changes and comes back |
| 03 | Kit group select | racks switch to Shields |
| 04 | Rack part button | starts swap job; panel locks while the robot works with a "working" tooltip; job finishes, part on mech; Bay mech select shows "Custom mech (edited)" |
| 05 | Big "Cut off <part>" button | starts a cut-off job; slot empty; button disabled with reason |
| 06 | "On the mech" slot Cut off buttons | starts a cut-off job for Legs; slot empty |
| 07 | Reset bay button | default mech restored; select shows "Service mech (default)" |
| 08 | Bay mech preset select + Reset | SandPiper, Reset → default, Champion, Reset → default; select text stays in step |
| 09 | Start shift button | mode playing, 3 orders, rows = 2; HUD on; preset + reset locked with a "Locked during a shift" tooltip |
| 10 | Work order row | jumps racks to the right group and page |
| 11 | Wrong rack part | job starts; order rows disabled during the job; −10 s, streak ×1, banner "WRONG PART · −10 s" |
| 12 | Right rack part | row works again after the job; job starts; +100, streak ×2, row shows FITTED and is disabled |
| 13 | Leave shift button | back to free play, bay mech controls unlocked |
| 14 | Won → Run shift again → Leave shift | result card; same seed 7 replayed with 2 rows; leave works |
| 15 | Timeout → Free play button | "Clock ran out"; card closes, HUD clock hidden |
| 16 | Timeout → Run shift again → Leave shift | replay works after a loss too |
| 17 | 3D bay: click a mech part | real pointer click on the canvas cuts that slot off; Reset bay restores |
| 18 | 3D bay: click a shelf part | real pointer click on the canvas fits that part (wide and tablet layouts; skipped at 390 px) |
| 19 | End state | free play, default mech, no job running |
| 20 | Panel Hide / Show button | body folds away (panel 43 px tall, the bay point under it hits the canvas), label and `aria-expanded` flip, Show restores the panel |

## Defects found and fixed in this pass

1. **Frozen page after QA captures (my test tooling).** `setPausedForScreenshot(true)` froze the
   simulation with no visible sign. While it was on, Start shift showed a clock that never ticked
   and the first rack click started a robot job that never moved, so every rack, page, group and
   Cut off button stayed disabled. The pause now ends by itself after 15 s by default
   (`setPausedForScreenshot(true, maxMs)`), and the self-test releases it in `finally`.
2. **Bay mech select out of step with the mech.** After choosing a preset and pressing Reset bay,
   the select still showed the old preset. The select now follows the mech on every panel refresh:
   preset name, or a disabled "Custom mech (edited)" entry when parts were swapped by hand.
3. **Silent disabled buttons.** Locked controls (preset select, Reset bay, page arrows, group
   select, Cut off) now carry a title that says why: "Ring robot is working. It takes a few seconds."
   or "Locked during a shift. Leave the shift to change the bay mech."
4. **Hidden-tab resize.** The frame loop now calls `fitView()` on every frame (it returns at once
   when the size did not change), so a resize that happened while the tab was hidden is applied on
   the first frame shown.

## Limits of this run

- Real OS-level mouse clicks through the preview tool could not be delivered this turn: the
  Freebuff window was not in front, so the preview tab reported `visibilityState: hidden` and
  injected clicks produced no `pointerdown`/`click` events on the page. I verified the earlier
  real-click path in the first pass (Start shift, order row, rack part, Run shift again).
  This pass uses the browser's own hit test plus the full pointer event sequence instead.
- Touch input is still not tested.
