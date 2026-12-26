# Generator copy — The Klown Gate

- **Part id:** `klown-gate`
- **Kind:** door
- **Status:** draft-unapproved
- **WorldSmith generator:** `https://www.worldsmith.io/generator/content/puzzle`
- **Settings:** model smart (balanced where offered), "Use inspiration" / custom note on, no campaign files needed. Paste the baseline template into the custom note when the generator allows a long note; otherwise paste the prompt and attach one baseline still as a campaign file.
- **Anchor on the pad (m):** x -18.5, z 37.5
- **Size:** 4.0 m x 4.4 m double leaf gate, padlock, blacklit klown faces on each leaf, riddle: "I laugh without lungs, bite without hunger, and open only for the one who carries me home."
- **Strange scale:** The only locked door in the park: it opens only when its riddle is answered while carrying the 2.3 m key from under the big top; wrong answers and bad picks make the teeth trap snap.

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

A puzzle door: a 4 m double gate with neon trim, teeth along the inside and a blacklit klown face on each leaf, held by a big yellow padlock. It needs the oversized key from the crate under the Showground Big Top. Give me the lock's riddle, a way to pick it badly, and what the gate does when a key holder clicks it a second time.

## Output from WorldSmith

_Generated in worldsmith.io — Puzzle Generator (balanced model), account JASONJAMES. Saved to My Creations in the site._

### The Klownlock Gate of the Showground Big Top
*A neon carnival gate that laughs when it bites*

**Intro Text.** Under the blacklight glare of the midway, you find the gate: a towering double door of warped metal, edged in buzzing neon and lined inside with wicked teeth. Two painted klown faces leer from the leaves, their mouths stretched around a yellow padlock big enough to anchor a chain. Faded letters above it read: 'NO FREE ENTRY, NO FREE EXIT, NO FUN WITHOUT A KEY.' A speaker hidden somewhere inside crackles once, then whispers in a sing-song voice: 'Riddle me in, riddle me out, sugar.'

**Description.** A 4-meter-tall double gate stands at the edge of the Showground, its edges traced in flickering neon trim and its inner teeth glinting like chrome fangs under blacklight. Each leaf bears a broad, grinning klown face painted in reactive dye that seems to grin wider whenever a living creature approaches. The gate is secured by a massive yellow padlock that can only be opened with the oversized key hidden in the crate beneath the Showground Big Top. The lock is protected by a riddle and a crude fail-safe: tampering with it without the proper key can still work, but the gate punishes incompetence in a very theatrical way.

**Reward for solving.** Opening the gate reveals a stash compartment built into the threshold containing a neon-circus cache worth 300 gp total (junk jewelry, bottled fuel, and a sealed ticket tin), plus one uncommon magic trinket of the DM's choice themed to the carnival. The oversized key is reusable, and any creature that solves the lock can later use the gate's second-click feature to trigger the gate's hidden mechanism.

**Hints**
1. DC 10 Intelligence (Investigation): The padlock is oversized on purpose; it is meant for a key larger than normal, not a conventional thieves' tools approach.
2. DC 12 Wisdom (Perception): Faint scuff marks and a trail of glittery grease lead from beneath the Big Top toward the gate, suggesting the key is stored nearby.
3. DC 13 Intelligence (Arcana) or (Religion): The lock seems enchanted to respond theatrically to the correct key and to react violently to tampering.
4. DC 15 Charisma (Performance): The mechanism seems to enjoy being addressed like a stage prop; speaking the riddle's answer aloud may coax it into opening briefly.
5. DC 15 Dexterity (Thieves' Tools): The tumblers are simple enough to defeat, but the lock is trapped with a spring-bite mechanism that will trigger if forced carelessly.

**Solution**
1. The lock opens normally with the oversized key found in the crate beneath the Showground Big Top. Inserting the correct key and turning it requires one action.
2. To learn the riddle, a creature within 10 feet can make a DC 13 Intelligence (Investigation) check to notice faint embossed words around the padlock shackle: 'I laugh without lungs, bite without hunger, and open only for the one who carries me home.'
3. The riddle's answer is 'the key' or, more specifically, 'the oversized key from the crate under the Big Top.' The lock is not meant to be guessed to unlock it physically, but speaking the answer aloud can allow a DC 14 Charisma (Performance or Persuasion) check to "please" the lock-spirit; on a success, the lock emits a delighted honk and unlocks for 1 minute as though keyed correctly. Optional flavor, not required.
4. A creature without the key can attempt to pick the lock badly: thieves' tools and a DC 22 Dexterity check. On a success the lock opens, but the mechanism is damaged: the first time the gate is closed again, it jams and cannot be relocked without the oversized key or a DC 17 Intelligence (Tinker's Tools) or Dexterity (Thieves' Tools) check taking 10 minutes.
5. If a creature possessing the oversized key turns it once, the gate opens normally. If that same key holder clicks the key a second time while it remains in the lock, the gate performs its hidden carnival routine: both leaves snap inward in a sudden, spring-loaded flourish, the inner teeth lock into a barred position, and the klown faces blast a shrill honking laugh. The gate closes and seals itself for 10 minutes, impossible to open by nonmagical means from either side. Creatures within 10 feet must succeed on a DC 14 Dexterity saving throw or take 2d6 piercing damage from snapping teeth and be pushed 5 feet away. The noise carries 300 feet and may attract attention. After 10 minutes it opens again with the key as normal.
6. If the party finds the oversized key in the crate, the lock is straightforward; the riddle still explains the gate's magical behavior.
7. The interior teeth and blacklight faces are an old carnival security system built to punish thieves, mock trespassers, and trap prey long enough for the show to "find" them.

**Failure Consequence.** Failed attempts to pick or force the lock badly trigger the gate's teeth-trap. Each failed thieves' tools attempt by 5 or more deals 2d6 piercing damage to the creature making the attempt, and that creature must succeed on a DC 13 Constitution saving throw or have disadvantage on the next ability check to interact with the gate before the end of its next turn, due to panic, blood loss, or the gate's relentless honking. Using the wrong object as a key or jamming the mechanism locks the gate down for 1 minute and sounds a loud klaxon; each creature within 15 feet must succeed on a DC 13 Dexterity saving throw or be startled, losing reactions until the start of its next turn. Repeated abuse may draw hostile attention from anyone patrolling the Showground.
