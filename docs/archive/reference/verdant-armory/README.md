# VerdantAI Armory — reference copy

Reference only. Not part of the Breachline build. Do not import these files into `src/` or `public/` until a merge decision says "port" and the licence file is added.

## Source

- Chat: `VerdantAI weapon Armory and village demo` (no `WS - ` or `1 - ` prefix; the chat built no WS/1 workstream).
- Repo: `teretzdev/verdant-ai` (private) @ `master` commit `461b14a11dcbdddf2886acdab36a84e31113011d`.
- Same files in `teretzdev/convergence-arena` (private) @ `master` commit `e9db3f1dd236344d86c7cce81f0b0551638d4b07`, folder `VerdantAI/` (tree sha `53673503c73f216facfbfc15265060cbf0e8daea` in both).
- Intake: `planning/chats/verdant-armory/` (reply, full export, manifest).
- Reply says: "Repo license is MIT". `package.json` has `"license": "MIT"`. **No LICENSE file exists** in either repo, and GitHub shows no licence.

## What is here (616 KB, 33 files)

- `src/` — AI core (agent, behavior, combat, senses, stats, weapons, world, and others), plain ES modules.
- `test/` — 7 node:test files (reply says 56 pass, 0 fail).
- `examples/battle.mjs` — a small simulation example.
- `demo/` — Armory and village demo: `index.html`, `main.js` (all the Armory panels, in one large `boot()`), `rig.js`, `scenario.js`, `scene.js`, `sparring.js`, `style.css`.
- `tools/serve.mjs` — local static server.
- `package.json`, `package-lock.json` — needs `three ^0.187.0`, Node test runner.

## What is not here

- `data/DesertTempest/` and `demo/desert-tempest.*` — another workstream (3.9 MB+).
- `demo/bandit-base.*` — another workstream.
- `agent-signup/` — untracked in the chat session; not in the repo.

`demo/index.html` and `demo/style.css` also link the DesertTempest and bandit-base workstreams. If those workstreams are merged, fix those links by hand.

## How to run (from a copy of this folder)

```bash
npm install
npm test
node tools/serve.mjs 5173   # then open http://127.0.0.1:5173/
```

## Key data (from the reply)

- Ten weapons: sword, greatsword, maul, flail, knuckles, bottle, shotgun, hatchet, throwAxe, broadAxe.
- Series: first to 3 round wins (`SERIES_WINS = 3`); single rounds stay the default.
- Cup: 10-weapon bracket, first to 3 wins per match (`CUP_MATCH_WINS = 3`), at most 7 fights (`CUP_MAX_FIGHTS = 7`); a time-out tie goes to summed health left.
- Fight-all matrix: 45 unordered pairs, 60 s round cap, 20/50/100 runs. Cache keys `verdant.matrix.v2:*`, `verdant.cup.v2:*`; settings `verdant.settings.v1`.
- Deep links: `?armory=1`, `?spar=sword,hatchet&series=1`, `?dummy=maul`, `?showcase=flail`, `?matrix=1`, `?cup=1`.

## Open decision

See `planning/18-merge-decisions.md`, section 6. Breachline has no player melee or gun combat yet. Decide if this AI core or the weapon test bench belongs in Breachline (for example monster/guard AI or a test bench), or stays reference only.
