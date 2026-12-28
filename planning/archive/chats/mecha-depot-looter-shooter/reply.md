CHAT: Mecha Depot Looter Shooter — Raid Loop, Modes, Avatar/Voice Adapter
THREAD: unknown
ONE LINE: Unity prototype design for a post-apocalyptic mecha-depot looter shooter, plus one Meta avatar/voice adapter script with a capsule fallback.
STATUS: prototype

CONVERSATION EXPORT:
- Link: https://drive.google.com/file/d/188xSx40w2ukdObuxjbhHBLKMATppnEyi/view
- Format: md
- Covers: 2026-12-21 14:32 UTC to 2026-12-23 16:08 UTC
- Includes attachments or tool output? no (tool results and decisions are summarized in the file)

WHAT THIS CHAT MADE (3 bullets max)
- Design plan and rules for the raid loop, on-foot vs mecha play, map in simple shapes, multiplayer rules, interactions, modes, location/server switching, voice plan, and build order.
- `PlayerPlatformAdapter.cs`: one adapter script for avatar (Meta third-person full-body load behind the `META_AVATARS_SDK` define) and voice (stub interface), with blue capsule fallback and on-screen status overlay.
- Full conversation export in Markdown.

MUST-KEEP
- No story names or named lore. Plain words only.
- Loop: prepare → enter → explore loot → fight or hide → start the old mecha or extract → exit call timer → result.
- Modes: solo, join a friend solo, PvPvE. Each location is its own session on its own server. Moving to a new location loads the new scene and joins the new server.
- Max 5 humans per session (owner + 4 others). Crawler = safe hub owned by its owner; guests’ loot goes to their own stash. Pairs are the only teams.
- Avatars and voice stay behind one adapter script. Show the capsule when the Meta avatar fails or times out.

KEY DATA
- On foot: weak, quiet, tunnels, 10 small items. Mecha: strong, loud, wide doors, 4 heavy items, 25 s heavy exit, 30 s old mecha start.
- 4 players first, later 8. Mech limit 1 in first test, 2 at 8 players. Spawn protection 10 s. Disconnect grace 60 s. Small exit 10 s. Raid 5 min first test.
- Map ~120 × 120 m. 60 common, 12 rare, 8 heavy, 3 fuel cells, 1 old mecha, 24 AI (~12 active), 2 small exits, 1 heavy exit.
- Interactions: pickup 1 s, wide gate 3 s, board mecha 2 s, revive 15 s. Server decides health, loot, doors, exits and hits.
- Crawler closes 60 s after its owner leaves. Raid continues if its owner leaves. Meta Voice SDK = voice commands (Wit.ai), not voice chat; voice chat needs something like Vivox.

ASSETS (for each: type, name, where it is, a picture of it, and its licence if known)
- GitHub: teretzdev/mecha-depot-raid-handoff @ main, commit 45310ea (script commit ed5c691, first commit 0ff2cad)
- Key paths: `Assets/Scripts/Platform/PlayerPlatformAdapter.cs`, `README.md`. https://github.com/teretzdev/mecha-depot-raid-handoff
- Drive folder (anyone with link): https://drive.google.com/drive/folders/1peRU3wtbNmF0Z5zfSkzQj-l0kaZloO35 — holds the export, README and script
- Script: `PlayerPlatformAdapter.cs` (C#). Licence: none set.
- Style notes: blue capsule (0.15, 0.45, 0.95) with white front marker. Map key: blue = player, red = AI, orange = enemy player, yellow/orange/white = loot, green = exits, dark grey = ground.

HOW TO RUN OR BUILD (exact commands; or "not code")
- No Unity build here. Copy the script into a Unity 6000.0.66f2+ project, install Meta Avatars SDK 40.0.1 and samples, add `AvatarSdkManagerStyle2Meta` prefab, set the PC app ID, add define `META_AVATARS_SDK`, build Windows desktop. Remove the define to test the fallback. Steps are in README.

WHAT TO PULL INTO THE MERGED GAME
- `PlayerPlatformAdapter.cs` as the single avatar/voice adapter for player visuals. Keep `IVoiceBackend` and plug in the chosen voice service later.
- The raid rules, map zone plan, interaction timings, and mode/location rules as design specs.

GAPS / RISKS
- The real flat-screen Meta avatar load was not run. There is no Unity project or editor in this workspace. Compile checks passed with and without the define against stand-in types; Meta calls were checked against the real SDK 40.0.1 / Platform 69.0.0 source.
- Voice backend is not chosen or wired.
- The full conversation export is on GitHub only as a Drive link: GitHub rejects the large single file in this tool, so the export itself lives in Drive. The GitHub repo has the README and the script.
