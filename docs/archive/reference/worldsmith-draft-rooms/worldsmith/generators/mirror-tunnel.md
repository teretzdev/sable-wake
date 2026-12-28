# Generator copy — Mirror Tunnel

- **Part id:** `mirror-tunnel`
- **Kind:** attraction
- **Status:** existing
- **WorldSmith generator:** `https://www.worldsmith.io/generator/content/dungeon`
- **Settings:** model smart (balanced where offered), "Use inspiration" / custom note on, no campaign files needed. Paste the baseline template into the custom note when the generator allows a long note; otherwise paste the prompt and attach one baseline still as a campaign file.
- **Anchor on the pad (m):** x 25.2, z 16.55
- **Size:** two bent bays, 7.5 m run, 2.9 m wide, 2.5 m tall, mirror walls and neon rings
- **Strange scale:** A mirror walk that bends the wrong way and is the only straight line the funhouse allows; a ride camera follows it into the big top.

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

Design a short crooked mirror-tunnel dungeon: four bays of leaning mirrors, pink UV strips on the glass and cyan neon frames, ending inside a striped big top. It is also a ride path. Give me three mirror encounters, one riddle about reflections, and a treasure behind the glass.

## Output from WorldSmith

_Not generated in the browser yet. Open the generator link above, paste this prompt, generate, then copy the result here._
