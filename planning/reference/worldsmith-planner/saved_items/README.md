# saved_items — theme save folders (all local)

Saved planning items/templates live in this folder.

Each theme gets **its own save folder** here, so work on one theme never
overwrites another: `saved_items/<theme>/` holds that theme's plan, runbook,
maps and notes. `themes.json` lists every theme, its folder and its plan id.

| Theme | Save folder | Template | Plan id |
| --- | --- | --- | --- |
| Cyberpunk City | `saved_items/cyberpunk-city/` | `cyberpunk_city.json` | `plan-cyberpunk-city-full` |
| Tiddy Mountain | `saved_items/TittyMountains/` | `TittyMountains.json` | `plan-strip-club-tiddy-mountains` |
| Nightshade Mile | `saved_items/NightshadeMile/` | `NightshadeMile.json` | `plan-club-district-nightshade-mile` |

Folder names are local only. Each theme folder is the single save location for
that theme; no website is used.

Rules:

- One theme = one folder. Never save a theme into another theme's folder.
- The template (`<theme>.json`) starts with an **empty generator list**, so you
  can fill it with your own prompt. The finished plan is the `plan.json` inside
  the theme's save folder.
- The save script refuses to overwrite a folder that holds a different plan id.

Each saved item template is a JSON file with:

- `id` — stable identifier
- `name` — display name
- `kind` — `saved-item`
- `theme` — theme slug (the folder name under `saved_items/`)
- `prompt` — the prompt the item is driven by (leave empty to start blank)
- `generators` — the generator list; **empty by default** so you can fill it with your prompt
- `full_plan` — pointer to the completed plan file
- `save_folder` — this theme's folder under `saved_items/`
- `notes` — human-readable notes

## Cyberpunk City

`cyberpunk_city.json` is the saved template for the cyberpunk city. It starts with
an **empty generator list** so you can fill it with your own prompt. The finished
22-generator plan stays intact in `../plan_cyberpunk_city.json`, with the
step-by-step generator prompts in `../runbook_cyberpunk_city.md` and the map in
`../map_cyberpunk_city.svg` / `../map_cyberpunk_city.txt`. The 4 stacked 3D model
passes and the final model are in `saved_items/cyberpunk-city/glb/`.

## Tiddy Mountain

`saved_items/TittyMountains/` is the save folder for the Tiddy Mountain theme.

- `plan.json`, `generators.json`, `runbook.md`
- `map.svg` / `map.txt` (GM floor plan), `map_handout.svg` / `map_handout.txt`,
  `map_rooms.svg` / `map_rooms.txt`
- `gm_pack/` — back rooms, keys and secrets, night timeline, stat blocks, opening scene
- `glb/` — 4 stacked 3D model passes, the final `tiddy_mountains.glb`, `passes.json` and `passes.md`

## Nightshade Mile

`saved_items/NightshadeMile/` is the save folder for the Nightshade Mile theme: a PvPvE
looter-shooter raid map of a cyberpunk club district held by the rival gang the Velvet
Jackals.

- `plan.json`, `generators.json`, `runbook.md`
- `map.svg` / `map.txt` (GM district map), `map_handout.svg` / `map_handout.txt`,
  `map_interiors.svg` / `map_interiors.txt`
- `gm_pack/` — district key, vault room, endings, night clock, stat blocks, opening scene, arc
- `glb/` — 4 stacked 3D model passes, the final `nightshade_mile.glb`, `passes.json` and `passes.md`

Regenerate and check it with:

```bash
python -m worldsmith_planner.make_club_district_plan
python -m worldsmith_planner.make_club_district_map
python -m worldsmith_planner.make_club_district_extras
python -m worldsmith_planner.make_club_district_interiors
python -m worldsmith_planner.make_club_district_arc
python -m worldsmith_planner.make_club_district_glb
python -m worldsmith_planner.save_club_district_theme
python -m worldsmith_planner.selfcheck_club_district
```

## Tiddy Mountain — regenerate

Regenerate and check it with:

```bash
python -m worldsmith_planner.make_strip_club_plan
python -m worldsmith_planner.make_strip_club_map
python -m worldsmith_planner.make_strip_club_extras
python -m worldsmith_planner.make_strip_club_rooms
python -m worldsmith_planner.make_strip_club_glb
python -m worldsmith_planner.save_strip_club_theme
python -m worldsmith_planner.selfcheck_strip_club
```
