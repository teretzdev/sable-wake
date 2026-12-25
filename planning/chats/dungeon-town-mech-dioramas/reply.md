All project files are pushed and reachable without sign-in: the repo `teretzdev/dungeon-town` is public, and every link below returned 200 from curl without login.

CHAT: Mech diorama rebuild (chat title not available in this session)
THREAD: Not available
ONE LINE: Rebuilt the crawler, walker and APC as detailed mech dioramas, with gallery pages and index links.
STATUS: assets only

SESSION LOG:
• Link: https://github.com/teretzdev/dungeon-town/blob/main/docs/session-log-2026-12-23-mech-dioramas.md (raw: https://raw.githubusercontent.com/teretzdev/dungeon-town/main/docs/session-log-2026-12-23-mech-dioramas.md)
• Format: md
• Covers: 2026-12-22 18:27 UTC to 2026-12-23 16:40 UTC
• Includes attachments or tool outputs: yes (command and check results summarized)

DELIVERABLES (3 bullets max):
• Core Elements: Three mech scenes. Crawler and walker are hexapod sea/road/land hulls (walker has no sails, with pontoons and propellers). APC is a modern 8x8 amphibious vehicle. Each has a dark gallery page with 5 views: hero, side, front, plan, vtt. `files/index.html` has a new "The mechs" section.
• Key Data: Cycles CPU, 1500 x 1500 px, 56 samples. Cameras `cam_hero`, `cam_side`, `cam_front`, `cam_plan`, `cam_vtt` in every scene. Plan/vtt are orthographic: crawler 72/62, walker 56/48, APC 11.6/10.5. Exposure: crawler -0.25, walker -0.15, APC 0.
• Assets: 15 PNGs `files/{crawler,walker,apc}-{hero,side,front,plan,vtt}.png`, 3 thumbnails `files/*-thumb.jpg`, 3 scenes `files/*-diorama.blend`, scripts `mech_env.py`, `*_scene.py`, `*_shots.py`. Preview: https://dungeon-town-galleries-9p311o.freebuff.site/. License: not stated in the repo.

LOCATIONS & SETUP:
• GitHub: `teretzdev/dungeon-town` @ `main`, commit `453545c` (mech content from `63d5bcc`). Paths: root scripts, `files/`, `docs/`.
• Drive: not used; GitHub is public, so no Drive folder was made.
• Style Notes: dark gallery pages (`#cdd6e4` text, `#7fa6d6` accent). Renders are 1500 px PNG, thumbnails are 900 px JPG. No audio.
• Build/Run Commands: `blender -b -P crawler_scene.py` (same for walker, apc) saves the `.blend`. `blender -b files/crawler-diorama.blend -P crawler_shots.py` (same for walker, apc) renders the 5 views. Blender 5.2.3 LTS.
• Integration Notes: pull `files/` images and pages, link `crawler.html`, `walker.html`, `apc.html` from the game index, and reuse `mech_env.py` plus the camera values for new views.
• Gaps / Risks: The live site is a separate Freebuff Sites project deployed from a staged copy, not from the repo. Redeploy it after any file change. `files/arena-vtt.png` and `files/arena-vtt-grid.png` exceed the 25 MiB site limit. LOCAL ONLY (untracked, from other work): `C:/Users/Owner/.freebuff/worktrees/ac994398/81afbb59d13bc5b330627ebbc6d8b98a4e58ccabe8d1acff/files/HMS-Relentless-Book.pdf`, `.../files/HMS-Relentless-Map-Pack.pdf`, `.../files/hms-relentless.html`, `.../files/hms-relentless/`, `.../hms_*.py`. No game stats or rules exist yet.
