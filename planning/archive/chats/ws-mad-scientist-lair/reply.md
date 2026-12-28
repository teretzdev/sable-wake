CHAT: WS - Mad scientist lair with interdimensional capers
THREAD: 17f2cacd-1042-4516-8bc1-eac34da63232 (this hand-off turn); earlier turns use other thread ids
ONE LINE: A villain mode for Breachline: Doctor Lazarus Marrow's Hinge lab, cloning vats, portals to three town layers, and six capers.
STATUS: working build (Capers 1–2 and lab steps 1–4 only)

CONVERSATION EXPORT:
• Link: https://github.com/teretzdev/crossworlds/blob/freebuff/ws-mad-scientist-lair-with-interdimensional-capers/planning/19-chat-130-export.md → correct file: https://github.com/teretzdev/crossworlds/blob/freebuff/ws-mad-scientist-lair-with-interdimensional-capers/planning/19-chat-export.md
• Format: md
• Covers: 2026-12-20 11:54 UTC to this hand-off turn, no gaps
• Includes attachments or tool output? yes (tool results are condensed to decisions and checks; all user messages are verbatim)

WHAT THIS CHAT MADE (3 bullets max)
- The Hinge lab in 3D: Hall start, Map Room, Theatre, back-door doorway, Room Dial sockets, phase keys; Caper 1 (The Borrowed Thunder) and Caper 2 (The Family Recipe).
- Design docs: `planning/13`–`19` (lab, capers, tuning, playtest, fixes, session summary, chat export) and WorldSmith raw output in `raw/`.
- Game systems: Day 1 at 30:00, Wait for storm and dusk, Marrow Tonic, Suspicion per layer 0–6, charity day, 8 back-door tags, 30 s Room Dial Lock.

MUST-KEEP (names, ideas, numbers, rules, or visual styles to preserve in the combined game)
- Breachline: one town in three layers: Modern (Marrow Bay), Sci-fi (Marrow Grid), Fantasy (Marrowhold).
- Villain mode stays separate from the town rules: Doctor Lazarus Marrow, the Marrow Saint; lair "the Hinge"; plaque line "No one gets downstairs until all three agree on the same moment."
- Back doors stay hidden: HUD and brass plate only, no town map marker.

KEY DATA (mechanics, formulas, content lists, or design values worth reusing)
- Clock: 1 real second = 1/60 game minute at speed 1; 2 game min cooldown ≈ 120 real seconds; Day 1 starts at 30:00. Caper 1 plan at 32:30; Caper 2 jobs 13:00–18:00.
- Caper 2 prep: copper wire + Kestrel static voucher → jammer; 1 empty jar + 1 storm charge → filled Night Jar. Loot: recipe, 3 bottles, 3/3 patent, Glasshouse Shed and Market Cellar tags.
- Tonic: `TONIC_BATCH=3`, `TONIC_BATCH_COST=30`, `TONIC_PRICE=20`, `TONIC_HUM_AT=10` (10th bottle hums in any layer; Vex hears it).
- Suspicion 0–6 per layer: Saint, Whispers (2), Watched (3), Warrant talk (4), One step from a raid (5), Raid! (6). `CHARITY_COST=60` money or 3 bottles for −1. Loud job at 4+ adds +1. Watched back door use adds +1. Raid at 6 is a log warning only.
- Dial Lock: sockets copper wire, coolant cell, mana dust; `LOCK_WINDOW_SECONDS=30`; `LOCK_COOLDOWN_MINUTES=2`; late key resets keys and adds +1 Suspicion in `lockLastZone`.
- Back-door spots: docks (38.6, 25.2), glasshouse-shed (-53.5, 31.4), market-cellar (4.1, 27.0), vault-tunnel (-49.5, -18.0), tower-lift (-10.5, -22.5), harbor-lamp (50.0, 30.0), undercroft-chapel (2.5, -6.5), old-bridge-alcove (-2.5, 7.5).
- Controls: WASD move, drag camera, wheel zoom, E interact, F hand-off, E at Hall back door cycles tags, R loads sockets or turns a phase key.

ASSETS (for each: type, name, location, preview image if available, and license if known)
• GitHub: teretzdev/crossworlds @ `freebuff/ws-mad-scientist-lair-with-interdimensional-capers`, commit `0d036cc`; paths `src/`, `planning/`, `docs/screenshots/`, `raw/`.
• Drive: not used (repo is public; link returned HTTP 200 without sign-in).
• Style notes: three layer skins (Modern amber, Sci-fi cyan, Fantasy gold); sockets and phase keys use those colours. Screenshots in `docs/screenshots/` (town skins, Hinge Hall, Map Room, Theatre); licence: original project art, no external assets or licence file seen. No audio.

HOW TO RUN OR BUILD (exact commands, or "not code")
- `npm install`
- `npm run build` (`tsc && vite build`)
- `npm run dev -- --host 127.0.0.1 --port 5199`
- Dev test hook: `window.__breachline` (`state`, `player`, `tick(sec)`, `lab.backDoor`, `lab.lock`).

WHAT TO PULL INTO THE MERGED GAME (specific items the next developer should integrate from these links)
- `planning/13`–`19` and `raw/` for the Marrow Saint mode and capers.
- Hinge lab code: `src/data/lab.ts`, `src/data/shops.ts`, `src/scene/hinge.ts`, `src/scene/lab.ts`, `src/ui/shop.ts`, `src/main.ts`, `src/game/clock.ts`.
- Shop jobs, ranks 2–3, hints and key recharge in commit `3d070c7`, if the merged game lacks them.

GAPS / RISKS (broken, unfinished, private, outdated, or "LOCAL ONLY" items)
- Only Capers 1–2 and one monster (Stitched Colossus) exist. 8 of 12 lab rooms are missing.
- Raid at Suspicion 6 is a log warning only. Multiplayer is same-browser two tabs (`BroadcastChannel`), not real network.
- Steps 5–9 are open: other monsters, Capers 3–6, WorldSmith batch 2 + licence, real network, audio/minimap/labels/mobile.
- Steps 1–4 visuals were not viewed on screen. No full playthrough from Day 1. No audio exists.
- `planning/18-session-summary.md` says "done, uncommitted"; it is now committed.
- Nothing is LOCAL ONLY. The code lives in this repo and branch above.

Note: the first Link line in my draft had a typo; use this link: https://github.com/teretzdev/crossworlds/blob/freebuff/ws-mad-scientist-lair-with-interdimensional-capers/planning/19-chat-export.md
