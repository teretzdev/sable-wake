# Dungeon-town VTT maps and public gallery — reference copy

Reference only. Not part of the Breachline build. Do not import these files into `src/` or `public/` until a merge decision says "port" and the licence is settled.

## Source

- Chat: title given as an id, `5bb83aa5-6665-42f9-9402-526fe266c941` (thread `9cd752cea5b42313afa26455`). No `WS - ` or `1 - ` prefix.
- Repo: `teretzdev/dungeon-town` (public) @ `main` commit `b7fc2230364e22fd694e8e29ba7cb79dc56be3f6`. Work commits named in the reply: `2924821`, `1244d15`. (`main` has newer commits from other chats; this copy is pinned to `b7fc223`.)
- Public gallery: https://dungeon-town-galleries-9p311o.freebuff.site (site id `f2376b27-de9a-435f-b53e-ab9250abd5bb`); preview: https://dungeon-town-galleries-9p311o-preview.freebuff.site.
- Intake: `planning/chats/dungeon-town-vtt-galleries/` (reply, full session log, manifest).

## What is here (15 files, about 1.46 MB, plus this README)

- `arena_shots.py`, `quarry_shots.py` — Blender render scripts for the 4K VTT maps of the ring court ("arena") and the quarry court, including the quarter-frame denoise method.
- `arena_grid.py` — adds the uniform mid-grey 100 px grid with equal margins.
- `arena_jpeg.py` — makes the chat copies (long edge 1400 px).
- `arena_compress.py` — makes the 4096 px JPEG copies (quality 92, no colour subsampling).
- `arena_lib.py`, `setup.sh` — shared Blender helpers and setup used by the scripts.
- `UPSTREAM-README.md` — the repo README at `b7fc223` (denoise method, commands, gallery URL).
- `files/index.html`, `files/arena.html`, `files/quarry.html` — gallery pages with the top-nav links to both courts and the VTT download labels.
- `files/shot-vtt.jpg`, `files/shot-vtt-grid.jpg`, `files/shot-quarry-vtt.jpg`, `files/shot-quarry-vtt-grid.jpg` — the VTT map previews used by the gallery pages.

## What is not here

- The full 4K VTT masters and their JPEG copies (`arena-vtt.png`, `arena-vtt-grid.png`, `arena-vtt.jpg`, `arena-vtt-grid.jpg`, `quarry-vtt.png`, `quarry-vtt-grid.png`, `quarry-vtt.jpg`, `quarry-vtt-grid.jpg`). Each is 2 MB or more, so they stay on GitHub (2 MB rule).
- The `.blend` and `.glb` diorama files and the rest of `files/`.
- `site/worker.js`, `site/manifest.json`, `site/site-id.txt`, `site/assets/` — gitignored LOCAL ONLY files in the other chat folder `/workspace/chats/9cd752cea5b42313afa26455/site/`. The public URL serves the content.

## Key data

- 4K VTT = 100 px per 5 ft square. `arena-vtt.png`: 4096×4096, 48 samples; `quarry-vtt.png`: 4096×2048, 48 samples.
- Denoise fix: each quarter is a whole 2048 px frame rendered with `cam_vtt` ortho scale halved and moved onto the quarter (`cycle use_denoising = True`); tiles resume from disk; no border crops.
- `wpp = ortho_scale / width`; tile camera offset `home + ((col-0.5)*half_w*wpp, (row-0.5)*half_h*wpp)`.
- Noise drop (mean abs diff from blur): quarry apron 3.296 → 1.531; west floor 3.590 → 1.500; whole 1.71×. Arena blocks 1.647 → 1.011 and 1.741 → 1.006; whole 1.24×.
- Compressed sizes: arena-vtt 3.90 MB, arena-vtt-grid 4.14 MB, quarry-vtt 1.98 MB, quarry-vtt-grid 2.09 MB.
- Ring court and quarry court stay separate Blender builds with their own scene scripts and `.blend` files.
- Never reproduce the Patreon/Afternoon Maps watermark or logo.
- Public gallery: static Freebuff site with 47 curated files; gallery pages redirect (307) from `.html` to extensionless URLs.

## How to run (on the full repo with Blender and the `.blend` files)

```bash
./setup.sh
/tmp/blender/bl -b files/<court>-diorama.blend -P <court>_shots.py -- vtt
bl -b -P arena_grid.py -- files/<court>-vtt.png
bl -b -P arena_jpeg.py -- files/<court>-vtt.png files/<court>-vtt-grid.png
/tmp/vtools/bin/python arena_compress.py <png...>
cd files && python3 -m http.server 3000    # local gallery
```

Site deploy used `sites deploy` with `site/manifest.json` (gitignored, not in this copy).

## Licence

No LICENSE file in `teretzdev/dungeon-town`; GitHub reports no licence. The maps rebuild two battle maps from Afternoon Maps (Patreon); the reply says never reproduce the Patreon/Afternoon Maps watermark or logo. Reference only.

## Known gaps from the reply

- `SESSION-LOG.md` was written before the final merge commit; commit hashes appear in the reply, not in the log.
- README conflicts were resolved by hand; no full re-render or browser UI test was done that turn.
- Push needs a working GitHub connection (an earlier failure cleared after reconnect).

## Open decision

See `planning/18-merge-decisions.md`, section 6: whether this VTT/denoise work belongs in Breachline or stays reference only, whether the chat belongs in the merge at all (the title is an id, not `WS - ` / `1 - `), and the map licence.
