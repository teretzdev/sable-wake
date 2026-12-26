# Generator copy — Big Wheel

- **Part id:** `big-wheel`
- **Kind:** ride
- **Status:** existing
- **WorldSmith generator:** `https://www.worldsmith.io/generator/content/encounter`
- **Settings:** model smart (balanced where offered), "Use inspiration" / custom note on, no campaign files needed. Paste the baseline template into the custom note when the generator allows a long note; otherwise paste the prompt and attach one baseline still as a campaign file.
- **Anchor on the pad (m):** x 37, z -40
- **Size:** 6.2 m rim in two planes, scrap cars on every other spoke, 5 m ground footprint, neon rings
- **Strange scale:** A scrap car big wheel only 6.2 m across yet taller than its booth, turning one full turn each 24 s and speeding up when clicked.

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

An encounter on a scrap-car big wheel made of scaffold A-frames and crushed car gondolas. It turns slowly and can be goaded into a fast surge. Give me a ride mishap table (d6), what a passenger sees at the top, and a prize for surviving a full fast turn.

## Output from WorldSmith

_Not generated in the browser yet. Open the generator link above, paste this prompt, generate, then copy the result here._
