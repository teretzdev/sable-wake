# WorldSmith procgen map — Riverwatch Scrapring run

Saved from worldsmith.io/generator/content/maps (logged in as JASONJAMES) on
2026-12-20 with the Download button (PNG). The map title on the site was still
"Untitled Map"; the file is named after the session it serves.

- `riverwatch-scrapring-klown-keep-run.png` — 1228 x 1780 px, the live map output.

## Settings used on worldsmith.io

| Setting | Value |
| --- | --- |
| Layout Preset | Sprawling |
| Room Size | Medium (5-9) |
| Number of Rooms | Large (10) |
| Chaos | Loose |
| Corridor Intensity | Long |
| Circular Chance | Many |
| Show Room Numbers | on |

## Shape of the map

Ten numbered rooms. Room 1 has the entry stairs. Rooms 1, 2, 3, 4, 5, 6 and 10
are square; rooms 7, 8 and 9 are round.

| Room | Shape | Joined to | Notes |
| --- | --- | --- | --- |
| 1 | square | 2, 3 | entry stairs at the bottom; north gate |
| 2 | square | 1, 4, 5 | hub for the dark tents |
| 3 | square | 1, 6, 7 | central room; the fighting bowl |
| 4 | square | 2, 8 | on the way up to the big top |
| 5 | square | 2 | dead end; the Tilted Teacup Exchange |
| 6 | square | 3 | dead end; the spiked pits |
| 7 | round | 3, 9, 10 | the Klownlock Gate |
| 8 | round | 4 | dead end; the Showground Big Top and the key |
| 9 | round | 7 | dead end; the Keep exit chute back to the midway |
| 10 | square | 7 | dead end; the Klown Keep and the lime warden head |

The room positions and the route through them are stored in `src/newLevel.js`
and drawn over this PNG on `/new-level.html`.
