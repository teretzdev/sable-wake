# WorldSmith Planner — reference copy

Reference only. Not part of the Sable-Wake build. Do not copy these files into `Assets/` or
`src/` until a merge decision says "port" and the licence is settled (T51).

## Source

- Repo: https://github.com/teretzdev/worldsmith-planner (public) @ branch `master`, commit
  `a2166c30271f3df4eba3236c5a48f75e55be4dba` (26 Dec 2026, "Re-render all theme GLB previews
  with the 3d viewer script").
- Import: 26 Dec 2026 with `git archive HEAD` from a shallow clone (depth 1).
- Upstream README: `UPSTREAM-README.md` (was `README.md`).

## What is here (211 files, about 20 MB, plus this README)

Sorted by type:

- **Code — `worldsmith_planner/`** (Python 3, no runtime dependencies): `models.py`, `catalog.py`,
  `planner.py` (decompose a goal into a dependency-ordered generator plan), `adapter.py` (ready
  payloads and runbook), `cli.py` (`wsplan`), `server.py`, `glb_export.py` (`GlbBuilder` and
  `validate_glb`), `gm_lint.py`, `theme_registry.py`, `theme_diff.py`, `save_tracker.py`,
  `check_all.py`. Theme builders and self-checks: `make_*_plan.py`, `make_*_map.py`,
  `make_*_glb.py`, `make_*_arc.py`, `make_*_extras.py`, `make_*_rooms.py`, `make_cyberpunk_gm.py`,
  `make_pdf_bundles.py`, `save_*_theme.py`, `selfcheck_*.py`. Web page: `web/index.html`,
  `web/app.js`, `web/style.css`.
- **Project files**: `pyproject.toml` (`wsplan` script, requires Python ≥ 3.9), `uv.lock`,
  `tests/test_planner.py`.
- **Theme: Cyberpunk City** — root files `plan_cyberpunk_city.json`, `runbook_cyberpunk_city.md`,
  `arc_cyberpunk_city.md`, `district_cyberpunk_city.md`, `night_cyberpunk_city.md`,
  `opening_scene_cyberpunk_city.md`, `stats_cyberpunk_city.md`, `vault_cyberpunk_city.md`,
  `map_cyberpunk_city.svg/.txt`, `map_cyberpunk_town.svg/.txt`; `cyberpunk_city/glb/` (4 passes,
  final model, `passes.json/.md`); save folder `saved_items/cyberpunk-city/` (plan, generators,
  runbook, maps, `gm_pack/`, glb, `renders/`, `bundle.pdf`).
- **Theme: Nightshade Mile** (club district; PvPvE looter-shooter raid for 2–6 squads) —
  `nightshade_mile/`: `plan_club_district.json`, `runbook_club_district.md`,
  `arc_club_district.md`, `district_club_district.md`, `vault_club_district.md`,
  `endings_club_district.md`, `night_club_district.md`, `stats_club_district.md`,
  `opening_scene_club_district.md`, GM map + handout + interiors (`.svg` / `.txt`), `glb/`;
  save folder `saved_items/NightshadeMile/` (same set, `gm_pack/`, `bundle.pdf`).
  Key facts: 9 blocks, 6 venues (Club Halcyon, The Pit, Hotel Velvet, Bassment, Neon Arcade
  Market, Cannery / Locker Row), 3 alleys, 2 streets, 9 cut-throughs (P1–P9), 5 exfils (E1–E5),
  hidden Vault Room, 17-name cast (12 Velvet Jackals + 5 neutrals). Endings: TOTAL WIPE, DITCH,
  FAIL, LOOT ROOM (Jackpot). Raid clock 04:00, alarm meter 0–5.
- **Theme: Tiddy Mountain** (strip-club venue) — `tiddy_mountains/`: 22-generator plan, runbook,
  arc, back rooms (22), keys and secrets, night timeline, stats (21 staff), opening scene, GM
  map + handout + rooms (`.svg` / `.txt`), `glb/`; save folder `saved_items/TittyMountains/`.
- **Theme: CustomChrome** — `saved_items/customchrome/` (Gibson-style cyberspace plan, 22
  generators).
- **Save templates**: `saved_items/themes.json`, `saved_items/README.md`,
  `saved_items/cyberpunk_city.json`, `saved_items/NightshadeMile.json`,
  `saved_items/TittyMountains.json`.
- **Renders — `renders/`**: 11 PNG previews (`city_*.png`, `town_*.png`, `glb_*.png`).
- **3D tools — `3d/`**: `glb_preview.py` (three.js r160 in headless Chromium), `README.md`,
  `cyberpunk_city_map.html`.
- **Other**: `world/index.html` (standalone viewer page), `notes/qa.md` (QA table for the
  cyberpunk plan: 22 requirements, 10 edges, 22 payloads).

## Duplicates kept

The three theme `glb/` folders at the root are identical to their `saved_items/<Theme>/glb/`
copies (`diff -rq`, no differences). Both copies stay because the repo ships both. The maps and
GM pack files also exist once at the root and once inside the save folder.

## What is not here

- `.git/` (history of the shallow clone).
- Upstream `.session/` (6 AI session notes: `current`, `index.md`, 4 session files) and
  `.gitignore`.
- Nothing else was removed. Largest files: `saved_items/TittyMountains/bundle.pdf` (1.12 MB)
  and the four 1.07 MB `tiddy_mountains` GLBs. All files are below the 2 MB rule.

## Licence and credit

- No `LICENSE` file in the repo. `pyproject.toml` lists author `shadow` and no licence field.
  Reference only; licence stays open under T51.
- The models, maps and JSON are made by the repo's own Python scripts; no outside art is
  named in the README.
- The content is tabletop RPG material with mature themes (strip-club venue). It is not
  Sable-Wake content.

## How to run (from this copy)

```bash
PYTHONPATH=planning/reference/worldsmith-planner python -m pytest -q planning/reference/worldsmith-planner/tests
# 7 passed (offline, stdlib + pytest)
python -m worldsmith_planner.check_all     # offline theme check table (from the copy root)
```

`UPSTREAM-README.md` lists the rest: `wsplan plan --backend rules`, `save_tracker`,
`make_pdf_bundles`, `theme_diff`, and the offline rules (no network, optional local Ollama at
`127.0.0.1:11434`).

## Note for Sable-Wake

- Nightshade Mile is the closest match to the Raid loop (`planning/Raid.md`, `planning/Maps.md`):
  exfils by choice, a raid clock, an alarm meter, a hidden vault with 3 locks, loot nodes and
  named cast. Compare before porting anything; the numbers are tabletop numbers, not Sable-Wake
  rules.
- `glb_export.py` builds each theme model in 4 stacking passes (shell → fixtures → props →
  cast). That order is a possible pattern for map blockouts (**guess**). Do not load the GLBs
  into the game: the rule is no downloaded models in `Assets/` (AGENTS.md; T51).
