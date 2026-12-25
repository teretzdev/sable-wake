CHAT: Salvage Union real-time play table
THREAD: ff48ccf4c9d8c66205049c35
ONE LINE: A real-time Salvage Union crawler hub and 3D battle game in React, with a pure, tested rules engine.
STATUS: working build
CONVERSATION EXPORT:
• File / Link: https://github.com/teretzdev/salvage-union-play-table/blob/salvage-union-play-table/handoff/conversation.md
• Format: md
• Covers: 2026-12-03 08:58 UTC to 2026-12-23 (this handoff). All user messages are verbatim. Assistant turns are condensed to their final answers and decisions.
• Includes tool outputs? yes (key facts and results; Wreckers stills and clips in `handoff/assets/`)
WHAT THIS CHAT MADE (3 bullets max)
• MUST-KEEP: OGL 1.0b only. Keep the `src/App.tsx` attribution footer and "Powered by Salvage · OGL 1.0b". No Leyline art or logos. No turn-based play. Rolls resolve without stopping the loop. One screen everywhere with a full-screen moving background; most UI stays hidden until it is an obvious choice. Mechs stay 3D walkers. Stick figures are only for pilots and creatures, with poses `stance`, `fire`, `hurt`, `down`, `slump`. Real-time timings: opposition acts every 6 s, weapon cooldown is `4400 + heat*600` ms, frame recycle is 2200 ms, tick is 100 ms. Pilots and creatures lose HP from hazards; Mechs lose SP. A non-mech at 0 HP goes down directly, with no Mech critical table.
• KEY DATA: Engine in `src/engine/` is pure, seeded and React-free. It covers fire, vent, Push, on-foot Move/Hide/Hack/Repair, Reactor Overdrive, abilities, modules and systems, weapon traits, cover and bad ground. Campaign: crawler sheet, scrap by Tech Level, downtime spend, jobs, travel countdown with one road choice, intros, events and outros with effects, rival crew, daily job, share link, run-over record. Wreckers seed 1019: Mirrorball A 47 SP, Wastelander B 4 HP, Trooper C 8 HP; hold-out 6 activations. Brawler: 30mm Autocannon 5 SP, Needle Missile Pod 3 SP, Ramming 1 SP. Checks passed: `npx tsc --noEmit`, `npm run build`, `npx vitest run` (255 tests in 23 files).
• ASSETS: GitHub: `teretzdev/salvage-union-play-table` @ `salvage-union-play-table`, commit `94642e4`. Key paths: `src/`, `handoff/conversation.md`, `handoff/assets/`, `deploy/`, `vendor/`, `files/`. Stills: `real-wreckers-both-down.png`, `real-wreckers-stand.png`, `-fire.png`, `-flinch.png`, `-down-trooper.png` (Wreckers fight with orange stick pilots, HUD rail over the field). Clips: `wreckers-firing.webm`, `wreckers-flinch.webm`, `wreckers-down.webm`. Frame sheets: `focus-sheet-*.jpg`. Full `shots/` folder (about 150 MB) and `reference/` are LOCAL ONLY under `/workspace/chats/ff48ccf4c9d8c66205049c35/`.
	• GitHub: repo `teretzdev/salvage-union-play-table` @ branch `salvage-union-play-table`, commits `94642e4` (handoff files) and `11eba63` (game code). Working tree is clean.
	• Local / Other: none needed; all handoff files are pushed.
	• Style notes: wasteland rust and dusty tan palette with orange pilots; 3D scene with overlaid HUD; clips are webm, 30 fps, about 10–15 KB each; sound is generated in code; all in-game visuals are code-made. Stick rig angles come from Stickman Shorts on GitHub; check its licence.
HOW TO RUN OR BUILD: `npm ci`, then `npm run dev` (port 3000), `npm test`, `npm run build`. Build output goes to `dist/`; the build also copies `files/`.
