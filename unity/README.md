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
| `Assets/Scripts/Core/` | Engine-free pure C# port of the web data and rules (namespace `Breachline.Core`): raid data, raid rules, clock, camp, save, town, shops, jobs, lab, inventory, heat, town law (guards, chases, warrant, hazard, downed), lock, capers, vat, world map. No UnityEngine references. |
| `Assets/Scripts/Unity/` | Unity runtime layer: `BreachlineGame` (boot + screen switch), `CampScreen`, `HangarScreen`, `TownScreen` (with `TownScreenGuards`), `ShopScreen`, `RaidController`, `RaidWorld`, `MechKit`, `Prim`, `GuiKit`, `SaveIO`. |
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
  - Move: **W A S D** relative to the camera. Turn the camera: **Left/Right arrows**, or hold the
    left mouse button and drag. Tilt the camera: **Up/Down arrows** or mouse drag (10-66 deg).
  - The camera pulls in when a building, the Hinge front or the Tower is between it and the player
    below the roof (`WorldData.CameraBlocked`); the figure hides when the camera pulls in close.
  - **E** takes the layer's key crystal at its landmark, opens the shop at the shop door, or starts a
    gate channel. Stand still for 4 s to cross a gate to its other layer.
  - Town law: two guards per layer walk the patrol routes (one at night, R29). At heat 3 or more they
    chase you at 5.2 m/s; at 1.8 m or less they catch you: 20% fine of that zone's money, heat −1, and
    you are put at the shop door. The shop and its doorstep (3 m) are a safe spot: a chase pauses there
    and gives up after 8 s. At heat 5 the law posts a cross-zone warrant for 8 game hours. Heat cools
    1 level per 4 minutes when you are not chased, not in the shop and not downed. An unstable gate's
    hazard (glass dust, cold static, rune heat) takes 10 health a second near the gate in its own zone
    until you have its ward in the bag. At 0 health you are downed for 30 s, wake at the shop door with
    full health, keep your bag and lose 10% of that zone's money (R8, R16, R19, R20, R22).
  - HUD: layer name, day and clock, light or dark, wallet, bag, shop rank, active job, health, heat,
    warrant or chase line, a minimap (shop, gates, key, guards in orange, red on a chase), hazard and
    downed banners, and the message log. The clock chip shows **STORM** in the layer's storm window
    (Fantasy 34:00-40:00, Sci-fi 40:00-46:00, Modern 46:00-52:00), with rain, a darker sky and
    thicker fog; Sci-fi has steady rain all day. Town progress saves to `PlayerPrefs`.
- **Shop** — opens from the shop in Town. A 3D shop interior (hardware store, neon kiosk or alchemist
  shop) behind a tabbed panel: **Jobs** (take and drop jobs, one at a time), **Stock** (rank-locked
  items, buy), **Hints** (key steps and gate hint at Rank 2), **Services** (key recharge at Rank 3,
  sell other-layer resources for 20), **Trade & Wait** (money exchange with 10% fee, charity day with
  money or tonic, Marrow Tonic brew and sell, wait to the next storm window or dusk). **Esc** or
  **BACK** returns to Town. Time runs in both Town and Shop.
  - Guards plan a path around buildings (`Core/TownNav.cs`: A* on a 1 m walkable grid, then a straight-line
    pull) on patrol and in a chase; a guard wedged at a block edge steps free. Same paths as the web game
    (`src/game/nav.ts`, checked by `CoreCheck`).
  - Not in the Unity town yet: the Hinge lab rooms and Capers.
- **Raid** — the depot map from the web slice: 60 common, 12 rare, 8 heavy and 3 fuel loot spots, two
  small exits and one Heavy Exit that opens at 2:00 and is closed by the storm at 4:00, the old mecha in
  the old bay (30 s loud start; the start raises an alarm noise), one big guard in the old bay behind the
  tank in its south-east corner, 24 guards in all (12 active at once), the reactor and vent tunnel.
  Guards catch only a player on foot; a mecha outruns a chase (chase 2.4 / 2.0 m/s against 3.2 m/s).
  All five camp goals can be reached with guards on (checked by `CoreCheck`).
  - Move: **W A S D**. Turn camera: mouse (cursor locked) or **Left/Right arrows**. Tilt: mouse Y or
    **Up/Down arrows** (13-66 deg).
  - Interact: hold **E** for the shown time (pick up, start/board/leave mecha, call exit).
  - **Esc** frees the mouse cursor; click the game and use Esc again to re-lock.
  - Camera pulls in when a wall is between it and the player. The test uses the ray height, so the
    camera looks over low cover (pipes, crates, tanks) and stops at walls and tall props
    (`RaidData.RaidCameraBlocked`). The figure hides when the camera is under 2.2 m from the player.
  - Storm look: red sky (#2a1712), red fog (#7a3b2c), rain mesh that follows the player, lightning
    flash and a pulsing red HUD edge.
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
heat, shop, town law (guard patrol, chase, catch and fine, safe spot, warrant, heat cooling, gate hazard,
downed and wake), lock, capers, vat, save).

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
