# Dungeon-town mech dioramas (crawler, walker, APC) — reference copy

Reference only. Not part of the Breachline build. Do not import these files into `src/` or `public/` until a merge decision says "port" and the licence is settled.

## Source

- Chat: title not available in this session (`Mech diorama rebuild`). No `WS - ` or `1 - ` prefix.
- Repo: `teretzdev/dungeon-town` (public) @ `main` commit `453545cb954f768fdfdc7b2acd3ca6b2207af835`. The reply says the mech content came from `63d5bcc`. (`main` has newer commits from other chats.)
- Live gallery: https://dungeon-town-galleries-9p311o.freebuff.site/ (Freebuff Sites project id `f2376b27-de9a-435f-b53e-ab9250abd5bb`). It is deployed from a staged copy, not from the repo; redeploy after any file change.
- Intake: `planning/chats/dungeon-town-mech-dioramas/` (reply, session log, manifest).

## What is here (about 0.5 MB, 16 files, plus this README)

- `mech_env.py` — the shared outdoor environment builder (coast, sky, light, terrain).
- `crawler_scene.py`, `walker_scene.py`, `apc_scene.py` — the three Blender scene builders (save the `.blend` files).
- `crawler_shots.py`, `walker_shots.py`, `apc_shots.py` — render the 5 views per scene.
- `arena_lib.py`, `setup.sh` — shared Blender helpers and setup used by the scripts.
- `files/index.html` — repo gallery index with the new **"The mechs"** section.
- `files/crawler.html`, `files/walker.html`, `files/apc.html` — dark gallery pages for each mech (5 views each).
- `files/crawler-thumb.jpg`, `files/walker-thumb.jpg`, `files/apc-thumb.jpg` — 900 px thumbnails used by the index.

## What is not here

- The 15 render PNGs (`files/{crawler,walker,apc}-{hero,side,front,plan,vtt}.png`, 1500 x 1500 px) — too large for the 2 MB rule; they stay on GitHub. The gallery HTML pages refer to them by file name.
- The 3 `.blend` scenes (`files/{crawler,walker,apc}-diorama.blend`) — large binaries; stay on GitHub (or rebuild with the scene scripts).
- The rest of `files/` and the repo (arena, quarry, dungeon renders and galleries).
- LOCAL ONLY files from other work (`HMS-Relentless-*.pdf`, `hms-relentless.html`, `hms-relentless/`, `hms_*.py` in a Windows worktree) — not part of this chat, not touched.

## The three mechs

- **Crawler** — hexapod sea/road/land hull ("Union Crawler" walking settlement mech).
- **Walker** — hexapod mech with no sails, with pontoons and propellers ("Land Walker").
- **APC** — modern 8x8 amphibious vehicle.

## Key data

- Render: Cycles CPU, 1500 x 1500 px, 56 samples.
- Cameras in every scene: `cam_hero`, `cam_side`, `cam_front`, `cam_plan`, `cam_vtt`.
- Plan and VTT cameras are orthographic: crawler 72 / 62, walker 56 / 48, APC 11.6 / 10.5 (plan / vtt scale).
- Exposure: crawler −0.25, walker −0.15, APC 0.
- Gallery style: dark pages, text `#cdd6e4`, accent `#7fa6d6`; renders are 1500 px PNG, thumbnails are 900 px JPG. No audio.
- Tools: Blender 5.2.3 LTS.

## How to run (from a full copy of the repo with Blender)

```bash
blender -b -P crawler_scene.py          # saves files/crawler-diorama.blend
blender -b files/crawler-diorama.blend -P crawler_shots.py   # renders the 5 views
# same for walker and apc
./setup.sh
```

## Gaps and risks from the reply

- The live site is a separate Freebuff Sites project deployed from a staged copy, not from the repo. Redeploy it after any file change.
- `files/arena-vtt.png` and `files/arena-vtt-grid.png` exceed the 25 MiB site limit.
- No game stats or rules exist yet for these three mechs (assets only).
- Licence: not stated in the repo; no LICENSE file.

## Open decision

See `planning/18-merge-decisions.md`, section 6: whether these mech models, gallery pages, or the `mech_env.py` camera setup belong in Breachline (for example as vehicle or mech art) or stay reference only, and whether the chat belongs in the merge at all (the title is not available and has no `WS - ` / `1 - ` prefix).
