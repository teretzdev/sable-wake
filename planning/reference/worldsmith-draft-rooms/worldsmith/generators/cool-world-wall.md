# Generator copy — The Cool World Wall

- **Part id:** `cool-world-wall`
- **Kind:** attraction
- **Status:** existing
- **WorldSmith generator:** `https://www.worldsmith.io/generator/content/story`
- **Settings:** model smart (balanced where offered), "Use inspiration" / custom note on, no campaign files needed. Paste the baseline template into the custom note when the generator allows a long note; otherwise paste the prompt and attach one baseline still as a campaign file.
- **Anchor on the pad (m):** x -1, z -53
- **Size:** 6.4 m x 5.2 m painted backlot front, 9 m checkerboard floor, three doodle cards
- **Strange scale:** Flat cartoon ink in a 3D scrapyard: a city front with a heavy black outline and a 9 m checkerboard floor.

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

Write a story encounter at a 6.4 m painted backlot flat in flat neon ink with a heavy black outline, standing at a junkyard gate. It reads COOL WORLD / DOODLES ONLY. A checkerboard floor and three doodle cards surround it. Give me the gatekeeper, the rules of the cartoon side, and what happens if a real person steps on the checkerboard.

## Output from WorldSmith

_Not generated in the browser yet. Open the generator link above, paste this prompt, generate, then copy the result here._
