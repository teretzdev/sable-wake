# Generator copy — The Killer Klowns

- **Part id:** `killer-klowns`
- **Kind:** monster
- **Status:** draft-unapproved
- **WorldSmith generator:** `https://www.worldsmith.io/generator/content/monster`
- **Settings:** model smart (balanced where offered), "Use inspiration" / custom note on, no campaign files needed. Paste the baseline template into the custom note when the generator allows a long note; otherwise paste the prompt and attach one baseline still as a campaign file.
- **Anchor on the pad (m):** x -18.5, z 43
- **Size:** 6 gaunt figures, 14–17 ft tall (4.27–5.18 m), pink/orange/cyan/lime hats, cleavers and mallets
- **Strange scale:** Six towering Junkyard Carnival Klowns, gaunt and 14–17 ft tall, swaying in place behind the keep walls; hit or break the lime warden head and each klown makes a DC 13 Wisdom save or panics for a minute, running for the nearest exit.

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

Create a monster family: six killer klowns guarding a walled pen in a junkyard carnival. Each is 4.4 to 5.3 m tall, with a bone-white UV face, hollow sockets, cyan eye pins, a pink/orange/cyan/lime hat, striped suit, and either a cleaver or a mallet. They sway and stomp in place. Give me a stat block for the Cleaver and the Mallet, a pack tactic, and a morale rule if their warden head is smashed.

## Output from WorldSmith

_Generated in worldsmith.io — Monster Generator (balanced model), account JASONJAMES. Saved to My Creations in the site._

### Junkyard Carnival Klown
*Huge Humanoid (klown), Chaotic evil • Neon Pen Wardens*

**Description.** A towering carnival klown with a UV-white face, black socket hollows, cyan pin-lights for eyes, a riotous hat, and a striped suit hung over long, whiplike limbs. It carries either a cleaver or a mallet and constantly sways in place, like a puppet trying to remember how gravity works.

**Lore.** Six Junkyard Carnival Klowns prowl the rusted midway of a collapsed amusement park, guarding a walled pen of stolen scrap, captives, and whatever the carnival's warped machinery has deemed "prize stock." They are gaunt, towering things of painted menace, each standing 14 to 17 feet tall and swaying in place as if their joints are tuned to an unheard beat. Their bone-white faces glow under ultraviolet light, their hollow sockets ringed by cyan eye pins that glitter like misplaced buttons. Each wears a violently colored hat—pink, orange, cyan, or lime—and a striped suit stitched from banners, seat covers, and caution tape. One hand bears a cleaver; another grips a dented mallet that looks stolen from a funhouse demolition crew. Their behavior is unnerving in its patience: they stomp, rock, and grin while waiting for intruders to get close enough to be "welcomed" into the pen.

**Hit Points** 85 (10d10 + 30) · **Armor Class** 16 (natural armor) · **Speed** 30 ft.

**Skills** athletics (+6), intimidation (+1), perception (+3)
**Languages** understands Common and one other language of its warden; can't speak except in honking squeals and warped laughter
**Damage Resistances** fire · **Damage Immunities** poison · **Damage Vulnerabilities** radiant
**Senses** Darkvision 60 ft., Passive Perception 13
**Challenge** 4 (1,100 XP)

**Features**
- *Swaying Menace:* Advantage on saving throws against being knocked prone or forcibly moved. While not incapacitated, difficult terrain made of junk, rubble, or wreckage doesn't cost extra movement.
- *Blacklight Grin:* A creature within 10 feet that starts its turn there must succeed on a DC 13 Wisdom saving throw or have disadvantage on the next attack roll it makes before the start of its next turn.
- *Pack Tactic:* Advantage on an attack roll against a creature if at least one allied Junkyard Carnival Klown is within 5 feet of the creature and the ally isn't incapacitated. When two or more allied klowns are within 10 feet of the same enemy, the enemy has disadvantage on opportunity attacks made against one of those klowns during that round, as the group's stamping misdirection overwhelms its footing.
- *Warden Morale:* If the warden head of the Junkyard Carnival pen is smashed or destroyed, each klown that can see or hear the wreckage must succeed on a DC 13 Wisdom saving throw or become panicked for 1 minute. A panicked klown must use its action each turn to move toward the nearest exit or, if no exit is available, to attack the nearest non-klown creature with reckless abandon. It can repeat the save at the end of each of its turns.

**Actions**
- *Multiattack:* Two attacks, choosing between Cleaver or Mallet.
- *Cleaver:* Melee Weapon Attack: +6 to hit, reach 10 ft., one target. Hit: 11 (2d6 + 4) slashing damage. A creature must succeed on a DC 14 Strength saving throw or be pushed 5 feet and knocked off balance, granting advantage on the next attack against it before the end of the klown's next turn.
- *Mallet:* Melee Weapon Attack: +6 to hit, reach 10 ft., one target. Hit: 10 (1d12 + 4) bludgeoning damage. A Large or smaller target must succeed on a DC 14 Constitution saving throw or be dazed until the start of its next turn (can't take reactions, speed reduced by 10 feet).
- *Staggering Stomp (Recharge 5–6):* Each creature of its choice within 10 feet makes a DC 14 Dexterity saving throw, taking 14 (4d6) thunder damage on a failure, or half on a success. On a failure it also can't take reactions until the start of its next turn.

**Reactions**
- *Hook the Laugh:* When a creature within 10 feet misses the klown with a melee attack, the klown can move up to 5 feet without provoking opportunity attacks.

**Loot**
- *Cyan Eye Pin (x2):* Tiny glass-and-metal pin, faintly luminous under blacklight. Wearing it adds 1d4 to one Intimidation check per long rest.
- *Striped Carnival Scrap:* Bundle of stitched cloth, reflective tape, and bright synthetic dye; useful for costumes, disguises, or ugly banners.
- *Rust-Crushed Mallet Head:* Brutal improvised hammerhead patched with salvage plates. Mounted as a trophy, grants advantage on one check to frighten or cow junkyard workers or scavengers.
