# worldsmith-planner

Turn goals (+ images + choices) into a dependency-ordered plan of tabletop-RPG
generator requirements. The whole suite runs **offline**: no website, no login,
no API keys and no network calls. It plans the content, writes ready payloads,
a runbook, maps, GM packs, 3D models and PDF bundles on your own machine.

## What it does

1. **Decompose** a goal into the smallest useful set of generator runs
   (World → Deity → Species → Class → NPC → Monster → Encounter → Quest → Story,
   plus items, spells, traps, shops, puzzles, etc.).
2. **Order** them as a dependency DAG so foundational content generates first.
3. **Map** each requirement to generator input/output settings: prompt, attached
   images / library creations, and stat-block sections to generate.
4. **Export** a machine-readable plan JSON, a markdown runbook and the theme
   folder under `saved_items/<theme>/`.

## Install

```bash
cd C:/Users/Shadow/worldsmith_planner
python -m venv .venv
.venv/Scripts/activate
pip install .            # or pip install -e . for editable
```

LLM decomposition uses a local Ollama model (`qwen3.5:4b` default) at
`http://127.0.0.1:11434`. No API keys, no external network beyond localhost.
If Ollama is unavailable, a deterministic rule-based fallback runs offline.

## CLI

```bash
# list all Worldsmith generators and their input/output settings
wsplan list-generators

# plan a goal (Ollama backend, falls back to rules)
wsplan plan --goal "A gothic realm with a mist goddess, elves, and a ruined-city encounter" \
  --image C:/imgs/realm.png:world_sketch:image/png \
  --choice sys=system:"D&D 5e" \
  --out plan.json --runbook runbook.md

# fully offline (rules only)
wsplan plan --goal "..." --backend rules --out plan.json
```

`--choice id=label=value` records user choices (system, tone, level, etc.) that
constrain the generated prompts. `--image path[:purpose[:mime]]` attaches user
images to the plan (only to generators that accept images).

## Outputs

* `plan.json` — full plan with every requirement (generator, prompt, images,
  library creations, output sections, dependencies, priority).
* `runbook.md` — step-by-step generator prompts, the local save folder for each
  result, plus the payloads as JSON.

## Saved venue plan: Tiddy Mountain (strip club) — `tiddy_mountains/`

* `tiddy_mountains/plan_strip_club.json` — 22-generator plan for the venue.
* `tiddy_mountains/runbook_strip_club.md` — runbook with a saved-elements checklist.
* `tiddy_mountains/map_strip_club.svg` / `tiddy_mountains/map_strip_club.txt` — top-down floor plan and map key.
* Regenerate: `python -m worldsmith_planner.make_strip_club_plan` and
  `python -m worldsmith_planner.make_strip_club_map`.
* Saved elements: 2 very large rooms (Grand Stage Hall, Velvet Lounge) with tables,
  seats and bars; 15 small rooms; 4 main halls; 4 restrooms; plus the lower Dead-End
  Hall Wing: Hall 1 and Hall 2, 22 doors at irregular gaps, all locked from the hall
  side, dead ends at the far wall and bottom, staff can open a door from the inside.
* Staff cast: almost all staff are robotic females or human female dancers (usually
  with minor cybernetic implants). The men on staff are owner Donnie Draco (a
  high-powered rifle dealer), male DJ Vex, and male door bouncers who mostly work outside
  the club.
* Named cast: head bartender Vesper; bartenders Cassis and Marnie; servers Cherry and
  Pippa; DJ Vex (male); stage manager Neon; head of security Hilde; inside bouncers
  Greta and Onyx; outside door bouncers Bruno and Otis; coat check Penny; VIP host
  Sable; dancers Sapphire (lead), Cherry Noir, Lola Lumen, Ivy Volt, Dahlia Dusk and
  Ruby Static. The map has a colour-coded name tag at every post (bars, stages, rooms,
  doors, runway) and a STAFF ROSTER panel that shows where each person is posted.

### Follow-up pack (same folder)

* `back_rooms_strip_club.md` — the 22 back rooms behind the hall-wing doors (codes
  A1–A7, B1–B9, C1–C3, D1–D3), with contents, who opens each door from inside, and a hook.
* `keys_secrets_strip_club.md` — keys, codes, inside-handle list and the secrets sheet.
* `night_strip_club.md` — one night at the club, hour by hour, with a d6 "what goes wrong" table.
* `stats_strip_club.md` — light 5e-compatible stat blocks for all 21 named staff.
* `opening_scene_strip_club.md` — session-one opening scene at the front door.
* `map_strip_club_handout.svg` / `.txt` — player handout map: main floor only, no staff
  names, no roster panel, no hall wing.
* `map_strip_club_rooms.svg` / `.txt` — furniture-level sheet for the Grand Stage Hall and
  the Velvet Lounge: every table (T1–T11, L1–L5), booth and stool is numbered and keyed.
* Regenerate the pack: `python -m worldsmith_planner.make_strip_club_extras` and
  `python -m worldsmith_planner.make_strip_club_rooms`.
* `glb/` — 3D model of the venue in glTF 2.0 binary format (.glb), built in 4 generation
  passes that stack: `pass1_shell.glb` (floors, walls, slabs, stairs, 22 back rooms),
  `pass2_fixtures.glb` (+ main stage, runway, poles, DJ booth, bars, Stage 2, restrooms and
  room fixtures), `pass3_furniture.glb` (+ tables, chairs, 21 bar stools, 7 booths, waiting
  seats), `pass4_cast_doors.glb` (+ 21 named staff posts and 22 locked hall doors);
  `tiddy_mountains.glb` = pass 4 (final model); `passes.json` / `passes.md` list each pass
  with its node, triangle and size counts. Regenerate: `python -m worldsmith_planner.make_strip_club_glb`.

### Theme save folder and self-check

* `saved_items/TittyMountains/` — the Tiddy Mountain theme's own save folder
  (plan, generators, runbook, maps, `gm_pack/`), plus the `saved_items/TittyMountains.json`
  template. This folder is the only save location for the theme; the runbook
  tells you to save each of the 22 results there. `saved_items/themes.json` lists
  each theme, its folder and its plan id (Cyberpunk City and Tiddy Mountain each
  have their own folder; no shared folder).
* Save the theme: `python -m worldsmith_planner.save_strip_club_theme` (refuses to
  overwrite a folder that holds a different plan id).
* Self-check: `python -m worldsmith_planner.selfcheck_strip_club` regenerates the plan,
  maps, GM pack and theme folder, then checks 22 requirements with unique prompts,
  21 roster rows, 22 back rooms, 21 stat blocks, valid SVGs, a player handout with no
  staff names/tags/roster/hall wing, and one save folder per theme. Exit code 0 = pass.

## Saved raid plan: Nightshade Mile (club district) — `nightshade_mile/`

A PvPvE looter-shooter raid environment for 2-6 squads of 1-4 players: one large,
labyrinthine cyberpunk club district held by the rival gang the Velvet Jackals.

* `nightshade_mile/plan_club_district.json` — 22-generator plan for the raid map.
* `nightshade_mile/runbook_club_district.md` — runbook with the saved-elements checklist,
  the 17-name cast roster (12 Jackals + 5 neutrals) and the endings table.
* `nightshade_mile/map_club_district.svg` / `.txt` — GM district map: 9 blocks, 6 venues
  (Club Halcyon rave warehouse, The Pit, Hotel Velvet, Bassment rave cave, Neon Arcade
  Market, Cannery / Locker Row), alleys (Rat Run, Bone Alley, Static Lane), streets
  (Hush Street, Velvet Row), 9 cut-throughs (P1-P9), 5 exfils (E1-E5), the hidden
  Vault Room and the endings panel.
* `nightshade_mile/map_club_district_handout.svg` / `.txt` — player handout: no vault,
  no tunnel, no cut-throughs, no endings and no gang names; it keeps the 5 exfils and the
  "exfils are by choice" rule.
* `nightshade_mile/map_club_district_interiors.svg` / `.txt` — Club Halcyon, Hotel Velvet
  and the Vault Room floor plans, with loot nodes, alarm meter and raid clock.
* Regenerate: `python -m worldsmith_planner.make_club_district_plan`,
  `python -m worldsmith_planner.make_club_district_map`,
  `python -m worldsmith_planner.make_club_district_extras`,
  `python -m worldsmith_planner.make_club_district_interiors`,
  `python -m worldsmith_planner.make_club_district_arc`.

### Endings (by player choice)

* **TOTAL WIPE** — down all 12 named Velvet Jackals, then reach any exfil.
* **DITCH** — leave through any exfil at any time and keep what you carry.
* **FAIL** — squad wiped, clock hits 04:00, or the alarm meter reaches 5 (lockdown).
* **LOOT ROOM (Jackpot)** — open the hidden Vault Room under Club Halcyon (Vault Key from
  Tally Vane, Gate Code from Deacon Pale, Rave Override from Sister Static, or three
  breaker boxes) and carry the Crown of the Mile out. Stacks with Total Wipe.
* Exfils are by choice: E1 Skyrail Station, E2 Canal Dock, E3 Garage Lift, E4 Subway
  Stair and E5 Rooftop Pad are open from 23:00.

### Follow-up pack (same folder)

* `district_club_district.md` — the 9 blocks, 6 venues, alleys, cut-throughs, exfils and loot nodes.
* `vault_club_district.md` — the hidden Vault Room, its 3 locks, 5 crates and escape chute.
* `endings_club_district.md` — the 4 endings, exfil rules and ending matrix.
* `night_club_district.md` — the 10-beat raid clock, alarm meter, d6 disruption, rave rules.
* `stats_club_district.md` — 20 light stat blocks (12 named Jackals + 8 mooks).
* `opening_scene_club_district.md` — the 23:00 drop-in scene.
* `arc_club_district.md` — the Crown Job arc: 5 acts, 10 jobs, Mile Skills, unique loot, one-long-raid plan.
* `glb/` — 3D model of the club district in glTF 2.0 binary format (.glb), built in 4 generation
  passes that stack: `pass1_shell.glb` (ground, 3 alleys, 2 streets, 11 block shells, hidden Vault
  Room and tunnel), `pass2_fixtures.glb` (+ Club Halcyon, Hotel Velvet, The Pit, Skyrail, Garage
  Lift, Canal Dock, market, tenements, subway, Cannery, Bassment and yard fixtures),
  `pass3_props.glb` (+ 15 loot nodes incl. vault crates V1-V5, 5 exfil pads, 9 cut-through
  markers, 3 breaker boxes, cover and hatch), `pass4_cast_locks.glb` (+ 17 named cast tokens:
  12 Velvet Jackals + 5 neutrals, and the vault door with 3 locks); `nightshade_mile.glb` = pass 4
  (final model); `passes.json` / `passes.md` list each pass with its node, triangle and size
  counts. Regenerate: `python -m worldsmith_planner.make_club_district_glb`.

### Theme save folder and self-check

* `saved_items/NightshadeMile/` — this theme's own save folder (plan, generators, runbook,
  maps, `gm_pack/`), plus the empty `saved_items/NightshadeMile.json` template. This
  folder is the only save location for the theme; the runbook tells you to save each
  of the 22 results there.
* Save the theme: `python -m worldsmith_planner.save_club_district_theme` (refuses to
  overwrite a folder that holds a different plan id; it never writes into another theme).
* Self-check: `python -m worldsmith_planner.selfcheck_club_district` regenerates everything,
  then checks the plan, runbook, district key, vault, endings, night clock, stat blocks,
  valid SVGs, the GM map, the clean player handout and one save folder per theme.
  Exit code 0 = pass. `saved_items/themes.json` now lists 3 themes, each with its own folder.

## GLB export

`worldsmith_planner/glb_export.py` writes glTF 2.0 binary files with no third-party
dependencies: `GlbBuilder` (boxes, cylinders, spheres, named nodes with extras),
`read_glb`, `validate_glb` and `glb_summary`. Three themes use it, each with 4 stacked
generation passes (every pass is a full model that holds all earlier passes) plus a
final model and a pass manifest:

* `python -m worldsmith_planner.make_strip_club_glb` — Tiddy Mountain strip club;
  writes `tiddy_mountains/glb/` (`tiddy_mountains.glb` = pass 4).
* `python -m worldsmith_planner.make_cyberpunk_glb` — Cyberpunk City (Neon Hollow);
  writes `cyberpunk_city/glb/` (`cyberpunk_city.glb` = pass 4).
* `python -m worldsmith_planner.make_club_district_glb` — Nightshade Mile club
  district; writes `nightshade_mile/glb/` (`nightshade_mile.glb` = pass 4).

Each output folder holds `pass1_shell.glb` ... `pass4_*.glb`, the final `.glb`,
`passes.json` and `passes.md`. The save scripts copy `glb/` into the theme folder
under `saved_items/`.

```python
from worldsmith_planner import GlbBuilder, validate_glb

b = GlbBuilder(palette={"floor": "#241019"})
b.add_box("Room/Floor", "floor", (0, -0.1, 0), (4, 0.2, 3))
data = b.to_glb("My room")           # bytes of a valid .glb
assert validate_glb(data) == []
```

## Python API

```python
from worldsmith_planner import Planner, WorldsmithAdapter

planner = Planner(prefer_llm=False)  # rules-only, offline
result = planner.plan(
    goal="Build a frontier shop and a wandering merchant NPC.",
    images=[...],
    choices=[...],
)

adapter = WorldsmithAdapter()
payloads = adapter.plan_payloads(result.plan)   # ready-to-use payload dicts
runbook = adapter.emit_runbook(result.plan)     # markdown runbook (offline)
```

## Project files

```
worldsmith_planner/
  pyproject.toml
  worldsmith_planner/   # __init__, models, catalog, planner, adapter, cli
  tests/                # test_planner.py (offline, pytest)
  README.md
```

## Theme tools

All theme tools read one shared registry: `saved_items/themes.json`.

* Check all themes (one pass/fail table): `python -m worldsmith_planner.check_all`
* Print-ready PDF bundle per theme (`saved_items/<theme>/bundle.pdf`):
  `python -m worldsmith_planner.make_pdf_bundles`
* Save progress tracker (22 steps per theme):
  `python -m worldsmith_planner.save_tracker status [theme]`,
  `save_tracker mark <theme> <step>`, `save_tracker unmark <theme> <step>`,
  `save_tracker reset <theme>`
* Theme changes from git: `python -m worldsmith_planner.theme_diff <theme|all>
  [--from REF] [--to REF] [--stat-only]`

Each self-check also runs GM pack content checks: files are filled in, no
placeholder text, each file names the theme, vault has 3 locks, night clock has
10+ time marks, stats has 5+ blocks, arc has 10 jobs.

## Offline

* Every generator, self-check, save script and PDF bundle runs locally. Nothing
  reads from or writes to a website, and no login is needed.
* `python -m worldsmith_planner.check_all` also runs an offline audit: it fails
  if any shipped file still mentions the old website steps or a browser driver.
* The optional LLM backend talks only to a local Ollama at `127.0.0.1:11434`.
  The rules backend needs nothing at all. There is no browser driver.
* Images attached to a plan are paths on your own disk; they are never uploaded.

## Tests

```bash
pytest
```
All tests run offline with no API keys.
