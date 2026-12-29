# Conversation record — Sable-Wake build chat

- Chat id: `bcb045b224925db0a336b4ea`
- Dates: 23 Dec 2026 14:17 UTC to 29 Dec 2026 (UTC)
- Repo: https://github.com/teretzdev/sable-wake
- Live web build: https://ohmygame.ai/g/y9phbg

## About this record

Freebuff keeps the full raw chat (all text, tool calls and tool results) with the desktop app on the user's PC. This file cannot read that store. It holds four things:

1. The condensed record of the chat, kept in the agent's chat memory at the time of the handoff.
2. The 29 Dec messages (item 1 and the handoff request) word for word.
3. The session notes for this repo.
4. The first prompts of the chat, as found in the chat history.

To add the raw turns: open this chat on the PC and run `/export conversation.md`, or read the chat row from the desktop database with `research/fbsess.py`. Add the file to this bundle.

## 1. Condensed record (23–29 Dec 2026)

### Objective

Build the reference docs into Sable-Wake one item at a time.

- Item 1 (this pass): put the Ironhold mech kit (374 parts) and all 46 roster mech choices into the Garage configurator. Write code and data even though Unity is not connected, and report what could not be compiled or viewed.
- Item 2 (next): rigged Moveen `2 leg robot` in the configurator and the 460 attack loops.
- Then: the Union Crawler hub, then the Ironhold ring level.

### Work before item 1 (same chat, 23–29 Dec 2026)

- Merged the reference chats (titles `WS - …` and `1 - …`) into one game: the base build chat plus 15 reference chats collected into `planning/chats/` with reply, conversation and manifest files. Reference copies sit in `docs/reference/`. Sources include `teretzdev/ironhold`, `teretzdev/dungeon-town`, `teretzdev/salvage-union-play-table`, `teretzdev/scrapyard-circuit`, `teretzdev/crossworlds`, and Google Drive exports.
- Sable-Wake planning docs in `planning/` (overview, design, parts, Garage, Junkyard, Arena, Raid, Maps, LootTables, Blueprints, SaveSystem), decisions log, task board (`TASKS.md`), and agent rules (`AGENTS.md`).
- Unity 6000.3.22f1 project at the repo root (Built-in pipeline, Standard shader, old Input Manager). Scenes are built by editor scripts, never edited by hand.
- Core rules and data in `Assets/Scripts/Rules/`, `Assets/Scripts/Data/`, `Assets/StreamingAssets/data/`. Editor self-tests with dotnet 8 harness checks: Rules, Data, Garage, Junkyard, Layout, UI, Raid loop, Raid maps, loot, content, arena, save.
- Garage screen (`GarageUI.cs`, `GarageSceneBuilder.cs`), Junkyard run (`JunkyardModel.cs`, `JunkyardHud.cs`, objective panel), Raid scene `Raid.unity` (`RaidSceneBuilder.cs`, `RaidBootstrap.cs`), seven raid maps (`RaidMaps.cs`), town guards, Arena, save store, loadout and craft UI, trader stalls.
- Graphics and UI passes: Sable shaders (`Sable/Sky`, `Sable/Grade`, `Sable/Surface`, `Sable/Hazard`), Orbital Bastion main menu restyle, main menu entry renamed `CONFIGURATOR`, keyboard focus, pause and confirm dialogs, Junkyard HUD objective panel.
- Emerald AI 2025 + Moveen squad (PC-local assets): `MoveenUnit.cs`, `MoveenPlayerController.cs`, `MoveenEmeraldBuilder.cs`, `MoveenSquadSelfTest.cs` (11 checks pass in play mode in `MoveenSquad.unity`), prefabs `Moveen_Enemy`, `Moveen_Companion`, `Moveen_Player`, Standard role-tint materials. Demo scene only; not wired into Raid or Junkyard. Emerald AI, Moveen and `Guard_Humanoid.prefab` stay PC-local and are not in git.
- OhMyGame: published the web build as `Sable-Wake` at https://ohmygame.ai/g/y9phbg (share id `71864bec-4e15-4f6d-a183-66324ebee76c`). Set Freebuff as an OhMyGame model provider through the local bridge `fb9r` (github.com/Godde3s/freebuff-9router-provider). Wrote `scripts/publish-unity-webgl.mjs` for the Unity WebGL build listing; only a stub folder was tested, the Unity build was not run. Freebuff bridge catalog update not started.
- Chat id for the session note `s-20261226-1422-b7e4` was `653e47ef-87a6-422e-a5ee-21c323a37863`; this pass uses chat id `bcb045b224925db0a336b4ea`.

### Item 1 (29 Dec 2026)

Decisions and choices:

- The Garage 3D bay replaces the 8-box `BoxMechView` with `IronholdMechView` (one mesh, one submesh per kit material). The Junkyard keeps `BoxMechView` for the pilot mech.
- 46 roster mechs are paired to kit models by role via `IronholdKit.RosterSpecPairs` (id = spec key, 46 entries; 30 distinct models used), because 39 showcase specs + 6 runner specs = 45 models. Fallback is kit order. This pairing, `baseScale = 0.85f` at `referenceHeight = 3.6f`, and the picker layout are guesses.
- `Garage.unity` is left stale (still has the old 8-box `Box Mech`). It must be rebuilt on the PC with `Breachline > Build Garage Scene` or `GarageSelfTest.Run` (which calls the builder first).
- Kit loading: `File.ReadAllText` in Editor/desktop; `UnityWebRequest` on WebGL (`#if UNITY_WEBGL && !UNITY_EDITOR`). `GarageUI.Update` fills the roster panel when the kit finishes loading.
- Standard materials are made at runtime from `Resources.Load<Material>("GreyboxMat")` (fallback `Shader.Find("Standard")`); emissive mats come from the kit `emissive` colours.

Work done:

- `scripts/export-unity-mech-kit.mjs`: output dir now root `Assets/StreamingAssets/data`; ran it, all 10 export checks OK, wrote `mech-kit.json` (730,592 B) and `mech-roster.json` (359,812 B).
- New files with `.meta` files: `Assets/Scripts/Data/MiniJson.cs` (namespace `Breachline.Data`), `Assets/Scripts/Garage/IronholdKit.cs`, `IronholdMechView.cs`, `RosterCatalog.cs`.
- `Assets/Scripts/UI/GarageUI.cs`: `mechView` is `IronholdMechView`; bottom-centre roster panel at (356, -544), 560 x 96, Prev `<` / Next `>` 42 x 32 buttons, name 20 bold amber, counter 13 right-aligned, role 12, detail 12, design 11 with best-fit line; both buttons in the keyboard menu list.
- `Assets/Editor/GarageSceneBuilder.cs`: removed 4 tier material calls; builds `Ironhold Mech` at localPos (0, 0.04, 0), rotation (0, 180, 0), with `IronholdMechView` (0.85 / 3.6 / index 0); log adds `roster=`, `kitParts=`, `kitLoadError=`.
- `Assets/Editor/SceneCaptureTool.cs`: finds `IronholdMechView`.
- `Assets/Editor/GarageSelfTest.cs`: rewritten for the kit and roster (374 parts, 9 groups, 14 samples, 8 classes, 17 roster specs, 6 runners, 12 colours, 2 glow colours; roster 46 / 460 attacks / 46 mapped; humanoid parts; KNUCKLEBOX, TAKEDOWN, PEACOCK, LOPEHOUND and BLINKSTEP texts; view build, scale, mesh and materials; all 46 build; Next / Prev / Select wrap; menu has Prev and Next).
- Checks: dotnet 8 stub harness `Temp/ironhold-check/` (gitignored, not committed): 33 checks PASS, `IRONHOLD ALL PASS`. `dotnet build -p:DefineConstants=UNITY_WEBGL` succeeds with 0 errors. A rough `csc` syntax-only scan showed only missing-reference errors.
- Not run: no Unity Editor in the VM and the PC Unity MCP was offline. Unity did not compile the UI, builder or tests, and nothing was viewed in Unity. `Garage.unity` was not rebuilt.

Docs updated in this pass: `README.md`, `planning/32-decisions-log.md` (row 82), `TASKS.md` (T11, T51), `HANDOFF.md`, `planning/chats/README.md` (ironhold row set to Partly merged), `.session/sessions/s-20261229-2030-ironhold.md`, `.session/index.md`.

## 2. Messages of 29 Dec 2026 (word for word)

**User:**

> Go ahead and start item 1 now: put the Ironhold mech kit and the 46 roster mech choices in the Garage configurator. Write the code and data even though Unity is not connected, and tell me what you could not compile or view.import everythng

**Assistant work:** wrote the exporter change, data, runtime code, editor code and tests; ran the exporter and the dotnet 8 stub harness (33 checks PASS); ran the WebGL define build. The final reply to this message was not sent because the user stopped the turn.

**User (stopped the turn, then asked):**

> better yet, i wank you add fully qualified links for eveyr resource here. i wan tto handoff this convo and all the wokr. include all convo as a zip along wiht the mecha, configuraotr , ironhold, etc. we're gatehring all the parts somewhere else.

**User (stopped again, then asked):**

> need either rpepo or public lijnks

**Assistant work:** finished the docs, made the handoff bundle and zip, committed and pushed the work to the public repo `main`, and gave the full link list in `handoff/2026-12-29/README.md` and `HANDOFF.md`.

## 3. Session notes

Copies of the session notes are in `docs/session-notes/` inside this zip:
- `s-20261225-1552-c387.md` — T01 data export, C# loader and self-test.
- `s-20261226-1422-b7e4.md` — Sable-Wake handoff, default map skill, Mecha Depot raid scene (T20), default handoff fields, Junkyard fixes.
- `s-20261229-2030-ironhold.md` — this pass.

## 4. First prompts of the chat (23 Dec 2026, from the chat history)

1. "can you identify and combine all the covnersations start with WS or 1 here into a game? it will take a while but be worth it."
2. "nappping?"
3. "no. the names of our freebuff convos. some start with 'WS - ' while others start w '1 - '."
4. "how do i export the chat?"
5. "List the export files in the folder these chats came from, and merge the ones titled 'WS - ' or '1 - ' into a single game."
6. "I will export the Freebuff chats titled 'WS - …' and '1 - …' with /export and attach them here. List the export files, then merge the matching chats into one game."
7. "giev me series of cmds to run in terminal for windows"
8. "My chat titles are 'WS - …' and '1 - …', but my Windows chat store is a .freebuff/desktop-v2.db file. Give me a simpler command series to list the matching titles and export each with fbsess.py, without a long Python block."
9. "nake them pdfs"
10. Followed by pasted handoff replies from the reference chats (Mecha Depot, IRONHOLD, Mad Scientist Lair, VerdantAI, DesertTempest, WorldSmith draft rooms, Salvage Union, Dungeon-town VTT, Sablewake, Scrapyard Circuit, Riverwatch, Mech dioramas) and merge intake work. Those replies are kept word for word in `planning/chats/<chat>/reply.md`.
