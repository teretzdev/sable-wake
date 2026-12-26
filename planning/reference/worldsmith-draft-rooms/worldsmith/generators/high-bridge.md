# Generator copy — The High Bridge

- **Part id:** `high-bridge`
- **Kind:** attraction
- **Status:** existing
- **WorldSmith generator:** `https://www.worldsmith.io/generator/content/puzzle`
- **Settings:** model smart (balanced where offered), "Use inspiration" / custom note on, no campaign files needed. Paste the baseline template into the custom note when the generator allows a long note; otherwise paste the prompt and attach one baseline still as a campaign file.
- **Anchor on the pad (m):** x 7.25, z -38.75
- **Size:** 17.5 m span, deck 5.4 m up, 2 m wide, crooked kink, neon underside
- **Strange scale:** A crooked plank bridge over the gate road that forces a kink in the middle, linking the Crooked House to the Camp.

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

A puzzle set on a 17.5 m crooked plank bridge 5.4 m over a road in a junkyard carnival. One bay is loose, one rail is a UV trap, and something hangs under the kink. Give me a crossing puzzle with three clues painted on the boards and a consequence for the wrong step.

## Output from WorldSmith

_Not generated in the browser yet. Open the generator link above, paste this prompt, generate, then copy the result here._
