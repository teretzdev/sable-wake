# Cyberpunk City — saved theme

- theme folder: `saved_items/cyberpunk-city/`
- plan id: `plan-cyberpunk-city-full`
- generators: **22** (all filled, every prompt distinct)
- goal: Full 22-generator cyberpunk city plan: every Worldsmith generator refit from fantasy to cyberpunk equivalents, each with its own distinct goal, input_prompt, and powers section (six superpowers with implants/AI/altreum justification, limits, and cost).

Save the 22 generator results in this folder (`saved_items/cyberpunk-city/`).
The runbook names the item for each step. Everything is local.

This folder belongs to the Cyberpunk City theme only. Other themes have
their own folder under `saved_items/` (see `saved_items/themes.json`).
Regenerating this theme writes here and does not touch any other theme.

## Files

- `plan.json` — full plan with every generator's goal and prompt
- `generators.json` — flat list of the generators (same content, one list)
- `runbook.md` — step-by-step prompts
- `map.svg` / `map.txt` — city map (districts, arena, shops, rooftop skycar patios)
- `map_town.svg` / `map_town.txt` — town map (same refits, organic layout)
- `gm_pack/district.md` — tile grid, zones, shops, rooftop patios, exfils
- `gm_pack/vault.md` — arena vault, 3 locks, loot
- `gm_pack/night.md` — 10-beat night clock
- `gm_pack/stats.md` — NPC and mook stat blocks
- `gm_pack/opening_scene.md` — 19:00 drop-in scene
- `gm_pack/arc.md` — the Hollow Run arc: 5 acts, 10 jobs, City Skills, unique loot, one-long-night plan
- `glb/pass1_shell.glb` — 3D model pass 1: shell (ground, barrier walls, 16 tile floors, arena tiers, skybridge, vault shell)
- `glb/pass2_fixtures.glb` — pass 2: + city buildings, arena stage, server room, hab-pod, control room, shrine, shops, rooftop pads
- `glb/pass3_props.glb` — pass 3: + skybridge crates and drone alcove, skycars, market stalls, cover crates, mesh nodes, data core
- `glb/pass4_cast_exfils_vault.glb` — pass 4: + 4 named NPCs, 5 exfil pads, vault door, 3 locks, vault loot, quest beacons
- `glb/cyberpunk_city.glb` — final 3D model (same as pass 4)
- `glb/passes.json` / `glb/passes.md` — pass list with node, triangle and size counts

## Regenerate

```bash
python -m worldsmith_planner.make_cyberpunk_plan
python -m worldsmith_planner.make_cyberpunk_map
python -m worldsmith_planner.make_cyberpunk_town_map
python -m worldsmith_planner.make_cyberpunk_arc
python -m worldsmith_planner.make_cyberpunk_gm
python -m worldsmith_planner.make_cyberpunk_glb
python -m worldsmith_planner.save_cyberpunk_theme
python -m worldsmith_planner.selfcheck_cyberpunk
```
