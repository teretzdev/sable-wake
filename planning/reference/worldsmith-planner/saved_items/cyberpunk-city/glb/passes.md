# Cyberpunk City (Neon Hollow) - GLB generation passes

3D city model of Neon Hollow in glTF 2.0 binary format (.glb).
Every pass is a full model: it holds all earlier passes plus new content.
Metres, Y up. 16 district tiles (4x4, 1 tile = 10 m), the Neon Colosseum on the 2x2
centre tiles, the maglev skybridge at Y = 8.2 m and the arena vault at Y = -4.0 m.

| Pass | File | Adds | Nodes (+added) | Triangles | Size |
|---|---|---|---|---|---|
| 1 - Shell | `pass1_shell.glb` | Ground slab, energy-barrier perimeter, 16 district tile floors and curbs, Neon Colosseum seating tiers (3 rings x 16 blocks), skybridge deck and columns, and the arena vault shell. | 44 (+44) | 1728 | 138740 B |
| 2 - Fixtures | `pass2_fixtures.glb` | City buildings on the 12 block tiles, arena stage, energy ring, holo stage and dais, skybridge railings, secure server room (4 racks, 5 laser bars, plasma blade), hab-pod garden and coolant pool, control-room server stacks and console, AI shrine altar, 5 shop kiosks and the 4 rooftop skycarbare pads. | 78 (+34) | 3420 | 256972 B |
| 3 - Props | `pass3_props.glb` | Skybridge supply crates (4) and drone alcove, 4 skycars on the rooftop pads, market stalls and crates, 4 cover crates, 2 hardware crates, the 3 mesh nodes (Gate Code parts) and the data core on the arena stage. | 91 (+13) | 3864 | 294080 B |
| 4 - Cast, exfils and vault | `pass4_cast_exfils_vault.glb` | The 4 named NPCs as coloured tokens (Fixer Vel, Corp Exec Syn, AI-pantheon priest, Arena champion Kane), the 5 exfil pads (E1-E5), the vault door with 3 locks, the 4 vault loot crates (Neon Crown, Hollow Runner, Corp Mantle, Med-gel and ammo) and 2 quest beacons. | 110 (+19) | 5336 | 364264 B |

Final model: `cyberpunk_city.glb` (same bytes as pass 4, 364264 bytes, sha256 `6581fb59d8a3aa23...`).

Regenerate: `python -m worldsmith_planner.make_cyberpunk_glb`

View: open any `.glb` in a glTF viewer (Blender, Windows 3D Viewer, gltf-viewer.donmccurdy.com).
Node names and extras (tile, zone, room, kind, npc, exfil, lock, pass) carry the plan data.
