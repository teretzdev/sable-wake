CHAT: `/workspace/chats/6ff59d5d8cdad457b370b4b7` (branch `freebuff/6ff59d5d8cdad457b370b4b7`, local commit `f3bf70b`)
THREAD: 1 — slice 1 build, playtest, 1st/3rd person view
ONE LINE: Imported Breachline, added a 1st/3rd person view toggle, and playtested it at narrow and wide window sizes.
STATUS: working build
SESSION LOG:
• Link: https://github.com/teretzdev/crossworlds-thread-1-view/blob/main/docs/session-log-2026-12-23-thread-1-view-toggle.md
• Format: md
• Covers: 2026-12-20 10:10 UTC to 2026-12-23 16:50 UTC (prompts, decisions, checks; no missing range)
• Includes attachments or tool output? no (checks are summarized; screenshots are local only)

DELIVERABLES CREATED (3 bullets max):
• First-person/third-person camera view: `V` key plus HUD chip `#viewBtn` (`3rd`/`1st`).
• `docs/thread-1-view-toggle.patch` — full code change against slice 1 commit `77a2c62` of `teretzdev/crossworlds` (64 insertions, 3 deletions; `index.html`, `src/main.ts`, `src/scene/player.ts`).
• Session log and README in the public repo.

CORE ELEMENTS TO RETAIN (names, concepts, numbers, rules, or visual style required for the unified build):
• Toggle: `V` or click `#viewBtn`; default third person.
• First person: player model hidden, camera at eye height `y + 1.7`, wheel zoom disabled, own pitch limits (first −1.05..1.05, third 0.22..1.15), each view keeps its own pitch.
• Dev hook adds `toggleView`. Hinge Hall camera clamp on newer `main` must apply to first person too.

KEY DATA (mechanics, formulas, content lists, or design values to carry over):
• World: `wx = (mapX−800)*0.1`, `wz = (mapY−560)*0.1`; shop (4.1, 30.8), B01 (−1.4, 3.4), spawn (−1.4, −9.8); radii: gate 2.0, shop 2.9; enter: shop 3.1, gate 4.4; channel 4 s.
• Gates: B01 every 12 min, open 1.5; B03 every 20, open 2; B10 every 15, open 0.75; day 72 min, dark 36..72.
• Tested: Rift & Co. Phase Band $100; bag 8 slots; test grant $150 / 150 chips / 150 crowns.
• Wide layout 1600×900: canvas 1228×900, HUD column 372 px.

ASSETS (list type, name, location, preview image, and license if known):
• GitHub: `teretzdev/crossworlds-thread-1-view` @ `main`, commit `39b330c` (files: `README.md`, `docs/session-log-2026-12-23-thread-1-view-toggle.md`, `docs/thread-1-view-toggle.patch`; patch added in `7c80abe`). Release tag `handoff-2026-12-23` exists but has no assets. Patch applies to `77a2c62`; apply by hand on newer `main` (`f987bd4`+).
• Drive: not used (GitHub worked; the Drive connector could not take local binary files).
• Style notes: no art assets; all textures are canvas-generated. Screenshots (PNG, 1600×900) are LOCAL ONLY (see gaps).

BUILD OR RUN INSTRUCTIONS (exact commands, or "not code"):
• `npm ci` then `npm run build`; dev: `__VITE_ADDITIONAL_SERVER_ALLOWED_HOSTS=<host> npm run dev -- --port 3000 --strictPort`. Add `?zone=scifi` or `?zone=fantasy` to pick a skin.

INTEGRATION PRIORITIES (specific items the build session should pull from your links):
• Apply `docs/thread-1-view-toggle.patch` by hand to the newer `main` (`player.ts` has the Hinge clamp and new avatar; check HUD chip look).
• Read session log §7 (integration notes) and §8 (packaging).
• Optional open text fix: "Buy one at the Rift & Co.." → "Buy one at Rift & Co." in `tryStartCross` (`src/main.ts`).

GAPS / RISKS (broken features, unfinished work, restricted access, outdated files, or "LOCAL ONLY" items):
• Base is older than `crossworlds` `main`; do not overwrite newer files with this branch's copies.
• LOCAL ONLY: `/workspace/chats/6ff59d5d8cdad457b370b4b7/playtest-*.png` (17 files), `docs/screenshots/slice1-*.png` (4), and `handoff/*.zip`.
• The chat's GitHub token could not write files (403); the GitHub app wrote only text files. No licence file.
• Not checked: shop close-up in first person, Fantasy night, real GPU frame rate, mobile.

REFERENCE REPO (if this session only produced a plan and the code lives elsewhere, list that repository, branch, and commit):
• `teretzdev/crossworlds` @ `main` (`958739e` at handoff); this thread's base: `77a2c62`.
