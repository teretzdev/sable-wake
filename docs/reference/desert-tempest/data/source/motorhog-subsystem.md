# Motorhog Subsystem — source notes

Source: `Motorhog Subsystem - Final v1.0 (extracted text).txt` (full extracted text of the attached PDF, 53,684 characters).

License and credit (from the document): ORC License; "Plogoroid Ancestry, Stellar Ballad, CHAOSANDMAGIC ©, written by Mario Erick Barrera, art by Veronica "@voryloop" Argüello". Rules based on the Pathfinder 2e ruleset (Paizo Inc.). Keep this credit on anything published from it.

This file is a working index for WorldSmith notes. The full text stays in the `.txt` file.

## What it is

The Motorhog subsystem is a vehicle game mode: crews ride combustion-powered vehicles with weapons, bombs and turbo boosts. It has three modes:

| Mode | Shape | Key rules |
| --- | --- | --- |
| **Race** | Single-driver vehicles, ~30 ft average speed, NPC rivals equal to the number of players | Race Points (RP) = speed each turn; re-rank each round; track = 5–6 events mixing racing rounds and obstacles; obstacle DCs; bonus items (d20 table) |
| **Death Race (Death Rally)** | Team vehicles (pilot + gunners), 2+ crew; 7 zones on an elongated track; 5–10 rounds | Zone distance and DC changes; pilot actions; mounted siege weapons; uncontrolled = move back one zone; crew acts as a group; pilot acts first |
| **Demolition Arena (Demolition Derby)** | Open arena 50x50 ft min (100x100 ft on a grid) | Victory modes: Total Demolition, Battle to the Death, Skull Hunt; Repair Vehicle; NPC crew routines |

## Racing mode

- **Race Points:** add the vehicle's speed at the end of each turn; reorder by total RP each round. Ties go to the one who acted first / had higher initiative.
- **Average speed:** sum the speeds, divide by the number of vehicles, round up. A vehicle 5+ feet above average takes +1 to its piloting DC.
- **Start:** all pilots make a piloting check for initiative; first round is always a racing round.
- **Racing actions:** Accelerate, Block, Overtake Rival, Ram, Brace for Impact, Use Bonus Item (free), Navigate Obstacle.
  - Accelerate: +10 speed on crit success, +5 on success, 0 on failure, -5 on crit failure.
  - Block: target one position behind; crit +10/-10, etc.
  - Overtake Rival: target one position ahead, within 10 ft speed and 10 RP.
  - Ram: target one position ahead or behind; clumsy 2 (crit) or clumsy 1.
  - Brace for Impact: -5 speed now, +2 circumstance to the next obstacle check.
  - Navigate Obstacle: crit gives a random bonus; failure -5 speed; crit failure -10 speed.
- **Bonus items (d20):** 1–6 Speed Booster, 7–9 Caltrops, 10–12 Emergency Parachute, 13–15 Lateral Boxing Glove, 16–18 Wheel Spikes, 19 Guided Missile, 20 Arcane Orb. One bonus at a time.
- **Obstacle examples:** Mild Curve, Steep Curve, Falling Rocks, Growing Stakes, Stampede, Chasing Ghosts, Heavy Fog, Colossal Vigilant (Appearance / Observation / Climbing Down).

## Death Rally

- Crews of 2+ per vehicle; pilot first, then gunners in any order.
- **Zones (7):** same zone 15–25 ft (DC +0), 1 zone 25–55 ft (0), 2 zones 60–115 ft (+1), 3 zones 120–235 ft (+2), 4 zones 240–485 ft (+5), 5 zones 490–1000 ft (+10).
- **Pilot actions:** Engage (2 actions), Evade (2), Maintain Speed (1), Slam (1), Slow Down (1), Speed Up (1). Reckless actions: -2 circumstance penalty to act boldly. Traits: Motorhog, Steer.
- **Uncontrolled:** instead of stopping, the vehicle moves back one zone; aboard creatures are clumsy 2.
- **Start:** pilots roll initiative; the top half (rounded up) start one zone ahead.
- **Mounted siege weapons:** side-mounted fire at the same zone, front-mounted at zones ahead, rear-mounted at zones behind. Hitting a vehicle forces the pilot's save; vehicle takes full damage, crew takes half.

### Mounted siege weapons

| Weapon | Item | Price | Aim | Load | Launch |
| --- | --- | --- | --- | --- | --- |
| Spinning Pop-Shooter | 3, rare | 260 gp | 1 (up to 180°) | 2 (DC 18 Crafting/Thievery) | 2: 60-ft line, 3d6 piercing, basic Reflex, DC 5 misfire |
| Firespitter | 5, rare | 350 gp | 1 (90°) | 2 (DC 22 Crafting/Thievery) | 2: 30-ft cone, 4d6 fire, basic Reflex, DC 5 misfire |
| Whack-a-Man | 7, rare | 650 gp | 2 (up to 90°) | 3 twice (DC 21 Athletics/Crafting) | 1: 5-ft burst in 15-ft reach, 3d12 bludgeoning, basic Reflex, off-guard after |
| Zoom-Boom | 11, rare | 1,500 gp | — | 3 twice (DC 21 Athletics/Crafting) | 2: guided missile vehicle, 5d12 piercing + 5d12 fire (DC 23) |

## Combustion vehicles

- **Start Combustion Vehicle** (2 actions, manipulate): DC 5 flat check (DC 15 if broken).
- Fuel: diesel; combustion tech comes from oil- and gas-rich regions of the star sea.

| Vehicle | Level | Price | Size | Crew | Speed | AC / Fort / Hardness / HP | Extras |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Junkel Dieselrat | 3 rare | 150 gp | Large | 1 pilot + 1 passenger | 40 ft | 15 / +9 / 5 / 60 (BT 30) | Wheelie (4 actions); collision 3d8 (DC 20); fuel 300 miles |
| Junk Rocketbeettle | 5 rare | 450 gp | Huge | 1 pilot + 3 passengers | 30 ft | 18 / +12 / 8 / 70 (BT 35) | Slow Start; collision 4d8 (DC 21); mounts forward 1 medium, left 1 small, right 1 small; fuel 500 miles |
| Rampart Motored Lifter | rare | 450 gp | Huge | 1 pilot + 2 passengers | 35 ft | 19 / +13 / 8 / 70 (BT 35) | Slow Start; All-terrain; collision 4d8 (DC 21); mounts forward 1 medium, back 1 large; fuel 500 miles |

(Note: in the source text the Rampart's description paragraph repeats the Rocketbeettle's; the stat block is the Rampart's.)

## Demolition Derby

- Arena of at least 50x50 ft (100x100 ft recommended on a grid).
- Victory modes: Total Demolition (last vehicle standing), Battle to the Death (most surviving crew after a set number of rounds), Skull Hunt (hold the skull the longest in 10–20 rounds).
- Skull Hunt: touching the skull captures it; colliding with the carrier steals it; score by starting your next turn with it aboard. Repair Vehicle (2 actions, Crafting) keeps vehicles in the fight.
- Coupling rule: PCs on one team; enemy vehicles should not be more than 2 levels above or below the PCs' vehicle.

## Where it fits in DesertTempest

- **Festival / Battledream crater:** the three modes as events — Grand Race (Race), Tempest Death Rally (Death Race), Crater Skull Hunt (Demolition Arena).
- **Battledream Pit Garage:** the shop for fuel, parts, the three vehicles and the four mounted weapons.
- **Dune road (Akkoro's Oasis to Battledream):** Rustcart ambush as a Death Rally chase.
- **Colossal beast:** the Cavern Worm or a dune beast as a "Colossal Vigilant"-style obstacle.
