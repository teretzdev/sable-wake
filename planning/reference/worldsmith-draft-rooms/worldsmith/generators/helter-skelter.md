# Generator copy — Helter-Skelter and the Local Service

- **Part id:** `helter-skelter`
- **Kind:** ride
- **Status:** existing
- **WorldSmith generator:** `https://www.worldsmith.io/generator/content/quest`
- **Settings:** model smart (balanced where offered), "Use inspiration" / custom note on, no campaign files needed. Paste the baseline template into the custom note when the generator allows a long note; otherwise paste the prompt and attach one baseline still as a campaign file.
- **Anchor on the pad (m):** x 11, z 22
- **Size:** 10 m mast, chute from 9.2 m down to 3.2 m, one full lap of the 18.2 m ring, four stops
- **Strange scale:** A slide that is also the only road round the ring: one lap, four named stops, four shut barriers.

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

A quest built round a helter-skelter slide that runs from a 10 m tower down to the ring walkway and a full lap of the bowl, calling at four stops (carnival, fair, funhouse, gate). The walkway is shut in four places by hoardings and wrecks. Give me a four-stop quest with a token at each stop, a rival rider and a toll at the last mat.

## Output from WorldSmith

_Not generated in the browser yet. Open the generator link above, paste this prompt, generate, then copy the result here._
