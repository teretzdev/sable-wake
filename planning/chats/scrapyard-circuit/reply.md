# Handoff reply — Scrapyard Circuit

Source: user message in chat `1c2dda8e002b2b4b411d3fb4` (Dec 23, 2026).

CHAT: 1c2dda8e002b2b4b411d3fb4
THREAD: 1c2dda8e002b2b4b411d3fb4
ONE LINE: Designed Scrapyard Circuit (Junkyard → Garage → Arena, plus raids) and wrote the full design, numbers, and Unity prototype plan.
STATUS: design only

SESSION LOG:
• Link: https://github.com/teretzdev/scrapyard-circuit/blob/main/SESSION_LOG.md
• Format: md
• Covers: 2026-12-23T05:04:54Z to 16:36Z; no gaps
• Includes attachments or tool output? no (key outputs and decisions are summarized)

DELIVERABLES CREATED:
• Full design doc, v0.2, sections 1–10 (1392 lines): `design/SCRAPYARD_CIRCUIT_RAID_DESIGN.part1.md` … `part8.md`, plus `design/assemble-design-doc.sh` to rebuild the single file byte-for-byte (sha256 `ac3d949496ec085ddae3cd41a5014d4c8274ff6371dea9defebc4cd541af7f75`).
• Handoff summary: `HANDOFF.md`. Session log: `SESSION_LOG.md`. Repo guide: `README.md`.
• Full doc artifact (design + plan + section 11 work record): `/#artifact=01a2a254-0259-76de-b774-d714502c565a`, revision 11.

CORE ELEMENTS TO RETAIN:
• Three loops: Junkyard (gather) → Garage (build) → Arena (prove), fed by Raids (contest).
• Mech: 6 slots (Chassis, Core, Legs, Arms, Weapon L, Weapon R). Pilot fights on foot in raids and junkyard; fights in the mech in the arena.
• Raids: 18 min, 1 fuel cell. Random room roll from 10–20 spots: 1 primary vault, 1 secondary vault, 1–2 armories, 1–2 motor pools, 2–4 side rooms.
• Key cards: 1 use, 1 slot, bring-in cap 2. Hold times: 20 / 5 / 8 / 15 s.
• Primary vault alarm names the zone, 30 s marker, loot spawns at open. Raiders spawn ≥ 50 m away (head start ~15 s).
• Exfil: Standard, Quiet, Hot. All 3 ship in the first raid build (Step 9).
• Arena: rival pilots only, no PvP. 1v1, 3:00 clock. 4 styles, 13 rivals.
• Boxes only; placeholder build plan in 3 phases (Steps 1–14 + gates).

KEY DATA:
• Ratings C2/U3/R5/E8; starter 12; gates 0/18/28/40.
• Fuel 1 per raid or fight (overdrive +1). Wagers 50/100/200/500, win pays 2×. Repairs 60/120/220/350 or 1 kit. Craft 200/250/500.
• Stats C/U/R/E: health 1000/1250/1600/2000; energy 60/80/110/150; speed 5/6/7/8; punch 40/60/90/130; weapon multiplier ×1.0/1.2/1.45/1.8.
• Weapons: MG 12, Scatter 18×5, Autocannon 30, Plasma 45, Rocket 80, Rail 180. Heat lock at 100, unlock at 40.
• Bag 8 slots; heavy part −8% speed each. Junkyard 10 min; crusher 90 s per section.
• 7 maps with spot counts, enemies, and traits (section 6).

ASSETS:
• GitHub: teretzdev/scrapyard-circuit @ main, commit 3a123795cefaf965f26c5a67988fedaac2c9df1f. Paths: `README.md`, `HANDOFF.md`, `SESSION_LOG.md`, `design/`.
• Drive: not used.
• Style notes: none made. Plan uses grey/blue/red/yellow/orange/green boxes; tier colors grey/green/blue/purple.

BUILD OR RUN INSTRUCTIONS:
• Not code. Rebuild doc: `bash design/assemble-design-doc.sh`.
• Unity: 6 or 2022 LTS, 3D template, TextMeshPro, Input System (per section 9).

INTEGRATION PRIORITIES:
• Rebuild the single doc, then use its numbers as the Scrapyard Circuit data layer.
• Build Phase A (Steps 1–4), then Phase B (Steps 5–9). Each step lists numbers and tests.
• Reconcile overlap with the "WS - …" / "1 - …" threads (raid controller, save file, arena, map spots) against sections 7 and 10.

GAPS / RISKS:
• No Unity project, code, or test.
• Section 1 says raid is "player against player," but the plan has no network code. Decide or reword.
• Numbers are starting points; repair kit across all leagues is untested.
• Section 11 work record is only in the artifact.
• LOCAL ONLY: `/workspace/chats/1c2dda8e002b2b4b411d3fb4/SCRAPYARD_CIRCUIT_RAID_DESIGN.md` (same bytes as the 8 repo parts).

REFERENCE REPO: none.
