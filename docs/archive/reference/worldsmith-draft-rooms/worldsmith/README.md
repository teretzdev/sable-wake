# WorldSmith parts for Riverwatch Scrapring

This folder makes the level usable with [worldsmith.io](https://www.worldsmith.io/generator), the tabletop generator site (world, encounter, shop, monster, NPC, treasure, trap, puzzle, dungeon).

## What is here

- `parts.json` — the whole level as parts: id, name, kind, WorldSmith generator, anchor on the pad, size, strange-scale note, prompt and status. Format `riverwatch-worldsmith/1`.
- `generators/<part-id>.md` — a saved copy of the generator recipe for each part: the WorldSmith generator link, settings, the baseline template, the prompt, and a place for the output.
- `ATTRACTIONS.md` — the list of every attraction and everything going on in the park.
- `sessions/riverwatch-big-top-key.md` — the live WorldSmith Session output, all five scenes: "Riverwatch Scrapring: Big-Top Key, Small-Time Terror" (saved to My Creations on 2026-12-20).
- `maps/riverwatch-scrapring-klown-keep-run.png` — the live WorldSmith procgen map download: 10 numbered rooms, rooms 7, 8 and 9 round, entry stairs at room 1. `maps/README.md` lists the settings and the room links.
- `src/newLevel.js` — the new draft level: the 5 session scenes and 10 map rooms, with a crossing type for every link (planks, spring pads, funhouse tube, service chute, coaster track). Built in 3D by `src/newLevelBuild.js` on `/new-level.html`.
- `src/worldsmith.js` — the source these files are written from. `npm run worldsmith` rewrites them.

## Status and the approval rule

- `status: "existing"` — already built in the park. Do not move or replace it.
- `status: "draft-unapproved"` — the new procedural expansion (Tilted Teacup Exchange shop, Klown Keep, locked Klown Gate with its riddle, big-top key, Killer Klowns, Spiked Pits, The Bone Rattler and The Violet Comet coasters). It is added on top of the finished park in `src/expansion.js`. Nothing already built was deleted, moved or replaced. Wait for the user's approval before any of it becomes the new base.

## WorldSmith limits found

- Custom Generators are marked **COMING SOON** on worldsmith.io/pricing; there is no public API and JSON export is listed as temporarily unavailable.
- With the JASONJAMES account logged in, four outputs were generated live and saved to My Creations on worldsmith.io: The Tilted Teacup Exchange (shop), Klown Keep of the Neon Scrap Carnival (world), Junkyard Carnival Klown (monster) and The Klownlock Gate of the Showground Big Top (puzzle). Their full text is copied into `generators/exchange.md`, `generators/klown-keep.md`, `generators/killer-klowns.md` and `generators/klown-gate.md` under "Output from WorldSmith".
- The draft part `teacup-shop` uses the same shop generation, so `generators/teacup-shop.md` carries the same output: 32 parts, 5 copies with a live output from 4 WorldSmith generations, and 27 copies that still hold only their prompt. Open the link, paste the prompt, generate and send the output to be copied in. The live outputs are stored in `tools/generated-output.mjs`, so `npm run worldsmith` keeps them.

## How to use a copy

1. Open the generator link in the copy (for example `content/shop` for The Exchange).
2. Paste the prompt from the copy into "Describe your creation...".
3. Keep the tone and scale notes: things are too big, too small or in the wrong place on purpose.
4. Generate, then paste the result under "Output from WorldSmith" in the copy and save.

## Regenerate the copies

    npm run worldsmith

`npm test` checks that every part has a generator copy and that every copy has a prompt and the baseline template.
