# Salvage Union play table — reference copy

Reference only. Not part of the Breachline build. This is a separate React app that follows another game's rules under the Salvage Union Open Game Licence 1.0b. Do not import it into `src/` or `public/`, and do not copy Salvage Union rules, names or marks into Breachline, until a merge decision and a licence review say so.

## Source

- Chat: `Salvage Union real-time play table`, thread `ff48ccf4c9d8c66205049c35` (no `WS - ` or `1 - ` prefix).
- Repo: `teretzdev/salvage-union-play-table` (public, formerly `teretzdev/union-walker`), branch `salvage-union-play-table`, commit `94642e4109f1c977588c36844c8be95f0a466c1b` (handoff files; parent `11eba63` is the game code).
- The repo default branch `main` is the older Union Walker site, not this game.
- Intake: `planning/chats/salvage-union-play-table/` (reply, full export, manifest).

## What is here (108 files, about 1.70 MB, plus this README)

- `src/` — 92 files: `src/engine/` (pure, seeded, React-free rules engine with 23 test files), `src/data/`, `src/three/` (walker model and gear), `src/ui/`, `src/world/` (battle, crawler, stick rig), `src/App.tsx`, `src/styles.css`.
- `handoff/assets/` — 3 frame sheets (`focus-sheet-down.jpg`, `focus-sheet-firing.jpg`, `focus-sheet-flinch.jpg`) and 3 clips (`wreckers-down.webm`, `wreckers-firing.webm`, `wreckers-flinch.webm`).
- `deploy/` — `manifest.json`, `worker.js`.
- `UPSTREAM-README.md` — the repo README at that commit (renamed so this file can sit at the top).
- `GAPS.md` — the project's own gap list (what works and what is missing).
- `package.json`, `package-lock.json`, `tsconfig.json`, `vite.config.ts`, `index.html`, `.gitignore`.

## What is not here

- The 5 Wreckers PNG stills (`real-wreckers-*.png`, 3.68 MB total) — stay on GitHub (2 MB rule).
- `vendor/` (`three`, `walker-src`, `riverwatch`), `files/` (dungeon-town gallery and GLB exports), the Blender/Python scripts, `assets/`, `union-walker.zip` — other workstreams in the same repo; stay on GitHub.
- `shots/` (about 150 MB) and `reference/` — LOCAL ONLY in the other chat folder `/workspace/chats/ff48ccf4c9d8c66205049c35/`.

## How to run (from a full copy of the repo on branch `salvage-union-play-table`)

```bash
npm ci
npm run dev      # http://localhost:3000
npm test         # vitest
npm run build    # tsc --noEmit && vite build (copies files/)
```

The build copies `files/`, which is not in this reference copy.

## Rules and licence (must-keep if this app is reused)

- Rules: Salvage Union Beta Quickstart v1.5 under the **Salvage Union Open Game Licence 1.0b** (OGL 1.0b only).
- Keep the footer in `src/App.tsx`: Leyline Press copyright and permission line, "Powered by Salvage · OGL 1.0b", and the "unofficial play aid" note.
- No Leyline art or logos. All in-game visuals and sound are code-made.
- No turn-based play. Rolls resolve without stopping the loop.
- One screen everywhere with a full-screen moving background; most UI stays hidden until it is an obvious choice.
- Mechs stay 3D walkers. Stick figures are only for pilots and creatures, with poses `stance`, `fire`, `hurt`, `down`, `slump`.
- Stick rig angles are ported from Stickman Shorts (`github.com/himanshuxoox/stickman-shorts`). Its licence has not been checked.
- The repo has no repo-wide LICENSE file; GitHub reports no licence.

## Key data

- Real-time timings: opposition acts every 6 s; weapon cooldown `4400 + heat*600` ms; frame recycle 2200 ms; tick 100 ms.
- Pilots and creatures lose HP from hazards; Mechs lose SP. A non-mech at 0 HP goes down directly, with no Mech critical table.
- Engine covers fire, vent, Push, on-foot Move/Hide/Hack/Repair, Reactor Overdrive, abilities, modules and systems, weapon traits, cover and bad ground.
- Campaign: crawler sheet, scrap by Tech Level, downtime spend, jobs, travel countdown with one road choice, intros, events and outros with effects, rival crew, daily job, share link, run-over record.
- Checks from the reply: `npx tsc --noEmit`, `npm run build`, `npx vitest run` (255 tests in 23 files).
- Known gaps (from `GAPS.md`): single player only; no line of sight beyond cover; no action economy; wrecks auto-salvage at half value; cargo capacity unused; downtime thin; no travel or world map; missions are one-shot; no custom pilot or Mech; gear is the quickstart subset; no rules reference in play; no onboarding; accessibility gaps; code-generated SFX only.

## Open decision

See `planning/18-merge-decisions.md`, section 6. Breachline is a different game with its own rules and names. Decide if this app stays a separate project or reference only, whether any engine patterns (real-time timings, seeded pure engine) are worth copying in our own words, and whether the chat belongs in this merge at all (no `WS - ` or `1 - ` prefix).
