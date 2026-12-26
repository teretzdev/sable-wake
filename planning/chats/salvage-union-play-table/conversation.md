# Chat export — Salvage Union play table (Freebuff chat)

- Chat title: Salvage Union as a real-time React action TTRPG (play table)
- Thread / branch id: `ff48ccf4c9d8c66205049c35` (branch `freebuff/ff48ccf4c9d8c66205049c35`)
- Repo: `teretzdev/salvage-union-play-table` (formerly `teretzdev/union-walker`), branch `salvage-union-play-table`, head `11eba63`
- Work range: 2026-12-03 08:58 UTC → 2026-12-23 (this handoff)
- Status: working build (React + Vite + Three.js; rules engine unit-tested)
- Format note: every user message is verbatim. Assistant turns are condensed to their final replies, decisions and outcomes (intermediate progress notes and repeated tool calls are omitted). Key tool results are kept in the "Decisions and facts" section.

---

## 1. User messages (verbatim, UTC timestamps)

### 2026-12-03
- 08:58 — vould you plan out salvage union as a action ttrpg sort of game in react?
- 09:00 — pull the pdf from google workspace
- 09:01 — Switch to Build and pull that Salvage Union Quickstart PDF down, extract its text (OCR if it's image-only), and use it to ground the plan for the React game. Also tell me what the licence actually allows before we build on it.
- 09:08 — lets try 1
- 18:21 — The Thresher's Heavily Armoured and the Mirrorball's shield dome are shown to the player but not actually applied in combat, so fix those in the engine with tests. Then load the app in a real browser, play a scene through and tell me what you actually saw.

  also do we have campaign?
- 18:30 — Build the campaign layer we talked about: a persistent crawler sheet with a scrap bank by Tech Level, mounted systems and modules, and save/load so a run survives a refresh, with downtime as a spend step instead of a free full heal.
- 19:07 — I do not how the majority of this game is text.
- 19:18 — need a lot more graphics
- 20:17 — are you ready to make this action realtime graphics gaming?
- 20:17 — we imported a graphical walker
- 21:26 — its the other conversation in this project
- 22:39 — Try pulling the union walker from https://filebin.net/massivewalker77/massive-walker.zip in this chat — that link was used in another conversation, so download it here and wire the walker into the Mech Bay hero, the recruit cards and the battle tokens in place of my silhouettes. If the link has expired, tell me plainly instead of redrawing anything.
- 22:48 — i said i wanted full video looking agmeplay. this is still words. fuck no. think harder
  at least fmv made w code bgs
- 23:15 — we need fmv block with all the text as OVERLAY UI not solid bg. that makes no sense. no turn based. all rolls should occur wihtout pausing loop
- 23:27 — Review the real-time gameplay change with fresh eyes: the new realtime adapter, the interval loop in Play, and the stage HUD. Simplify where you can, remove dead code and unused CSS left from the turn-based screen, and cut anything that is not needed.
- 23:34 — Add unit tests for the realtime adapter: fireNow with and without Push armed, the heat and Energy gates, that no pending roll is left behind, vent capping heat/EP, and npcVolley returning a shot. Keep them pure like the existing engine tests.

### 2026-12-04
- 00:08 — Add tests for the untested half of real-time mode: pull the weapon cooldown gating and the auto-retarget-on-kill logic out of Play into pure helpers and cover them, keeping the same pure, seeded style as the engine tests.
- 01:24 — Using the whole conversation as context, think up the most valuable follow-ups for this VTT now that real-time play and its engine tests are in place — including ideas nobody has raised yet, not just restating what was discussed — each with why it is worth doing, ranked by value, and don't start on any of them.
- 02:40 — these aree seems reasonable. lets do them
- 05:20 — Finish the fight-log loop: let me load a saved recording and replay it in the app, not just download it. Then give the whole batch a fresh-eyes pass to cut anything that is not carrying its weight.

### 2026-12-06
- 03:55 — howse this looking?

### 2026-12-10
- 21:34 — Play a fight through to the debris screen, save the fight log, then load that JSON back through the crawler's Replay log picker and watch the replay through. Fix whatever breaks, then commit the batch as a checkpoint. We also need several missions and goals and really open world cpaabilities with serveral npcs.
- 21:51 — Give the new job board, sites and standing code a fresh-eyes review: simplify it, remove any cases that are not needed, and cut anything that is not carrying its weight before this goes further.
- 22:11 — we need a better interface then all on one page. we need it modular wiht popups instead of one page like this.
- 22:22 — what about having the cralwer moving and the camera following in three js for the bg rather then parked? i think that would look good for all views with a slow orbit
- 22:40 — i want full video bg with the ui overlaid only. not another panel. all one screen everywehre.
- 22:42 — you erased my walker. no.
- 22:44 — there are walkers, mecham, and union crawwlers, yes? pull from repo first then consider it.
- 23:24 — we need a gap list for overall game
- 23:29 — lets fix these
- 23:46 — Add pilot actions on foot (move, hide, hack, repair) so the last P0 rules gap is closed, and show them in the play rail.

### 2026-12-11
- 00:02 — Fix the on-foot rules holes: a frozen or fleeing Pilot should not act, and Hack should hit the foe in reach, not the first live one. Then run the checks.
- 01:23 — When the Pilot is frozen or fleeing, disable the on-foot buttons in the play rail (Move, Hide, Hack, Repair, Dismount, Remount) so the rail matches the engine lock. Also tidy the frozen-dismount test that builds the scene twice.
- 02:11 — okay, do we have enough to procedually generate video feeds in three.js using this as src of truth for generation? ie realtiem stremaing game casual but action if it comes up
- 02:46 — think like fallout 4 style fmv
- 02:47 — all those cmds have to virtual loopback if needed
- 02:48 — /steer i mean you need a fmv, i meant fullscreen prod gen video
- 02:48 — show me scrennsh\hots
- 02:52 — GET all the stuff you removed back. wtf. wjeeres all thee town n legs

### 2026-12-12
- 00:46 — can we have a few settings to reduce the detail of the town etc that loads slowly? like ultra-low settigns for town? vs gppu settigns?
- 01:00 — /steer we need to sync and pull form github
- 01:29 — Push this branch to the union-walker remote as its own branch, not main, so the checkpoint is on GitHub without mixing the two projects.
- 03:38 — i wnat top combinge it all togetehr into a game
- 19:29 — The mech bay room shows generic stalls. Make it show my own Mech with the gear I have mounted, so the room matches the run.

### 2026-12-13
- 00:52 — The Mech in the mech bay room still crowds the right edge of the frame and sits partly under the room note. Pull the room camera back and centre your Mech so the whole frame and its mounted gear are clear on a wide screen and a tall one.
- 06:10 — Think up the most valuable next steps for the crawler hub and its rooms, including ideas nobody has raised yet, and rank them by value. Do not start on any of them.
- 06:15 — lets do 1 2 3 4 5 6 7 9
  do two older offers also then push
- 06:57 — number 8 is important. weather and time of day outisde. Dust storms, night w hull floodlightso on,gives floodlight n scanner gear something to act on
- 07:16 — merge our work
- 22:58 — Look at the whole game as it stands now, including the weather and night work, and rank the most valuable next steps with why each is worth doing. Do not start on any of them.
- 23:06 — these are all great

### 2026-12-14
- 02:42 — use this as new destination: branch on GitHub: https://github.com/teretzdev/dungeon-town/tree/freebuff/aaf759821fc893c1cc62798d
- 02:49 — Open the game from the branch root and the Riverwatch scene in vendor/riverwatch, confirm both still load after the move, and fix whatever broke.
- 03:19 — The production build only ships the game, so the files/ gallery and files/level-3d.html viewer are missing from a build. Make the build include them too, and confirm they open. we alsso need to make sure all views are full lvideo like before. these panes wont cut it.
- 05:01 — Commit all uncommitted work and push it to the branch on GitHub, then give me the link.
- 05:04 — when i goto the published site, its the hacked site movie
- 05:47 — On the published site, start a job from the hub and play one fight to the end, then tell me anything that breaks on the live build. I want to know the game works there, not only the hub.
- 06:12 — there is a lot wrong with the game. the fight sequences are boring without an real intro or outro or any variety. we should have multiple intros and outros to pick form and that shape the events that occur for gameplay. also, i couldnt fix my mecha. if the btn exists, i didnt see it. i also think depending on the view, a lot of ui should be invisible. only the obvious choices you can make should be seen.
- 06:45 — I answered your questions:

  Do you want these changes on the live site now?
  we need about 20x more varity  for intros and outros and enemies and events. if we need to travel for a while, we have to wait on travel til start mission with realworld timer and come back once union crawler has got tehre. but it all should be full video and occuring.

  Should I commit and push this work to the dungeon-town branch?
  No commit

  Continue using these answers.
- 06:46 — this is teh salvgae-iunion project not modular town whatveer
- 06:47 — Start the bigger variety pass: many more intros, outros, enemies and events, each with a clear effect on the fight. Keep it uncommitted.
- 07:26 — Add travel to jobs: a real-time countdown while the crawler drives to the site, shown in a full-screen moving scene, and the job starts when it arrives. Keep it uncommitted.
- 07:44 — /steer the startup shouldnt be six cards of mechs to choose from, it should be a hangar full of mecha and we choose by the camera doing cool shit and noises and illuminating our choices by mose over. if click, we get close or in that mecha powered up and confirm or go back.
- 08:10 — In the hangar start screen, make the whole stall clickable and hoverable — the pad and the floor ring as well as the Mech — so pointing at a bay is enough. Keep the same step-in and step-back flow.
- 08:14 — Think up the most valuable next steps for this Salvage Union game from here, including ideas nobody has raised yet, rank them by value with a reason for each, and do not start on any of them.
- 10:15 — Travel is a countdown with nothing to do. Add one choice on the road that changes the next fight, so the drive feels active without breaking the arrival timer.
- 10:34 — Add a short camera move and a slow-motion beat on the hit that ends a fight and on a critical hit. I want fights to look dramatic, not just play well.
- 11:44 — Fights still end in a few seconds, so the intros, mid-fight events and outros barely show. Make fights last long enough for those systems to matter, then check a few fights end to end.
- 12:14 — Review the uncommitted work in this Salvage Union repo with fresh eyes: simplify the new hangar, travel and event code, remove anything not needed, and keep the cleanest version.
- 13:00 — Fights now last long enough for the intros, events and outros. Look at the whole conversation and list the most valuable next steps for the play table, including ideas nobody has raised yet, each with why it is worth doing. Rank them by value and do not start on any of them.
- 13:01 — all these mech look exact same. we need different chassis and arms and legs and cockpits and wepaons and livery

### 2026-12-15
- 02:54 — we need a chef cooking in the middle of the cantina
- 04:18 — finih doign these: Here are the next steps I would take, ranked. Nothing is started.
  1. Make the fight clock run on real time, not on frames (cap each step; events at 4 s/12 s showed at 41 s/76 s on a slow machine).
  2. Give the mid-fight events one answerable choice (brace / duck / rush the salvage; no answer = current effect).
  3. Balance the crew against the longer fight (crew 25 Structure, opposition hits every 6 s; Wreckers close to unwinnable).
  4. Teach the new cadence on the first job (recycle, heat, 6 s opposition clock).
  5. Share a fight, and a daily job (seed + crew inputs in a link; same seeded job for everyone each day; no server).
  6. A rival crew that remembers you (takes refused jobs, gains from your losses, extra hostile with own intro line).
  7. An ending, and a record that survives it (run-over screen, final log, record across runs).
  8. Site-specific events and intros (each site gets 2–3 events/intros that only appear there).
  9. Sound with a spine (low bed follows fight heat, sharper crit hit, silence during finishing beat).
  10. Touch and reduced-motion pass (phone layout, thumb rails, honour reduced motion for camera push-ins and beat).
- 04:53 — Review this batch of ten changes with fresh eyes and simplify anything over-built, then check the crew balance across all six frames and make sure each has a fair chance.
- 06:31 — Look over the whole conversation and the play table as it stands now, list the most valuable next follow-up ideas (including ones nobody has mentioned), each with why it is worth doing, ranked by value, and do not start on any of them.
- 08:17 — akk of these are great but we need stickmen foudn at Here is the list of agent skills for stick-figure fight animations. "Violent" here means cartoon fighting: punches, kicks, slams and K.O.s, with no gore.
  - **Best pick: Stickman Video Skill (sg9215)** — demo "The Challenger" (24.5 s): run, jump, punch, kick, camera shake, impact hits, fall, get-up; 20+ actions, 10-segment jointed stickman, 11 scene styles. Demo: https://github.com/sg9215/stickman-video-skill/blob/main/demo/video.mp4 Code: https://github.com/sg9215/stickman-video-skill
  - **Stickman Shorts (himanshuxoox)** — most violent fights; RED vs BLUE; dash combos, uppercut launch, air combo, ground slam, wall splats, beam clash, K.O.; run `python -m stick.fight`. https://github.com/himanshuxoox/stickman-shorts
  - **Stickman Video (vargHQ/skills)** — three exchanges, hit sounds, reversal, winner pose. https://github.com/vargHQ/skills/blob/main/stickman-video/SKILL.md
  - **Stickman MCP (vallahrich)** — local server with punch, kick, dodge, fall-get-up and 100+ actions. https://github.com/vallahrich/stickman-mcp
  - **Stickman Kino (dsauce)** — four agent skills, demo "Chorus". https://github.com/dsauce/stickman-kino
  - **Stickman Video Director (kaomei)** — 18 narrated styles; combat style only planned. https://github.com/kaomei/stickman-video-director
  - **Stickman Animation Skill (4mJ0k3r)** — clean jointed rig with impact effects. https://github.com/4mJ0k3r/animation-skill
  - **Stick Motion (cafermutluozkan)** — browser stick figure rig for walks, jumps, poses. https://github.com/cafermutluozkan/stick-motion
  - (The rest of the message noted the full list is in the document beside the chat and that two buttons were added: the Challenger demo and Stickman Shorts.)
- 08:52 — you fucking iidot replaced mecha with stickmen. we needed the smae humanids not the giant ones.

### 2026-12-17
- 10:03 — Review the stick-figure humanoid change in src/world/battle.ts and src/world/stickRig.ts with fresh eyes. Simplify the rig and battle wiring, cut unused poses or helpers, and keep only what the pilot figures need.
- 10:20 — Test the stick-figure humanoids in a real encounter that has pilot enemies like Wastelander and Trooper, not only a made-up fixture. Check the standing pose, their firing pose, flinch when hit and lying down when destroyed, and keep the changes uncommitted.
- 11:21 — Humanoid NPCs with 0 SP show as destroyed at full HP when they stand on bad ground, because the hazard tick subtracts SP from every unit. Make Pilots and creatures lose HP from hazards instead, and add a small test.

### 2026-12-21
- 07:17 — Record short clips of the Wreckers fight so the firing, flinch and down poses are checked in motion, not just in still screenshots.
- 07:42 — Retake the Wreckers shot where both Wastelander and Trooper are down, with no close-up camera beat covering the field, so both lying figures show clearly above the HUD rail.

### 2026-12-23
- 14:23 — k pusha all work
- 16:07 — Handoff request: export this chat, push all files and the export to GitHub, reply with the handoff template.

---

## 2. Assistant replies and outcomes (condensed by phase)

1. **Plan and licence.** Found the official Salvage Union SRD and the user's Drive PDF `Salvage Union BETA Quickstart Digital Final v1.5.pdf` (7.76 MB; file id `1C74-kC_HwJhH5ioMk3wmh-7uh5hVNpVA`). Licence check: OGL 1.0b keeps attribution in the game footer; no Leyline artwork or logos. Plan chosen: React, pure seedable rules engine, no backend, state in page + localStorage, code-generated graphics and audio.
2. **Engine and fights.** Built `src/engine/` (pure, React-free, seeded PRNG, unit tests). Fixed Thresher Heavily Armoured and Mirrorball shield dome effects with tests. Replaced the turn-based screen with a real-time adapter and interval loop ("no turn based; all rolls occur without pausing the loop").
3. **Campaign layer.** Persistent crawler sheet, scrap bank by Tech Level, mounted systems and modules, save/load across refresh, downtime as a spend step. Added mission/job board, sites, standing, replay log picker and in-app replay.
4. **Look and feel.** Moved to one full-screen animated 3D background with UI overlaid everywhere ("full video bg with the ui overlaid only, not another panel, all one screen everywhere"); UI hides to only obvious choices per view. Kept the walkers and mechs 3D; added weather and night with floodlights/scanners. Added display settings (Ultra-low, Low, High, GPU) for slow town loads.
5. **Content pass.** Many more intros, outros, enemies, events (each with a fight effect), site-specific events, rival crew, daily job, share link, run-over ending with record across runs, sound spine, first-job coach. Jobs now include real-time travel countdown in a full-screen moving scene, with one road choice that changes the next fight. Hangar start screen: full hangar of Mechs, hover highlights a stall, click steps in and powers up, confirm or step back.
6. **Mech bay and variety.** Mech bay room shows the player's own Mech with mounted gear, camera pulled back to centre it on wide and tall screens. Different chassis, arms, legs, cockpits, weapons and livery per Mech.
7. **Pacing and drama.** Fights stretched so intros, mid-fight events and outros show (opposition activates every 6 s, weapon recycle 4.4 s + heat, frame recycle 2.2 s). Added camera move and slow-motion beat on the finishing hit and critical hit. Ten follow-up changes built: real-time fight clock, answerable mid-fight events, crew balance across all six frames, first-job coaching, share link + daily job, rival crew, ending + record, site events/intros, sound spine, touch and reduced-motion pass.
8. **Stick pilots.** First stick rig replaced the Mechs by mistake; fixed so stick figures are only for humanoid pilots (`kind: 'pilot'`, also `kind: 'creature'`), Mechs stay 3D walkers. Rig ported from Stickman Shorts (`github.com/himanshuxoox/stickman-shorts`, `stick/rig.py` and `POSES` in `stick/fight.py`) and cut to the five poses the field uses: `stance`, `fire`, `hurt`, `down`, `slump`. Battle wiring uses `fireUntil` / `hurtUntil` timers; down pose at scale 0.8; NPC lane offset `2.5 + i * 3.5`.
9. **Real Wreckers testing.** Played real Wreckers fights (Brawler frame, seed 1019) through the normal UI. Fixed hazards: non-mech units lose HP (destroyed at `hp <= 0`), Mechs still lose SP. Fixed `acceptRoll` / `rollCritical` so a non-mech at 0 HP goes down directly (`${name} is down.`) with no Mech crit table, keeping the RNG draw to preserve the stream. Captured stills and three short clips (firing, flinch, down) and retook the both-down still without the camera beat.
10. **Push.** Committed everything as `11eba63` and pushed `HEAD:salvage-union-play-table` to origin. GitHub reports the repo moved to `teretzdev/salvage-union-play-table`. Later added this handoff export and assets.

---

## 3. Decisions and facts worth keeping

### Product and constraints
- OGL 1.0b only. Attribution footer in `src/App.tsx`; rail shows "Powered by Salvage · OGL 1.0b". No Leyline artwork or logos.
- Rules engine pure and React-free in `src/engine/`, seedable PRNG, unit-tested. No backend; state in page + localStorage; graphics and audio are code-generated.
- Design rules from the user: no turn-based play; full-screen animated scene with UI overlaid only (no extra panels); all views one screen; most UI invisible until it is an obvious choice.
- Mechs are 3D walkers. Stick figures are only for humanoid pilots and creatures.

### Numbers and timings
- Opposition activations: every 6 s (`NPC_EVERY = 6` in `src/engine/pacing.ts`). Simulation tick: 100 ms.
- Frame recycle after any shot: 2200 ms (`FRAME_RECYCLE`). Weapon cooldown: `4400 + heat * 600` ms (`cooldownFor`). Reactor Overdrive (extra action) skips one recycle.
- Pose timers in `src/world/battle.ts`: `fireUntil = clock + 0.3`, `hurtUntil = clock + 0.38` (virtual seconds). Beat camera overrides drift while `beatLeft > 0`.
- Slow-motion capture trick: `SLOW = 0.12` virtual rAF timestamps installed after the camera settles; clips recorded with `canvas.captureStream(30)` + `MediaRecorder` at 1,600,000 bps.
- Wreckers seed 1019 roster: Mirrorball A 47 SP Long; Wastelander B 4 HP Close; Trooper C 8 HP Close. Hold-out objective: 6 enemy activations.
- Brawler weapons: 30mm Autocannon 5 SP Medium (cooldown 4400 ms); Needle Missile Pod 3 SP Long, Guided + Targeter + Area Effect(1) + 1 EP (one hit downs Trooper 8 HP and Wastelander 4 HP); Ramming/Improvised 1 SP Close.
- Crew has 25 Structure. Content at time of writing: 6 pregens, 9–10 encounters, 5 road dilemmas, 10 events, 10 NPC profiles, 6 sites, 10 world NPCs, ~45 gear items (quickstart subset).
- Validation: `npx tsc --noEmit` passed; `npm run build` passed; `npx vitest run` → 23 test files, 255 tests passed.

### Engine and UI structure
- `src/engine/` — `core.ts`, `combat.ts`, `scene.ts`, `realtime.ts`, `terrain.ts`, `pacing.ts`, `missions.ts`, `campaign.ts`, `recorder.ts`, `record.ts`, `share.ts`, `travel.ts`, `road.ts`, `events.ts`, `drama.ts`, `framing.ts`, `rival.ts`, `daily.ts`, each with a `.test.ts` (plus `abilities`, `balance`, `engine`, `foot`, `objectives`, `tempo`, `damage` tests).
- `src/data/` — `catalogue.ts`, `events.ts`, `frames.ts`, `npcs.ts`, `pregens.ts`, `road.ts`, `world.ts`.
- `src/ui/` — `Play.tsx` (real-time stage, HUD rail, event/roll/beat overlays, brief card, coach), `Setup.tsx`, `Hangar.tsx`, `Travel.tsx`, `Crawler.tsx` + `crawler/` room popups (`JobBoard`, `MechBay`, `Sites`, `Workshop`, `Downtime`, `Log`, `Dialog`), `Replay.tsx`, `World.tsx`, `Walker3D.tsx`, `Walker.tsx`, `Instruments.tsx`, `Glyphs.tsx`, `Sheets.tsx`, `sound.ts`.
- `src/world/` — `battle.ts` (3D battle, camera, stick billboards), `stickRig.ts`, `bay.ts`, `hangar.ts`, `crawler.ts`, `wasteland.ts`, `title.ts`, `conditions.ts`, `quality.ts`, `legacy/` (town, cantina, crawler, walker source).
- `src/three/` — `mechSpec.ts`, `walkerModel.ts`, `walkerGear.ts`, `walkerShot.ts`.
- `vendor/walker-src/` (Union Walker site), `vendor/riverwatch/` (Riverwatch salvage scene), `files/` (dungeon-town gallery + level-3d viewer, copied into `dist/files/`), `deploy/` (`manifest.json` + `worker.js` static-asset worker with SPA fallback to `../dist`).
- Other repo folders (from the town merge): `blender_*.py`, `town_*.py`, `statue_*.py`, `assets/`, `test/`, `reference/` (local only, not tracked).

### Real-fight verification facts
- Wreckers stills: `real-wreckers-stand.png`, `real-wreckers-fire.png`, `real-wreckers-flinch.png`, `real-wreckers-down-trooper.png`, `real-wreckers-both-down.png`.
- Clips: `wreckers-firing.webm` (Wastelander guard → tracer → held arm-forward fire pose), `wreckers-flinch.webm` (Wastelander lying; Trooper guard → Ramming tracer → hurt pose at 1/8 HP), `wreckers-down.webm` (Trooper standing → Needle tracer → lying flat at 0/8 HP).
- Both-down still: Wreckers live 3/6, HUD shows Wastelander 0/4 DOWN and Trooper 0/8 DOWN, both orange stick figures lying flat above the HUD rail, no beat/event/roll/modal overlay, captured by freezing clocks and using CDP `Page.captureScreenshot`.
- Playwright quirks: `page.screenshot` hangs on the animated canvas; MediaRecorder webm has `duration = Infinity` so seeking fails — sample by playing muted and drawing frames. Click animated overlays via `el.click()` in `page.evaluate`.
- Setup flow for a fresh real fight: clear localStorage, reload, pick Brawler, deploy, seed 1019, pick Wreckers, override `Date.now` +300000 so travel finishes, click "Roll out" on `.brief-card`, dismiss coach with "Got it".

---

## 4. Gaps (from `GAPS.md`, current open items)

- P0: single-player only (no GM tools, no second seat, no shared table).
- P1: cover is a per-band shield, not line of sight; real-time cooldowns replace the action economy; initiative table unused; reactor table picks first Module/System; no in-scene ejection/escape; wrecks auto-salvage at half value; Cargo Capacity unused; downtime is thin; travel/world map is new since this list; missions mostly one-shot; no custom Pilot/Mech creation; no rules reference in play; no onboarding beyond the brief card and first-job coach.
- P2: keyboard-only play, canvas descriptions, colour-blind palettes, text scaling; music/volume persistence; performance in software WebGL; one save per browser (export/import works); replay covers fights only (campaign replay absent).
- Note: `GAPS.md` predates the Dec 14–15 travel, variety, pacing and stick-pilot passes, so some P1 lines (travel, missions) are partly closed in code.

---

## 5. Local-only material

- `shots/` (about 150 MB of browser check screenshots, clips and contact sheets) is gitignored. The Wreckers shots and clips were copied into `handoff/assets/`; the rest is **LOCAL ONLY** at `/workspace/chats/ff48ccf4c9d8c66205049c35/shots/`.
- `reference/` is gitignored (**LOCAL ONLY**): `/workspace/chats/ff48ccf4c9d8c66205049c35/reference/`.
- Preview URLs from Freebuff preview are private/expiring; use `npm run dev` or the GitHub source instead.
- `deploy/` is committed but was not deployed by this chat in the final state; deployment needs a Cloudflare-style asset worker with `dist/` beside it.

---

## 6. Handoff assets included

- `handoff/assets/real-wreckers-both-down.png` — both pilots down, no beat, HUD rail visible.
- `handoff/assets/real-wreckers-stand.png`, `real-wreckers-fire.png`, `real-wreckers-flinch.png`, `real-wreckers-down-trooper.png` — real Wreckers fight stills.
- `handoff/assets/wreckers-firing.webm`, `wreckers-flinch.webm`, `wreckers-down.webm` — short canvas clips (VP8/VP9 webm, 30 fps, ~10–15 KB each).
- `handoff/assets/focus-sheet-firing.jpg`, `focus-sheet-flinch.jpg`, `focus-sheet-down.jpg` — sampled frame sheets from the clips.
- All other visuals in the game are code-generated (Three.js shapes, CSS, canvas) and carry no external art licence. Stick rig proportions and pose angles are ported from Stickman Shorts (MIT-style public GitHub skill; check its licence before reuse).
