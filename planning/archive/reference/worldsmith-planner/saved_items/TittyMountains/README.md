# Tiddy Mountain — saved theme

- theme folder: `saved_items/TittyMountains/`
- plan id: `plan-strip-club-tiddy-mountains`
- generators: **22** (all filled, every prompt distinct)
- goal: Plan Tiddy Mountain, a strip club: 2 very large rooms with tables, seats and bars; 15 small rooms; halls; 4 restrooms; long dead-end halls with locked doors that staff open from the other side; almost all staff are robotic females or human female dancers (usually with minor cybernetic implants); the men on staff are owner Donnie Draco (a high-powered rifle dealer), male DJ Vex, and male bouncers who mostly work outside the club.

Save the 22 generator results in this folder (`saved_items/TittyMountains/`).
The runbook names the item for each step (for example `01 World - Tiddy Mountain`).
Everything is local.

This folder belongs to the Tiddy Mountain theme only. Other themes have
their own folder under `saved_items/` (see `saved_items/themes.json`).
Regenerating this theme writes here and does not touch any other theme.

## Files

- `plan.json` — full plan with every generator's goal and prompt
- `generators.json` — flat list of the generators (same content, one list)
- `runbook.md` — step-by-step prompts, item name per step, checklist and cast roster
- `map.svg` / `map.txt` — GM floor plan with staff posts, and its key
- `map_handout.svg` / `map_handout.txt` — player handout (no staff names, no hall wing)
- `map_rooms.svg` / `map_rooms.txt` — furniture-level sheet for the two big halls
- `gm_pack/back_rooms.md` — 22 back rooms behind the hall doors
- `gm_pack/keys_secrets.md` — keys, codes and secrets
- `gm_pack/night.md` — one night at the club
- `gm_pack/stats.md` — stat blocks for the 21 named staff
- `gm_pack/opening_scene.md` — session-one opening scene
- `gm_pack/arc.md` — the Velvet Ledger arc: 5 acts, 10 jobs, House Skills, unique weapons, one-long-night plan
- `glb/pass1_shell.glb` — 3D model pass 1: shell (floors, walls, slabs, stairs, 22 back rooms)
- `glb/pass2_fixtures.glb` — pass 2: + stages, runway, bars, DJ booth, restrooms, room fixtures
- `glb/pass3_furniture.glb` — pass 3: + tables, chairs, stools, booths, waiting seats
- `glb/pass4_cast_doors.glb` — pass 4: + 21 named staff posts and 22 locked hall doors
- `glb/tiddy_mountains.glb` — final 3D model (same as pass 4)
- `glb/passes.json` / `glb/passes.md` — pass list with node, triangle and size counts

## Regenerate

```bash
python -m worldsmith_planner.make_strip_club_plan
python -m worldsmith_planner.make_strip_club_map
python -m worldsmith_planner.make_strip_club_extras
python -m worldsmith_planner.make_strip_club_rooms
python -m worldsmith_planner.make_strip_club_arc
python -m worldsmith_planner.make_strip_club_glb
python -m worldsmith_planner.save_strip_club_theme
python -m worldsmith_planner.selfcheck_strip_club
```
