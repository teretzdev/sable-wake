# 35 — Sable-Wake cohesive plan (1 Jan 2027)

This is the one plan for Sable-Wake. It pulls together the work from all chats and repos.
The raid loop is the top priority. Section 4 gives the next steps in order.
Section 7 lists the places where the old docs disagree with each other or with the PC build.

## 1. What Sable-Wake is

From the repo's own words (`README.md`, `AGENTS.md`): Sable-Wake (working title) is a 3D mech game.
Scavenge parts in the Junkyard, build a mech in the Garage, fight rivals in the Arena, and run the
Raid for rare parts, cards and blueprints. The three loops feed each other: junk pays for repairs
and fuel, the arena pays scrap and prizes, and the raid brings rare parts and blueprints.
The build target is Unity 6000.3.22f1 at the repo root. Render pipeline: Built-in (Standard shader).
Scenes are built by code from editor scripts. Rules are plain C# with no Unity types where possible.
The single plan for the game is this file.

## 2. What is built and working now

"Pass" below means the check printed its ALL PASS line. "Hub harness" means a plain dotnet 8
harness in a cloud VM, with stubs for Unity types. "PC" means the owner's Unity Editor on the PC.

### Raid loop (core)

- Rules and flow: `Assets/Scripts/Raid/RaidMission.cs`, `RaidActions.cs`, `RaidRules.cs`,
  `RaidData.cs`, `RaidAi.cs`, `DepotRaidAi.cs`, `Weapon.cs`, `RaidMaps.cs`, `RaidMapLayout.cs`,
  `RaidBootstrap.cs`, `DepotBootstrap.cs`, `TraderStall.cs`.
- View and scene: `Assets/Scripts/UI/RaidHud.cs`; builder `Assets/Editor/RaidSceneBuilder.cs`;
  scene `Assets/Scenes/Raid.unity`; data `Assets/StreamingAssets/data/raid-maps.json`,
  `raid-map.json`, `raid-loot.json`, `raid-config.json`, `weapons.json`, `parts.json`.
- Raid helpers: `Assets/Scripts/Ai/MoveenUnit.cs`, `MechPilotable.cs`, `PilotController.cs`,
  `MechPose.cs`, `MechLadder.cs`; prefabs `Assets/Prefabs/Player_Bot.prefab` and
  `Assets/Prefabs/Mechs/Mech_Lvl1..3.prefab`; builder `Assets/Editor/MoveenEmeraldBuilder.cs`;
  scene `Assets/Scenes/MoveenSquad.unity`.
- On `main` (origin, 31 Dec 2026): the 18:00 raid, three exfil types, key cards, vault alarm
  hold, loot tables, 8-slot bag, clock events, 7 raid maps with traits, trader stalls on Goblin
  Town, and the raid loadout (Step 14, `89b5631`: HP from armor, bag slots from rig, weapon in
  hand, exfil returns gear, death loses it). Box enemy AI covers six enemy types.
- Checks on `main`: `Assets/Editor/RaidLoopSelfTest.cs`, `RaidMapSelfTest.cs`,
  `ContentSelfTest.cs` and `RulesSelfTest.cs`. They pass in a hub harness. They were not
  compiled or run in Unity from the hub.
- Checks on the PC (owner report): `RaidLoopSelfTest` and `ContentSelfTest` pass in Unity.
  The raid HUD shows HP, weapon and shield. Medkit on `H`, grenade on `T`, and player damage to
  HP are wired. A live play-mode check passed for HP, medkit and grenade.

### On the PC copy of `main` (reported, not yet on origin)

- ReactorYards greybox district: `Assets/Editor/ReactorYardsSceneBuilder.cs` and
  `Assets/Scenes/ReactorYards.unity`, with self-tests in `RaidLoopSelfTest` and `ContentSelfTest`.
- `Assets/StreamingAssets/data/npcs.json`: 42 NPCs (13 confirmed, 29 marked guess because the
  district placement is not confirmed). `sablewake-lore.json`: a separate 18-NPC story list;
  `SablewakeCitySelfTest` fixes that count at 18. Quest data is separate; no dynamic quests
  asset exists yet.
- World map: a ports data file with one port per time zone, a `WorldMap` scene built by code,
  and a `SceneTravel` script. `SceneTravel` loads and unloads location scenes additively while
  the map stays loaded.
- `Assets/Scripts/RefitBay/MechLoader.cs` is fixed so the Unity project compiles.

### Other loops and systems

- Garage: `Assets/Scripts/Garage/GarageModel.cs`, `IronholdKit.cs`, `IronholdMechView.cs`,
  `RosterCatalog.cs`, `MoveenAttackRig.cs`; `Assets/Scripts/UI/GarageUI.cs`; builder
  `Assets/Editor/GarageSceneBuilder.cs`; scene `Assets/Scenes/Garage.unity`. PC check:
  `GARAGE ALL PASS 149/149`; all 460 attack loops fire their hit event (30 Dec).
- Arena: `Assets/Scripts/Arena/ArenaMatch.cs`, `ArenaCombat.cs`, `ArenaSession.cs`, `Rivals.cs`;
  `Assets/Scripts/UI/ArenaHud.cs`; `Assets/Editor/ArenaSceneBuilder.cs`, `ArenaSelfTest.cs`.
  Hub harness pass (74 checks). Not run in Unity.
- Junkyard: `Assets/Scripts/Junkyard/*`, `Assets/Scripts/UI/JunkyardHud.cs`,
  `Assets/Editor/JunkyardSceneBuilder.cs`, `Junkyard.unity`. `JunkyardSelfTest` 105 PASS in a
  PC headless run; play-mode HUD checked.
- Save: `Assets/Scripts/Save/SaveStore.cs`, `Assets/Editor/SaveSelfTest.cs` (hub harness pass).
- Moveen squad demo: `MoveenSquadSelfTest.cs` 31/31 ALL PASS in Play mode on the PC (30 Dec).
  The self-test is now gated: **Run On Start** off by default, or `-moveenSquadSelfTest`, on
  branch `freebuff/7f2dd0103870ed9a7877df8a-moveen-gate` (`78869c3`). The gate had a Roslyn
  syntax parse only (0 errors); it was not compiled or run in Unity.
- RefitBay / MechForge: `Assets/Editor/RefitBaySceneBuilder.cs`, `Assets/Scripts/RefitBay/`
  (`MechLoader.cs`, `RefitBayWalk.cs`), `Assets/MechForgeCheck/Models/` (5 GLBs). PC check:
  `REFIT BAY ALL PASS 41/41`. `MechLoader.cs` fix is on `main` (`330d23c`).
- Ironhold ring: `Assets/Scenes/IronholdRing.unity`, `IronholdRingSceneBuilder.cs`,
  `IronholdRingSelfTest.cs`. PC check: `IRONHOLD RING ALL PASS 52/52`; walk through door 1
  checked in Play mode.
- Data on `main`: 17 JSON tables in `Assets/StreamingAssets/data/` (parts, weapons, leagues,
  junkyard, loot tables, blueprints, cards, raid maps, save defaults, mech kit, mech roster,
  ironhold ring, camp, net, raid config, raid loot, raid map).

## 3. What is open or unverified

### Branches not merged into `main` (origin `main` = `330d23c`, 31 Dec 2026)

| Branch | Head | What it is | Action |
| --- | --- | --- | --- |
| `freebuff/7f2dd0103870ed9a7877df8a-moveen-gate` | `78869c3` | Gates the MoveenSquad self-test (Run On Start + command-line switch); docs rows. This plan is on it too. | Merge into `main`, then rebuild `MoveenSquad.unity` on the PC. |
| `freebuff/7f2dd0103870ed9a7877df8a` | `9965709` | Older Step 14 loadout work on an old tree; `main` already has Step 14 as `89b5631`. | Do not merge. Close it. |
| `junkyard-to-main` | `8436eac` | Old 28 Dec archive branch (prototype scenes, old planning docs). | Do not merge. Close it. |

Merged and safe to ignore: `agent/t41-hud-menus`, `freebuff/unity-desktop`,
`freebuff/bcb045b224925db0a336b4ea`, `backup/main-2026-12-26`, `merge/unity-desktop`.

### Not on origin `main` yet

- All PC work above: ReactorYards, raid HUD HP/shield/medkit/grenade, player damage to HP,
  `npcs.json`, `sablewake-lore.json`, `SablewakeCitySelfTest`, the ports file, `WorldMap` scene,
  `SceneTravel`, and the MechLoader compile fix if it is newer than `330d23c`.
- `planning/34-scifi-neon-grid-vertical-slice.md`: named by the owner, but it is not on origin
  `main` and not on any remote branch. It is assumed to exist on the PC copy only. This plan
  uses number 35, so 34 stays free for it.
- TASKS.md on `main` is behind the PC: T32 still says HP, weapon-in-hand, medkit, grenade and
  shield are not wired into the raid view. The PC now has them.

### Open items and checks not done

- `MoveenSquad.unity` needs a rebuild on the PC to pick up the latest builder changes and to
  show the gated `Squad SelfTest` (Run On Start off).
- Weapon and attachment stats live in two tables: `Assets/Scripts/Raid/Weapon.cs` and
  `Assets/Scripts/Data/PartData.cs` (plus `weapons.json`). They can drift apart.
- Not verified in Unity from the hub: Arena, Save, Raid loop view, UI. Only the hub harness ran
  for those. The PC runs cover Garage, Junkyard HUD, Ironhold, RefitBay, MoveenSquad, and the
  raid HUD HP/medkit/grenade check.
- Not yet checked in Play mode: shield recharge and break, grenade damage, the full raid from
  spawn to exfil and death with the new HUD, ReactorYards end to end, WorldMap travel with
  `SceneTravel`, and the NPC district placements (29 of 42 are guesses).
- No dynamic quest asset exists yet.
- Licence (T51): Ironhold kit has no stated licence; the Sci-Fi Frontier catalog and its 33
  plate JPGs are reference only (Synty Studios art); Emerald AI 2025 is owned.
- The MechForge mechs (BASTION, RANGER, SAMURAI, TITAN, VANGUARD, WARDEN) look too similar and
  need distinct shapes.
- Design rule needed: the owner's scout + AI guard mecha direction (see step 4) is not written
  into the rule docs yet.

## 4. Next steps toward a playable raid loop (in order)

1. **Push the PC work and merge the gate branch.**
   Why: the raid loop work from the PC and the self-test gate are not on origin `main`. No one
   can build on the same tree until they land. The merge may clash in `TASKS.md`,
   `HANDOFF.md` and `planning/32-decisions-log.md`, because the gate branch adds row 92 on
   `330d23c`.
   Where: `teretzdev/sable-wake`, PC `main` commits; merge
   `freebuff/7f2dd0103870ed9a7877df8a-moveen-gate` (`78869c3`); push `main`.
2. **Make one raid playable end to end in ReactorYards.**
   Why: the raid is the core loop. The rules, map data and HUD exist, but no run has gone from
   spawn through loot and guard to exfil and back to the hub in one pass.
   Where: `Assets/Editor/ReactorYardsSceneBuilder.cs`, `Assets/Scenes/ReactorYards.unity`,
   `Assets/Scripts/Raid/RaidMission.cs`, `RaidBootstrap.cs`, `Assets/Scripts/UI/RaidHud.cs`;
   add the map to `Assets/StreamingAssets/data/raid-maps.json` and `RaidMaps.cs`; prove it with
   `RaidLoopSelfTest` and a Play-mode run (exfil, death, 18:00 timeout).
3. **Lock the HUD and kit numbers to one rule source.**
   Why: HP, weapon magazine and reserve, shield, medkit (`H`) and grenade (`T`) must match
   `RaidLoadoutRules` (`kit.maxHp`, `kit.reserveMagazines`, `kit.shieldBelt`) and the gear
   numbers in `PartData.cs`. A mismatch breaks the loss rule.
   Where: `RaidMission.cs`, `RaidHud.cs`, `RaidActions.cs`; checks in `RaidLoopSelfTest.cs`
   for shield 50 with 6 s recharge, medkit hold, grenade damage, and gear loss on death.
4. **Write the scout + AI guard mecha rule, then build it.**
   Why: the owner's direction is "mecha can stay ai guard while human scouts". The human scout
   is the player. The mecha stays an AI guard. Summoning it must be limited and must cost time
   or noise. The guard needs follow / hold / return commands, clear limits, HUD status and a
   loss rule. This changes raid balance, the HUD and the old "mech only in the Arena" rule.
   Where: new plain-C# rules in `Assets/Scripts/Raid/` (for example `GuardRules.cs`), view in
   `RaidMission.cs` and `RaidHud.cs`, reuse `MechPilotable.cs`, `MoveenUnit.cs` and Emerald AI
   from the MoveenSquad demo (`Assets/Prefabs/Mechs/`, `MoveenEmeraldBuilder.cs`); add checks
   to `RaidLoopSelfTest.cs`; log a decision row and update `planning/Raid.md` and `AGENTS.md`.
5. **Put the guard and the scouts into the ReactorYards raid.**
   Why: the MoveenSquad demo already proves park/wake, boarding, follow and ladder climb
   (31/31). Reuse that instead of the soon-to-be old boardable flow, and prove one guard
   summon with its cost and its loss rule in the real raid scene.
   Where: `Assets/Editor/ReactorYardsSceneBuilder.cs`, `Assets/Editor/MoveenEmeraldBuilder.cs`,
   `Assets/Scenes/MoveenSquad.unity`, `Assets/SelfTest/MoveenSquadSelfTest.cs`; rebuild
   `MoveenSquad.unity` and keep the gate off by default.
6. **Keep one table for weapon and attachment stats.**
   Why: `Weapon.cs` and `PartData.cs` each hold the personal weapon stats. Two tables drift
   and then a test can pass while the raid and Garage disagree.
   Where: keep `Assets/StreamingAssets/data/weapons.json` + `Assets/Scripts/Data/PartData.cs`;
   have `Weapon.cs` read `PartData`; check with `RulesSelfTest`, `ContentSelfTest` and
   `RaidLoopSelfTest`.
7. **Settle the NPC list and add quest data.**
   Why: `npcs.json` (42: 13 confirmed, 29 guess) and `sablewake-lore.json` (18 story NPCs) are
   two lists. A district raid needs one list with known placements, and quests need their own
   data file before any dynamic quest can exist.
   Where: `Assets/StreamingAssets/data/npcs.json`, `sablewake-lore.json`, new quests file,
   `SablewakeCitySelfTest.cs`; make `npcs.json` the one runtime list, fold the 18 lore names
   into it, confirm or fix the 29 guesses, and add a quest table with a self-test.
8. **Connect the raids to the WorldMap with `SceneTravel`.**
   Why: the WorldMap scene and `SceneTravel` let a raid load and unload additively while the
   map and the save stay loaded. This turns one playable raid into the raid loop.
   Where: the PC's `WorldMap` scene builder, ports data file, `SceneTravel.cs`,
   `Assets/Scripts/Save/SaveStore.cs`; check: pick a port, load ReactorYards, exfil, unload,
   return to the map with the haul saved.
9. **Give the MechForge mechs distinct shapes.**
   Why: BASTION, RANGER, SAMURAI, TITAN, VANGUARD and WARDEN read the same at a glance.
   Shape is how a player tells them apart in a raid and in RefitBay.
   Where: `Assets/MechForgeCheck/Models/*.glb`, `Assets/Scripts/RefitBay/MechLoader.cs`,
   `Assets/Editor/RefitBaySceneBuilder.cs`, `Assets/Scripts/RefitBay/RefitBayWalk.cs`; check
   with `REFIT BAY ALL PASS` and a side-by-side screenshot.
10. **Make the two core self-tests the merge gate.**
    Why: `RaidLoopSelfTest` and `ContentSelfTest` pass on the PC. Every raid change must run
    them, plus the hub harness for rules that do not need Unity.
    Where: `Assets/Editor/RaidLoopSelfTest.cs`, `ContentSelfTest.cs`, `TASKS.md`; list the
    command and the result in every handoff.

## 5. Where each piece lives, and its single home

| Piece | Lives now | Single home |
| --- | --- | --- |
| Game code, scenes, prefabs, data tables, builders, self-tests | `teretzdev/sable-wake` (origin `main`, branches, and the PC copy) | `teretzdev/sable-wake` `main` only. Nothing game-side outside this repo. |
| PC work: ReactorYards, raid HUD, medkit/grenade, `npcs.json`, `sablewake-lore.json`, WorldMap, `SceneTravel`, ports file, `planning/34-...` | PC copy of `sable-wake` only | `teretzdev/sable-wake` `main` (push from the PC). |
| Raid design doc (Scrapyard Circuit) | Source `teretzdev/scrapyard-circuit` (`design/` parts 1-8); copy in `sable-wake/docs/reference/scrapyard-circuit/`; chat copy `SCRAPYARD_CIRCUIT_RAID_DESIGN.md` in `teretzdev/dungeon-town` | `sable-wake/docs/reference/scrapyard-circuit/` (edit, run `assemble-design-doc.sh`, copy back to the source repo). |
| The plan (this file), `HANDOFF.md`, `TASKS.md`, decision log, planning files | `teretzdev/sable-wake` | `teretzdev/sable-wake` `planning/`, `HANDOFF.md`, `TASKS.md`. |
| Chat records, public handoffs, session logs | `teretzdev/dungeon-town` (`handoff/`, `docs/`), including `handoff/sable-wake-handoff-2026-12-31.md` | `teretzdev/dungeon-town` is the record for this chat. Status for the game lives in sable-wake. |
| Sablewake cyberpunk island city (districts, lore, 49 sites, city data) | Reference copy in `sable-wake/docs/reference/sablewake/`; source `teretzdev/sablewake` | Reference: `sable-wake/docs/reference/sablewake/`. Runtime data: `sable-wake/Assets/StreamingAssets/data/` (for example `npcs.json`). |
| Ironhold ring and mech kit | Reference `teretzdev/ironhold`; runtime `sable-wake` (`ironhold-ring.json`, `mech-kit.json`, `mech-roster.json`, `IronholdRing.unity`) | Runtime: `teretzdev/sable-wake`. Reference: `sable-wake/docs/reference/ironhold-3d-ring/`. |
| Sci-Fi Frontier catalog and Salvage Union viewer | `sable-wake/docs/reference/sci-fi-frontier-salvage-union/`; sources are freebuff preview sites / the other repo | Reference only, stays under `sable-wake/docs/reference/`. Never put the art in `Assets/`. |
| MechForge GLBs and RefitBay | `sable-wake/Assets/MechForgeCheck/Models/`, `Assets/Scripts/RefitBay/`, `Assets/Editor/RefitBaySceneBuilder.cs` | `teretzdev/sable-wake`. |
| Moveen squad demo and AI ground work | `sable-wake` (`MoveenSquad.unity`, `MechPilotable.cs`, `PilotController.cs`, `MoveenUnit.cs`, `MoveenSquadSelfTest.cs`) | `teretzdev/sable-wake`. It is the test bed for the scout + guard mecha. |
| Other repos: `crossworlds`, `verdant-ai`, `dungeon-town` park build, `salvage-union-play-table`, `ironhold`, `worldsmith-planner` | Separate repos; some copied under `sable-wake/docs/reference/` | Reference only. Do not build game code there. Pull in only what a decision row accepts. |

Rule: no game code in another repo or chat. If a piece is needed by the game, copy it into
`teretzdev/sable-wake` and commit it there. If it is only an idea or reference, it stays in
`docs/reference/`.

## 6. How to use this plan

- Read sections 1-3 first. Then take the first step in section 4 that is not done.
- Update this file when a step is finished. Keep the order and keep the raid loop at the top.
- Add a decision row for any new rule (number, date, area, decision, why, decision/guess).
- Do not hand-edit `.unity`, `.prefab` or `.asset` YAML. Change the builder and rebuild.
- Report what you checked, what failed, and what you could not check.

## 7. Conflicts found between the sources

| # | Conflict | Pick for this plan |
| --- | --- | --- |
| 1 | `planning/23-raid-basis.md` (Mecha Depot chat) describes a 5-minute raid (12-15 later), one heavy exit with a crane, an old mecha started in 30 s, 10 small / 4 heavy bag slots, and PvPvE with 6 humans. `planning/Raid.md`, `AGENTS.md` and the code use 18:00, three exfil types, an 8-slot bag, and single-player against NPC raiders. | Keep the 18:00 / 3-exfil / 8-slot rules that are built and tested. Use `planning/23` only for the mecha-as-guard and summon-cost flavour. Mark the rest of `23` as reference. |
| 2 | `planning/Game_Overview.md` says the raid is "High risk. Player vs player." The build and the 27 Dec design fix use NPC raiders; player-vs-player needs network play and is a later mode. | Single-player against NPC raiders. Fix the line in `Game_Overview.md`. |
| 3 | `planning/Game_Overview.md` points at `docs/reference/sablewake/docs/SCRAPYARD_CIRCUIT.md` for the design doc. The actual copy is `docs/reference/scrapyard-circuit/SCRAPYARD_CIRCUIT_RAID_DESIGN.md`. | Point to `docs/reference/scrapyard-circuit/`. |
| 4 | Origin `main` (`330d23c`, 31 Dec) has no ReactorYards, no HP/shield/medkit/grenade raid HUD, no `npcs.json`, no WorldMap or `SceneTravel`. `TASKS.md` T32 says these are not wired. The owner reports the PC built them and the tests pass. | The PC copy is ahead. Push it to `main` and update `TASKS.md`. |
| 5 | Two Step 14 commits: `main` `89b5631` "Take the raid loadout into the raid" and the old chat branch `9965709` "Apply the Garage loadout at raid start". | Use `main` `89b5631`. Do not merge `9965709`. |
| 6 | `planning/34-scifi-neon-grid-vertical-slice.md` was listed as a source, but it is not on origin `main` or any remote branch. | It likely exists on the PC copy only. This plan is 35, so 34 stays free. Push 34 with the PC work. |
| 7 | Personal weapon and attachment stats live in two code tables (`Weapon.cs`, `PartData.cs`) plus `weapons.json`. | One source: `weapons.json` + `PartData.cs`; `Weapon.cs` reads it. |
| 8 | Two NPC lists: `npcs.json` (42: 13 confirmed, 29 guess) and `sablewake-lore.json` (18 story NPCs, count fixed by `SablewakeCitySelfTest`). | One runtime list in `npcs.json`; fold the 18 lore names into it; keep the test count in step with the merge. |
| 9 | Scrapyard Circuit says the pilot fights on foot in raids and in a mech only in the Arena. The owner now says "mecha can stay ai guard while human scouts". | Follow the owner: the player is a human scout; the mecha is an AI guard, summoned at a cost. Update `Raid.md` and `AGENTS.md` with a decision row. |
| 10 | Our public handoff `handoff/sable-wake-handoff-2026-12-31.md` says the raid HP, medkit, grenade and shield effects are not wired. The PC now has them. | The PC is right. Push the code and update the handoff. |
| 11 | The gate branch adds decision row 92 on `330d23c`, `TASKS.md` and `HANDOFF.md` changes. The PC work also edits shared files (`TASKS.md`, `HANDOFF.md`, `planning/32-decisions-log.md`, `RaidLoopSelfTest.cs`). | Merge the PC push first if it lands first; renumber the gate's row 92 if the PC used 92. |
