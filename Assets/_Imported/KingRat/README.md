# KingRat

## Source

Freebuff Desktop records the project **king-rat** at `C:\Users\Shadow\.config\freebuff-desktop\local-projects\653e47ef-87a6-422e-a5ee-21c323a37863`. That path is a link to `D:\UnityProjects\Sable-Wake-workspace`.

Copied read-only: **38 GLB files** found under `docs/reference` and `planning/reference` in that workspace, keeping their paths here. These are reference sets, not a dedicated King Rat model: 30 are Worldsmith duplicate copies, and the rest are `Sablewake.glb`, `riverwatch-junkyard.glb`, `riverwatch-warparty.glb` and `ironhold-mecha-depot-ring.glb` reference copies.

## GDD job

**KING RAT**, final boss at the bottom of Nightshade Mile (GDD sections 6 and 10). Phase 1 is a cobbled king-mech made of stolen parts; phase 2 is a huge rat in the pipes; phase 3 is a long clash chain. The fight uses the grab-escape prompt (400 ms) and a boss Cut part. The copied models can serve as boss-room and scrap-world reference only.

## Import state

34 of 38 GLBs pass Khronos glTF validation with 0 errors. The 2 unique Riverwatch models (`riverwatch-junkyard.glb`, `riverwatch-warparty.glb`, each copied twice) have 1 error: `MESH_PRIMITIVE_TOO_FEW_TEXCOORDS` (a material uses UVs that mesh 4 does not have). Unity Editor import is not run yet.

No dedicated King Rat rat or king-mech model was found. That gap is still open.
