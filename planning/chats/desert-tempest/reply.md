CHAT: DesertTempest — WorldSmith desert region (72 entries, canon, run books, sessions 1–2)
THREAD: not exposed to this session
ONE LINE: Built the DesertTempest tabletop region (72 WorldSmith entries, canon, run books, viewer) and wrote the handoff log.
STATUS: design only (content, docs and a viewer page; no game build)
CONVERSATION EXPORT:
- Link: https://github.com/teretzdev/convergence-arena/blob/master/VerdantAI/data/DesertTempest/session-log.md — also https://github.com/teretzdev/verdant-ai/blob/master/data/DesertTempest/session-log.md
- Format: md
- Covers: 2026-12-19 10:03 UTC to 2026-12-23 16:25 UTC. One limit: the app history index keeps only the first part of long replies. The log shows that part, then a short digest marked **[digest]**. User messages are complete.
- Includes attachments or tool output? Key tool output only (commits, push ranges, tree checks).

WHAT THIS CHAT MADE:
- 72 WorldSmith entries in `raw/` (wave 1: 01–56; wave 2: 57–64; wave 3: 65–72), the guide `desert-tempest.md` and the viewer data `desert-tempest.json`.
- GM books: `canon.md`, `run-sheet.md` (8 legs), `race-night.md` (Tempest Cup), `site-sheets.md` (6 site cards).
- Session 1 and 2 prep with player handouts; viewer page `VerdantAI/demo/desert-tempest.{html,css,js}`.

MUST-KEEP:
- Region DesertTempest with 6 draft locations: `akkoro-oasis`, `battledream`, `festival`, `cavern-worm`, `sandwalkers`, `region` (open dunes).
- Rules base: Motorhog Subsystem. Maps use 128 px per grid square. Festival and Battledream share one crater.
- Fixed cast names from the 14 continuity fixes: Kessa Varn, Brakka D4, Sivra Venn, Vexa Torchwhistle.

KEY DATA:
- 01 Water-Warden CR1 AC14 HP27; 02 Sable CR2 AC14 HP44; 03 Berrik CR2 AC15 HP52; 65 Rustcart Dune Runner CR3 AC15 HP52; 63 Dune Stalker CR7 AC15 HP136; 71 Sump-Clack Skimmer CR4 (omen only).
- 49 guardian AC14 HP85 swim 40, surge DC14 Str. War-rig Junk Rocketbeettle AC18 HP70 speed 30.
- 37 treasure: 12 pp, 6 jars, scroll-case, pump-key.
- Draft values, labelled "draft": pay 30/25/50 gp; NPC names Ossa, Nine, Coop, Nasrin/Pip/Sef/Tamm; entry 34 chase zones.

ASSETS:
- GitHub: `teretzdev/convergence-arena` @ `master`, commit `e9db3f1`; paths `VerdantAI/data/DesertTempest/` and `VerdantAI/demo/desert-tempest.*`.
- GitHub (Verdant only): `teretzdev/verdant-ai` @ `master`, commit `461b14a`; path `data/DesertTempest/`. Its tree matches `master:VerdantAI` (`5367350`).
- Drive: not used.
- Style notes: 8 labelled desert maps (webp), 128 px squares; viewer is one HTML page with filters, cross-links and print.

HOW TO RUN OR BUILD:
- From `VerdantAI/`: `node tools/serve.mjs 5173`, then open `http://127.0.0.1:5173/demo/desert-tempest.html`.
- From `VerdantAI/`: `node data/DesertTempest/tools/run-all.cjs` to check entries and rebuild guide and viewer data.

WHAT TO PULL INTO THE MERGED GAME:
- The 72 entries and `canon.md` as content for a DesertTempest module.
- `race-night.md` for a race minigame and `run-sheet.md` legs for a quest chain.
- `desert-tempest.json` as ready viewer data.
- `session-log.md` as this workstream's handoff record.

GAPS / RISKS:
- Locations are still draft. Some session stats and NPC names are drafted, not from entries.
- The Motorhog PDF file is missing; only extracted text is in the repo.
- Other workstreams also edit `VerdantAI/demo/index.html`; merge those links by hand.
- `agent-signup/` is untracked and not part of this work (LOCAL ONLY, outside the repo history).
- This chat did no "WS - ..." or "1 - ..." build work.

REPOSITORY: code and data live in `teretzdev/convergence-arena` @ `master`, commit `e9db3f1`. The working tree is clean, and both remotes hold this export.
