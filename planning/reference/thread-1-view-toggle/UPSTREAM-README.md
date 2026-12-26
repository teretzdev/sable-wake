# crossworlds-thread-1-view — handoff package (thread "1 — slice 1 + 1st/3rd person view")

This public repo carries the work of one Freebuff chat on Breachline (`teretzdev/crossworlds`):

- Import of the project and start of the dev server.
- Playtest pass 1 (narrow window).
- First-person / third-person camera view toggle (V key + HUD chip `#viewBtn`).
- Playtest pass 2 (wide window 1600 x 900, first-person shop and gate crossing).

## Files

- `docs/session-log-2026-12-23-thread-1-view-toggle.md` — full session log and integration notes.
- `docs/thread-1-view-toggle.patch` — the complete code change of this thread against slice 1 commit `77a2c62` of `teretzdev/crossworlds` (64 insertions, 3 deletions; `index.html`, `src/main.ts`, `src/scene/player.ts`).

## Apply the patch

On a checkout of `77a2c62`: `git apply docs/thread-1-view-toggle.patch`.
On newer `main`: apply the same changes by hand (the newer `player.ts` has the Hinge Hall camera clamp; the first-person camera must respect it).

## Not in this repo

The playtest screenshots and the zip packages are binary and could not be written with the chat tools. They are LOCAL ONLY in the chat workspace `/workspace/chats/6ff59d5d8cdad457b370b4b7` (`playtest-*.png`, `docs/screenshots/`, `handoff/*.zip`).
