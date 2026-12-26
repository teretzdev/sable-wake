# 23 — The game basis: raid loop (from the Mecha Depot chat)

Decision rows 38–39 in `18-merge-decisions.md`.

Source: `planning/chats/mecha-depot-looter-shooter/conversation.md` (turns 6, 9, 10, 11), README and `PlayerPlatformAdapter.cs` in `docs/reference/mecha-depot-looter-shooter/`.
Drive copies: [folder](https://drive.google.com/drive/folders/1peRU3wtbNmF0Z5zfSkzQj-l0kaZloO35) (README, full chat export, adapter) and [export](https://drive.google.com/file/d/188xSx40w2ukdObuxjbhHBLKMATppnEyi/view).

## Decision

- The **Mecha Depot raid loop** is the basis of the whole game.
- **All games are one game:** Breachline town, Scrapyard Circuit, VerdantAI and Mecha Depot are parts of the same title (working title Breachline).
- The raid rules use **plain words**: no story names, no named lore. Breachline's existing names (Grayhaven, Neon Grid, Marrowhold, the Hinge, Doctor Marrow) stay where they already exist.

## Core loop

1. **Prepare:** pick a foot kit or a mecha, and pick a goal. (In the merged game, the mad scientist helps with the goal and the plan.)
2. **Enter:** foot spawn or mech spawn, at the map edges.
3. **Explore and loot:** rooms and tunnels on foot; bays and the reactor in a mecha.
4. **Fight or hide:** enemy AI and other players react to noise. Mechas make the most noise.
5. **Big choice:** start the old mecha, or leave with what you have.
6. **Extract:** on foot = small exit. In a mecha = heavy exit with a crane.
7. **Result:** keep your loot and mecha, or lose them. Then plan the next raid.

## On foot vs in a mecha

| | On foot | In a mecha |
|---|---|---|
| Strength | Weak | Strong |
| Noise | Quiet | Loud |
| Space | Small gaps and tunnels | Wide doors and open yards only |
| Loot | Small parts and gear (10 small items) | Heavy parts and fuel (4 heavy items) |
| Cost to lose | Cheap kit | You lose the mecha |
| Exit | Small exit (10 s call) | Heavy exit (25 s call) |

The big prize: one old mecha per raid. Start it (30 s, loud), ride it out the heavy exit, keep it in your stash.

## Raid rules (first test values)

- Map: about 120 × 120 m. One ring road. No sight line over about 40 m. Three routes to the center (open yard, hangar row, tunnel path). Cover at 3 heights. One landmark per zone, by shape, not text.
- Zones: outer yard (safe), small rooms (foot only), hangar row, tunnels (foot only), reactor room (fuel cells, many AI), old mech bay (foot through a vent), exits.
- Counts per raid: 60 common, 12 rare, 8 heavy, 3 fuel cells, 1 old mecha, 24 enemy AI (about 12 active at once), 2 small exits, 1 heavy exit, 8 spawn points (6 foot, 2 mecha).
- Players: 4 first, then 8. Humans per session: **6 (two teams of 3)**. Mechas per raid: 1 first, 2 at 8 players.
- Teams: **two teams of 3** (decision row 40; this overrides the chat's "pairs only" and its 5-human cap). In solo mode a team is just the one player.
- Friendly fire is **optional** (user, Dec 23, 2026; decision row 41). The raid host sets it for the session: on or off. The defaults are off inside a team and on between teams. In solo mode there is no friendly fire.
- Timing: raid 5 minutes first (12–15 later). Small exits open at the start. Heavy exit opens at 2 minutes. Storm closes the heavy exit 1 minute before the end. At zero, the raid ends and the loot is lost.
- Spawn protection: 10 s, or ends on shooting or moving toward the center. Spawns 15 m apart. No spawn in sight of rare loot. No joining after start.
- Death: lose bag, kit and mecha. Body stays 60 s to loot. Wrecked mecha stays to salvage. No re-entry into the same raid.
- Disconnect: the player stands still for 60 s. No return = death, loot drops.
- Extraction: stay in the zone for the call time. Leaving resets it. One call per exit at a time. One mecha per heavy call.
- Loot is shared. Bag limits: 10 small on foot, 4 heavy in a mecha. Loot moves only on pickup and death.

## Interactions (time, noise, counter)

| Action | Time | Noise | Counter |
|---|---|---|---|
| Pick up loot | 1 s | Low | Other player can grab it first |
| Open wide gate | 3 s | Loud | Player is open while opening |
| Start old mecha | 30 s | Loud | Damage resets it |
| Board or leave mecha | 2 s | Low | Player is open while boarding |
| Disable a mecha | Shoot the legs | Very loud | Pilot can eject; wreck can be salvaged |
| Call small exit | 10 s | Low | Leave the zone and it resets |
| Call heavy exit | 25 s | Loud | Mecha must stay in the zone |
| Shoot fuel cell | Instant | Very loud | Blast hurts AI and players nearby |
| Revive a teammate | 15 s | Low | Your team only, one use per raid |
| Friendly fire (host option) | — | — | On or off per session; default: off inside a team, on between teams |

Readable signals: a light beam over an exit call, a bright light and alarm in the bay when the old mecha starts, smoke on a damaged mecha, a noise circle on mechas.

## Modes and locations

| Mode | Who is with you | Max humans | Raid |
|---|---|---|---|
| Solo | You only (your team of 1) | 1 | Private depot, AI only, no voice |
| Join a friend solo | You plus friends on that friend's crawler | 6 (owner + 5: two teams of 3) | PvPvE from the friend's crawler, or a private one alone |
| PvPvE | Strangers matched into one raid | 6 (two teams of 3) | Public depot, players and AI |

A team has 3 players: you and up to 2 teammates. Two teams face each other in a session.

- The **crawler** is the safe hub. The owner controls entry (open, friends, invite). The owner owns the crawler stash and progress; a guest's loot goes to the guest's own stash. Owner can kick a guest.
- **Each location is its own session on its own server.** Move = load the new scene while the old one is up (streaming), then join the new server and drop the old one. The old server hands player data (stash, kit, mecha state, health) to the new server.
- Crawler closes 60 s after its owner leaves. A raid continues if its owner leaves. Solo is the same system with a private flag.
- Voice chat: one channel per session, 3D in raids, push-to-talk by default, mute, block player. Meta Voice SDK is for voice commands (Wit.ai), not voice chat; voice chat needs a service such as Vivox.

## Network rules

- The server decides health, loot, doors, exits and hits. Players send input only.
- Host model for the test: one player hosts, one shared raid clock.
- If the server sees a hit, it counts. Loot pickup is locked by the server to one player at a time.
- Matchmaking later: by region and ping (for example under 150 ms).

## Avatars and voice

- One adapter script set for player visuals and voice: `PlayerPlatformAdapter.cs` (`docs/reference/mecha-depot-looter-shooter/`, Unity 6000.0.66f2+, Meta Avatars SDK 40.0.1). Meta avatar load sits behind the `META_AVATARS_SDK` define; the blue capsule shows on any failure or timeout.
- Voice behind `IVoiceBackend`; the backend is not chosen yet.
- Avatars and voice never decide game state.
- Licence: none set on the script. Do not ship it in the web build; decide the licence before Unity use.

## Town law and gate kinds (rule, Dec 23, 2026 — Buffy's judgement on user Q2)

- The **town is the safe hub**. Heat, guards, warrants and shops work there as they do today. A raid never carries town heat, and there is no town law inside a raid.
- In raids, **gate kinds become map features**: timed = a door or gate that opens on the raid clock; keyed = a door that needs a key card; unstable = a hazard zone.
- The **gate-crossing job board** (B01–B10 jobs) is no longer the main loop. It stays in town as a side activity.
- Capers and Suspicion stay as they are (the scientist's heist plans, see `14-capers.md`).

## How the parts become one game (proposed mapping)

| Part | In the raid-basis game |
|---|---|
| **Mecha Depot raid** | The core loop and the main play (above) |
| **Scrapyard Circuit** | The **camp side** between raids: Junkyard (salvage parts), Garage (build and repair mecha), Arena (practice fights). Its "Scrapyard" map also becomes raid Map 2 (open, tall stacks, good for mechas). Map 3 = Warehouse block (tight rooms, good for foot players). |
| **VerdantAI** | The enemy AI brain: noise circles, senses, patrol, attack the nearest threat, mecha as bait, big AI wait at tunnel mouths. |
| **The Hinge / mad scientist** | The player's crew planner: at the Map Room he helps set the raid goal (for example "find 2 rare parts", "take the old mecha") and gives hints on zones and enemy noise. Capers stay as heist plans. |
| **Breachline layers** | Grayhaven (Modern), Neon Grid (Sci-fi), Marrowhold (Fantasy) become the **three skins of raid locations** (same 120 × 120 map plan, one skin per raid). |
| **Breachline town** | The walkable **hub town** inside/next to the crawler: shops, three currencies (1:1, 10% exchange fee), breacher shops and ranks. |
| **Heat, guards, keys, gate jobs, B01–B10** | Decided (rule above): town law stays as hub heat; gate kinds become raid map features; the gate job board stays as a town side activity. |
| **Currency** | Three currencies at 1:1 with a 10% exchange fee stay as the camp economy. |

Same engine path as `21-unified-game-and-engine-plan.md`: Three.js now, Unity later. Data and rules stay in `src/data/` and `src/game/` (see `22-data-shapes.md`).

## Keep out until fun is proven

One map only. No mech upgrades. Online play after the AI raid works. Shapes and colours only. No story text or named groups. No trading (dropping loot is enough). 4 emotes at most.

## Build order (next steps)

1. **Raid config and shapes** — defaults in `src/data/raid.ts`; raid state types in `src/game/`.
2. **One depot map in Three.js** — 120 × 120 greybox from the 12-piece kit; one player with two modes (on foot, in a mecha); storm timer; small exit and heavy exit; loot boxes; old mecha start.
3. **Noise and enemy AI** — noise circles, patrol, small/big AI tunnel rule (VerdantAI patterns).
4. **Camp and crawler** — prepare screen (kit or mecha, goal), stash, Garage; join a friend's session with a two-tab test (max 5).
5. **Modes and server switch** — solo, join a friend, PvPvE; location directory; one free-option network layer in the browser.
6. **Unity move** — the same data; adapter script; Meta avatars; Emerald AI 2025 for combat AI; CIVIL-AI-SYSTEM for the hub town crowd; Scrapyard Circuit loops. Started: see `planning/29-unity-move.md` (Unity project at `unity/Breachline`, engine-free C# port, mecha kit and roster JSON, playable raid slice, camp and hangar screens).

## Answers to the open questions (Dec 23, 2026)

1. **Player cap and teams:** two teams of 3 (6 humans per session). The chat's "pairs only" and 5-human cap are dropped.
2. **Town law and gate kinds:** decided by judgement, written above.
3. **Three layers as raid skins:** still open (user did not decide).
4. **Scrapyard Circuit role:** agreed. Junkyard → Garage → Arena is the camp side; "Scrapyard" is also raid Map 2.
