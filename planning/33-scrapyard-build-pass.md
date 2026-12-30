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
- Economy (200,000 simulated junkyard runs): 4 common nodes = 339.6 scrap + 0.80 fuel (expected 340 scrap, 0.80 fuel); 4 deep nodes = 504.1 scrap + 1.00 fuel (expected 505 scrap, 1.00 fuel; target 0.8–1.2); wreck node avg 147.6 scrap. The deep fuel roll was cut on 28 Dec — see the tuning note at the end of this file.

## Not verified / open

- No Unity Editor or Unity CLI here: the Unity view, scene and UI scripts were NOT compiled or run in Unity. First Editor pass must compile and run: `ArenaSceneBuilder.Build`, `ArenaSelfTest.Run`, `SaveSelfTest.Run`, `RaidLoopSelfTest.Run`, `RaidMapSelfTest.Run`, `ContentSelfTest.Run`.
- `Arena.unity` was not built here (the builder script creates it on the first run), and `UIMainMenuBuilder` now lists `Assets/Scenes/Arena.unity` in the scene order, so build the Arena scene before the menu scene rebuild or WebGL build.
- Resolved (28 Dec 2026): `LeagueUI`, `CraftUI` and `LoadoutUI` now open over the Garage (`TraderUI` opens from Goblin Town stalls), the Garage has a Raid button, and New Game adds Pistol C + Armor Plate C. See the follow-up section at the end of this file. Stale note: the "Arena HUD is on agent/t13-arena-match" line.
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

## Garage screens, raid button and starter gear (follow-up, 28 Dec 2026)

- **New Game gear.** `SaveRules.NewGame` puts Pistol C and Armor Plate C in the stash (`SaveRules.StarterGear`, section 7.5); the default loadout is Pistol C + Armor Plate C (HP 125, valid). `Assets/StreamingAssets/data/save-defaults.json` and `DataSelfTest` match. Old saves are not changed (empty gear stays empty).
- **Garage raid button.** New `raidButton` below Junkyard run. `GarageModel.RaidBlock()` gates it: "Mech is wrecked", "Need 1 fuel cell", or the loadout message "Pick a weapon". When open it shows "Raid (1 fuel cell)", saves, and loads the `Raid` scene; the Raid scene still charges the fuel cell on load (`chargeEntryOnLoad`, decision row 60). `GarageRules.TryEnterRaid` now also refuses a wrecked mech (section 8).
- **League screen.** The Garage league buttons now open `LeagueUI` instead of entering at once. The Garage gate no longer counts the stake scrap (`GarageModel.LeagueButtons(false, false)`), so a 0-scrap starter can open the League screen and pick "no wager". `GarageUI.OnEnterArenaFromLeague` saves and fills `ArenaSession` (`League`, `RivalIndex` from the rival name or -1 for Random, `Overdrive`, `WagerOn`, `HasEntry`), then loads `Arena`; Back returns to the Garage. `GarageModel.TryEnterLeague` stays for tests and tools.
- **Loadout screen.** New `loadoutButton` opens `LoadoutUI` with `new LoadoutModel(model.State)`; Save and close writes `stash.loadout` and saves. `RaidBringIn.BringLoadoutCards` brings the cards picked in the loadout (up to 2) from the stash into the raid bag; with no pick the Raid scene falls back to `AutoBringCards`. The other Step 14 in-raid effects (HP from armor, bag slots from rig, weapon in hand, brought gear leaving the stash) were wired in `RaidMission` later (see the Step 14 section at the end of this file).
- **Craft screen.** New `craftButton` ("Craft (blueprints)") opens `CraftUI`; the Part bench panel still crafts Uncommon parts for 200 scrap. `CraftUI` gained `onChanged` / `onClose` hooks, so crafting refreshes and saves the Garage; its row refresh works in edit mode and does not stack the "No unlocked blueprints" label.
- **Trader screen.** `TraderUI` was already wired: F at a Goblin Town stall calls `RaidMission.OpenTrader` and the stall sells through `RaidTraderBridge`. No change.
- **Garage layout.** The left panel is taller (524) with 40 px rows: Junkyard run, Raid, 4 leagues, Loadout, Part bench, bench message, Craft (blueprints), Repair, New Game. While a content screen is open, the Garage menu is off and its buttons lose arrow navigation; the first usable screen button gets the focus. Closing the screen restores the menu, the opener button focus and the model state.
- **Checks (dotnet 8 harness, no Unity Editor here).** `RulesSelfTest` 179 PASS (`RULES ALL PASS`), `ArenaSelfTest` 74 PASS, plus 12 `GarageModel` / loadout / bring-in checks in the harness: raid gate (starter, wrecked, no fuel, no weapon), New Game gear, default loadout, `BringLoadoutCards` with and without a pick. All 73 C# files parse with Roslyn (syntax only).
- **Not verified in Unity.** `GarageUI.cs`, `LeagueUI.cs`, `CraftUI.cs`, `LoadoutUI.cs`, `RaidMission.cs` (view part), `ArenaMatch.cs` and the edited `GarageSelfTest` / `UISelfTest` / `ContentSelfTest` / `DataSelfTest` were not compiled or run in Unity. Check in play mode: the new Garage buttons and layout, the league screen open/enter/back path, loadout pick and raid card bring-in, craft from a blueprint, and the raid button block messages.

## Economy tuning: deep node fuel (28 Dec 2026)

- Deep table: Uncommon part 25% -> 20%, 2 fuel cells at 20% -> 1 fuel cell at 25%. 200-350 scrap 45%, repair kit 5% and +50 scrap 5% are unchanged; the wreck table is unchanged.
- 200,000 simulated runs (seed 20261228): 4 deep nodes = 504.1 scrap + 1.001 fuel, 0.801 Uncommon part, 0.201 kit (expected 505.0 scrap + 1.000 fuel). 4 common nodes = 339.6 scrap + 0.803 fuel. 1 wreck node = 147.6 scrap + 0.401 fuel. Before the change: 4 deep nodes = 505.5 scrap + 1.59 fuel.
- `JunkyardSelfTest` economy checks (4000 runs, seed 20261226): common 335.9 scrap + 0.826 fuel; deep 499.4 scrap + 1.005 fuel (inside the 0.8-1.2 target). Node EV: deep 126.25 scrap, 0.25 fuel, 0.20 Uncommon part, 0.05 kit. `RulesSelfTest` deep table and deep roll checks updated; `DataSelfTest` table match still holds because `junkyard.json` matches `JunkyardRules.DeepTable`.
- Files: `Assets/Scripts/Rules/JunkyardRules.cs`, `Assets/StreamingAssets/data/junkyard.json`, `Assets/Editor/RulesSelfTest.cs`, `Assets/Editor/JunkyardSelfTest.cs`, design doc part4 + assembled, `planning/Junkyard.md`.
- Not run in Unity: `RulesSelfTest` and `JunkyardSelfTest` were edited but not run here. The simulation ran in a dotnet 8 console harness against the real `JunkyardRules.cs` and `Rng.cs`.

## Step 14 raid loadout at raid start (30 Dec 2026)

- **Loadout at start.** `RaidBringIn.BeginRaid(save, inventory)` (engine-free, `RaidActions.cs`) applies the Garage loadout: the worn and fitted gear (weapon, attachment, armor, rig) leaves `save.stash.gear` and is listed in `RaidInventory.equipped`; the armor sets max HP (125 / 150 / 180 / 220, base 100); the rig sets the bag slots (10 / 11 / 12, base 8). Brought items (Ammo C, Medkit C/U, Grenade U, Shield Belt R) leave the stash for the bag and take 1 slot each; picked cards come in as before. Ammo C adds 2 magazines to the start reserve (3 + 2 = 5; melee stays 0). It returns a `RaidStartState`. `BeginRaid` does not charge fuel: `RaidMission` still charges fuel first (`chargeEntryOnLoad`).
- **Raid view.** `RaidMission.Start` calls `BeginRaid` (new `applyLoadoutOnStart` flag, default on), sets `PlayerMaxHp` / `PlayerHp`, and puts the picked weapon in the player's hand as a `RaidWeapon` on the player drop, on a copy of the weapon def with the Scope range and Grip fire rate bonuses and the start reserve. `AutoBringCards` now runs only when the loadout picked no cards. `RaidHud` shows `HP hp/maxHp` in the top bar and the weapon name, magazine and reserve at bottom left; the HUD start values come from `UpdateHud()` at the end of `Start`.
- **Exfil and death.** `BuildHaul` adds `inventory.equipped` to `haul.gear`, so exfil returns worn and fitted gear to `save.stash.gear` with the brought items; death loses them. `RaidInventory.Clear` clears the equipped list.
- **Checks (dotnet 8 harness, no Unity Editor here).** `RaidLoopSelfTest` ran in a stub-Unity console harness against the real `RaidActions.cs`, `PartData.cs`, `SaveRules.cs`, `GarageRules.cs`, `RaidRules.cs`, `RaidMaps.cs`, `TraderStall.cs` and `RaidLoopSelfTest.cs`: `RAID LOOP ALL PASS`, 0 FAIL, including 12 new `LoadoutStartChecks`. Design test 1 (SMG + Grip U + Armor Plate U + Backpack Rig C + 2 cards + Medkit C + Ammo C): HP 150, bag 10, 4 used / 6 free, SMG in hand, reserve 5; the rest of the stash stays; exfil returns all 10 gear keys and 2 cards; death loses them. New Game default: HP 125, bag 8, reserve 3. No weapon: nothing in hand. Siege Hammer: reserve 0, Ammo C stays carried. `ContentSelfTest` gained 2 checks (Armor Plate E + Rig R -> 220 HP, 12 slots, gear leaves the stash); the same code ran in the harness: PASS. `RaidMission.cs`, `RaidHud.cs`, `RaidActions.cs`, `Weapon.cs`, `RaidMaps.cs`, `TraderUI.cs` and the UI scripts compile against a stub UnityEngine (0 errors, 0 warnings). All 73 C# files parse with Roslyn.
- **Not verified in Unity.** `RaidMission` and `RaidHud` were not compiled or run in Unity. Check in play mode: HP and weapon text on the HUD, the weapon reserve, bag slots from rigs, and exfil/death of the brought gear.
