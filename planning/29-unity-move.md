# 29 — Unity move (start of the Unity phase)

Status: started 2026-12-25. Step 6 of `planning/23-raid-basis.md` ("Unity move") is now under way.
The web game is unchanged and still passes its checks; the Unity project lives beside it.

## Decision

- Unity project at `unity/Breachline` (Unity 6, `6000.0.66f2`), **Built-in Render Pipeline** (no URP/HDRP
  package), IMGUI HUD (`OnGUI`), no scene objects: `BreachlineGame` boots with
  `[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]`.
- All art is built in code from primitives (boxes, cylinders, combined mech meshes). No downloaded models
  or textures.
- Data and rules are ported to engine-free C# under `Assets/Scripts/Core` (`Breachline.Core`), so they
  compile and run under plain dotnet. This follows the earlier rule: data and rules stay engine-free.

## What was converted

| Web source | Unity side |
| --- | --- |
| `src/data/raid.ts`, `src/game/raid.ts` | `Core/RaidData.cs`, `Core/RaidRules.cs` (all 83 loot spots, 96 blockers, 24 AI spawns, exits, storm timings, hold-E actions, old mecha run, camp booking) |
| `src/game/clock.ts`, `camp.ts`, `save.ts` | `Core/Clock.cs`, `Core/Camp.cs`, `Core/Save.cs` |
| `src/data/town.ts`, `world.ts` | `Core/TownData.cs` (+ palettes), `Core/WorldData.cs` (99 buildings, 20 trees, walk rules, hills, bay) |
| `src/data/shops.ts`, `jobs.ts`, `lab.ts` | `Core/ShopsData.cs`, `Core/JobsData.cs`, `Core/LabData.cs` |
| `src/game/inventory.ts`, `heat.ts`, `shop.ts`, `lock.ts`, `capers.ts`, `vat.ts` | `Core/RulesMisc.cs` |
| `docs/reference/ironhold-3d-ring/mech-components.mjs` | `Assets/StreamingAssets/mech-kit.json` (374 parts, 9 groups, 14 samples, 8 classes, 17 roster specs, 6 runner classes, material colours) |
| `docs/reference/ironhold-3d-ring/mech-roster-40.mjs` | `Assets/StreamingAssets/mech-roster.json` (46 mechs, 460 attack loops, 10 AI loop profiles) |

Regenerate the mecha JSON with `node scripts/export-unity-mech-kit.mjs`.

## Unity runtime scripts (`Assets/Scripts/Unity`)

- `BreachlineGame` — boot, camera, screen switch (Camp / Hangar / Raid), camp save/commit.
- `CampScreen` — campfire hub, stash, build mecha, goal and loadout, start raid, hangar link.
- `HangarScreen` — 46 roster mechs built from the kit, pages of 12, stats and attack list.
- `RaidController` — first-person movement with the same `RaidBlocked` tests as the web, third-person
  camera with wall clip, hold-E actions, AI guard visuals by state, HUD, minimap, catch warning, result.
- `RaidWorld` — depot geometry from `RaidData` (walls, doors, gates, vents, cover, exits, reactor, old
  mecha, loot), reactor pulse, storm look (dark red fog and light).
- `MechKit` — kit/roster loader and combined mesh builder (one submesh per material, emissive and glass
  materials). `Prim`, `GuiKit`, `SaveIO` are helpers.

## Verification done here

- `~/.dotnet/dotnet run --project unity/Tools/CoreCheck/CoreCheck.csproj` → 190 passed, 0 failed.
  It checks the C# data against `unity/Tools/CoreCheck/fixtures/ts-fixture.json` (built from the TypeScript
  by `node scripts/export-unity-core-fixture.mjs`) and runs rule scenarios.
- `~/.dotnet/dotnet build unity/Tools/UnityCompileCheck/UnityCompileCheck.csproj` → succeeds. The Unity
  runtime scripts compile against minimal UnityEngine stubs (syntax, types, member names).
- Web code was not changed in this step.

## Not verified yet

There is no Unity Editor, licence or player build in this workspace. The project has **not** been opened
in Unity, no scene has been run, and nothing has been seen on screen. First Play session in the Editor
should check: shader availability (`Standard`), lighting/fog levels, mech scale in hangar and camp, camera
height and wall clip, UI scaling at 16:9 and 16:10, and keyboard focus/cursor lock.

## Next steps

1. Open the project in Unity 6, press Play, fix visual and input issues from the first run.
2. Add the town overworld, shop, lab and caper screens (the data and rules are already ported).
3. Mecha combat and attack loops: animation playback for the 460 loops, rig from `mechClasses` walk data.
4. Decide on URP or HDRP later for lighting quality; the MVP keeps Built-in for zero setup.
