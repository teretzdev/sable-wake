# Nightshade Mile - GLB generation passes

3D district model of the Nightshade Mile club district in glTF 2.0 binary format (.glb).
Every pass is a full model: it holds all earlier passes plus new content.
Metres, Y up. 11 blocks (B1-B11), 3 alleys, 2 streets, 5 exfil pads, 9 cut-throughs.
The hidden Vault Room sits one level down (Y = -3.6 m) under Club Halcyon (B2).

| Pass | File | Adds | Nodes (+added) | Triangles | Size |
|---|---|---|---|---|---|
| 1 - Shell | `pass1_shell.glb` | District ground slab, 3 alleys (Rat Run, Bone Alley, Static Lane), 2 streets (Hush Street, Velvet Row), 11 block shells (floors and walls) and the hidden Vault Room under Club Halcyon with its tunnel from the Cannery. | 32 (+32) | 828 | 75036 B |
| 2 - Fixtures | `pass2_fixtures.glb` | Club Halcyon (dance floor, stage, DJ booth, main bar, east bar, chill room, breaker room), Hotel Velvet (lobby, lobby office, lift, hotel bar, penthouse floor), The Pit (cage, betting, bar, back office), Skyrail Station (3 platforms, ticket hall, newsstand), Garage Lift (5-car stack, lift), Canal Dock (water, skiff, boat lockers, sluice gate), Neon Arcade Market (4 stalls, ripperdoc chair, fence stall, lockers, noodle counters), Bone Alley Tenements (3 rows of 5 rooms), Subway Stair (stair landing, 3 vending machines), Cannery (10 lockers, loading bay, cold room), Bassment (cave floor, cave bar, cloakroom) and Static Lane Yard (3 containers). | 75 (+43) | 2164 | 180376 B |
| 3 - Props | `pass3_props.glb` | The 15 loot nodes (HAL-BAR, HAL-VIP, DJ, HUSH, OFFICE, PENT, PIT-SAFE, BASS-CLOAK, MKT-LOCKERS, CAN-LOCKERS and vault crates V1-V5), the 5 exfil pads (E1-E5), the 9 cut-through markers (P1-P9, P8 hidden), the 3 breaker boxes, street cover, Velvet Row steam vents, Static Lane Yard cover and the Cannery hatch. | 111 (+36) | 3536 | 267788 B |
| 4 - Cast and vault locks | `pass4_cast_locks.glb` | The 17 named cast tokens (12 Velvet Jackals: Vanta Six, Rook Halloran, Moxie Cyan, Deacon Pale, Sister Static, Tally Vane, Gutter Saint, Nyx Caliber, Kilowatt Brask, Lace Marrow, Pup Mendoza, Old Cass; 5 neutrals: Mama Ocho, Splice, Toll, Wick, Inspector Vale) and the vault door with its 3 locks (Vault Key, Gate Code, Rave Override). | 132 (+21) | 6440 | 376152 B |

Final model: `nightshade_mile.glb` (same bytes as pass 4, 376152 bytes, sha256 `f95e9fc09f776614...`).

Regenerate: `python -m worldsmith_planner.make_club_district_glb`

View: open any `.glb` in a glTF viewer (Blender, Windows 3D Viewer, gltf-viewer.donmccurdy.com).
Node names and extras (block, room, kind, cast, exfil, loot, lock, pass) carry the plan data.
