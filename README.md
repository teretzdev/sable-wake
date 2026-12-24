# Breachline

Working title. One port town in three layers: **Modern**, **Sci-fi**, and **Fantasy**. A 3D game built with Three.js, Vite, and TypeScript.

The main mode is a three-layer heist game. The villain mode, **The Marrow Saint**, adds Doctor Lazarus Marrow and his hidden lab, **the Hinge**, behind three charity fronts at 12 Foundry Row. The game starts in the Hinge Hall.

## What is in the game now

- The town with its 8 landmarks, 12 breaches (gates), three breacher shops, jobs, and ranks.
- Hinge Hall with the Room Dial, the three layer doors, the inner door to the rooms, the hidden back-door doorway, and the Room Dial Lock (sockets and phase keys).
- The Map Room and the Theatre, with storm jars, Applause, Mother's vat, and the Stitched Colossus.
- Caper 1, "The Borrowed Thunder", and Caper 2, "The Family Recipe".
- Marrow Tonic, Suspicion for each layer (0–6), charity days, and 8 back-door tags.
- Local heat per layer, patrol guards (police, security bots, town watch), chases, and a cross-zone warrant (R8).
- Day 1 starts at 30:00. The Wait button offers the next storm window or the next dusk.
- First raid slice: greybox Mecha Depot map (120 × 120 m), on foot or in a mecha, hold-E loot,
  the old mecha start, two small exits and one heavy exit (crane), storm timer, and result
  (`src/data/raid.ts`, `src/game/raid.ts`, `src/scene/raid.ts`).

Not built yet: Capers 3–6, four more monsters, enemy AI and noise in the raid, camp/crawler,
online play, and 8 of the 12 Hinge rooms.

## Run it

```bash
npm install
npm run dev
```

Open the local URL that Vite prints (default port 3000).

```bash
npm run build     # type check + static site in dist/
npm run preview   # serve the built site
```

Add `?zone=modern`, `?zone=scifi`, or `?zone=fantasy` to the URL to start in that town layer. Two tabs of the same dev server can test the hand-off through a breach (rule R12).

Add `?raid=1` to start the raid on foot, or `?raid=mecha` to start in a mecha. In a raid, hold `E` to take loot, board or leave a mecha, start the old mecha, or call an exit; `R` restarts the raid.

## Controls

- `W` `A` `S` `D` move.
- `E` use a dial, door, gate, shop, job, or vat. At the Hall back door, `E` cycles the earned back-door tags.
- `R` at the Room Dial loads the next socket resource; at the Hinge front in a layer, `R` turns that layer's phase key.
- `F` hand off at a timed gate.
- Drag to turn the camera. Wheel to zoom.
- `Esc` close an overlay.

## Layout

| Path | What lives there |
|---|---|
| `src/main.ts`, `src/style.css` | Boot, game loop, input, HUD wiring, styles. |
| `src/data/` | Typed content: the world, town, shops, jobs, palettes, the Hinge lab (`lab.ts`), and the raid config and Mecha Depot map (`raid.ts`). |
| `src/game/` | Rules: the clock and gates (`clock.ts`), and the raid rules (`raid.ts`). |
| `src/scene/` | 3D builders: town, landmarks, markers, player, textures, the Hinge Hall, the lab rooms, and the greybox raid map (`raid.ts`). |
| `src/ui/` | Overlays such as the shop and the hand-off card. |
| `public/` | Game assets that ship (models, textures, audio, fonts). See `public/README.md`. |
| `planning/` | The design files (01–19), the merge log (`18-merge-decisions.md`), and the chat index (`chats/README.md`). |
| `raw/` | Raw WorldSmith prompts and results (`raw/prompts/`, `raw/output/`). |
| `docs/` | Screenshots (`docs/screenshots/`) and look-only reference projects (`docs/reference/`). |
| `scripts/`, `research/` | Build tools and outside reference copies. |

## Planning and merge intake

- `planning/README.md` — index of the design files.
- `planning/13-evil-lab.md` — the Marrow Saint, the Hinge, rooms, cover story, mechanics.
- `planning/14-capers.md` — the six capers and side seeds.
- `planning/18-session-summary.md` — what lab steps 1–4 added (Caper 2, Marrow Tonic, Suspicion, back doors, Room Dial Lock).
- `planning/19-chat-export.md` — the WS chat export.
- `planning/12-build-plan.md` — what is built, what comes next, how to run.
- `planning/18-merge-decisions.md` — what each merged chat adds and which value wins in a clash.
- `planning/chats/README.md` — index of the chats being merged (`WS - …` and `1 - …`).
- `planning/23-raid-basis.md` — the game basis: the raid loop, rules and build order.
- `planning/27-raid-slice-handoff.md` — handoff for the first playable raid slice (built Dec 24, 2026; start it with `?raid=1` or `?raid=mecha`).

## Reference sources (Google Drive)

- Mecha Depot Looter Shooter handoff (raid rules and map shapes, used as the game basis): [folder](https://drive.google.com/drive/folders/1peRU3wtbNmF0Z5zfSkzQj-l0kaZloO35) — README, full chat export, `PlayerPlatformAdapter.cs`.
- Sablewake handoff (cyberpunk city reference): [folder](https://drive.google.com/drive/folders/1FzRSV6nScWqm1jWeQvkAh7fy1i7q3R_D) and [zip](https://drive.google.com/file/d/16kUXt8siOMGNoQcfbIvC5XAZVLOFQNdx/view).
- Local copies of both are in `docs/reference/`. The full list of Drive links is in `planning/24-resource-table.md`.

## Notes

- The current build downloads no art. Textures and signs are drawn on canvas at load.
- The game's licence is all rights reserved; see `LICENSE`. Third-party parts keep their own licences.
- The licence check for outside assets (rule W6) is still open. Do not ship an asset whose licence is unknown.
- The game name is still a working title.
