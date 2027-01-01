# Assets Imported — Salvage Rogue

Imported from read-only source copies. Existing sable-wake assets were not renamed, moved or deleted.

GLB support: `com.unity.cloud.gltfast` **6.22.0** is already in `Packages/manifest.json`. No package was added.

| Set | Source path or repo | Files | Format | Imports clean | GDD job |
| --- | --- | ---: | --- | --- | --- |
| BanditCamp | Local bandit-camp project, `goblin-village/goblin-village.glb` and `goblin-village/items/*.glb` | 29 | GLB (static, no rigs) | Yes: 29/29 pass Khronos glTF validation; Unity Editor import not run yet | Depth 1 Bandit Camp biome, stage and slice room kit; goblin enemies and camp props for The Bandit King (GDD 6, 11) |
| MechKit | Local thing project / `teretzdev/ironhold` at `8fa0bf8`, top-level `mech-kit.html`, `mech-*.mjs`, `mech-kit.md`, `mech-roster-40.md` | 21 | HTML, JavaScript modules, Markdown | Yes as text assets; no Unity model files yet | Chassis classes (Bulwark, Dart, Kestrel, Hex Tank, Hex Carrier), 425 parts, assembly and garage kit (GDD 3, 5, 8) |
| SalvageUnion | `teretzdev/sci-fi-frontier-and-salvage-union-handoff` (0 GLBs tracked); 51 GLBs exported from the 51-chassis preview site `salvage-union-mechs-41c7cb-preview.freebuff.site` | 51 | GLB (static, no rigs) | Yes: 51/51 pass Khronos glTF validation; Unity Editor import not run yet | Salvage Union frame line, unlockable specialist chassis and Prime-part visual base (GDD 5, appendix) |
| Worldsmith | Local checkout `C:\Users\Shadow\worldsmith_planner` (`teretzdev/worldsmith-planner`), `cyberpunk_city`, `nightshade_mile`, `tiddy_mountains`, `saved_items` | 30 | GLB (static; includes 15 duplicate `saved_items` copies) | Yes: 30/30 pass Khronos glTF validation; Unity Editor import not run yet | The Pit Stop strip-club hub layout; Nightshade Mile and CyberCity Depth 2 stages and bosses (GDD 3, 6) |
| KingRat | No local king-rat project or model files found | 0 | — | Skipped: not found locally | King Rat final boss, king-mech and rat phases (GDD 6, 10) |
| MechaAssembly | No local mecha-assembly project or model files found | 0 | — | Skipped: not found locally | Garage assembly, turntable and hardpoint reference (GDD 3, 5, appendix) |
| ProjectAssembly | No local project-assembly project or model files found | 0 | — | Skipped: not found locally | Assembly and garage part kit (GDD 3, 5, appendix) |

## Missing

- **MechKit exported models:** no mech-kit GLB or model export exists in the local ironhold checkout. The 21 files are source only. Conversion to GLB/prefabs is pending.
- **King Rat:** no local king-rat project or model files found. Model export or path needed.
- **mecha-assembly:** no local project or model files found. Model export or path needed.
- **project-assembly:** no local project or model files found. Model export or path needed.
- **Dungeon room kit:** 32 rooms / 97 files from the Google Drive `models` folder or `teretzdev.github.io/dungeon-room-kit` are not imported yet.
- **Turn This Into a:** dungeon room sets, Lakeside High, boss scene, space station, level and arena sets, and Sunken Vault code are not imported yet.
- **CVLT:** Unity work and monster parts are not imported yet.
- **salvage-rogue-game:** three.js grey-box slice and timing logic are not imported yet. Timing values from the brief: Clash Perfect 160 ms, Good 300 ms, Dodge 220 ms, Grab Escape 400 ms, Rip 350 ms.
- **Asset audit:** the "SALVAGE ROGUE: Asset Audit" artifact was not found in the connected Google Drive search. GDD jobs currently come from the GDD itself.
- **Audio and FMV:** no audio or FMV assets were found in the GDD. They remain gaps and are not invented here.
