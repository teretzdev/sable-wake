CHAT: IRONHOLD 3D ring level from WorldSmith.io map item 54, then a walk-through test of the ring viewer (collision, doors, round hall, stairs) with fixes.
THREAD: not available in this chat
ONE LINE: Ring level builds from the WorldSmith map; walk-through blockers are fixed and tested; session log is pushed to `teretzdev/ironhold` `main`.
STATUS: working build (ring level module only; no unified build yet)

CONVERSATION EXPORT:
• Link: https://github.com/teretzdev/ironhold/blob/main/worldsmith/mecha-depot/3d-ring/session-log-2026-12-23.md
• Format: md
• Covers: 2026-12-22 18:33 to 2026-12-23 16:22 UTC (commits `4550b42` to `b9432be`); no known gaps
• Includes attachments or tool output? no (key outputs are summarized)

WHAT THIS CHAT MADE
• Ring level rebuilt from the map (`4550b42`): 10 rooms, 8 doors, 1 hall link, 3D GLB, collision data, 12 renders.
• Walk-through fixes (`addbd16`): collision band bottom at 0.45 m, gallery layout moved off door-3 to door-7 axis, 5-step entrance stairs.
• Session log (`b9432be`) and updated READMEs.

MUST-KEEP
• Hard tech only ("No Magic, Only Systems"). Ring/concept layout is canon; Hub & Spoke is superseded.
• Repo: `teretzdev/ironhold`, branch `main` (public).
• Map scale S=5, origin map cell (23,16). Layout: pit `x[-20,20] z[-20,20]`; round hall centre `(2.5,-47.5)` R22.5, openings 0°/90°/180°; gallery `x[-55,-25] z[-10,15]`; staging `x[75,115] z[-15,20]`; stairs `x[-5,5] z[20,30]`.
• Walk band y=0.45..2.6 m; eye 1.7 m, radius 0.38 m, speed 4, run 8.
• Gallery: cases on south wall, shelves on north wall, kiosks north; keep z=0..5 clear.
• Stairs floors: -0.11, -0.22, -0.33, -0.44, -0.55 m.

KEY DATA
• Spawn `(0,12)` yaw 0. Ring bays r=15.6 every 45°: 0° vanguard, 45° bulwark, 135° ironclad, 225° specter; 315° riser with rack; 90°/180°/270° empty.
• Door rects: door-1 [0,-30,5,-15]; door-2 [15,0,30,5]; door-3 [-30,0,-15,5]; door-4 [65,0,80,5]; door-5 [20,-50,35,-45]; door-6 [-30,-50,-15,-45]; door-7 [-65,0,-50,5]; door-8 [70,-50,85,-45]; hall-1 [-85,-25,-80,-15].
• Rebuild: 150,432 verts, 75,216 tris, 4 materials, 5,447,436 bytes; collision 203 boxes, 1,353 obbs, 58 cyls, 3 arcs; mech max height 4.96 m, width 7.12 m, passes door headers.
• Validator: 0 errors/warnings/infos/hints. Offline flood fill: all 10 rooms, 9 links reachable. Headless real-key walk test: all routes passed, 56 fps.

ASSETS
• GitHub: `teretzdev/ironhold` @ `main`, commit `b9432beb4c26e35d8724342d82f1fe5abc23ff69`
• Key paths: `build-ring3d.mjs`, `ring-viewer.config.mjs`, `level-viewer.mjs`, `ring-3d.html`, `serve.mjs`, `validate-glb.mjs`, `render-ring.mjs`; `worldsmith/mecha-depot/3d-ring/` (GLB, `ring-collision.json`, `renders/*.png`, `manifest.json`, README, session log); map files `raw/54_*`, `md/54_*`, `maps/54_*`, `images/54_*.png`
• Drive: not needed (GitHub push worked)
• Style notes: dark industrial, low floor trim 0.3 m, GLB binary, PNG stills; license not stated in repo

HOW TO RUN OR BUILD
```
node serve.mjs   # http://127.0.0.1:4180/ring-3d.html?ui=1 (&mode=walk)
node build-ring3d.mjs
node validate-glb.mjs worldsmith/mecha-depot/3d-ring/ironhold-mecha-depot-ring.glb
node render-ring.mjs
```

WHAT TO PULL INTO THE MERGED GAME
• The 4 scripts above, `level-viewer.mjs`, `ring-viewer.config.mjs`, `ring-3d.html`, and the `3d-ring` folder (GLB, collision, renders, README).
• Ring viewer hooks: `__setMode`, `__setWalk(x,z,yaw)`, `__walkState()`, `__state()`, `__ready`, `__error`.
• Map item 54 raw files as "WS - ..." source data.

GAPS / RISKS
• No combined "WS - ..." + "1 - ..." build exists yet; only the ring level is here.
• Walk test used `?quality=low` only.
• Small non-blocking sidesteps: terminal at `(-16.6,-46.6)`, skid near `(80, 2.9)`.
• LOCAL ONLY: temp clone `C:/Users/Owner/AppData/Local/Temp/ironhold_view` (same content as `b9432be`); local server `http://127.0.0.1:4180`.
• WorldSmith API key and login are not in the repo.
