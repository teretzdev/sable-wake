# 33 — Three-town plan: breachline / sable wake / ironhold

Correction to `10-town-plan.md`: the game world has **three separate towns**, not one town in three layers.
Breachline, sable wake, and ironhold are distinct places. Each town keeps its own map, shops, gates, and
story. Junkyard.unity is a scene asset living in this world (the Junkyard run loop, built by
`JunkyardSceneBuilder.Build` per TASKS.md T12).

## The three towns

| Town | Role in the world | What it's for | Connected scenes |
|---|---|---|---|
| **breachline** | Home town / start | Junkyard scavenging, garage build, first jobs, broker contact | `Junkyard.unity`, `Garage.unity`, `Main.unity`, `MainMenu.unity` |
| **sable wake** | Arena league city | 1v1 arena matches, leagues, prizes, scrap | `ArenaComplex.unity`, `ArenaTest.unity` (test), `Raid.unity` (raid maps zone) |
| **ironhold** | Raid / exfil city | Rare parts, blueprints, vaults, armories, motor pools, exfil | `Raid.unity`, `hangar_raid.unity`, `warehouse_cluster.unity` |

Notes:
- `breachline` ties to the existing `Breachline.Junkyard` namespace in `Assets/Scripts/Junkyard/` — the original plain-C# model layer (`JunkyardModel.cs`, `JunkyardRunController.cs`, `JunkyardLayout.cs`). Keep it as breachline's town code.
- The newer `LLMController.Junkyard` scripts in `Assets/Junkyard/` are the runtime for the Junkyard scene (fixed in commit `2e7fcf36e` on `main`). They duplicate breachline's namespace — decide whether to keep one or merge before handoff to freebuff.
- `Arena.md` covers match rules; `Raid.md` covers raid flow; `Maps.md` covers the seven raid maps.

## Scene → town map (existing scenes in `Assets/Scenes/`)

| Scene | Town | Status |
|---|---|---|
| `MainMenu.unity` | (shell) | done — built by script |
| `Main.unity` | breachline | start / hub |
| `Junkyard.unity` | breachline | done — Junkyard run loop, T12 |
| `Garage.unity` | breachline | done — mech build, T11 |
| `ArenaComplex.unity` | sable wake | arena, T13 open |
| `ArenaTest.unity` | sable wake | test only |
| `Raid.unity` | ironhold | Mecha Depot built, T20 done; raid loop T21 open |
| `hangar_raid.unity` | ironhold | raid map variant |
| `warehouse_cluster.unity` | ironhold | raid map variant |
| `alley_extract.unity`, `character_stage.unity`, `dungeon_level__a.unity`, `dark_fantasy_dungeon.unity`, `highcity.unity`, `LudusHub.unity`, `small_town__a.unity`, `thunderdome.unity`, `Tower_01.unity`, `TempSquareArenaBuild.unity`, `test_map.unity`, `AtriumGenerated.unity`, `ProceduralWorld.unity`, `room_templates.unity`, `SliceBlockout.unity` | reference / prototypes | do not build from; `planning/reference/` and `planning/screenshots/` are reference only |

## How towns connect (open decision)

Not yet decided. Options:
1. **World map travel:** pick a town from a menu; each town loads its own scenes. Simplest, matches "three separate towns."
2. **Overland travel:** travel between towns on a map with time cost; gates/clocks shared.
3. **Breach travel:** towns linked by breach gates (like the 12 breaches in `03-breach-map.md`).

Recommendation: start with option 1 (menu travel). Add overland/breach travel later as a content slice.

## Build order by town

| Slice | Town | What it tests | Depends on |
|---|---|---|---|
| 1 | breachline | Junkyard run, garage build, start area | T00–T02 done; T11, T12 done |
| 2 | sable wake | Arena match, leagues, prize flow | T11 (garage), T13 open |
| 3 | ironhold | Raid Mecha Depot, exfil, loot | T20 done; T21–T23 open |
| 4 | cross-town | Town selection, shared save, broker | T14 save/load open |

Build one slice at a time. Do not start the next town's slice until the current town passes its test rules in `05-test-questions.md`.

## What stays from `10-town-plan.md`

- One game day = 72 minutes (36 light, 36 dark), same clock everywhere — keep, applies per town.
- Wait button at safe spots — keep.
- Heat is local — keep, scoped to a town.
- Breach gates B01–B12 and the key cycle — these were designed for one town with three layers. **Re-scope:** either keep them inside breachline only, or re-key them as town-to-town links. Open decision.

## Open decisions (log these in `32-decisions-log.md`)

1. Three towns vs one town — **decided:** three towns (breachline, sable wake, ironhold). Supersedes `10-town-plan.md`'s one-town model.
2. Town-to-town travel — open (recommend menu travel to start).
3. B01–B12 breach gates — open (re-scope to breachline or re-key as town links).
4. `Breachline.Junkyard` vs `LLMController.Junkyard` namespace — open; keep both for now, merge before freebuff handoff.

## Source of truth

Spec remains `planning/` (`Game_Overview.md`, `Game Design Document.md`, `Mechanics_and_Parts.md`, `Garage.md`, `Junkyard.md`, `Arena.md`, `Raid.md`, `Maps.md`, `LootTables.md`, `Blueprints.md`, `SaveSystem.md`). Combat is real-time action per `34-action-combat.md` — not turn-based. This doc adds the three-town layer on top.
