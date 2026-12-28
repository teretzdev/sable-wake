# Nightshade Mile — saved theme

- theme folder: `saved_items/NightshadeMile/`
- plan id: `plan-club-district-nightshade-mile`
- generators: **22** (all filled, every prompt distinct)
- goal: Plan Nightshade Mile, a PvPvE looter-shooter multiplayer raid map: one large labyrinthine cyberpunk club district, a rival gang (the Velvet Jackals) and their territory, raves and night scene, multiple endings (kill all gang members, ditch them, fail, unlock a hidden loot room) and exfils that players choose to use.

Save the 22 generator results in this folder (`saved_items/NightshadeMile/`).
The runbook names the item for each step (for example `01 World - Nightshade Mile`).
Everything is local.

This folder belongs to the Nightshade Mile theme only. Other themes have
their own folder under `saved_items/` (see `saved_items/themes.json`).
Regenerating this theme writes here and does not touch any other theme.

## Files

- `plan.json` — full plan with every generator's goal and prompt
- `generators.json` — flat list of the generators (same content, one list)
- `runbook.md` — step-by-step prompts, save path per step, checklist, cast roster and endings
- `map.svg` / `map.txt` — GM district map (blocks, venues, cut-throughs, exfils, vault, endings)
- `map_handout.svg` / `map_handout.txt` — player handout (no vault, tunnel, endings or gang names)
- `map_interiors.svg` / `map_interiors.txt` — Club Halcyon, Hotel Velvet and the Vault Room
- `gm_pack/district.md` — 9 blocks, 6 venues, alleys, cut-throughs, exfils, loot nodes
- `gm_pack/vault.md` — the hidden Vault Room, its 3 locks and its loot
- `gm_pack/endings.md` — Total Wipe, Ditch, Fail, Loot Room and the exfil rules
- `gm_pack/night.md` — the 10-beat raid clock, alarm meter, d6 disruption, rave rules
- `gm_pack/stats.md` — 20 stat blocks (12 named Velvet Jackals + 8 mooks)
- `gm_pack/opening_scene.md` — 23:00 drop-in scene
- `gm_pack/arc.md` — the Crown Job arc: 5 acts, 10 jobs, Mile Skills, unique loot, one-long-raid plan
- `glb/pass1_shell.glb` — 3D model pass 1: shell (ground, 3 alleys, 2 streets, 11 block shells, hidden Vault Room and tunnel)
- `glb/pass2_fixtures.glb` — pass 2: + Club Halcyon, Hotel Velvet, The Pit, Skyrail, Garage Lift, Canal Dock, market, tenements, subway, Cannery, Bassment, yard fixtures
- `glb/pass3_props.glb` — pass 3: + 15 loot nodes (incl. vault crates V1-V5), 5 exfil pads, 9 cut-through markers, 3 breaker boxes, cover and hatch
- `glb/pass4_cast_locks.glb` — pass 4: + 17 named cast tokens (12 Velvet Jackals + 5 neutrals) and the vault door with 3 locks
- `glb/nightshade_mile.glb` — final 3D model (same as pass 4)
- `glb/passes.json` / `glb/passes.md` — pass list with node, triangle and size counts

## Regenerate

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
