# MechKit

## Source

Copied read-only from the local **thing** project (the **ironhold** repository, `https://github.com/teretzdev/ironhold.git`, checkout at commit `8fa0bf8864b3fb8b44602de44ad1f13877fc1a42`):

- `C:\Users\Shadow\.config\freebuff-desktop\local-projects\ca678635-9c5c-4985-86b0-9b1a47e079ba\mech-kit.html`
- `C:\Users\Shadow\.config\freebuff-desktop\local-projects\ca678635-9c5c-4985-86b0-9b1a47e079ba\mech-*.mjs`
- `C:\Users\Shadow\.config\freebuff-desktop\local-projects\ca678635-9c5c-4985-86b0-9b1a47e079ba\mech-kit.md`
- `C:\Users\Shadow\.config\freebuff-desktop\local-projects\ca678635-9c5c-4985-86b0-9b1a47e079ba\mech-roster-40.md`

The originals were not changed. `Source/` holds 21 files: the mech-kit page, 18 ES modules (component builders, part sets, roster and checks), and 2 design/roster documents. No exported mech-kit GLB or other model file was found in this checkout. The kit builds its mechs from code at run time.

## GDD job

The **thing** chassis and parts kit (GDD sections 3, 5 and 8): Bulwark, Dart, Kestrel, Hex Tank, Hex Carrier and the 425-part pool. It supplies the garage chassis classes, assembly turntable parts, hardpoint pieces, silhouettes and later the rival/HUD cockpits and arena competitors.

## Still to convert

These are three.js procedural parts, not Unity assets. They need an export step (or a Unity-side rebuild) before use:

1. Run the three.js builders in Node or a browser and export each chassis and each part as GLB or FBX, with its named nodes and hardpoints.
2. Record the 425 part IDs, groups, class presets and stats in a manifest and Unity data table.
3. Bring the exported models through glTFast/Unity, make prefabs, and add sockets, materials and animation rigs.
4. Do not treat `Source/` as runtime code. Unity imports it as text only. It needs `three` 0.187.x to run in its original form.
