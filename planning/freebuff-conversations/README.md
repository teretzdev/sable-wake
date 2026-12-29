# Freebuff Local Conversation Data

All conversation data extracted from the Freebuff Desktop app's local SQLite databases.

## Source

- **App data path:** `C:/Users/Shadow/.config/freebuff-desktop/projects/<uuid>/desktop-v2.db`
- **Cloud projects path:** `C:/Users/Shadow/.config/freebuff-desktop/cloud-projects/<hash>/desktop-v2.db`
- **Total databases scanned:** 78 `desktop-v2.db` files found across the system
- **Databases with conversation data:** 4 (see below)
- **Scan date:** 2026-12-28
- **Hermes proxy DB:** `C:/Users/Shadow/AppData/Local/hermes/freebuff-proxy/data/freebuff.db` (no direct conversation text)

## Databases With Conversation Data

| Project | Threads | Messages | File |
|---|---|---|---|
| MechAssembly | 16 | 156 | [`mechassembly-conversations.md`](mechassembly-conversations.md) |
| Tiddy Mountains | 7 | 98 | [`tiddy-mountains-conversations.md`](tiddy-mountains-conversations.md) |
| Union Walker | 5 | 78 | [`union-walker-conversations.md`](union-walker-conversations.md) |
| ae35dac9 | 19 | 10 | [`ae35dac9-conversations.md`](ae35dac9-conversations.md) |

**Total: 47 threads, 342 messages**

## Caveat

This is local app data only — it persists across account switches, but nothing is readable for accounts whose conversation data hasn't been written to disk yet. Account-specific conversations not yet written to disk are only accessible via the Freebuff web app, which requires login.

## File List

- `mechassembly-conversations.md` — MechAssembly project (WorldSmith mecha depot: 8-room Hub & Spoke floorplan, IRONHOLD mecha creatures, map regeneration)
- `tiddy-mountains-conversations.md` — Tiddy Mountains strip club plan (staff roster, named staff on map, 22-requirement self-check script, commit + push)
- `union-walker-conversations.md` — Union Walker Three.js site (filebin.net download, browser mode testing, GitHub push to teretzdev/union-walker, leg textures, crane animation, shadow refresh optimization, VR interiors)
- `ae35dac9-conversations.md` — ae35dac9 project (19 threads, 10 messages)
