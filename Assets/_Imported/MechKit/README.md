# MechKit

## Source

Copied read-only from the local **thing** project (Freebuff Desktop name `thing`; the **ironhold** repository, `https://github.com/teretzdev/ironhold.git`, checkout at commit `8fa0bf8864b3fb8b44602de44ad1f13877fc1a42`), at `C:\Users\Shadow\.config\freebuff-desktop\local-projects\ca678635-9c5c-4985-86b0-9b1a47e079ba`.

- `Source/` holds 21 files: `mech-kit.html`, 18 ES modules (component builders, part sets, roster and checks), `mech-kit.md` and `mech-roster-40.md`.
- `Models/` holds 51 GLB files from the same checkout: `funhouse-level*.glb`, `dungeon5.glb`, `rooms/*.glb`, `scrapyard-*.glb`, `tomb-*.glb`, `tomb-level/rooms/*.glb` and `worldsmith/mecha-depot/*.glb`.

The originals were not changed. Total: **72 files** (21 source + 51 GLB). No exported GLB for the 425-part mech kit itself was found; those mechs are built from code at run time.

## GDD job

- `Source/` — the **thing** chassis and parts kit (GDD sections 3, 5 and 8): Bulwark, Dart, Kestrel, Hex Tank, Hex Carrier and the 425-part pool. It supplies garage chassis classes, assembly turntable parts, hardpoint pieces, silhouettes and later rival/HUD cockpits.
- `Models/` — environment and reference sets from the same repo: The Funhouse stage (GDD 6), dungeon/tomb room bases, the scrapyard yard and Ironhold depot ring for hub/arena reference.

## Still to convert

The mech kit parts are three.js procedural parts, not Unity assets. They need an export step (or a Unity-side rebuild) before use:

1. Run the three.js builders in Node or a browser and export each chassis and each part as GLB or FBX, with its named nodes and hardpoints.
2. Record the 425 part IDs, groups, class presets and stats in a manifest and Unity data table.
3. Bring the exported models through glTFast/Unity, make prefabs, and add sockets, materials and animation rigs.
4. Do not treat `Source/` as runtime code. Unity imports it as text only. It needs `three` 0.187.x to run in its original form.

## Import state

All 51 GLBs in `Models/` pass Khronos glTF validation with 0 errors. Unity Editor import and prefab setup are not done yet.
