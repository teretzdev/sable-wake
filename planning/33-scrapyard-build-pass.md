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
- Not wired yet: `LeagueUI`, `CraftUI`, `TraderUI`, `LoadoutUI` into the Garage/raid screens; the Garage raid button; New Game adding Pistol C + Armor Plate C; Goblin Town trader stalls; loose crates in the raid loop; the "Arena HUD is on agent/t13-arena-match" note is now stale.
- Wager rule: `TryEnterArena` always takes the league stake (50/100/200/500 scrap). The doc says the wager is optional ("stake the league value or none"), and the starter has 0 scrap, so the first arena fight needs 50 scrap from the junkyard first. Decide: keep the forced stake or add a "no wager" option.
- Raid exfil pad colours in the scene are fixed names (Standard/Quiet/Hot) while the types roll by distance; check in Unity.
- T03 (collider helpers + `ColliderSelfTest`), T24, T40 (WebGL build), T42 (audio/minimap/pings), T50 (playtests), T51 (licence) stay open.
