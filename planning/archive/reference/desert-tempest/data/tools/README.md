# DesertTempest rebuild tools

Small Node scripts (no dependencies; Node 16 or newer) that rebuild the derived files from `worldsmith-plan.json` and `raw/`. Keep them.

| Script | What it does | Writes |
| --- | --- | --- |
| `analyze.cjs` | Checks every `raw/NN_*.json` against the plan (missing entries, short text, wrong generator, duplicate titles) and prints character stats | `raw/_index.json` |
| `compile.cjs` | Builds the readable guide (contents table + every entry, grouped by generator) | `desert-tempest.md` |
| `build-viewer-data.cjs` | Builds the data file for the demo page `/demo/desert-tempest.html`: hero, locations with maps and keys, entry sections, Motorhog block, Race night block, sources | `desert-tempest.json` |
| `run-all.cjs` | Runs the three scripts above in order and stops on the first error | all three |

## How to run

From the `VerdantAI/data/DesertTempest` folder:

```
node tools/run-all.cjs
```

Or one at a time:

```
node tools/analyze.cjs
node tools/compile.cjs
node tools/build-viewer-data.cjs
```

`compile.cjs` and `build-viewer-data.cjs` read every entry in the plan, so every plan entry needs its `raw/<file>.json` first. `build-viewer-data.cjs` also reads `raw/_index.json`, so run `analyze.cjs` before it (or just use `run-all.cjs`).

## When to run them

- After you add or edit entries in `worldsmith-plan.json` or capture new files to `raw/`.
- After you add a map or key in `source/maps.json` (the viewer lists maps and keys from there).
- After you change fixed viewer text (hero, Motorhog block, Race night block) in `build-viewer-data.cjs`.

## What they do not touch

`raw/NN_*.json`, `worldsmith-plan.json`, `worldsmith-plan.md`, `source/`, and the viewer page itself (`VerdantAI/demo/desert-tempest.html`, `.css`, `.js`). `worldsmith-plan.md` is the readable copy of the plan and is edited by hand (or by a one-off script) when the plan changes.
