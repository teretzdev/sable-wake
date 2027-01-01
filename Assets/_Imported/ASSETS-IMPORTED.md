# Assets Imported — Salvage Rogue

Imported from read-only source copies. Existing sable-wake assets were not renamed, moved or deleted.

GLB support: `com.unity.cloud.gltfast` **6.22.0** is already in `Packages/manifest.json`. No package was added.

| Set | Source path or repo | Files | Format | Imports clean | GDD job |
| --- | --- | ---: | --- | --- | --- |
| BanditCamp | Local bandit-camp project, `goblin-village/goblin-village.glb` and `goblin-village/items/*.glb` | 29 | GLB (static, no rigs) | Yes: 29/29 pass Khronos glTF validation; Unity Editor import not run yet | Depth 1 Bandit Camp biome, stage and slice room kit; goblin enemies and camp props for The Bandit King (GDD 6, 11) |
| MechKit | Local `thing` project / `teretzdev/ironhold` at `8fa0bf8`: top-level `mech-kit.html`, `mech-*.mjs`, docs, plus 51 repo GLBs | 72 | 21 HTML/JS/Markdown + 51 GLB (static) | Source loads as text; 51/51 GLBs pass Khronos glTF validation; Unity Editor import not run yet | Chassis classes (Bulwark, Dart, Kestrel, Hex Tank, Hex Carrier), 425 parts, assembly kit; Funhouse, room, yard and depot reference sets (GDD 3, 5, 6, 8) |
| SalvageUnion | `teretzdev/sci-fi-frontier-and-salvage-union-handoff` (0 GLBs tracked); 51 GLBs exported from the 51-chassis preview site `salvage-union-mechs-41c7cb-preview.freebuff.site` | 51 | GLB (static, no rigs) | Yes: 51/51 pass Khronos glTF validation; Unity Editor import not run yet | Salvage Union frame line, unlockable specialist chassis and Prime-part visual base (GDD 5, appendix) |
| Worldsmith | Local checkout `C:\Users\Shadow\worldsmith_planner` (`teretzdev/worldsmith-planner`), `cyberpunk_city`, `nightshade_mile`, `tiddy_mountains` | 15 | GLB (static; duplicates removed) | Yes: 15/15 pass Khronos glTF validation; Unity Editor import not run yet | The Pit Stop strip-club hub layout; Nightshade Mile and CyberCity Depth 2 stages and bosses (GDD 3, 6) |
| DungeonKit | `teretzdev/dungeon-room-kit` cloned to temp; `rooms/<room>/<room>.glb` | 15 | GLB (static) | Yes: 15/15 pass Khronos glTF validation; Unity Editor import not run yet | Base modular room tile kit for all biomes and The Old Mile Dungeon (GDD 4, appendix) |
| KingRat | Recorded Freebuff path `local-projects\653e47ef-...` -> `D:\UnityProjects\Sable-Wake-workspace`; `docs/reference` and `planning/reference` | 38 | GLB (static; reference copies, 30 Worldsmith duplicates) | Partial: 34/38 pass; 2 unique Riverwatch GLBs have 1 texture/UV error each (copied twice); Unity Editor import not run yet | King Rat final boss room and scrap-world reference (GDD 6, 10); no dedicated King Rat model |
| MechaAssembly | Recorded Freebuff path `local-projects\5b14e1c0-...`; only `.freebuff` metadata | 0 | — | Skipped: folder found, no model files | Garage assembly, turntable and hardpoint reference (GDD 3, 5, appendix) |
| ProjectAssembly | Recorded Freebuff paths `local-projects\b63c0bc4-...` and `local-projects\fcf8ab9b-...`; docs, planning, metadata and one ZIP, no models | 0 | — | Skipped: folders found, no model files | Assembly and garage part kit (GDD 3, 5, appendix) |
| CVLT | Recorded Freebuff path `local-projects\45847447-...` with `TheWork` link to `D:\TheWork`; procedural Unity project | 0 | — | Skipped: folder found, no GLB/FBX/OBJ files | CVLT monster enemy pool, Prime parts and The Old Mile Dungeon boss (GDD appendix) |
| TurnThisIntoA | Recorded Freebuff cloud paths `cloud-projects\ae35dac9-...` (ZIP is a WebGL build, no models) and `cloud-projects\64620fe1-...` (metadata only) | 0 | — | Skipped: folders found, no model files | Dungeon/Lakeside High/station/arena sets and Sunken Vault code (GDD 4, 6, appendix) |

## Missing

- **MechKit mech exports:** the 425-part kit and chassis presets are still procedural three.js source. No exported mech GLB exists yet. Conversion to GLB/prefabs is pending.
- **King Rat dedicated model:** the recorded `king-rat` path is the Sable-Wake workspace with reference GLBs. No rat or king-mech model was found.
- **mecha-assembly:** folder found, no model files. Model export or path needed.
- **project-assembly:** folders found, no model files. Model export or path needed.
- **CVLT:** folder found, no GLB/FBX/OBJ files; procedural Unity project only. Monster parts and boss need extraction or rebuild.
- **Turn This Into a:** cloud folders found, no model files on disk; attachment ZIP is a WebGL build only. Dungeon, Lakeside High, boss, station, level and arena sets, and Sunken Vault code still need an export.
- **Dungeon room kit, full Drive set:** the public repo supplied 15 room GLBs; the larger Google Drive `models` folder set (reported as 32 rooms / 97 files) is not imported yet.
- **salvage-rogue-game:** three.js grey-box slice and timing logic are not imported yet. Timing values from the brief: Clash Perfect 160 ms, Good 300 ms, Dodge 220 ms, Grab Escape 400 ms, Rip 350 ms.
- **Asset audit:** the "SALVAGE ROGUE: Asset Audit" artifact was not found in the connected Google Drive search. GDD jobs currently come from the GDD itself.
- **Audio and FMV:** no audio or FMV assets were found in the GDD. They remain gaps and are not invented here.
