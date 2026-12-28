# Generator copy — The Crooked House

- **Part id:** `crooked-house`
- **Kind:** attraction
- **Status:** existing
- **WorldSmith generator:** `https://www.worldsmith.io/generator/content/dungeon`
- **Settings:** model smart (balanced where offered), "Use inspiration" / custom note on, no campaign files needed. Paste the baseline template into the custom note when the generator allows a long note; otherwise paste the prompt and attach one baseline still as a campaign file.
- **Anchor on the pad (m):** x -7, z -38
- **Size:** 16 m x 9 m plot; leaning shack of tilted floors, mirrors, wonky tower and long slide; blacklight clowns
- **Strange scale:** Every wall leans its own way; the UV klowns and cocoons are the only bright things under the black canopy.

## Baseline template (start every generation from this)

- **Theme:** A crushed-car salvage yard turned neon blacklight carnival: Mad Max scrap, Insane Clown Posse paint, no copied film art.
- **Look, day:** grit and rust under a low sun; baled cars, timber hoardings, striped canvas
- **Look, dusk:** deep violet night, blacklight lamps, unlit UV paint and neon
- **Palette:** #ff2fb4 #2ee6ff #a6ff3d #9b5bff #ffb066 #50463a
- **Scale rule:** Weird on purpose: things are too big, too small or in the wrong place. A 40 m tent over a 12.8 m pit; a 12 m klown head over a 4 m gate.
- **Graphics baseline:** files/riverwatch-junkyard-3d.webp, files/riverwatch-dusk-3d.webp, files/riverwatch-dusk-spook.webp, files/riverwatch-junkyard-plan.webp
- **Model baseline:** files/riverwatch-junkyard.glb (one 24 s loop, meshopt + webp)
- **Numbers:** The plan in src/plan.js is the single source of truth for every position and size.
- **Safety rule:** Draft parts never move or replace a part that is already built until the user approves them.

## Prompt

A funhouse dungeon that leans on purpose: tilted floors, mirrors, a wonky tower, one long slide, all painted black with neon checks and UV klown faces. Nine near-black klown figures with cyan eye pins stand in the shade. Give me four rooms, a mirror puzzle and a way out through the slide.

## Output from WorldSmith

_Not generated in the browser yet. Open the generator link above, paste this prompt, generate, then copy the result here._
