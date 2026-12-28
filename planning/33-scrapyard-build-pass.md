# 33 — Scrapyard Circuit build pass (27 Dec 2026)

Build pass over the Scrapyard Circuit design doc (chat `7f2dd0103870ed9a7877df8a`).
The doc lives in `docs/reference/scrapyard-circuit/` (parts 1–8 + assembled copy) and in the chat
workspace. Starting point: T00, T01, T02, T11, T12, T20, T41 were done; the rest of `TASKS.md` was open.

## Step 1 — Design doc fixes (done)

Eight small edits, applied to the part files and rebuilt with `assemble-design-doc.sh`
(1,396 lines, 101,718 bytes). The workspace copy matches byte-for-byte.

- Section 1: the raid is against rival raiders in the single-player build; player-against-player is a later mode that needs network play.
- Section 4.4 / 4.5 / Step 10: Variant 3 wins over every map trait (hot exfil only at 15:00).
- Section 8: quit (menu or window close) = loss rule (raid/junkyard loses the haul; arena quit = loss, wager lost).
- Phase setup: `saveVersion: 1`; a missing or unknown version starts a new save.
- Phase setup: Esc pause menu (Resume, Restart in runs only, Main menu, Quit; quit follows section 8).
- Section 10: resolved entry for the raid wording.

## Build files added on 2026-12-27

| Area | Files |
|---|---|
| Save (T14) | `Assets/Scripts/Save/SaveStore.cs`, `Assets/Editor/SaveSelfTest.cs`; hooks in `GarageUI.cs`, `JunkyardRunController.cs`, `ArenaMatch.cs` |
| Arena (T13) | `Assets/Scripts/Arena/ArenaMatch.cs`, `ArenaCombat.cs`, `ArenaSession.cs`, `Rivals.cs`; `Assets/Scripts/UI/ArenaHud.cs`; `Assets/Editor/ArenaSceneBuilder.cs`, `ArenaSelfTest.cs`; Garage league button loads Arena; `Arena.unity` added to the build scene order |
| Raid loop (T21) | `Assets/Scripts/Raid/RaidMission.cs`, `RaidActions.cs`; `Assets/Scripts/UI/RaidHud.cs`; `Assets/Editor/RaidLoopSelfTest.cs` |
| Raid enemies (T22) | `Assets/Scripts/Raid/RaidAi.cs`, `Weapon.cs` |
| Raid maps (T23) | `Assets/Scripts/Raid/RaidMaps.cs`, `RaidMapLayout.cs`; `Assets/Editor/RaidMapSelfTest.cs` |
| Content (T30–T34) | `Assets/Scripts/Arena/Rivals.cs`, `Assets/Scripts/Data/PartData.cs`, `Assets/Scripts/Raid/TraderStall.cs`; `Assets/Scripts/UI/LeagueUI.cs`, `CraftUI.cs`, `TraderUI.cs`, `LoadoutUI.cs`; `Assets/Editor/ContentSelfTest.cs` |

## Checks (dotnet 8 harness, no Unity Editor here)

- `RulesSelfTest`: 172 PASS, `RULES ALL PASS`.
- `ArenaSelfTest`: 64 PASS, `ARENA ALL PASS` (entry, tier ratings, 34-shot MG lock, 3 s lock, Scatter 90 at 5 m / 0 at 20 m, jump/dash numbers, punch, clock/draw/win, prize, wager, repair, rival roster and skills).
- `RaidLoopSelfTest`: 58 PASS (`RAID LOOP ALL PASS`) in the agent's scratch run.
- `RaidMapSelfTest` + `ContentSelfTest`: pass in the agents' scratch runs (7 maps, 100-roll checks, 13 rivals, trader, craft, loadout).
- Economy (200,000 simulated junkyard runs): 4 common nodes = 339.8 scrap + 0.80 fuel (doc target ~340 scrap, ~0.8 fuel); 4 deep nodes = 505.5 scrap + 1.59 fuel; wreck node avg 147.9 scrap. Deep runs give more than the 0.8–1.2 fuel target — tuning note only, no rule changed.

## Not verified / open

- No Unity Editor or Unity CLI here: the Unity view, scene and UI scripts were NOT compiled or run in Unity. First Editor pass must compile and run: `ArenaSceneBuilder.Build`, `ArenaSelfTest.Run`, `SaveSelfTest.Run`, `RaidLoopSelfTest.Run`, `RaidMapSelfTest.Run`, `ContentSelfTest.Run`.
- `Arena.unity` was not built here (the builder script creates it on the first run), and `UIMainMenuBuilder` now lists `Assets/Scenes/Arena.unity` in the scene order, so build the Arena scene before the menu scene rebuild or WebGL build.
- Not wired yet: `LeagueUI`, `CraftUI`, `LoadoutUI` into the Garage screens (the `TraderUI` panel opens from Goblin Town stalls); the Garage raid button; New Game adding Pistol C + Armor Plate C; the "Arena HUD is on agent/t13-arena-match" note is now stale.
- Resolved (28 Dec 2026): the arena wager is optional. `TryEnterArena`, `ApplyArenaResult` and `ArenaRules.CanEnter` take `wager = false` (no scrap needed, no stake taken). See the follow-up section at the end of this file.
- T03 (collider helpers + `ColliderSelfTest`), T24, T40 (WebGL build), T42 (audio/minimap/pings), T50 (playtests), T51 (licence) stay open.

## Raid loop gaps closed (follow-up, 27 Dec 2026)

- **Loose crates.** `RaidLootRoller.RollCrate` and `RollCommonGear` (in `RaidActions.cs`, constants in `RaidLootRules.cs`): 30-80 scrap, 30% Ammo C, 15% common gear (Armor Plate C 50%; else Scope / Suppressor / Grip C), 3% any card. `RaidMission` finds the 10 `LooseCrates/LooseCrate_00..09` boxes from the scene, shows "Press F to open loose crate", opens the loot panel (title "Loose Crate"), and hides the crate when it is empty. Loot rolls on the first open.
- **Exfil pad colours follow the rolled types.** `RaidMission.RollExfilPads` reads the scene's three pad and lamp materials by built name (`Exfil_Standard` amber, `Exfil_Quiet` teal, `Exfil_Hot` orange), then renames and re-skins each pad to its rolled type (pad floor, four pad marks, sign lamp). A runtime `Sable/Surface` fallback material is used if a scene material is missing.
- **Goblin Town trader stalls.** New map selection: `RaidBootstrap.mapKey` (scene component; default `"mecha-depot"`) or `RaidMission.mapKey` (empty = use the bootstrap). With `"goblin-town"`: `RaidActions.TraderStallRooms` turns 2 of the rolled side rooms into trader stalls; `RaidMission.BuildTraderStall` adds a counter box, a keeper box, a sign board and a "TRADER" text sign in the side-room skin; F opens `TraderUI`; `RaidTraderBridge` (in `TraderStall.cs`) copies carried scrap into the panel's haul and moves bought cards, fuel cells and gear into the raid bag. The map trait line and low-risk exfil times (standard 01:30-16:00) now come from the `RaidMaps` definition, and the briefing title shows the map name.
- **Checks (dotnet 8 harness, no Unity Editor here).** `RaidLoopSelfTest` now runs in the harness (with a small `SableData` stub that reads `raid-maps.json`): 75 PASS, `RAID LOOP ALL PASS` (17 new: trader room pick, trader bridge scrap/bag/sold-out messages, crate scrap range and item odds over 4000 rolls, common gear odds). `RulesSelfTest` 172 PASS, `ArenaSelfTest` 64 PASS.
- **Not verified in Unity.** `RaidMission.cs`, `RaidBootstrap.cs`, `TraderStall.cs` view parts and `RaidHud.cs` were not compiled or run in Unity. Check in play mode: crate prompt and panel, pad colours after the roll, the TRADER sign text orientation and size, and the stall panel clicks.
- **Known limit.** Goblin Town has 14 candidate spots but the built `Raid.unity` has 12 bays. With `mapKey = "goblin-town"` the mission logs a warning and rolls on the first 12 spots; a full Goblin Town scene (14 bays) is not built yet.

## No-wager arena option (follow-up, 28 Dec 2026)

- **Rule.** `ArenaRules.CanEnter`, `GarageRules.TryEnterArena` and `GarageRules.ApplyArenaResult` take `wager = true` as the last parameter. `wager = false` is the "no wager" choice from section 5.7 ("stake the league value or none"): no scrap is needed, no stake is taken, a win pays only the prize, a draw pays nothing, and a loss still wrecks the mech and still needs the repair. The default stays `true`, so the old callers keep the league stake.
- **League screen.** `LeagueUI.TryEnter` passes `wagerOn` into `TryEnterArena` (the old "take the stake, then refund it" workaround is removed). The wager button shows `Wager: 50 scrap` or `Wager: none (no stake)`; the Enter button is enabled at 0 scrap when the wager is off. `TryEnter` sets `ArenaSession.WagerOn`, and `ArenaMatch.ApplyResult` settles with `ArenaSession.HasEntry && ArenaSession.WagerOn`.
- **Garage model.** `GarageModel.LeagueButtons(overdrive, wager)` and `TryEnterLeague(index, overdrive, out message, wager)` take the same option. The Garage UI quick-entry button still uses the league wager.
- **Checks (dotnet 8 harness, no Unity Editor here).** `RulesSelfTest` 177 PASS (`RULES ALL PASS`), `ArenaSelfTest` 74 PASS (`ARENA ALL PASS`), plus 4 `GarageModel` no-wager checks in the harness. New checks: no-wager entry at 0 scrap, fuel and overdrive fuel rules, win pays the prize only, draw returns nothing, loss still wrecks, `ArenaSession.Clear` resets the wager choice.
- **Not verified in Unity.** `ArenaMatch.cs`, `LeagueUI.cs` and `GarageUI.cs` were not compiled or run in Unity. `LeagueUI` is still not wired into a scene, and the Garage league button still enters with the league wager.
