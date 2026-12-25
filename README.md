# Breachline (working title)

One 3D town, three layers. Players breach between **Grayhaven** (Modern), **Neon Grid** (Sci-fi) and
**Marrowhold** (Fantasy). Every layer uses the same streets and landmarks with a new look and new
rules. The core game is the **mecha depot raid**: prepare, enter, loot, fight or hide, start the old
mecha or extract, keep or lose the loot. A town hub and a villain lab (the Hinge) sit around it.

## What is in this repo

This repository starts from the design folder (`planning/`). It holds:

- the agreed design, rules, maps, missions and build records (`planning/`, files 01–32);
- rules for AI agents and human helpers (`AGENTS.md`);
- a task board for parallel work (`TASKS.md`);
- a small working starter app (Vite + Three.js + TypeScript) that builds and shows the
  one-town, three-layer idea.

The planning files record earlier prototypes (Three.js slices 1b–4, raid steps 1–6, the first Unity
steps). **That code is not in this tree.** Treat the planning files as the spec. Do not assume a
file named there exists here.

## Quick start

Requires Node 22.12 or newer.

```bash
npm install
npm run dev       # http://127.0.0.1:5173
npm run build     # type check + static site in dist/
npm run typecheck # tsc --noEmit
npm test          # vitest (no tests yet; passes with none)
```

## Start here

1. `AGENTS.md` — the rules every helper must follow. Read it first.
2. `TASKS.md` — the task board. Pick one open task and claim it.
3. `planning/README.md` — the index of design files.

Good reading order for the game design:

- `planning/01-concept-and-decisions.md` — the idea, breach types, mission types.
- `planning/02-zone-rules.md` — rules R1–R30 (the hard rules).
- `planning/03-breach-map.md` — the 8 landmarks and 12 breaches.
- `planning/23-raid-basis.md` — the raid loop that is the game basis.
- `planning/21-unified-game-and-engine-plan.md` — one game, two engines (Three.js now, Unity later).
- `planning/27-raid-slice-handoff.md` — the first raid slice spec.
- `planning/30-unity-migration.md` and `planning/31-collider-plan.md` — the Unity plan and colliders.

## Repo map

| Path | What lives there |
|---|---|
| `planning/` | The agreed design and build records. Change it only when your task says to. |
| `src/data/` | Data tables: world, town, shops, jobs, lab, raid, camp, net, pinball. Engine-free. |
| `src/game/` | Rules. Engine-free (no `three` import). Each rule module gets a test in `tests/`. |
| `src/scene/` | Three.js views: town, landmarks, player, gates, raid, Hinge, lab. |
| `src/ui/` | Overlays and HUD panels. |
| `src/main.ts` | Boot, loop, input, wiring. |
| `tests/` | Rule tests (vitest). |
| `AGENTS.md` | Rules for AI agents working here. |
| `TASKS.md` | Task board for parallel work. |
| `planning/32-decisions-log.md` | New decisions made in this repo (one row each). |

## Licence and content rules

- **All rights reserved**, Jason James, 2026. See `LICENSE`.
- **No downloaded art.** No downloaded 3D models, animations, textures or audio. All art is made
  in code (`planning/21`, decision 2). Check the licence of any outside asset first (rule W6).
- **No copied WorldSmith text.** Use WorldSmith output as raw material, then rewrite it.
- **No secrets** in the repo (tokens, keys, `.env*` files).
- **Simple English** in planning files and docs: short sentences, common words.

## How to help

Read `AGENTS.md`. Then pick an open task in `TASKS.md`, make a branch
`agent/<task-id>-<short-name>`, and keep your change inside that task. Do not push, deploy or
rewrite shared history unless the repo owner asks.
