# Handoff — Scrapyard Circuit (design only)

Thread: `1c2dda8e002b2b4b411d3fb4` · Date: 2026-12-23 · Status: **design only** (no Unity project, no code, no build).

Repo: `teretzdev/scrapyard-circuit` (public), branch `main`.

## What this thread owns

The **design, tuning numbers, and Unity prototype plan** for **Scrapyard Circuit**: a game from the user's Unity asset pack with three loops — **Junkyard → Garage → Arena** — and **Raids** that feed the mech parts needed for the arena. It does not include any earlier looter-shooter work.

## Deliverables in this repo

- `design/SCRAPYARD_CIRCUIT_RAID_DESIGN.part1.md` … `part8.md` — the full design doc, version 0.2, sections 1–10. Run `design/assemble-design-doc.sh` to rebuild `SCRAPYARD_CIRCUIT_RAID_DESIGN.md` byte-for-byte (1,392 lines, 100,769 bytes, sha256 `ac3d949496ec085ddae3cd41a5014d4c8274ff6371dea9defebc4cd541af7f75`).
- `SESSION_LOG.md` — full session log: all user prompts, replies, decisions, checks.
- `HANDOFF.md` — this file.
- Full doc artifact (web): `/#artifact=01a2a254-0259-76de-b774-d714502c565a`, revision 11. It adds section 11 (work record).

## Core elements to retain

- **Three loops, one ladder:** Junkyard gathers scrap, fuel, and common parts; Garage builds the mech; Arena proves it for scrap, prizes, and higher leagues; Raids bring rare and epic parts, cards, and blueprints.
- **Mech:** 6 slots (Chassis, Core, Legs, Arms, Weapon L, Weapon R). Ratings: C2 / U3 / R5 / E8. Starter rating 12. League gates: Junkyard Bouts 0, Circuit 18, Prime Circuit 28, Championship 40.
- **On foot vs mech:** the pilot fights on foot in the Junkyard and raids; the pilot fights in a mech in the Arena. Same shooting and health rules, scaled up.
- **Raids (decisive rules):**
  - 18 min. Entry: 1 fuel cell. Risk: carried items and cards lost on death or timeout.
  - Map has 10–20 candidate spots. Roll at mission start: 1 primary vault (hardest, best loot), 1 secondary vault (quiet), 1–2 armories, 1–2 motor pools, 2–4 side rooms. No spot twice; vaults ≥ 40 m apart (30 m in Cyberpunk City).
  - Key cards: 1 use per door, 1 bag slot, bring-in cap 2, unused cards return to stash on exfil, carried cards lost on death. Carried card pings its door; found card pings on pickup.
  - Door holds: primary vault 20 s, secondary 5 s, armory 8 s, motor pool 15 s.
  - Primary vault opens: one global alarm names the **zone**, not the player; 30 s map marker; loot spawns only at that moment; door stays open; loot is first come.
  - Head start: raiders spawn at the 6 candidate points farthest from the primary vault door, ≥ 50 m (about 15 s; Step 7 stopwatch at 5 m/s ≥ 10 s).
  - Exfil (all 3 types ship in the first raid build, Step 9): Standard 03:00–15:00, 10 s channel; Quiet all raid, 15 s, no ping; Hot opens on primary vault open or at 12:00, 10 s channel, 10 s map ping on channel start. Leaving the zone or taking damage resets the channel.
  - Raid variants, 1 in 6 raids: V1 2 armories / 0 motor pools; V2 2 secondary vaults; V3 2 motor pools and hot exfil only at 15:00.
  - Raid loop is **player against player** in concept, but the build plan has no network code (see gaps).
- **Arena (closed decision):** rival pilots only, no player-against-player matches. 1v1, 3:00 clock, no respawns, no healing, draw at equal health percent. Overdrive (optional, 1 extra fuel cell, R, 4 s) stays out of the first build.
- **Economy:** fuel 1 cell per raid/arena fight; wagers 50/100/200/500 by league, win pays 2×; repairs 60/120/220/350 scrap or 1 repair kit; crafting 200 / 250 / 500 scrap for U / R / E.
- **Build order and style:** placeholder boxes only; one material per role; tier colors C grey, U green, R blue, E purple; TextMeshPro + Input System; save JSON at `Application.persistentDataPath/save.json`.

## Key numbers

- Arena stat table (C/U/R/E): chassis health 1,000/1,250/1,600/2,000; core energy 60/80/110/150; legs 5/6/7/8 m/s; punch 40/60/90/130; weapon tier multiplier ×1.0/×1.2/×1.45/×1.8.
- Mech weapons (base): Machine Gun 12, 8/s, 25 m, heat 3; Scatter Cannon 18×5, 0.8/s, 15 m, heat 22; Autocannon 30, 2/s, 45 m, heat 9; Plasma Repeater 45, 1.2/s, 35 m, heat 15; Rocket Pod 80 + 4 m splash, 0.5/s, 60 m, heat 25; Rail Cannon 180, 0.4/s, 90 m, heat 40.
- Heat: cool 10/s after 1.2 s idle; locks at 100, unlocks at 40, cooling 20/s while locked (3 s full lock).
- Movement: jump 8 m/s up, gravity −20 m/s², cost 15 energy; dash 8 m in 0.2 s, cost 20, 1.2 s cooldown; energy regen 10/s after 1.5 s.
- Rivals: 4 styles (Brawler, Skirmisher, Bombardier, Sniper), 13 rivals, 4 leagues; skill table reaction delay 0.8 / 0.55 / 0.35 / 0.25 s, aim error ±8° / ±4° / ±2° / ±1°.
- Examples: Rustfang (Junkyard Bouts, Brawler, all Common, rating 12); Volt Hound (Circuit, Skirmisher, all Uncommon, 18); Longspur (Prime, Sniper, all Rare, 30); Big Mama (Championship, Bombardier, all Epic, 48).
- Junkyard: 10 min; 6 sections × 8 nodes; wreck node in section 6; crusher 90 s per section (10 s warning, 3 s slam); 2 scavengers per section 3–6; bag 8 slots; salvage hold 2.5 s; truck hold 5 s.
- On foot: 100 HP, 5 m/s, bag 8 slots; heavy mech part −8% speed each (×0.92); card 1 slot, gear 1, personal weapon 2, arms/core 2, mech weapon 2, legs/chassis 3.
- Personal weapons (8): Pistol C, SMG C, Shotgun U, Assault Rifle U, Marksman Rifle R, Rail Rifle R, Plasma Cutter E, Siege Hammer E (stats in section 7.5).
- Enemy stats: Raider/Goblin/Klown 60 HP (3/3/4 m/s), Creature 90 HP 4 m/s, Turret 40 HP 20 m 10 dmg/0.8 s, Dungeon Boss 500 HP 4 m/s 20 dmg/1.5 s. Alert: 25 m sight or hearing; klowns and boss chase from raid start.

## Plan map (section 9)

- **Phase A (Steps 1–4):** 1 parts + garage → 2 one Junkyard Bouts fight (Rustfang) → 3 junkyard run → 4 loop closure + Phase A gate. Test keys F1–F6 removed at Step 4.
- **Phase B (Steps 5–9):** 5 Mecha Depot map, 12 spots, mission-start roll, raider spawns → 6 doors, cards, map → 7 vault alarm + head start → 8 raid loot, bag, carry → 9 exfil (all 3 types), death, loss. Test keys F7–F11 + debug Leave removed at Step 9.
- **Phase C (Steps 10–14 + gate):** 10 full rooms and loot tables → 11 leagues, 13 rivals, wagers, overdrive → 12 remaining six maps → 13 blueprints, crafting, traders → 14 personal weapons, gear, loadout. Test keys F2, F3, F7–F12 removed at Step 14.
- Maps (7 raid): Mecha Depot 12 spots 90×90 (6 raiders); Raiders Base 14, 90×90 (8 raiders, 4 turrets, 2 armories always); Cyberpunk City 18, 120×90 (10 raiders, 2 turrets, vaults ≥ 30 m, hot exfil 10:00); Mad Scientist's Lab 12, 90×90 (4 raiders, 4 creatures, secondary vault main roll Rare mech part); Goblin Town 14, 90×90 (10 goblins, standard exfil 01:30–16:00, 2 trader stalls); Dungeon 16, 90×120 (6 creatures, boss in primary vault room); Klown Playground + Funhouse 10, 90×90 (6 klowns; at 06:00 standard + quiet close, hot opens).

## Integration priorities

1. Pull the design doc parts and run `design/assemble-design-doc.sh` (or copy the local single file at `/workspace/chats/1c2dda8e002b2b4b411d3fb4/SCRAPYARD_CIRCUIT_RAID_DESIGN.md`) to get the one canonical doc.
2. Adopt the three loops, rating formula, league gates, fuel/repair/wager numbers, and raid room/card/exfil rules as the Scrapyard Circuit data layer.
3. Build Phase A first (Steps 1–4) as the first playable; then Phase B (Steps 5–9). Each step has numbers and tests in section 9.
4. Reconcile with other "WS - …" / "1 - …" threads: where they touch the same systems (raid controller, save file, arena, map spots), use the numbers in section 10 and section 7 as the single set.

## Gaps and risks

- **Design only:** no Unity project, scripts, scenes, assets, or prefabs exist in this thread.
- **No network code is planned,** yet the raid loop is described as player against player (section 1). The prototype plan is single-player with NPC raiders. The integration session must decide how player raids are built or reword section 1.
- Section 1 line "Raid loop (contest). High risk, player against player." is unchanged and does not match "no network play" — flag for the build session.
- All prototype numbers are starting points; tune with playtests.
- The repair kit is assumed to work in every league (not yet tested).
- Rival list: 13 rivals are named in Step 11; Step 2 builds only Rustfang.
- The full doc is stored as 8 parts in the repo, not as one file; the single-file copy exists in this chat workspace only (LOCAL ONLY, path above).
- Artifact work record (section 11) lives in the Freebuff document artifact, not in the markdown file; the repo copy of the design doc is sections 1–10 only.
