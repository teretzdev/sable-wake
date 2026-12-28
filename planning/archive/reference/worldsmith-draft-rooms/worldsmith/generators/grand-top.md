# Generator copy — The Grand Top

- **Part id:** `grand-top`
- **Kind:** big-top
- **Status:** existing
- **WorldSmith generator:** `https://www.worldsmith.io/generator/content/world`
- **Settings:** model smart (balanced where offered), "Use inspiration" / custom note on, no campaign files needed. Paste the baseline template into the custom note when the generator allows a long note; otherwise paste the prompt and attach one baseline still as a campaign file.
- **Anchor on the pad (m):** x 7, z -16
- **Size:** eave radius 20.6 m, eave 19.6 m, peak 40 m, 8 masts, mirrored orb at 24.5 m
- **Strange scale:** The tent roof is wider than the whole settlement and twice as tall as any other tent; the bowl it covers is tiny under it.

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

Write the lore of the Grand Top: a single vortex-print tent 40 m tall and 41 m wide built over a small fighting pit in a junkyard. Its lining is blacklit neon spirals with an eye at the peak. A mirrored orb hangs on a cable over the sand, ringed by three turning neon hoops. The roof turns once every 24 seconds. Who raised it, what does the eye watch, and why does the tent turn?

## Output from WorldSmith

_Not generated in the browser yet. Open the generator link above, paste this prompt, generate, then copy the result here._
