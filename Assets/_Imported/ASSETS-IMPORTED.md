# Assets Imported — Salvage Rogue

Batch 1, imported on January 1, 2027 from read-only source copies. Existing sable-wake assets were not renamed, moved or deleted.

GLB support: `com.unity.cloud.gltfast` **6.22.0** is already in `Packages/manifest.json`. No package was added.

| Set | Source path or repo | Files | Format | Imports clean | GDD job |
| --- | --- | ---: | --- | --- | --- |
| BanditCamp | Local bandit-camp project, `goblin-village/goblin-village.glb` and `goblin-village/items/*.glb` | 29 | GLB (static, no rigs) | Yes: 29/29 pass Khronos glTF validation with 0 errors; Unity Editor import not run yet | Depth 1 Bandit Camp biome, stage and slice room kit; goblin enemies and camp props for The Bandit King (GDD 6, 11) |
| MechKit | Local thing project / `teretzdev/ironhold` at `8fa0bf8`, top-level `mech-kit.html`, `mech-*.mjs`, `mech-kit.md`, `mech-roster-40.md` | 21 | HTML, JavaScript modules, Markdown | Yes as text assets; no Unity model files yet | Chassis classes (Bulwark, Dart, Kestrel, Hex Tank, Hex Carrier), 425 parts, assembly and garage kit (GDD 3, 5, 8) |

## Missing

- **MechKit exported models:** no mech-kit GLB or model export exists in the local ironhold checkout. The 21 files are source only. Conversion to GLB/prefabs is pending.
- **Salvage Union:** 51 GLBs from `teretzdev/sci-fi-frontier-and-salvage-union-handoff` or the preview site are not imported yet.
- **Dungeon room kit:** 32 rooms / 97 files from the Google Drive `models` folder or `teretzdev.github.io/dungeon-room-kit` are not imported yet.
- **Turn This Into a:** dungeon room sets, Lakeside High, boss scene, space station, level and arena sets, and Sunken Vault code are not imported yet.
- **Worldsmith / tiddy-mountan:** Nightshade Mile, CyberCity and strip club sets are not imported yet.
- **King Rat:** boss work is not imported yet.
- **mecha-assembly / project-assembly:** not imported yet.
- **CVLT:** Unity work and monster parts are not imported yet.
- **salvage-rogue-game:** three.js grey-box slice and timing logic are not imported yet. Timing values from the brief: Clash Perfect 160 ms, Good 300 ms, Dodge 220 ms, Grab Escape 400 ms, Rip 350 ms.
- **Asset audit:** the "SALVAGE ROGUE: Asset Audit" artifact was not found in the connected Google Drive search. GDD jobs currently come from the GDD itself.
- **Audio and FMV:** no audio or FMV assets were found in the GDD. They remain gaps and are not invented here.
