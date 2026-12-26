# Generator copy — Showground Big Top

- **Part id:** `show-big-top`
- **Kind:** big-top
- **Status:** existing
- **WorldSmith generator:** `https://www.worldsmith.io/generator/content/encounter`
- **Settings:** model smart (balanced where offered), "Use inspiration" / custom note on, no campaign files needed. Paste the baseline template into the custom note when the generator allows a long note; otherwise paste the prompt and attach one baseline still as a campaign file.
- **Anchor on the pad (m):** x 32, z 25
- **Size:** radius 7 m, eave 4.2 m, peak 11 m; blacklight mural band, porch and ticket table
- **Strange scale:** The small show tent holds the key to the Klown Keep inside it, on a crate, under a rotating 2.3 m key.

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

An encounter inside a striped 7 m big top with a blacklight mural band and a mirror tunnel entering from one side. On a crate inside lies an oversized glowing key (2.3 m long) that opens the Klown Gate in the walled keep across the yard. Give me the scene, the trap on the crate, and what the key's teeth unlock besides the gate.

## Output from WorldSmith

_Not generated in the browser yet. Open the generator link above, paste this prompt, generate, then copy the result here._
