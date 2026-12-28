# Tiddy Mountain - GLB generation passes

3D floor model of the strip club venue in glTF 2.0 binary format (.glb).
Every pass is a full model: it holds all earlier passes plus new content.
Metres, Y up. Dead-End Hall Wing sits one storey down (Y = -3.4 m).

| Pass | File | Adds | Nodes (+added) | Triangles | Size |
|---|---|---|---|---|---|
| 1 - Shell | `pass1_shell.glb` | Floors, walls, slabs, stairs and the 22 back rooms: 2 very large rooms, entrance foyer, central hall, back-of-house hall, restroom hall, 15 small rooms, 4 restrooms and the lower Dead-End Hall Wing with Hall 1 and Hall 2. | 104 (+104) | 3132 | 264936 B |
| 2 - Fixtures | `pass2_fixtures.glb` | Main stage, runway, poles and rail posts, DJ booth, Main Bar and back bar, Stage 2, oval Velvet Bar, security desk, coat check, host podium, entrance doors, restroom stalls and sinks, and the fixtures of the small rooms (vanities, desk, safe, shelves, kitchen, cot, CCTV console, benches, banquettes). | 151 (+47) | 5296 | 405524 B |
| 3 - Furniture | `pass3_furniture.glb` | Tables and chairs (T1-T11, L1-L5, VIP 1-4, Champagne, 3 dance booths, break room), banquette booths (B1-B4, LB1-LB3), 9 Main Bar stools, 12 Velvet Bar stools and the 16 foyer waiting seats. | 187 (+36) | 17400 | 927304 B |
| 4 - Cast and locked doors | `pass4_cast_doors.glb` | The 21 named staff posts as coloured tokens (owner, bar, server, dancer, security, host, DJ) and the 22 locked doors of the Dead-End Hall Wing (A1-A7, B1-B9, C1-C3, D1-D3). | 252 (+65) | 21456 | 1118104 B |

Final model: `tiddy_mountains.glb` (same bytes as pass 4, 1118104 bytes, sha256 `b1ec830b5edd7bde...`).

Regenerate: `python -m worldsmith_planner.make_strip_club_glb`

View: open any `.glb` in a glTF viewer (Blender, Windows 3D Viewer, gltf-viewer.donmccurdy.com).
Node names and extras (room, kind, staff, door, pass) carry the plan data.
