# Sable-Wake handoff — Ironhold mech kit and Garage roster (29 Dec 2026)

Start here. This bundle holds the parts from the Sable-Wake build chat `bcb045b224925db0a336b4ea` that put the Ironhold mech kit and the 46 roster mechs into the Garage configurator (item 1). It also holds the conversation record. Use the link list below to reach every resource in the public repo or on the live web.

- Chat id: `bcb045b224925db0a336b4ea`
- Dates: 23 Dec 2026 to 29 Dec 2026 (UTC)
- Repo (public): https://github.com/teretzdev/sable-wake
- This folder: https://github.com/teretzdev/sable-wake/tree/main/handoff/2026-12-29
- Zip download: https://github.com/teretzdev/sable-wake/raw/main/handoff/sable-wake-handoff-2026-12-29.zip
- Live web build (Three.js, OhMyGame): https://ohmygame.ai/g/y9phbg

## What is in the zip

| Path in the zip | What it is |
|---|---|
| `README.md` | This file: contents, checks, and the full link list. |
| `conversation.md` | Conversation record for chat `bcb045b224925db0a336b4ea`. |
| `ironhold/data/` | `mech-kit.json` (374 kit parts) and `mech-roster.json` (46 roster mechs, 460 attacks) with Unity `.meta` files, as used by the Garage. |
| `ironhold/source/` | Ironhold kit generator sources: `mech-components.mjs`, `mech-part-helpers.mjs`, `mech-parts-*.mjs` (gladiator, heavy, heroes, humanoid, runners, simian, spiders-tanks), `mech-roster-40.mjs`, ring build and viewer scripts, `package.json`, `ring-3d.html`, `README.md`. |
| `ironhold/ring/` | Ring level reference: `ring-collision.json`, ring README, renders manifest, session log, WorldSmith map item 54 (map JSON, raw JSON, Markdown). The 5.4 MB GLB and 12 PNG renders are linked below, not in the zip. |
| `ironhold/export-unity-mech-kit.mjs` | Exporter that reads the kit sources and writes the two data files. |
| `configurator/Assets/` | Configurator code and Unity `.meta` files: `IronholdKit.cs`, `IronholdMechView.cs`, `RosterCatalog.cs`, `GarageUI.cs`, `MiniJson.cs`, `GarageSceneBuilder.cs`, `GarageSelfTest.cs`, `SceneCaptureTool.cs`. |
| `docs/` | Copies of the updated `HANDOFF.md`, `README.md`, `TASKS.md`, decisions log, chat index, and session notes. |

## Checks run

- `node scripts/export-unity-mech-kit.mjs`: all 10 export checks OK. Wrote `mech-kit.json` (730,592 B) and `mech-roster.json` (359,812 B).
- Dotnet 8 stub harness (`Temp/ironhold-check/`, not committed): 33 checks PASS, `IRONHOLD ALL PASS`. It loads the real JSON, checks all 46 mechs and 460 attacks, checks all specs resolve, builds all 46 meshes (1,296 to 6,760 vertices, 7 to 12 submeshes), checks the roster texts and wrap, and checks view replace and clear.
- `dotnet build -p:DefineConstants=UNITY_WEBGL` on the harness: 0 errors.

## Not checked

- There is no Unity Editor in the VM, and the PC Unity MCP was offline. Unity did not compile `GarageUI.cs`, `IronholdKit.cs`, `IronholdMechView.cs`, `RosterCatalog.cs`, `GarageSceneBuilder.cs`, `SceneCaptureTool.cs` or `GarageSelfTest.cs`.
- Nothing was viewed in Unity or in a browser. No screenshot of the new Garage bay or roster panel exists.
- `Assets/Scenes/Garage.unity` is stale (it still holds the old 8-box `Box Mech`). Rebuild it on the PC with **Breachline > Build Garage Scene**, or run `GarageSelfTest.Run` (it calls the builder first).
- The Ironhold reference states no licence (T51). Do not ship it until the licence is checked.

## Changes in this pass (decision row 82)

- Garage bay: the 8-box mech is replaced by `IronholdMechView` (one mesh child, one submesh per kit material, scale 0.85 at reference height 3.6 m).
- Roster picker: bottom-centre panel with Prev `<` and Next `>` buttons, uppercase mech name, `ROSTER nn / 46` counter, role line, detail line, and design line. Both buttons are in the keyboard menu list.
- 46 roster mechs are paired to kit models by role (`IronholdKit.RosterSpecPairs`, 30 distinct models used). The pairing, the scale, and the panel layout are guesses.
- `GarageSceneBuilder`, `SceneCaptureTool` and `GarageSelfTest` use the new view. Decisions log row 82, T11 note, T51 note, `README.md`, `HANDOFF.md` and the `ironhold-3d-ring` chat row are updated.

## Resource links (full URLs)

### Repo and live build

| Resource | Link |
|---|---|
| Repo home | https://github.com/teretzdev/sable-wake |
| Repo tree | https://github.com/teretzdev/sable-wake/tree/main |
| This handoff folder | https://github.com/teretzdev/sable-wake/tree/main/handoff/2026-12-29 |
| Handoff zip | https://github.com/teretzdev/sable-wake/raw/main/handoff/sable-wake-handoff-2026-12-29.zip |
| Live web build (Three.js) | https://ohmygame.ai/g/y9phbg |
| Ironhold source repo (`teretzdev/ironhold`, commit `b9432be`) | https://github.com/teretzdev/ironhold/tree/b9432beb4c26e35d8724342d82f1fe5abc23ff69 |

### Garage configurator code

| Resource | Link |
|---|---|
| `IronholdKit.cs` | https://github.com/teretzdev/sable-wake/blob/main/Assets/Scripts/Garage/IronholdKit.cs |
| `IronholdMechView.cs` | https://github.com/teretzdev/sable-wake/blob/main/Assets/Scripts/Garage/IronholdMechView.cs |
| `RosterCatalog.cs` | https://github.com/teretzdev/sable-wake/blob/main/Assets/Scripts/Garage/RosterCatalog.cs |
| `MiniJson.cs` | https://github.com/teretzdev/sable-wake/blob/main/Assets/Scripts/Data/MiniJson.cs |
| `GarageUI.cs` | https://github.com/teretzdev/sable-wake/blob/main/Assets/Scripts/UI/GarageUI.cs |
| `GarageSceneBuilder.cs` | https://github.com/teretzdev/sable-wake/blob/main/Assets/Editor/GarageSceneBuilder.cs |
| `GarageSelfTest.cs` | https://github.com/teretzdev/sable-wake/blob/main/Assets/Editor/GarageSelfTest.cs |
| `SceneCaptureTool.cs` | https://github.com/teretzdev/sable-wake/blob/main/Assets/Editor/SceneCaptureTool.cs |
| Garage scene (stale, rebuild on PC) | https://github.com/teretzdev/sable-wake/blob/main/Assets/Scenes/Garage.unity |

### Ironhold data and exporter

| Resource | Link |
|---|---|
| `mech-kit.json` (374 parts) | https://github.com/teretzdev/sable-wake/blob/main/Assets/StreamingAssets/data/mech-kit.json |
| `mech-roster.json` (46 mechs) | https://github.com/teretzdev/sable-wake/blob/main/Assets/StreamingAssets/data/mech-roster.json |
| `export-unity-mech-kit.mjs` | https://github.com/teretzdev/sable-wake/blob/main/scripts/export-unity-mech-kit.mjs |

### Ironhold kit and ring sources (reference copies in the repo)

| Resource | Link |
|---|---|
| Reference README | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/README.md |
| `mech-components.mjs` | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/mech-components.mjs |
| `mech-part-helpers.mjs` | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/mech-part-helpers.mjs |
| `mech-parts-gladiator.mjs` | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/mech-parts-gladiator.mjs |
| `mech-parts-heavy.mjs` | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/mech-parts-heavy.mjs |
| `mech-parts-heroes.mjs` | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/mech-parts-heroes.mjs |
| `mech-parts-humanoid.mjs` | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/mech-parts-humanoid.mjs |
| `mech-parts-runners.mjs` | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/mech-parts-runners.mjs |
| `mech-parts-simian.mjs` | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/mech-parts-simian.mjs |
| `mech-parts-spiders-tanks.mjs` | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/mech-parts-spiders-tanks.mjs |
| `mech-roster-40.mjs` (roster specs) | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/mech-roster-40.mjs |
| `build-ring3d.mjs` | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/build-ring3d.mjs |
| `ring-viewer.config.mjs` | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/ring-viewer.config.mjs |
| `level-viewer.mjs` | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/level-viewer.mjs |
| `ring-collision.json` | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/worldsmith/mecha-depot/3d-ring/ring-collision.json |
| Ring GLB (5.4 MB) | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/worldsmith/mecha-depot/3d-ring/ironhold-mecha-depot-ring.glb |
| Ring renders folder (12 PNG) | https://github.com/teretzdev/sable-wake/tree/main/docs/reference/ironhold-3d-ring/worldsmith/mecha-depot/3d-ring/renders |
| Ring README | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/worldsmith/mecha-depot/3d-ring/README.md |
| Ring session log | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/worldsmith/mecha-depot/3d-ring/session-log-2026-12-23.md |
| Map item 54 raw JSON | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/worldsmith/mecha-depot/raw/54_procgenMap_ironhold-mecha-depot-ring-floorplan-worldsmith-generated.json |
| Map item 54 map JSON | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/worldsmith/mecha-depot/maps/54_procgenMap_ironhold-mecha-depot-ring-floorplan-worldsmith-generated.map.json |
| Map item 54 Markdown | https://github.com/teretzdev/sable-wake/blob/main/docs/reference/ironhold-3d-ring/worldsmith/mecha-depot/md/54_procgenMap_ironhold-mecha-depot-ring-floorplan-worldsmith-generated.md |

### Docs, records, and earlier parts

| Resource | Link |
|---|---|
| `HANDOFF.md` | https://github.com/teretzdev/sable-wake/blob/main/HANDOFF.md |
| `README.md` | https://github.com/teretzdev/sable-wake/blob/main/README.md |
| `TASKS.md` (T11, T51) | https://github.com/teretzdev/sable-wake/blob/main/TASKS.md |
| Decisions log (row 82) | https://github.com/teretzdev/sable-wake/blob/main/planning/32-decisions-log.md |
| Chat merge index | https://github.com/teretzdev/sable-wake/blob/main/planning/chats/README.md |
| Ironhold handoff reply | https://github.com/teretzdev/sable-wake/blob/main/planning/chats/ironhold-3d-ring/reply.md |
| Ironhold manifest | https://github.com/teretzdev/sable-wake/blob/main/planning/chats/ironhold-3d-ring/manifest.json |
| Conversation record (text) | https://github.com/teretzdev/sable-wake/blob/main/handoff/2026-12-29/conversation.md |
| Session note (this pass) | https://github.com/teretzdev/sable-wake/blob/main/.session/sessions/s-20261229-2030-ironhold.md |
| Moveen squad scene (earlier in chat) | https://github.com/teretzdev/sable-wake/blob/main/Assets/Scenes/MoveenSquad.unity |
| Moveen builder (earlier in chat) | https://github.com/teretzdev/sable-wake/blob/main/Assets/Editor/MoveenEmeraldBuilder.cs |
| WebGL publish script (earlier in chat) | https://github.com/teretzdev/sable-wake/blob/main/scripts/publish-unity-webgl.mjs |
| Freebuff / OhMyGame setup notes | https://github.com/teretzdev/sable-wake/blob/main/planning/26-ai-setup.md |
| Freebuff bridge repo (third party) | https://github.com/Godde3s/freebuff-9router-provider |

### Not in the repo (no public link)

- Emerald AI 2025 and the Moveen / `2 leg robot` prefab: owned Unity assets that live on the user's PC only.
- Freebuff login and API keys: kept on the user's PC, never in the repo.

## Next steps

1. On the PC, rebuild the Garage scene and check the new bay picture and the roster panel: **Breachline > Build Garage Scene**, or run `GarageSelfTest.Run`.
2. Item 2: put the rigged Moveen `2 leg robot` in the configurator and wire the 460 attack loops.
3. Then the Union Crawler hub, then the Ironhold ring level.
4. Clear the Ironhold licence (T51) before shipping the kit.
