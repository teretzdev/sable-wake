# 21 — One game, two engines: plan (Dec 23, 2026)

Decision rows 32–34 in `18-merge-decisions.md`.

## The goal

One game. **Breachline** is the working title. It brings together:

- the Breachline town (three layers: Grayhaven, Neon Grid, Marrowhold), the Hinge lab and its capers;
- **Scrapyard Circuit** (Junkyard → Garage → Arena + raids) as the mech side;
- **VerdantAI** (NPC and enemy behaviour ideas) and design ideas from the other reference chats.

Build it in **Three.js** now. Move to **Unity** later.

**Basis (Dec 23, 2026):** the Mecha Depot raid loop (prepare → enter → loot → fight or hide → old mecha or extract → result) is the core loop of the game. Raid rules and how each part maps into the game are in `23-raid-basis.md`. Where the two docs differ on the merged shape, `23` wins.

## How to keep the move cheap

1. **Data and rules are engine-free.** Plain TypeScript/JSON in `src/data/` and `src/game/`. No Three.js imports there. All numbers, tables, schedules and save shapes live there.
2. **The Three.js layer is thin.** `src/scene/`, `src/ui/` and input only draw and read the data. No game rules call for in scene code. When we move to Unity, the data and rules are copied; only the view and input layer is rebuilt.
3. **Agree the data shapes now to match the Unity tools.**
   - NPC (agent): id, name, home, workplace, role, needs, schedule, character pool.
   - Building: type (house / workplace / shop / service), use spots, work roles.
   - Population region: which pools, houses and workplaces belong to it.
   - Items, service points, map spots, routes (NavMesh later).
   - Save file: plain JSON with `saveVersion: 1`.
4. **Text in one place.** Display strings in a table, so they can be edited for Unity or another language.
5. **Keep moving.** Do not spend big effort on Three.js-only features (advanced shaders, custom physics) that will be thrown away. Good enough to test the game.

## Tools: what each one does, and when

| Tool | Platform | What it does | When we use it |
|---|---|---|---|
| **Three.js** | Browser | Current game and prototypes | Now |
| **Unity 6.3 or later** | Unity | Final engine | After the Three.js loops are proven |
| **CIVIL-AI-SYSTEM** (Bard Tree, paid Unity asset, needs Unity 6.3; **owned**) | Unity only | Town life: jobs, homes, needs (sleep, food, social), population regions, travel, animation controller. No combat. | Unity phase, for town NPCs |
| **Emerald AI 2025** (Black Horizon, paid Unity asset, Unity 2020–6; **owned**) | Unity only | Combat AI: patrol, chase, attack, strafe, cover, dodge, 100+ animations | Unity phase, for guards, enemies and mech rivals |
| **WorldSmith.io** | Web | Content generator: NPCs, quests, events, shops, calendars, traps, encounters | Now (batch 2) and later. Rewrite text; drop 5e numbers |
| **Civitai 3D** | Web | AI models, 3D models with animate (GLB/FBX). Licence per model. | Optional: animated character models. Need a licence check and a decision on the "no downloaded art" rule |
| **VerdantAI** | Browser JS | NPC brain (senses, behaviour, combat) with tests | Now, as the prototype behaviour model. Not used in Unity |

Notes:
- CIVIL-AI-SYSTEM and Emerald AI 2025 are Unity Asset Store extension assets (per seat, Unity EULA). They cannot run in the browser. The user already bought both (Dec 23, 2026). Test them together once, early in the Unity phase.
- Do not try to use both for the same job: CIVIL runs town life, Emerald runs combat.
- Nothing in the three tools blocks the Three.js work.

## What the town-life prototype needs now (Three.js)

CIVIL's ideas can be copied in a small, simple form so the data is ready:

- each NPC has a home, a workplace, a role and a daily routine (wake, work, eat, free time, sleep);
- a needs model (sleep, food, social) that can interrupt work;
- buildings with use spots (where an NPC stands to sleep, work or eat);
- travel by walking a route between home and workplace (short paths on the shared town map);
- the town clock drives all of it (the 72-minute day fits well).

Start with about 10 NPCs on Grayhaven, then copy them to Neon Grid and Marrowhold with the layer skins.

## Proposed merged shape (to confirm)

- **One city, three layers** as now (Grayhaven, Neon Grid, Marrowhold) plus:
- **Scrapyard side:** Junkyard, Garage and mech Arena sit in Grayhaven (or just outside it). The player salvages, builds a mech and fights in the arena. Raids are a mission type across the layers.
- **Hinge lab and capers:** the mad scientist (Doctor Marrow) works with the player's crew. He helps plan the interdimensional heists, especially at the town model in the Map Room.
- **VerdantAI** gives NPC and enemy behaviour patterns.
- **WorldSmith** feeds NPCs, routines, events, quests and shops.

## Milestones

1. **Spine check — DONE** (Dec 23, 2026): rules moved to `src/game/` (inventory, shop, lock, capers, vat); versioned save module `src/game/save.ts`; data shapes for agents, buildings, regions and service points in `src/game/types.ts`. See `planning/22-data-shapes.md`.
2. **WorldSmith batch 2:** generate NPCs, routines, events, rumours and side quests; convert to our data tables in our own words.
3. **Town life prototype (Three.js):** 10 NPCs in Grayhaven with work, sleep and travel on the clock. One guard/police chase stays as is.
4. **Scrapyard Phase A (Three.js):** parts, garage, one arena fight, junkyard run, loop closure (Steps 1–4 of `docs/reference/scrapyard-circuit`).
5. **Unity migration spike:** one scene, import the same data, run the CIVIL demo town and one Emerald AI fight. Decide Unity version and assets after this test.

## Decisions (Dec 23, 2026)

1. Merged shape: agreed. Change: the mad scientist helps the crew in the interdimensional heists, especially in planning.
2. Downloaded 3D models and animations (Civitai or packs): **not used at this time.** Do not delete any model files that exist, and do not use them. All art stays generated in code.
3. CIVIL-AI-SYSTEM and Emerald AI 2025: **already bought.** No purchase needed; test them in the Unity phase.
4. Milestones 1–5: agreed.
