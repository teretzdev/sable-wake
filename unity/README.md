# Breachline — Unity project

This folder is the Unity side of Breachline (planning/29-unity-move.md). It uses the
**Built-in Render Pipeline** (no URP/HDRP package) and builds all scenes, meshes, materials and UI
from code. No models, textures or audio files are imported.

## Open it

1. Install **Unity 6 (6000.0.66f2)** from Unity Hub.
2. In Unity Hub choose **Add project from disk** and pick `unity/Breachline`.
3. Let Unity import. The first import creates `Library/` and `.meta` files (both are fine to leave uncommitted;
   commit the `.meta` files with the assets).
4. The game boots from any scene through `[RuntimeInitializeOnLoadMethod]` in
   `Assets/Scripts/Unity/BreachlineGame.cs`. You can press **Play** straight away.
5. Optional: menu **Breachline > Create Main Scene** writes `Assets/Scenes/Main.unity` and adds it to
   Build Settings. The menu item also runs on first load when no Main scene exists yet.

There are no scene objects to wire in the Inspector. `ProjectVersion.txt` pins the editor version.
Input uses the classic Input Manager (`Input.GetKey` / `Input.GetAxisRaw`). The manifest has no Input System
package, so the old handling is active. If you add the Input System package, set Project Settings > Player >
Active Input Handling to **Both**.
Settings: Built-in pipeline, IMGUI HUD, Linear or Gamma colour space both work; the project was set up
without the HDRP/URP packages so the default Built-in pipeline is used.

## What is in the project

| Path | Content |
| --- | --- |
| `Assets/Scripts/Core/` | Engine-free pure C# port of the web data and rules (namespace `Breachline.Core`): raid data, raid rules, clock, camp, save, town, shops, jobs, lab, inventory, heat, lock, capers, vat, world map. No UnityEngine references. |
| `Assets/Scripts/Unity/` | Unity runtime layer: `BreachlineGame` (boot + screen switch), `CampScreen`, `HangarScreen`, `TownScreen`, `ShopScreen`, `RaidController`, `RaidWorld`, `MechKit`, `Prim`, `GuiKit`, `SaveIO`. |
| `Assets/Editor/BreachlineSetup.cs` | Editor menu item that creates the Main scene. |
| `Assets/StreamingAssets/mech-kit.json` | The mecha component kit converted from `docs/reference/ironhold-3d-ring/mech-components.mjs`: 374 parts (boxes + cylinders), 9 groups, 14 samples, 8 mech classes, 17 roster specs, 6 runner classes, material colours. |
| `Assets/StreamingAssets/mech-roster.json` | The 46 roster mechs (10 attack loops each, 460 loops, 10 AI loop profiles) from `mech-roster-40.mjs`. |
| `../Tools/CoreCheck/` | dotnet console test that compares the C# core against a TypeScript fixture and runs rule scenarios. |
| `../Tools/UnityCompileCheck/` | dotnet compile check of the Unity runtime scripts against minimal UnityEngine stubs (syntax/type check only). |

## Screens and controls

- **Camp** — the hub: build a mecha (4 common + 2 rare), pick goal and loadout, start the raid, open the
  hangar. The camp saves to `PlayerPrefs` (same versioned JSON as the web save, `SaveVersion` 1).
- **Mecha Hangar** — pages through the 46 roster mechs, each built from the component kit, with stats and
  the 10 attack loops.
- **Town** — the 3D town overworld for the current layer, built from the world data: districts, roads,
  water, buildings, trees, the bridge, all landmarks (Vault, Tower, Glasshouse, Market, shop, Docks,
  Harbor Light, the Hinge), the layer's gates and key crystals. From Camp press **ENTER TOWN**.
  - Move: **W A S D** relative to the camera. Turn the camera: **Left/Right arrows**.
  - **E** takes the layer's key crystal at its landmark, opens the shop at the shop door, or starts a
    gate channel. Stand still for 4 s to cross a gate to its other layer.
  - HUD: layer name, day and clock, light or dark, wallet, bag, shop rank, active job, heat, law name,
    a minimap (shop, gates, key) and the message log. Town progress saves to `PlayerPrefs`.
- **Shop** — opens from the shop in Town. A 3D shop interior (hardware store, neon kiosk or alchemist
  shop) behind a tabbed panel: **Jobs** (take and drop jobs, one at a time), **Stock** (rank-locked
  items, buy), **Hints** (key steps and gate hint at Rank 2), **Services** (key recharge at Rank 3,
  sell other-layer resources for 20), **Trade & Wait** (money exchange with 10% fee, charity day with
  money or tonic, Marrow Tonic brew and sell, wait to the next storm window or dusk). **Esc** or
  **BACK** returns to Town. Time runs in both Town and Shop.
  - Not in the Unity town yet: guards and chases (heat is shown and rises on key theft and gate
    crossings), the unstable-gate hazard damage and downed state, the Hinge lab rooms and Capers.
- **Raid** — the depot map from the web slice: 60 common, 12 rare, 8 heavy and 3 fuel loot spots, two
  small exits and one Heavy Exit that opens at 2:00 and is closed by the storm at 4:00, the old mecha in
  the old bay (30 s loud start; the start raises an alarm noise), one big guard in the old bay behind the
  tank in its south-east corner, 24 guards in all (12 active at once), the reactor and vent tunnel.
  Guards catch only a player on foot; a mecha outruns a chase (chase 2.4 / 2.0 m/s against 3.2 m/s).
  All five camp goals can be reached with guards on (checked by `CoreCheck`).
  - Move: **W A S D**. Turn camera: mouse (cursor locked) or **Left/Right arrows**.
  - Interact: hold **E** for the shown time (pick up, start/board/leave mecha, call exit).
  - **Esc** frees the mouse cursor; click the game and use Esc again to re-lock.
  - Camera pulls in when a wall is between it and the player.
  - HUD: timer, phase, mode, zone, bags, goal and progress, prompt bar, catch warning, minimap, result.

## Rules and data checks (no Unity needed)

```
~/.dotnet/dotnet run --project unity/Tools/CoreCheck/CoreCheck.csproj
~/.dotnet/dotnet build unity/Tools/UnityCompileCheck/UnityCompileCheck.csproj
```

`CoreCheck` reads `unity/Tools/CoreCheck/fixtures/ts-fixture.json`, written by
`node scripts/export-unity-core-fixture.mjs` (bundles the TypeScript modules with esbuild and dumps the
numbers). It checks the loot table, blockers, zone lookup, AI spawns, world buildings and trees, clock
labels, gate windows, jobs, camp and rule labels against the TypeScript output, and runs rule scenarios
(timer loss, bag limits, old mecha run, spawn safety, 1.5 s catch warning, camp build/commit, inventory,
heat, shop, lock, capers, vat, save).

`UnityCompileCheck` compiles `Assets/Scripts/Core` + `Assets/Scripts/Unity` against `UnityStubs.cs`.
It proves the scripts are valid C# with the APIs named correctly; it does not run Unity.

## Regenerate the mecha JSON

```
node scripts/export-unity-mech-kit.mjs
```

## Ported from the web game

- Raid data and rules (loot, blockers, zones, exits, storm timing, AI patrol/investigate/chase/catch),
  clock, camp/garage, save shape, shops, jobs, lab, inventory, heat, lock, capers, vat, town/world data.
- The mecha kit and roster data, shown through the mesh builder.

## Not ported yet

- Lab and caper gameplay screens (data and rules are ported, UI is not).
- Mecha combat, attack animations and mocap playback (the 460 attack loops are data only right now).
- The crawler companion, the friend/solo mode, multiplayer, and mission/job UI.
- StreamingAssets are read with `System.IO.File`; this works in the Editor and desktop builds. Android/WebGL
  builds would need a UnityWebRequest loader.
- The visual look in Unity has not been seen yet in this workspace (no Unity Editor here). Expect the first
  Play session to need lighting, fog and scale tuning.
