# Thread 1 — view toggle handoff package (reference copy)

This chat is a `1 — ...` thread on Breachline itself, so its view toggle is merged into the working tree. These files are the upstream handoff package, kept for reference.

## Source

- Chat: `/workspace/chats/6ff59d5d8cdad457b370b4b7` (branch `freebuff/6ff59d5d8cdad457b370b4b7`, local commit `f3bf70b`).
- Thread: `1 — slice 1 build, playtest, 1st/3rd person view`.
- Repo: `teretzdev/crossworlds-thread-1-view` (public) @ `main` `39b330c9a83a54d828a72ed886f96dc55ed7ade2` (patch added in `7c80abe`; base: `teretzdev/crossworlds` commit `77a2c62`). Tag `handoff-2026-12-23` exists with no assets.
- Intake: `planning/chats/thread-1-view-toggle/` (reply, full session log, manifest).

## What is here

- `UPSTREAM-README.md` — the repo README (what the package holds, how to apply the patch, what is not in the repo).
- `thread-1-view-toggle.patch` — the complete code change of the thread against slice 1 commit `77a2c62`: 64 insertions, 3 deletions in `index.html`, `src/main.ts`, `src/scene/player.ts`.

The full session log is in `planning/chats/thread-1-view-toggle/conversation.md` (12,080 bytes, 206 lines). Sections 7 and 8 hold the integration notes and packaging list.

## What was merged into Breachline

Applied by hand to this working tree on Dec 23, 2026 (decision row 14 in `planning/18-merge-decisions.md`; listed in `planning/12-build-plan.md`):

- `index.html` — HUD chip `#viewBtn` (`3rd`/`1st`) in the speed row; footer hint `V 1st/3rd view`.
- `src/scene/player.ts` — `view` state (default `third`), `toggleView()`, `setPitch()`; first person hides the player model, eye at `y + 1.7`, pitch limits first −1.05..1.05 and third 0.22..1.15, each view keeps its own pitch; the room camera clamp (`camClamp`: Hinge Hall, Map Room, Theatre) is applied to the first-person eye.
- `src/main.ts` — `viewBtn` element, `V` key handler, `toggleView()` (updates chip label and title, logs `Camera: first person / third person`), `#viewBtn` click, pointer drag uses `player.setPitch()`, wheel zoom only in third person, DEV hook `__breachline.toggleView`.

Differences from the patch, kept from the newer working tree:

- `camDist` clamp stays `6.5..24` (patch: `7..24`).
- Default `camPitch` stays `0.5`; Hinge room pitches stay `0.34 / 0.4 / 0.42` (patch base had `0.62`).
- The first-person look target is computed from the clamped eye position, so the view direction stays correct if the clamp moves the eye.

Check: `npm run build` (tsc + vite) passed. The page was not opened in a browser for this merge; first-person view is not visually verified.

## Not in this repo

- The playtest screenshots (`playtest-*.png`, 17 files; `docs/screenshots/slice1-*.png`, 4 files) and `handoff/*.zip` are LOCAL ONLY in the other chat folder. The chat tools could not write binary files.
- The branch's older copies of `index.html`, `src/main.ts`, `src/scene/player.ts` and other files were not copied or overwritten (do not replace newer `main` files with them).

## Still open

- Optional text fix: "Buy one at the Rift & Co.." → "Buy one at Rift & Co." in `tryStartCross` (`src/main.ts`). That string does not exist in this working tree, so no change was made.
- Not checked: shop close-up in first person, Fantasy night, real GPU frame rate, mobile.
- No licence file in either repo; all art is canvas-generated. Rule W6 is still open.
