# 28 — Phase 1 raid material, step 3 and step 4 (Dec 24, 2026)

Build record for the work after `27-raid-slice-handoff.md`. Written with OhMyGame (`omg` CLI, 0.0.0-beta.6.3).

## Tool setup (this computer)

- `omg` 0.0.0-beta.6.3 (newest release, Dec 22 2026), home `C:\Users\Shadow\.ohmygame`.
- Blender plugin 0.1.3, wired to `D:\Blender 5.2\blender.exe` (Blender 5.2.2 LTS) with `omg plugin program blender blender "D:/Blender 5.2/blender.exe"`.
- Gemini plugin 0.1.3 installed; project image model set to the newest Nano Banana: `gemini/gemini-nano-banana-3` (in `ohmygame.json`).
  **Nano Banana has no free API tier** (checked Dec 24 2026: all Nano Banana models show "Free tier: Not available").
  Image generation stops with "Plugin gemini needs its apiKey" until a key is set:
  `omg plugin config gemini apiKey <key>` (paid per image), or sign in to an OhMyGame account, or install Antigravity CLI.
- Free coding model for `omg chat`: `nvidia/nemotron-3.5-super-vl:free` (through the OpenRouter key on this PC). `codex/codex-image` fails with 402 (no OpenRouter credits).
- Unity 6000.3.22f1 is installed at `D:\Unity\Hub\Editor\6000.3.22f1` for step 6.

## Phase 1 material (Blender -> GLB -> Three.js)

- `scripts/blender/raid_kit.py` builds every depot piece under one named root at the origin:
  `kit_crates`, `kit_tank`, `kit_pipe`, `kit_brokenwall`, `kit_tower`, `kit_catwalk`, `kit_ramp`, `kit_vent`,
  `kit_gate_pillar_x/z`, `kit_gate_bar`, `kit_reactor`, `kit_exit_small`, `kit_exit_heavy`,
  `kit_loot_common/rare/heavy/fuel`, `kit_foot` and the `mecha` rig (pivots `legL`, `legR`, `armL`, `armR`).
- Commands (OhMyGame Blender plugin):
  `omg blender script scripts/blender/raid_kit.py --arg assets-src/raid-kit.blend`
  `omg blender export assets-src/raid-kit.blend --to public/models/raid --name raid-kit`
- Output: `public/models/raid/raid-kit.glb` (631 KB, 196 meshes, 7,484 triangles, 31 materials).
- `src/scene/raid.ts` loads the GLB with `GLTFLoader`, clones the templates per prop, swaps materials by name
  (dynamic exit frames, loot glow, mecha body/trim/light per rig), scales each prop to the data size, and keeps the
  old boxes as a fallback when the GLB fails to load. Raid data and rules are unchanged; the mecha pivots swing as before.
- Not done: Nano Banana textures (no key). Materials are flat PBR colours from Blender. Walls are still boxes with the
  Blender wall materials.

## Step 3 — noise and enemy AI

- `src/data/raid.ts`: `RAID_AI` (senses, speeds, damage, noise radii, active radius), `RAID_ENEMY_SPAWNS` (24 posts:
  outer 4, hangars 5, old bay 3, reactor 4, yard 6, small rooms 2).
- `src/game/raid.ts`: `raidMakeNoise`, `raidChasers`; `tickRaid(rs, dt, player?)` moves the 12 nearest enemies.
  States: patrol (circle round home), investigate (go to the noise), chase (sight cone with wall check, damage on
  contact: 14/s on foot, 5/s in a mecha). Health 100 on foot, 400 in a mecha. At 0 health the raid is lost
  (`lossReason: 'downed'`). Noise circles for pickups, the old mecha start (28 m), exit calls, foot steps (quiet) and
  mecha steps (loud), each mecha step every 0.4 s.
- `src/scene/raid.ts`: 24 guard figures coloured by state (grey patrol, yellow investigate, red chase) and a pool
  of 24 expanding noise rings.
- `src/main.ts`: health row shown in a raid, "Depot guards" HUD row, downed loss text, dev hooks
  `__breachline.raid.noise/enemies/placeAt`.
- Checked: rules test (24 posts clear and in the right zone, idle no alert, noise 10 m -> investigate, close noise ->
  chase, contact damage 100 -> 86 in 1 s, mecha 400 -> 395, 0 hp -> lost/downed, patrol moves). In the browser a
  guard chased the mecha and health dropped to 379/400 with the HUD showing "1 chasing you".

## Step 4 — camp and crawler

- `src/data/camp.ts`: 3 kits (Scout, Bruiser +20 hp / -0.5 m/s, Hauler +2 small slots / -10 hp), 3 goals
  (any loot, 2 rare parts, the old mecha), stash shape, Garage cost (2 heavy + 2 rare + 1 fuel -> 1 mecha),
  starter stash has 1 mecha.
- `src/game/camp.ts`: camp state, save parse, build mecha, take mecha, `applyRaidResult` (escape keeps loot; mecha
  returns only when you ride out; lost raid keeps nothing; goal check).
- `src/main.ts`, `index.html`, `src/style.css`: crawler camp overlay (key `C` in a raid, `Camp` button, `?camp=1`).
  Camp pauses the raid. Stash, Garage, kit and goal pickers, Start on foot / Start in a mecha (uses 1 from the
  Garage), and a friends' crawler list over the existing two-tab party channel (Join as guest / Leave). Camp saves
  to `localStorage` `breachline-camp-v1`.
- Checked: rules test all pass; camp overlay rendered; two tabs in one browser context saw each other's crawler and
  tab 2 joined as guest; starting in a mecha took the stash mecha 1 -> 0 with raid health 400; Hauler gave 12 small
  slots. No console errors.
- Guest join is a lobby link only: the raid itself is still solo per tab. Real shared raids are step 5.

## Not started

- Step 5: modes (solo / join a friend / PvPvE) and the server switch with a real network layer.
- Step 6: the Unity move (Unity 6000.3.22f1 is on this PC).
