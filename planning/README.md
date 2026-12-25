# Breachline — planning folder

Working title: **Breachline**. Change it when we pick a real name.

This folder holds the agreed design for a game with one town map and three layers:
**Modern**, **Sci-fi**, and **Fantasy**. Players breach between layers.

## Files

| File | What it holds |
|---|---|
| `01-concept-and-decisions.md` | The agreed ideas from our talk. Concept, breach types, mission types, research, decisions. |
| `02-zone-rules.md` | The rules of the three zones. Travel, gear, money, death, echo rule. |
| `03-breach-map.md` | The shared town map, the 8 landmarks, and the 12 breaches. |
| `04-breacher-shops.md` | The three breacher shops, their stock, prices, and rules. |
| `05-test-questions.md` | Playtest questions, what to measure, and pass rules. |
| `06-mission-ideas.md` | 9 new mission ideas on top of the 5 early ones. |
| `07-mission-brief.md` | One full mission brief: "The Quiet Ledger". |
| `08-worldsmith-plan.md` | How we use worldsmith.io to make maps, stories, items, and shops. |
| `09-gta6-research-note.md` | GTA 6 facts and why we build original. |
| `10-town-plan.md` | The town: geography, 10 districts, factions, daily life, 72-minute day, build order, places under construction. |
| `11-quiet-ledger-playtest-script.md` | One-page moderator script for "The Quiet Ledger": setup, beats, hand-off timings, what to watch. |
| `12-build-plan.md` | 3D build plan: choices, what is in slice 1, what comes next, how to run. |
| `13-evil-lab.md` | Villain mode "The Marrow Saint": Doctor Lazarus Marrow, the Hinge lair, 12 rooms, back doors, cover story, mechanics, 10-generator WorldSmith result. |
| `14-capers.md` | Six capers (and 4 side seeds) for the Marrow Saint, with layer jobs, exploits, twists, unlocks, and test goals. |
| `15-solo-tune-capers-1-3.md` | Solo walkthrough of Capers 1–3: ledgers, starting state, and the values changed (and why). |
| `16-solo-playtest-capers-1-3.md` | Full solo paper playtest of Capers 1–3: times, Applause and Suspicion totals, and the numbers that feel off. |
| `17-proposed-fixes-open-findings.md` | Proposed fixes for open findings in 16 section 7; items applied Dec 20. |
| `18-merge-decisions.md` | Merge log for the WS/1 chats: what each chat adds, decision rows, clashes to watch, licence holds, open points. |
| `18-session-summary.md` | WS chat session summary (Dec 22): lab steps 1–4: Day 1 at 30:00, Wait shortcuts, Caper 2, Marrow Tonic, Suspicion, back doors, Room Dial Lock. |
| `19-chat-export.md` | Export of the WS chat: user messages, turn-by-turn decisions, game facts, key files. |
| `20-scrapyard-circuit.md` | Scrapyard Circuit (reference): blockers, proposed answers, finish-planning checklist. |
| `21-unified-game-and-engine-plan.md` | One game, two engines: Three.js now, Unity later; CIVIL-AI-SYSTEM, Emerald AI 2025, WorldSmith, Civitai, VerdantAI; merged shape and milestones. |
| `22-data-shapes.md` | Milestone 1: rules moved to `src/game/`, save format `saveVersion: 1`, town life data shapes. |
| `23-raid-basis.md` | Game basis: the Mecha Depot raid loop, rules, modes, locations, adapter; how all parts map into one game; build order; open questions. |
| `24-resource-table.md` | Every pulled chat and resource: what it gives, links, what is in the repo, and what is known but not transferred. |
| `25-attractions.md` | Proposed camp, town, and raid attractions. Not adopted, not built. |
| `26-ai-setup.md` | OhMyGame + 9Router free models: what runs where, the free model list, checked results, restore steps. |
| `27-raid-slice-handoff.md` | Handoff for a third party: first playable raid slice — status, rules, proposed map and data, wiring, checks. |
| `30-unity-migration.md` | Move the whole game to Unity: Emerald AI 2025 copied in, Moveen pending, migration map, phases, open points. |
| `31-collider-plan.md` | Collider plan for the Unity move: layers, collider per object type, mechs, humanoids, MeshCollider rules, order of work, checks. |
| `chats/README.md` | Chat merge index (`WS - …` and `1 - …` chats), one folder per chat with reply, conversation, and manifest. |
| `worldsmith-log.md` | Log of WorldSmith runs: prompt, settings, raw file (rule W3). |
| `32-decisions-log.md` | Decisions made in this repo since the fork (one row each). |

Villain campaign: files 13–19 add a separate mode and the record of its build. The main game and the town rules in 01–12 stay as they are. See `13-evil-lab.md` for the pitch. File number 18 exists twice: `18-merge-decisions.md` is the merge log; `18-session-summary.md` is the WS chat's session summary.

## Open questions

1. What is the real game name? — **Decided Dec 23, 2026:** keep **Breachline** for now. Pick a real name later.
2. Are the town names "Grayhaven / Neon Grid / Marrowhold" good, or change them? — **Decided Dec 23, 2026:** Grayhaven (Modern), Neon Grid (Sci-fi), Marrowhold (Fantasy). Renamed in the code, HUD and active docs (decision row 30).
3. Party size: 3 players (one per zone) or 6 players (two teams of 3)? — **Decided Dec 23, 2026:** 6 players, two teams of 3.
4. Do we build Modern + one breach to one zone first? — **Closed:** all three zone skins are built.
5. Three currencies at 1:1, or one shared currency? — **Decided Dec 23, 2026:** keep three currencies at 1:1, with the 10% exchange fee at the breacher shops (decision row 31).
6. Can items pass through a breach without a player crossing? (Rule R12 says yes, during a window.) — **Decided Dec 23, 2026:** yes. Hand-offs work at open timed gates.

Also decided Dec 23, 2026:

- **Shipping:** digital only for now.
- **Licence:** all rights reserved (Jason James, 2026). Outside reference material is not reused; its licence is decided later.
- **Real network play:** use a free option that is built into the browser. No paid service.
- **Push default:** merge and push to `main` by default.

Closed town questions (10 districts, map labels, 72-minute day, later places) are listed at the end of `10-town-plan.md`.

## Rules for this folder

- Write simple English. Short sentences.
- Mark a new guess as **guess**. Mark a fixed choice as **decision**.
- Do not copy WorldSmith text as final text. Use it as raw material, then rewrite.
