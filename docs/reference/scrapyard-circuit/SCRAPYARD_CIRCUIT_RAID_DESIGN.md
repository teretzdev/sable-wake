# Scrapyard Circuit — Game and Raid Design

Version 0.2 — standalone design. No link to any earlier project.

## 1. The game

**Scavenge parts. Build a mech. Win the arena.**

You are a salvage pilot. Every run you make is for one goal: get parts for your mech so you can fight in the Fighting Arena.
The arena pays scrap and prizes. The prizes let you reach higher leagues and deeper maps. The loop never stops.

The game has three loops, and they feed one ladder:

- **Junkyard loop (gather).** Low risk. Scavenge junk for scrap, fuel, and common parts.
- **Raid loop (contest).** High risk, player against rival raiders in the single-player build. (Player-against-player raids are a possible later mode and need network play.) Find cards, open loot rooms, and exfil with rare and epic parts and blueprints.
- **Arena loop (prove).** Fight your built mech. Earn scrap, parts, and the next league.

```
Junkyard  ->  scrap, fuel, common parts
                    |
                    v
              Garage: build the mech
                    |
        +-----------+-----------+
        |                       |
        v                       v
      RAID  -> rare parts,   ARENA -> scrap, prizes,
     cards, blueprints     higher leagues
        |                       |
        +-----------+-----------+
                    v
          stronger mech, deeper maps
```

One more rule holds the game together: **the pilot fights on foot in the junkyard and the raids. The pilot fights in a mech in the arena.** Both use the same shooting and health rules, scaled up for the mech.

## 2. The mech

A mech has 6 part slots. It cannot enter the arena until all 6 are filled.

| Slot | Gives |
|---|---|
| Chassis | Armor and health |
| Core | Energy for mech abilities |
| Legs | Speed and jump |
| Arms | Melee damage and stability |
| Weapon L | Left weapon damage and range |
| Weapon R | Right weapon damage and range |

### 2.1 Part tiers and rating

| Tier | Rating per part |
|---|---|
| Common | 2 |
| Uncommon | 3 |
| Rare | 5 |
| Epic | 8 |

**Mech rating** is the sum of all 6 parts. Starter mech: all Common parts, rating 12.

| League | Minimum rating |
|---|---|
| Junkyard Bouts | 0 |
| Circuit | 18 |
| Prime Circuit | 28 |
| Championship | 40 |

### 2.2 Where parts come from

- **Junkyard:** Common and Uncommon parts, and a small Rare chance from wreck nodes (section 3.1).
- **Raids:** Uncommon to Epic parts. Blueprints drop in raids and in arena prizes.
- **Arena prizes:** Junkyard Bouts gives a Common or Uncommon part (60% Common, 40% Uncommon). Circuit gives a Rare part. Prime Circuit and Championship give an Epic part. The first Championship win also gives Champion's Chassis (section 5.7).
- **Blueprints:** unlock Rare and Epic parts for crafting in the garage (Rare 250 scrap, Epic 500 scrap). A blueprint unlocks only when you exfil with it.

### 2.3 Upkeep

- **Fuel:** 1 fuel cell opens 1 raid or 1 arena fight. Overdrive adds 1 fuel cell to an arena fight (section 5.1). Junkyard nodes drop fuel cells. Trader stalls sell them (section 4.2).
- **Repairs:** a lost arena match wrecks your mech. Repair costs scrap by league: 60, 120, 220, or 350 (section 5.8). A repair kit covers one repair instead. Parts are never lost.
- **Scrap:** the currency. Junkyard junk breaks into scrap. Scrap pays for repairs, crafting, trader purchases, and wagers.

## 3. Loop 1: The Junkyard

The Junkyard is the starter location. It is always open, costs nothing, and has no locked doors or vaults.

- **Run time:** 10 minutes.
- **Layout:** 6 sections. Sections 1–3 hold common junk. Sections 4–5 hold deep junk. Section 6 holds 7 deep nodes and the wreck node, the best scrap in the yard. Each section holds 8 junk nodes.
- **The crusher:** a giant crusher sweeps section 1 to section 6, then repeats. It reaches each section every 90 seconds. A horn and lights warn 10 seconds before each slam. The slam lasts 3 seconds. If you stand on the section pad at the slam, you go down and lose your haul.
- **Scavengers:** 2 rival scavengers (goblins and raiders) spawn in each section from 3 to 6 (8 in total). They contest the best nodes. Fight them, or wait them out. They have 60 HP and move at 3 m/s. At 2 m, they deal 10 damage per second.
- **Pilot:** 100 HP and 5 m/s. You carry a placeholder pistol with unlimited ammo: 20 damage, 2 shots per second, 30 m, no reload. Raids use a loadout (section 7.5).
- **Salvage:** hold a junk node for 2.5 seconds. A junk node fills 2 carry slots. The wreck node fills 4. Releasing F or moving more than 0.5 m cancels the hold. If free slots are too few, «Bag full» shows and you take nothing. Base bag: 8 slots.
- **Exit:** the truck at the gate. Hold 5 seconds to leave. You can leave any time. A 60-second warning shows on the HUD. At 10:00 the gate closes and you lose your haul.
- **Back at the garage:** junk breaks into scrap automatically. Parts, fuel cells, and repair kits go to your stash.

### 3.1 Junkyard junk table

All numbers are starting points. Tune with playtests.

**Common node (sections 1–3)**

| Result | Chance |
|---|---|
| 100–200 scrap | 55% |
| Common part | 20% |
| 1 fuel cell | 20% |
| Any key card | 5% |

**Deep node (sections 4–5)**

| Result | Chance |
|---|---|
| 200–350 scrap | 45% |
| Uncommon part | 25% |
| 2 fuel cells | 20% |
| Repair kit | 5% |
| Any key card | 5% |

**Wreck node (section 6)**

| Result | Chance |
|---|---|
| 300–500 scrap | 37% |
| Uncommon part | 35% |
| Rare part | 8% |
| 2 fuel cells | 20% |

Why the junkyard matters: it is the only safe income in the game. It pays for repairs after a lost arena fight. It pays the fuel for the next arena fight and raid. A player who is broke can always earn their way back.

## 4. Loop 2: The Raid

A raid is 18 minutes. You drop in on foot, loot, fight other players, and leave by exfil.

- **Entry cost:** 1 fuel cell.
- **Goal:** parts for the mech, plus cards and blueprints.
- **Risk:** everything you carry is lost on death or on the final timer.

### 4.1 Raid flow

| Time | Event |
|---|---|
| 00:00 | Drop in. The briefing shows the room list, not the exact spots. |
| 00:00–03:00 | Loot side rooms. Find key cards. |
| 03:00 | Standard exfil opens. |
| Any time | A player with a matching card can open a vault early. The primary vault alarm fires at once. |
| 12:00 | Hot exfil unlocks. The clock warns: 6 minutes left. |
| 15:00 | Standard exfil closes. |
| 16:00 | Last call. All players hear it. |
| 18:00 | Raid ends. Players still inside lose their haul. |

Map traits and one raid variant change these times. Cyberpunk City opens the hot exfil at 10:00. Goblin Town keeps the standard exfil open 01:30–16:00. Klown Funhouse closes the standard and quiet exfils at 06:00 and opens the hot exfil. Variant 3 opens the hot exfil only at 15:00. See sections 4.4, 4.5, and 6.

### 4.2 Room types

| Room | Lock | Announcement | Loot |
|---|---|---|---|
| Primary vault | Primary Vault Card + 20-second hold | Yes: global alarm + 30-second map marker | Best loot on the map |
| Secondary vault | Secondary Vault Card + 5-second hold | No | Medium parts and gear |
| Armory | Armory Card + 8-second hold | No | Personal weapons, ammo, armor, attachments |
| Motor pool | Motor Pool Card + 15-second hold | No | Heavy mech parts |
| Side rooms | Open, or 3–5 second break | No | Low loot, small card chance |

**Primary vault**

- Hardest room on the map. Needs a Primary Vault Card and a 20-second hold.
- The hold is quiet. No alarm while the door opens.
- When the door opens, every player gets an alarm. A map marker shows for 30 seconds.
- The alarm names the vault zone, not the player. The opener stays a free target, not a marked one.
- Loot spawns when the door opens. Nobody can grab it before.
- The door stays open. Loot is first come, first served.
- Give the vault two exits where the map allows. A single door turns the opener into a trapped player.
- The opener gets a head start of about 15 seconds before the first rusher can reach the door. Enemies spawn at least 50 m from the primary vault door: 50 m takes about 17 seconds at 3 m/s and about 12 seconds at 4 m/s. Section 4.4 places the spawns after the vault roll.

**Secondary vault**

- Easy room. Needs a Secondary Vault Card and a 5-second hold.
- No announcement. This is the quiet option.
- Medium loot. Good safety net for a solo or cautious player.

**Armory**

- Needs an Armory Card and an 8-second hold. No announcement.
- Holds personal weapons, ammo, armor, and attachments for the on-foot fight.
- This is the "tool up" room. A player who opens it first has better guns for the vault rush.
- Can drop more cards.

**Motor pool**

- Needs a Motor Pool Card and a 15-second hold. No announcement.
- Heavy mech parts: chassis, legs, arms, cores, mech weapons.
- Heavy parts fill many carry slots and slow the player down. This is the greedy choice.
- Can drop more cards.

**Side rooms**

Each side room rolls one type at equal odds: 5 types, 20% each. Some types need a short hold to break in. Hold F, like a door.

| Room | To enter | Contents | Card or blueprint chance |
|---|---|---|---|
| Tool shed | Break 3 s | 100–250 scrap, 1 common gear, 40% repair kit | 10% Armory Card |
| Fuel store | Open | 2 fuel cells, 50–100 scrap | 15% Motor Pool Card |
| Supply cache | Break 3 s | 1 Ammo C, 1 medkit (C 70%, U 30%), 1 common weapon (Pistol 50%, SMG 50%) | 15% Secondary Vault Card |
| Office safe | Break 5 s | 150–350 scrap | 25% any card (4 types equal), 5% blueprint (Rare 75%, Epic 25%) |
| Trader stall | Open. Press F | Cards, fuel cells, and gear for sale | None |

- **Common gear roll** (tool sheds and crates): Armor Plate C 50%; otherwise Scope C, Suppressor C, or Grip C at equal odds.
- **Trader stall.** A counter box, a keeper box, and a sign. The stall takes carried scrap only (scrap in your bag).
  - Stock per stall: 1 of each card (Armory 100, Motor Pool 150, Secondary Vault 250, Primary Vault 500), 2 fuel cells (250 each), and 1 of each gear item: Armor Plate C 100, Armor Plate U 200, Shield Belt R 350, Medkit C 100, Ammo C 50, Scope C 80.
  - Bought items go to the bag with normal slot rules (card 1, gear 1, fuel cell 1). No space: «Bag full» and no scrap is taken. Short on scrap: «Need [price] scrap». Sold-out items grey out.

**Loose containers.** 10 crates per map at fixed spots. Each crate holds 30–80 scrap, 30% Ammo C, 15% common gear, and a 3% chance of any card.

### 4.3 Key cards

- A key card is a loot item with one use. One card opens one door.
- A card is used when its door opens.
- Cards drop in raid loot and junkyard nodes, or come from your stash before the raid.
- Cards are not tied to one fixed room. Any matching door on any map works.
- When you carry a matching card, its door pings on your map.
- A card found in raid pings its door as soon as you pick it up.
- An unused card goes back to your stash when you exfil.
- A card you carry and die with is lost. Bring one only if you will risk it.
- Bring-in cap: 2 cards per raid.

| Card | Where it drops | Risk |
|---|---|---|
| Primary Vault Card | Rare. Primary vault, office safe | High. The alarm marks you as the opener |
| Secondary Vault Card | Common. Supply cache, armory, loose loot | Low. Quiet room |
| Armory Card | Common. Tool shed, armory, office safe | Low |
| Motor Pool Card | Uncommon. Fuel store, motor pool, office safe | Medium. Heavy haul |

Trader stalls sell all 4 card types (section 4.2). Loose crates have a 3% chance of any card.

### 4.4 Vault and room assignment

- Each map has a pool of 10 to 20 candidate spots. Spots are tagged by what they can hold (vault, armory, motor pool, side room). Most spots hold more than one type.
- At mission start, before players drop in, the mission manager rolls the room list:
  - 1 primary vault spot
  - 1 secondary vault spot (different spot)
  - 1–2 armories
  - 1–2 motor pools
  - 2–4 side rooms
- The two vault spots are picked so the vaults are not next to each other.
- The briefing shows the room list present, not the exact spots.
- A card carried in pings its door. Found cards ping on pickup. Side rooms show on the map when you get near them.
- Loot is rolled per room after the rooms are placed.
- Enemy spawns: after the primary vault spot is picked, enemies spawn at the map points farthest from its door. No spawn is closer than 50 m to that door (Step 7).

**Map spot pools**

Vaults and side rooms can go in any spot. The armory and motor pool columns show how many spots allow each type.

| Map | Candidate spots | Armory spots | Motor pool spots |
|---|---|---|---|
| Mecha Depot | 12 | 8 | 6 |
| Raiders Base | 14 | 10 | 7 |
| Cyberpunk City | 18 | 12 | 9 |
| Mad Scientist's Lab | 12 | 8 | 6 |
| Goblin Town | 14 | 10 | 6 |
| Dungeon | 16 | 11 | 8 |
| Klown Funhouse | 10 | 7 | 5 |

**Raid variants.** Roll at mission start, 1 in 6 raids. 5 in 6 raids have no variant. The briefing adds one line: «Variant: …».

- **Variant 1: 2 armories, 0 motor pools.**
- **Variant 2: 2 secondary vaults.** All three vaults are at least 40 m apart. Side rooms: 1–3.
- **Variant 3: 2 motor pools.** The hot exfil opens only at 15:00 and ignores the vault alarm. Variant 3 wins over every map trait: on that raid the hot exfil opens only at 15:00.

Keep the primary vault in every raid. It is the main event.

**Example roll.** Raid 4471, Mecha Depot:

- Primary vault: spot 7 (crane bay).
- Secondary vault: spot 12 (office).
- Armory: spot 3.
- Motor pool: spot 9.
- Side rooms: 1 (tool shed), 5 (supply cache), 11 (office safe).

### 4.5 Exfil rules

Every map has 3 exfil points. Each map rolls their types and spots at mission start. All 3 exfil types are in the first raid build (Phase B, Step 9).

| Exfil | Open | Channel | Note |
|---|---|---|---|
| Standard | 03:00 to 15:00 | 10 s | Middle of the map |
| Quiet | All raid | 15 s | Far from vault spots. No ping. For solo, quiet runs |
| Hot | Opens when the primary vault opens, or at 12:00 | 10 s | Near the vault area. Shows a 10-second map ping when a player starts to exfil |

- Stay inside the zone and hold for the full channel time.
- Leaving the zone or taking damage restarts the hold.
- On finish, you leave with everything you carry.

Map traits change the exfil times: Cyberpunk City opens the hot exfil at 10:00. Goblin Town keeps the standard exfil open 01:30–16:00. Klown Funhouse closes the standard and quiet exfils at 06:00 and opens the hot exfil. Variant 3 opens the hot exfil only at 15:00. Variant 3 wins over the map traits: on that raid the hot exfil opens only at 15:00. See sections 4.4 and 6.

## 5. Loop 3: The Arena

The arena is the payoff. You bring the mech you built and fight a rival pilot's mech.

The arena stays against rival pilots only. It has no player-against-player matches.

- **Entry:** 1 fuel cell (2 with overdrive) and a mech rating at or above the league minimum. All 6 slots filled.
- **Match:** one fight, 1v1, 3:00 clock. First mech down loses.
- **Win:** take the prize for that league.
- **Lose:** no prize. The mech is wrecked and needs a repair before it can fight or raid again: the league's scrap cost, or 1 repair kit.
- **Wager:** stake scrap before the fight: 50, 100, 200, or 500, by league (section 5.7). The stake is taken at fight load. Win and get back 2× the wager with the prize (100 staked → 200 back). Lose and the stake is gone, and the repair cost still applies. Draw and the stake comes back.

### 5.1 Match rules and win condition

- One mech against one rival mech. No respawns. No healing.
- **Win condition:** reduce the rival mech to 0 health.
- **Clock:** 3:00. If time runs out, the mech with the higher health percent wins.
- **Tie:** a draw. No prize, no repair cost.
- Arena health, energy, and speed come from the parts:

| Part | Common | Uncommon | Rare | Epic |
|---|---|---|---|---|
| Chassis: health | 1,000 | 1,250 | 1,600 | 2,000 |
| Core: energy | 60 | 80 | 110 | 150 |
| Legs: speed | 5 m/s | 6 m/s | 7 m/s | 8 m/s |
| Arms: punch damage | 40 | 60 | 90 | 130 |

- **Energy:** fuels movement actions. It regenerates at 10 per second after 1.5 seconds with no use.
- **Overdrive (optional):** load 1 fuel cell before the fight. Press R for a 4-second overdrive: +40% fire rate, +25% speed, and no heat gain. One use per match. Leave it out of the first build.

### 5.2 Controls

| Action | Input | Notes |
|---|---|---|
| Move | W A S D | The legs steer the mech. |
| Aim | Mouse | The upper body turns to face the aim point. |
| Fire Weapon L | Left mouse button | Left weapon only. |
| Fire Weapon R | Right mouse button | Right weapon only. Both guns can fire at once. |
| Melee punch | E | 4 m range, 1.5 s cooldown, knocks the rival back. |
| Jump | Space | Costs 15 energy. 1.6 m jump height (8 m/s up, gravity −20 m/s²). Clears low cover, not catwalks. |
| Dash | Left Shift | Costs 20 energy, 1.2 s cooldown. A quick burst in the move direction. |
| Overdrive | R | Needs a loaded fuel cell. |

Gamepad: left stick moves, right stick aims, triggers fire, A jumps, B dashes, X punches.

### 5.3 Weapon behavior

- Each weapon has damage, fire rate, range, and heat. There is no ammo.
- **Heat is the limit.** Each shot adds heat. Heat cools at 10 per second after 1.2 seconds without firing.
- At 100% heat, the weapon overheats and locks. It unlocks when heat falls to 40%. Cooling during a lock is 20 per second.
- The two weapons are independent. One can be locked while the other still fires.
- Part tier multiplies damage: Common ×1.0, Uncommon ×1.2, Rare ×1.45, Epic ×1.8.

| Weapon | Base damage | Rate | Range | Heat per shot | Role |
|---|---|---|---|---|---|
| Machine Gun | 12 | 8/s | 25 m | 3 | Fast stream, small spread. Heats after about 4 seconds of fire |
| Autocannon | 30 | 2/s | 45 m | 9 | Steady all-round gun |
| Scatter Cannon | 18 × 5 pellets | 0.8/s | 15 m | 22 | Strong at point blank. No hit past 15 m |
| Plasma Repeater | 45 | 1.2/s | 35 m | 15 | Mid-range ball at 45 m/s. Vanishes at 35 m |
| Rocket Pod | 80 + 4 m splash | 0.5/s | 60 m | 25 | Slow rocket at 25 m/s. 80 within 2 m, 40 from 2 to 4 m. No self damage |
| Rail Cannon | 180 | 0.4/s | 90 m | 40 | 1.2 s charge with an aim line. Shots pass catwalk floors and 1 m cover; stop at mechs, 4 m pillars, and the ground. Dash or jump cancels. 2.5 s between shots |

### 5.4 Rival pilots

A rival is three things: a mech build, a fighting style, and a skill level for the league.

| Style | Wants to be at | Typical guns | Behavior | Weakness |
|---|---|---|---|---|
| Brawler | 0–12 m | Scatter Cannon + Machine Gun | Runs in, punches. Never strafes or dodges. Same as Rustfang (Step 2) | Must cross open ground |
| Skirmisher | 25–35 m | Plasma Repeater + Machine Gun | Holds 30 m and circles left or right. Backs off under 20 m, dashes away under 12 m | Weak at point blank |
| Bombardier | 35–50 m | Rocket Pod + Autocannon | Holds 40 m and fires rockets from 20 m or more. Moves to the nearest pillar while a gun cools | Slow rockets are easy to dodge |
| Sniper | 55–75 m | Rail Cannon + Autocannon | Takes a spot with a 50 m sight line or more. Charges the rail only with sight. Backs off under 25 m | Poor at close range |

Each rival checks these steps about 5 times a second:

1. **Check distance.** Compare the distance to the player with its best weapon range and its style range.
2. **Pick a move.** Come closer, hold, or back off. It also strafes sideways and changes direction every 1.5–3 seconds. Brawlers are the exception: they run straight in and never strafe.
3. **Check line of sight.** Fire only when the player is visible, in range, and the gun is not locked.
4. **Watch heat.** Stop firing at its league's heat limit. Back off or take cover while guns cool.
5. **React to danger.** When the player fires a heavy shot (rail charge, rockets) or gets close, it jumps or dashes after a short reaction delay. Only Prime Circuit and Championship rivals dodge heavy shots (skill table).
6. **Punch.** If the player is within 4 m, it punches when the cooldown is ready.

Skill changes with the league:

| League | Reaction delay | Aim error | Heat care | Cover and tricks |
|---|---|---|---|---|
| Junkyard Bouts | 0.8 s | ±8° | Stops only at overheat | Fights in the open |
| Circuit | 0.55 s | ±4° | Stops at 85% | Uses the nearest pillar while cooling |
| Prime Circuit | 0.35 s | ±2° | Stops at 80%, dodges heavy shots | Flanks and keeps cover |
| Championship | 0.25 s | ±1° | Stops at 75%, baits your overheat | Predicts your dash, uses overdrive once at 50% HP |

- Dodge heavy shot: when a rail aim line points at it or a rocket is within 15 m, jump or dash sideways after the reaction delay. Cost 20 energy.
- Bait overheat: when the player's fired gun is at 80 heat or more, close to 20 m and hold fire until the lock starts.
- Predict dash: during a player dash, aim at the player's position plus velocity × 0.3 s.

Example rivals:

| Rival | League | Style | Build |
|---|---|---|---|
| Rustfang | Junkyard Bouts | Brawler | All Common. Machine Gun + Scatter Cannon. Rating 12 |
| Volt Hound | Circuit | Skirmisher | All Uncommon. Plasma Repeater + Machine Gun. Rating 18 |
| Longspur | Prime Circuit | Sniper | All Rare. Rail Cannon + Autocannon. Rating 30 |
| Big Mama | Championship | Bombardier | All Epic. Rocket Pod + Plasma Repeater. Rating 48 |

### 5.5 Arena layout

- One octagonal pit, about 70 m across.
- 4 cover pillars and 2 side catwalks, 5 m high, reached by ramps. The center is open.
- Cover blocks line of sight. Ramps reach the catwalks. Jump clears low cover, not the catwalks.
- Hazards (steam vents, moving crushers) are a later addition per league. Not in the first build.

### 5.6 Example match

**Setup.** Circuit league, both rating 18.

- **Player mech, all-Uncommon build:** health 1,250, energy 80. Weapon L: Autocannon (36 damage, 2 per second, 45 m). Weapon R: Scatter Cannon (22 per pellet, 5 pellets, 15 m). Punch 60. The player plans to close in.
- **Rival: Volt Hound, Skirmisher, all-Uncommon:** health 1,250. Plasma Repeater (54, 1.2 per second, 35 m) + Machine Gun (14, 8 per second, 25 m). It wants to hold about 30 m.
- Spawn points are 56 m apart.

| Time | Player HP | Rival HP | What happens |
|---|---|---|---|
| 0:00 | 1,250 | 1,250 | Spawn at opposite ends. Volt Hound moves to 35 m and strafes right. |
| 0:03 | 1,250 | 1,178 | Player fires the autocannon: 2 hits, 72. Player autocannon heat 18. |
| 0:06 | 1,196 | 1,142 | Volt Hound lands one plasma hit (54). Player lands one autocannon hit (36). |
| 0:10 | 1,196 | 1,142 | Player pushes to 15 m. Volt Hound dashes back to 28 m (energy 80 → 60). |
| 0:13 | 1,196 | 1,034 | Player leads the strafe and lands 3 autocannon hits (108). Player autocannon heat 54. |
| 0:16 | 1,142 | 1,034 | Volt Hound lands one plasma hit (54). |
| 0:20 | 1,142 | 946 | Player reaches 11 m and fires the scatter cannon: 4 of 5 pellets land (88). |
| 0:24 | 1,142 | 946 | Volt Hound dashes behind pillar B (energy 60 → 40). Both sides' guns are hot, so both cool. |
| 0:29 | 1,058 | 946 | Volt Hound takes the left ramp to the catwalk and lands 6 machine gun hits (84). |
| 0:34 | 1,004 | 838 | Player's autocannon is cool: 3 hits (108). Volt Hound answers with a plasma hit (54). |
| 0:40 | 948 | 838 | Player moves to 25 m. Volt Hound lands 4 machine gun hits (56). Player breaks sight behind a pillar. Both cool. |
| 0:48 | 948 | 838 | Player takes the ramp to the catwalk. Volt Hound's plasma is at 60% heat, so it stops firing and backs along the catwalk. |
| 0:52 | 948 | 656 | Player dashes in and fires both guns: scatter 5 of 5 (110) and autocannon 2 hits (72). |
| 0:56 | 948 | 568 | Volt Hound jumps off the catwalk and misses its plasma shot. Player lands 4 scatter pellets (88). |
| 1:02 | 894 | 496 | Volt Hound lands a plasma hit (54). Player lands 2 autocannon hits (72). |
| 1:10 | 840 | 460 | Strafe exchange at 32 m: one plasma hit (54) and one autocannon hit (36). |
| 1:18 | 840 | 460 | Volt Hound's plasma passes 60% heat. It stops firing and dashes back. Player closes. |
| 1:24 | 840 | 300 | Player fires both guns at 12 m: scatter 4 pellets (88) and autocannon 2 hits (72). |
| 1:30 | 716 | 300 | Volt Hound cools, then lands one plasma hit (54) and 5 machine gun hits (70). |
| 1:35 | 716 | 198 | Player's scatter cannon is near overheat: one last scatter (3 pellets, 66) and one autocannon hit (36). |
| 1:40 | 606 | 198 | Volt Hound's last push: plasma hit (54) and 4 machine gun hits (56). |
| 1:44 | 606 | 96 | Player dashes in and fires both guns: scatter 3 pellets (66) and autocannon 1 hit (36). |
| 1:47 | 606 | 24 | Player lands 2 autocannon hits (72). |
| 1:49 | 552 | 24 | Volt Hound fires plasma at 90% heat and hits (54). The next shot pushes its plasma to 100% and locks the gun. |
| 1:50 | 552 | 0 | Player steps in and punches (60). Volt Hound reaches 0. Player wins. |

**What the match shows:**

- Volt Hound led 948 to 838 at 0:40 by holding range and using the catwalk.
- The player won by closing in: in the last minute, the scatter cannon did most of the damage.
- Volt Hound lost because it kept firing plasma at high heat and locked its own gun at 1:49. A Prime Circuit pilot would have stopped at 80% heat.
- The fight lasted 1:50 and left the player at 552 of 1,250 health (44%). That is a close match for two builds of the same rating.

**After the match:** win in the Circuit league. Prize roll: 520 scrap, one Rare part (Rare Legs), no blueprint. No repair cost. The player fits the Rare legs and moves toward rating 28 for the Prime Circuit.

### 5.7 League prizes

| League | Min rating | Prize: scrap | Prize: part | Blueprint chance | Wager |
|---|---|---|---|---|---|
| Junkyard Bouts | 0 | 150–300 | 1 Common or Uncommon part (60% / 40%) | 5% | 50 |
| Circuit | 18 | 400–700 | 1 Rare part | 15% | 100 |
| Prime Circuit | 28 | 900–1,500 | 1 Epic part | 35% | 200 |
| Championship | 40 | 2,000–3,000 | 1 Epic part, plus a unique part on first win | 60% | 500 |

- Part kind: Chassis, Core, Legs, Arms, or mech weapon at equal odds (20% each). A mech weapon part rolls a random family of the 6.
- Blueprint tier: Rare in Junkyard Bouts and Circuit; Epic in Prime Circuit and Championship.
- Champion's Chassis: Epic Chassis, rating 8, health 2,200. First Championship win only (save flag). Later wins give the normal prize.
- Wager: stake the league value or none. The stake is taken at fight load. A win pays back 2× the wager with the prize.

### 5.8 Repair cost

| League fought | Repair cost |
|---|---|
| Junkyard Bouts | 60 scrap |
| Circuit | 120 scrap |
| Prime Circuit | 220 scrap |
| Championship | 350 scrap |

Repair is the main scrap sink. It sends players back to the junkyard after a loss. A repair kit covers the repair instead of scrap. The repair button uses 1 kit if you hold one; otherwise it takes the league's scrap cost.

## 6. Mission areas

| Area | Loop | Role | Floor | Enemies | Trait |
|---|---|---|---|---|---|
| The Junkyard | Junkyard | Starter gather loop | — | Rival scavengers | None |
| Mecha Depot | Raid | Starter map and garage | 90 × 90 m | 6 raiders | None |
| Raiders Base | Raid | Mid map | 90 × 90 m | 8 raiders, 4 turrets | Fortified: 2 armories always (0 motor pools in variant 1) |
| Cyberpunk City | Raid | High-risk map | 120 × 90 m | 10 raiders, 2 turrets | Crowded: vaults at least 30 m apart; hot exfil opens at 10:00 |
| Mad Scientist's Lab | Raid | Rare-part map | 90 × 90 m | 4 raiders, 4 creatures | Rare parts: the secondary vault main roll is always a Rare mech part |
| Goblin Town | Raid | Low-risk trade map | 90 × 90 m | 10 goblins | Low risk: standard exfil 01:30–16:00; 2 side rooms are trader stalls |
| Dungeon | Raid | Deep boss map | 90 × 120 m | 6 creatures, 1 boss | Boss: boss in the primary vault room; container locked until it dies |
| Klown Playground + Funhouse | Raid | Event map | 90 × 90 m | 6 klowns | Twist: at 06:00 the standard and quiet exfils close and the hot exfil opens |
| Fighting Arena | Arena | The payoff | 70 m pit | Rival mechs | None |

- Raid maps hold 10–18 spots (section 4.4), 3 exfil candidate spots, and 10 loose crates.
- Exfil types per map: hot = the candidate nearest the primary vault; quiet = the farthest from the vaults; standard = the third.
- Vaults are at least 40 m apart. Cyberpunk City uses 30 m (its trait).

### 6.1 Enemy stats

| Enemy | HP | Speed | Attack | Notes |
|---|---|---|---|---|
| Raider | 60 | 3 m/s | 10 damage per second at 2 m | — |
| Goblin | 60 | 3 m/s | 10 damage per second at 2 m | — |
| Klown | 60 | 4 m/s | 10 damage per second at 2 m | Chases from raid start |
| Creature | 90 | 4 m/s | 10 damage per second at 2 m | — |
| Turret | 40 | Turns 90°/s | 10 damage every 0.8 s, range 20 m, line of sight | Box 1.5 × 1.5 × 1.5 on a post at a fixed spot. Player weapons destroy it. 4 on Raiders Base, 2 on Cyberpunk City |
| Boss (Dungeon) | 500 | 4 m/s | 20 damage at 3 m every 1.5 s | No gun. Chases from raid start. Spawns in the primary vault room when its door opens. The vault container shows «Locked» and opens only when the boss dies |

**Alert rule.** Raiders, goblins, creatures, and klowns stand still until they see the pilot (25 m, clear line of sight) or hear a gunshot (25 m). Klowns and the boss chase from raid start. Turrets always use their 20 m line of sight. A suppressor lowers the hearing range (section 7.6).

## 7. Loot and carry

### 7.1 Item types and carry slots

| Type | Slots | Examples |
|---|---|---|
| Personal weapon | 2 | Pistol, SMG, Shotgun, Assault Rifle, Marksman Rifle, Rail Rifle, Plasma Cutter, Siege Hammer |
| Gear | 1 | Ammo C, Medkit, Grenade, Shield Belt; armor or attachment found in a raid |
| Key card | 1 | All 4 card types |
| Blueprint | 1 | Rare or Epic mech part unlock |
| Light mech part | 2 | Arms, core |
| Heavy mech part | 2–3 | Mech weapon 2, legs 3, chassis 3 |
| Fuel cell | 1 | Run token |
| Scrap | 0 | Currency, collected on pickup |
| Junkyard junk | 2–4 | Junk node 2, wreck node 4 |

- Base backpack: 8 slots. Backpack rigs add 2 to 4 slots (C +2, U +3, R +4). The pilot has 100 HP on foot.
- Heavy mech parts slow the player by 8% each. Speed is 5 m/s × 0.92 per heavy part carried: 1 heavy 4.6 m/s, 2 heavy 4.23 m/s, 3 heavy 3.89 m/s.
- Start of raid: pick a loadout in the Garage: Weapon (1), Attachment (0–1, fitted to that weapon), Armor (1, worn), Rig (0–1, worn), up to 2 cards, and a Bring list from the stash (Ammo C, Medkit C/U, Grenade U, Shield Belt R). Worn armor and rig and a fitted attachment do not fill bag slots. Cards and brought items must fit the bag at start (8 + rig bonus − items). A raid needs a weapon. Without one, the raid button says «Pick a weapon». Default loadout: Pistol C + Armor Plate C when owned.
- Raids only. The Junkyard keeps its unlimited placeholder pistol and takes no loadout.
- At raid load, all loadout and brought items leave the stash and become carried or equipped. On exfil they return to the stash. On death they are lost.

### 7.2 Tiers

Common (C), Uncommon (U), Rare (R), Epic (E). Mech parts, armor, rigs, and attachments come in tiers. Personal weapons and gear items have the fixed tiers in sections 7.5 and 7.6. Blueprints are Rare or Epic.

### 7.3 Item pools

- **Personal weapons:** Pistol C, SMG C, Shotgun U, Assault Rifle U, Marksman Rifle R, Rail Rifle R, Plasma Cutter E, Siege Hammer E.
- **Gear:** Armor Plate C/U/R/E, Backpack Rig C/U/R, Scope / Suppressor / Grip C/U/R, Ammo C, Medkit C/U, Grenade U, Shield Belt R.
- **Mech parts:** Arms C/U/R/E, Legs C/U/R/E, Core C/U/R/E, Chassis C/U/R/E, Mech Weapon C/U/R/E. Six mech weapon families: Machine Gun, Scatter Cannon, Autocannon, Plasma Repeater, Rocket Pod, Rail Cannon.
- **Fuel cells:** C. Run token. Pays for one raid or one arena fight. Overdrive costs 1 extra cell.
- **Repair kit:** stash item. It covers one mech repair instead of scrap (section 5.8).
- **Blueprints:** unlock a Rare or Epic mech part for crafting. A blueprint unlocks only on exfil. Craft cost: Rare 250 scrap, Epic 500 scrap. Uncommon parts need no blueprint and cost 200 scrap. Blueprint tiers: Rare 50% / Epic 50% from the primary vault top item; Rare 75% / Epic 25% from an office safe; arena blueprints are Rare in Junkyard Bouts and Circuit, Epic in Prime Circuit and Championship.
- **Scrap:** currency.

### 7.4 Room loot tables

**Primary vault** — best loot on the map.

Top item, 1 roll:

| Item | Chance |
|---|---|
| Blueprint (Rare 50%, Epic 50%) | 30% |
| Epic Core or Chassis | 35% |
| Epic personal weapon (Plasma Cutter or Siege Hammer, equal odds) | 20% |
| Primary Vault Card (spare) | 15% |

Bonus roll, 2 rolls:

| Item | Chance |
|---|---|
| Rare mech part | 30% |
| Rare personal weapon | 25% |
| Rare gear | 15% |
| Primary Vault Card | 5% |
| Secondary Vault Card | 10% |
| Scrap | 15% |

Scrap: 300–600.

**Secondary vault**

Main roll, 1 roll:

| Item | Chance |
|---|---|
| Rare mech part | 35% |
| Rare personal weapon | 30% |
| Rare gear | 20% |
| Secondary Vault Card | 15% |

Fill roll, 2 rolls:

| Item | Chance |
|---|---|
| Uncommon gear | 30% |
| Uncommon weapon | 25% |
| Fuel cell | 15% |
| Secondary Vault Card | 10% |
| Scrap | 20% |

Scrap: 150–300.

On Mad Scientist's Lab, the main roll is always a Rare mech part (map trait, section 6).

**Armory**

- 2 weapons (50%) or 3 weapons (50%). Each weapon: Pistol 20%, SMG 25%, Shotgun 20%, Assault Rifle 25%, Marksman Rifle 8%, Rail Rifle 2%.
- 2 Ammo C.
- 1 armor plate: C 60%, U 30%, R 10%.
- 1 attachment (Scope, Suppressor, or Grip at equal odds): C 50%, U 40%, R 10%.
- 1 card roll: Armory Card 60%, Secondary Vault Card 30%, Motor Pool Card 10%.
- Scrap: 50–100.

**Motor pool**

- 2 mech part rolls: U 55%, R 40%, E 5%. Kind: legs, arms, core, chassis, or mech weapon at equal odds (20% each). A mech weapon part rolls one of the 6 families at random.
- 1 fuel cell, guaranteed.
- 1 card roll: Motor Pool Card 50%, Armory Card 30%, Secondary Vault Card 20%.
- Scrap: 50–150.

**Side rooms and loose crates.** Side room types, contents, and trader prices are in section 4.2. Each map has 10 loose crates (section 4.2).

### 7.5 Personal weapons (on foot)

These weapons work in raids only. The Junkyard keeps a placeholder pistol with unlimited ammo. Each personal weapon has a fixed tier; there is no tier multiplier.

| Weapon | Tier | Damage | Rate | Range | Magazine | Notes |
|---|---|---|---|---|---|---|
| Pistol | C | 20 | 2/s | 30 m | 12 | None |
| SMG | C | 12 | 8/s | 20 m | 30 | 4° spread |
| Shotgun | U | 8 × 5 pellets | 0.9/s | 12 m | 6 | 9° cone |
| Assault Rifle | U | 16 | 6/s | 35 m | 30 | 2° spread |
| Marksman Rifle | R | 55 | 1.2/s | 60 m | 10 | None |
| Rail Rifle | R | 120 | 0.35/s | 80 m | 5 | 1.0 s charge with aim line; shots pass 1 m cover and catwalk floors; dash or jump cancels |
| Plasma Cutter | E | 70 | 1.0/s | 30 m | 12 | Ball at 40 m/s |
| Siege Hammer | E | 180 | 0.7/s | 3 m | — | Melee, no ammo |

- Reserve: 3 magazines at raid start. Reload takes 1.5 s when the magazine is empty, or press Q. With 0 reserve the weapon does not fire.
- Ammo C adds 2 magazines. Bring it in, or pick it up and use it at once.
- Scope, Grip, and Suppressor fit one weapon (section 7.6).

### 7.6 Attachments and gear

**Attachments.** Fit one per weapon in the Garage.

| Attachment | C | U | R |
|---|---|---|---|
| Scope | range +20% | range +35% | range +50% |
| Grip | fire rate +10% | fire rate +15% | fire rate +20% |
| Suppressor | gunfire heard within 15 m | 10 m | 5 m |

Without a suppressor, gunfire is heard within 25 m.

**Gear effects**

| Item | Slots | Effect |
|---|---|---|
| Armor Plate C / U / R / E | worn | Max HP 125 / 150 / 180 / 220 (base 100) |
| Backpack Rig C / U / R | worn | +2 / +3 / +4 bag slots (base 8) |
| Scope / Grip / Suppressor C / U / R | fitted to a weapon | See the attachment table |
| Ammo C | 1 | +2 magazines (brought in, or picked up and used at once) |
| Medkit C / U | 1 | H: 2 s hold, heal 50 / 100 HP, 1 use |
| Grenade U | 1 | T: throw at 20 m/s, 3 s fuse, 120 damage in 4 m to enemies and turrets |
| Shield Belt R | 1 | Active while in the bag: 50 shield HP, takes damage before health, recharges after 6 s without damage |

- Medkit: taking damage cancels the hold and the medkit is not used.
- Grenade: no self damage.
- Shield belt: with 0 shield, the next hit takes health.
- Armor Plate: +25 / +50 / +80 / +120 HP. New Game adds Pistol C and Armor Plate C to the stash.

## 8. Loss and persistence

| Event | Result |
|---|---|
| Exfil | Carried items, unused cards, and scrap go to the stash. Blueprints unlock. |
| Raid death or timer at 18:00 | Carried items and cards are lost. The stash is not touched. |
| Before raid | Pick loadout and up to 2 cards. Spend 1 fuel cell to enter. |
| Before arena fight | Spend 1 fuel cell (2 with overdrive). The mech must not be wrecked, and the rating must meet the league minimum. An optional wager of 50–500 scrap is taken at fight load. |
| Junkyard exit | Junk breaks into scrap. Parts, fuel cells, and repair kits go to the stash. |
| Junkyard death or gate close | The haul is lost. No stash items are lost. |
| Arena loss | No prize. The wager stake is lost. Pay the repair cost (or use 1 repair kit) before the mech can fight or raid again. |
| Arena draw | No prize and no repair cost. A wager stake comes back. |
| Stash | Parts, gear, cards, fuel cells, repair kits, scrap, and blueprints stay between runs. |
| Quit (Esc to menu or window close) | Same as loss: a raid or junkyard run loses the haul; an arena quit counts as a loss (mech wrecked, wager lost). |

## 9. Unity prototype build order (from scratch)

Build the game in three phases. Each phase ends in a playable loop.

### Phase A — The spine (Junkyard → Garage → Arena)

This is the first playable build. It proves the reason to play: get parts, build the mech, win the arena.

Build it in four steps. Use placeholder boxes only. Do not start the next step until the tests of the current step pass.

**Setup common to all steps**

- Unity 6 or 2022 LTS, 3D template. Build every object from Unity primitive cubes and capsules. Use no final art, no animation, and no terrain.
- One material per role: floor grey, player blue, rival red, junk yellow, crusher orange, scavenger green, cover dark grey.
- Part tier colors: Common grey, Uncommon green, Rare blue, Epic purple.
- Three scenes: Garage, Arena, Junkyard. One `GameState` object holds the save and carries it across scenes.
- Save file: JSON at `Application.persistentDataPath/save.json`. Write on every change. Load on boot. If the file is bad, start a new save.
- Save version: the save has a version field, `saveVersion: 1`. A save with a missing or unknown version starts a new save.
- `PartDefinition` ScriptableObject fields: id, name, slot, tier, rating, damage, fire rate, range, heat per shot.
- UI: TextMeshPro. Input: the Input System package. Lock the cursor in the Arena and Junkyard scenes. Esc unlocks it.
- Pause menu: Esc opens it in the Garage, Arena, Junkyard, and Raid. It shows Resume, Restart (runs only), Main menu, and Quit. Quit follows the quit rule in section 8.
- Test keys, allowed in Steps 1–3 only: F1 adds one Uncommon part. F2 adds 100 scrap. F3 adds 1 fuel cell. F4 sets rival HP to 50 (Arena). F5 sets the clock to 10 s (Arena). F6 makes you take no damage (Arena) or sets the run clock to 8 s (Junkyard).

---

### Step 1 — Parts and the garage

**Goal:** one box mech built from 6 parts, with a rating that changes when parts change, saved to disk.

**What to build**

1. **Slots and tiers.** A slot list: Chassis, Core, Legs, Arms, WeaponL, WeaponR. A tier list: Common, Uncommon, Rare, Epic.
2. **Part assets.** Make 24 `PartDefinition` assets: Chassis, Core, Legs, and Arms at 4 tiers each, plus two weapons (Machine Gun, Scatter Cannon) at 4 tiers each. No other weapon families yet.
3. **Stat rules.** A mech reads its health from the chassis, energy from the core, speed from the legs, and punch damage from the arms. Weapon damage is the base value times the tier multiplier. Rating is the sum of the 6 part ratings.
4. **Box mech.** Build a mech from 6 cubes in the Garage scene: chassis 2 × 1.5 × 1.5 on two leg boxes 0.4 × 1.5 × 0.4, two arm boxes 0.4 × 0.8 × 0.4 on the sides, a core cube 0.6 on top, and one weapon box 0.3 × 0.3 × 1.5 on each arm. Tint each box by its part tier. Rebuild the boxes each time a part changes.
5. **Garage screen.** Camera at (0, 3, −8) looks at the mech. Show the rating, scrap, fuel cells, and repair kits. Show 6 slot buttons. Click a slot to list owned parts for that slot. Click a part to equip it. Show two league buttons that are not wired yet: Junkyard Bouts and Circuit.
6. **Stash and save.** Store owned parts, equipped parts, scrap, fuel cells, repair kits, and a wrecked flag. Save on every change. Add a New Game button.
7. **Starter save.** All 6 Common parts equipped (Chassis, Core, Legs, Arms, Machine Gun, Scatter Cannon). Rating 12. 2 fuel cells. 0 scrap. 0 repair kits. Not wrecked.

**Numbers**

| Tier | Rating | Health (chassis) | Energy (core) | Speed (legs) | Punch (arms) | Weapon damage |
|---|---|---|---|---|---|---|
| Common | 2 | 1,000 | 60 | 5 m/s | 40 | ×1.0 |
| Uncommon | 3 | 1,250 | 80 | 6 m/s | 60 | ×1.2 |
| Rare | 5 | 1,600 | 110 | 7 m/s | 90 | ×1.45 |
| Epic | 8 | 2,000 | 150 | 8 m/s | 130 | ×1.8 |

- Base weapon damage: Machine Gun 12 per shot. Scatter Cannon 18 per pellet, 5 pellets.
- Rating = sum of 6 parts. Starter: 6 × 2 = 12. All Uncommon: 18. All Rare: 30. All Epic: 48.

**How to test**

1. Start a new game. Check: 6 Common boxes show, rating is 12, fuel is 2.
2. Open the WeaponL slot list. Check: only Machine Gun and Scatter Cannon parts appear, not a chassis.
3. Press F1 to add an Uncommon part. Equip it in its matching slot. Check: rating rises by 1 (Common 2 → Uncommon 3), the box turns green, and the stat changes.
4. Press F1 until you own 6 Uncommon parts. Equip all six. Check: rating is 18.
5. Exit Play and enter Play again. Check: parts, equipped slots, and rating are the same as before.
6. Press New Game. Check: back to the starter mech, rating 12, 2 fuel cells, 0 scrap.

---

### Step 2 — One Junkyard Bouts arena fight

**Goal:** one 1v1 fight against Rustfang in the Junkyard Bouts league. It must have a win, a loss, a draw, a prize, and a repair cost.

**What to build**

1. **Arena boxes.** Floor 80 × 1 × 80 at y = −0.5. Four pillars 4 × 8 × 4 at (±15, 4, ±15). Two catwalks 12 × 0.5 × 5 at y = 5, x = ±30, each with a ramp 14 long tilted to reach 5 m. Boundary walls 2 m high. Spawns at (−28, 1.7, 0) for the player and (28, 1.7, 0) for Rustfang. One directional light.
2. **Player mech.** Blue boxes on a CharacterController: radius 1.2, height 3. Third-person camera that orbits with the mouse. The mech turns to the camera yaw. Shots start from the camera center and hit the first thing under the crosshair. WASD moves relative to the camera.
3. **Controls.** WASD move, mouse aim, LMB fires Weapon L, RMB fires Weapon R, E punches, Space jumps, Left Shift dashes. No overdrive in Phase A.
4. **Movement.** Move speed comes from the legs. Jump is 8 m/s up with gravity −20 m/s² and costs 15 energy. Dash covers 8 m in 0.2 s, costs 20 energy, and has a 1.2 s cooldown. Energy regenerates 10 per second after 1.5 s without a dash or jump.
5. **Weapons.** Both are hitscan rays with no ammo. Draw each ray as a thin line for 0.05 s. A shot can only hit the other mech.
   - Machine Gun: 12 damage, 8 shots per second, 25 m, 3° spread, 3 heat per shot.
   - Scatter Cannon: 5 rays × 18 damage, 0.8 shots per second, 15 m, 10° cone, 22 heat per shot.
6. **Heat.** One heat value per gun. Cool 10 per second after 1.2 s without firing. At 100 the gun locks and OVERHEAT shows. It unlocks at 40, cooling at 20 per second while locked, so a full lock lasts 3 s.
7. **Punch.** 4 m range, 40 damage (Common arms), 1.5 s cooldown, pushes the target 3 m.
8. **Rustfang.** Red boxes, all Common, Brawler, Junkyard Bouts skill. HP 1,000, speed 5 m/s. Same Machine Gun, Scatter Cannon, and punch as the player. Every 0.2 s it picks an action: run at the player when farther than 4 m. Fire the Scatter Cannon at 15 m or less. Fire the Machine Gun at 25 m or less. Punch at 4 m or less when ready. It needs line of sight to fire. Start its firing 0.8 s after the fight begins. Add ±8° aim error to each shot. It never strafes, never dodges, never uses cover, and stops firing only on overheat.
9. **Match rules.** 3:00 clock. A mech at 0 HP loses. At 0:00 the higher health percent wins. Equal health is a draw. No healing. At 0 HP the mech is wrecked.
10. **Entry and result.** The Garage «Junkyard Bouts» button needs 1 fuel cell and an unwrecked mech. Take the fuel when the Arena loads. Win: roll 150–300 scrap and 1 part (60% Common, 40% Uncommon, random slot). No blueprints in Phase A. Lose: set wrecked, no prize. Draw: no prize, no wreck. After a 3 s result screen, return to the Garage.
11. **HUD.** Player HP bar, rival HP bar, clock, one heat bar per gun, energy bar, and labels for OVERHEAT, WIN, LOSE, and DRAW.

**How to test**

1. Entry. Click Junkyard Bouts: fuel drops by 1 and the Arena loads. With 0 fuel the button says «Need 1 fuel cell». With a wrecked mech it says «Mech is wrecked».
2. Movement. Time a 25 m walk at 5 m/s (about 5 s). Jump onto a 1.5 m box (jump height is 1.6 m, so a 2 m box is too high). Dash and check: about 8 m covered, energy 60 → 40. Energy at 0 blocks dash and jump. Regen starts 1.5 s after the last action.
3. Machine Gun heat. Hold LMB and count shots. The 34th shot (about 4.25 s) locks the gun. OVERHEAT shows. LMB does nothing. RMB still fires. The gun unlocks 3 s later at 40 heat.
4. Range. At 5 m all 5 scatter pellets can land (90 damage). At 20 m a scatter shot does 0 damage.
5. Punch. At 4 m it deals 40 and pushes Rustfang about 3 m. A second press within 1.5 s does nothing.
6. Rival. Rustfang runs straight in. It opens fire at 25 m, at 15 m, and punches at 4 m. A pillar between you stops its fire. It keeps firing until a gun overheats.
7. Win. Press F4 (rival HP 50) and kill it. Check: WIN screen, +150–300 scrap, +1 part in the stash, fuel stays spent, not wrecked.
8. Lose. Let Rustfang kill you (F6 off). Check: LOSE screen, wrecked, no prize, and the Garage blocks the arena. Pay 60 scrap: wrecked clears and scrap drops by 60.
9. Draw. Press F5 (clock 10 s) with both at full HP. Check: DRAW, no prize, no wreck. Then run the clock down with the player at higher HP: the player wins.
10. Play two full fights with no hook keys. Check: the fight can be won and lost fairly.

---

### Step 3 — The junkyard run

**Goal:** one 10-minute first-person salvage run with junk nodes, the crusher, scavengers, the exit truck, and a payout into the stash.

**What to build**

1. **Junkyard boxes.** Ground 170 × 1 × 40 with outer walls. The gate and truck sit at x = 0. Six sections at x = 10, 35, 60, 85, 110, 135. Each section has a colored floor pad and a number sign. Sections 1–3 are common, 4–5 are deep, 6 is the wreck section.
2. **Player on foot.** Blue capsule on a CharacterController: radius 0.4, height 1.8, eye height 1.6. First-person camera. WASD moves, mouse looks, Space jumps. Health 100. Placeholder pistol: LMB, 20 damage, 2 shots per second, 30 m, no ammo limit. No sprint, no reload.
3. **Junk nodes.** 8 per section, each a 1.4 × 1 × 1.4 yellow box on the section pad. In section 6, one wreck node is a 3 × 2 × 3 orange box, plus 7 deep nodes. All nodes are rebuilt each run.
4. **Salvage.** Look at a node and hold F for 2.5 s with a progress bar. Releasing F or moving more than 0.5 m cancels it. A node fills 2 carry slots. The wreck node fills 4. The box disappears when taken. If free slots are too few, show «Bag full» and take nothing.
5. **Carry.** 8 slots. Show 8 slot pips on the HUD.
6. **Node rolls.** Roll when the node is salvaged. Card results become +50 scrap in Phase A because cards do not exist yet.
7. **Scavengers.** 2 green capsules per section in sections 3–6 (8 in total). HP 60, speed 3 m/s. They run straight at the player. At 2 m they hit for 10 damage once per second. Three pistol hits kill one. At 0 player HP the haul is lost and the Garage loads.
8. **Crusher.** One orange box 8 × 6 × 8 that hovers at y = 10 over the active section and slams down. It moves through sections 1 → 6 in order, then repeats. Each section takes 90 s: 10 s of horn and flashing light, then a 3 s slam. If the player is on that section pad at the slam, the run ends and the haul is lost. Scavengers are not hurt.
9. **Timer and exit.** A 10:00 run clock. Show a 60 s warning on the HUD. At 10:00 the gate closes and the haul is lost. The exit is a 4 × 4 × 4 trigger at the truck. Stay in it and hold 5 s with a progress bar. Leaving resets the hold. On finish, the Garage loads with a payout summary.
10. **Payout.** Each taken node is converted by its rolled result. Add scrap, fuel cells, repair kits, and parts to the stash. Clear the bag.

**Numbers**

| Node | Rolls |
|---|---|
| Common (sections 1–3) | 100–200 scrap 55%, Common part 20%, 1 fuel cell 20%, +50 scrap 5% (card slot) |
| Deep (sections 4–5) | 200–350 scrap 45%, Uncommon part 20%, 1 fuel cell 25%, repair kit 5%, +50 scrap 5% (card slot) |
| Wreck (section 6) | 300–500 scrap 37%, Uncommon part 35%, Rare part 8%, 2 fuel cells 20% |

- Slots: 8. Common and deep node: 2 slots. Wreck node: 4 slots.
- Salvage time: 2.5 s. Truck hold: 5 s. Run: 10:00.
- Crusher: 90 s per section, 10 s warning, 3 s slam.
- Scavenger: 60 HP, 3 m/s, 10 damage per second at 2 m. Pistol: 20 damage, 2 per second.

**How to test**

1. Hold F on a node. Release at 1 s: the node stays and no slot fills. Hold to 2.5 s: the node vanishes and 2 slots fill.
2. Take 4 common nodes (8/8 slots). Try a fifth: «Bag full», no pickup.
3. Exit by truck. Check: the summary matches the rolled results, the stash rises by the same amounts, and on the next run the nodes are back.
4. Crusher. Stand on section 1 when the horn starts and stay: the run ends at the slam and the haul is lost. Repeat and step into section 2 before the slam: you are safe. Check: slams on one section come 90 s apart.
5. Scavenger. Stand still next to one: 10 HP per second. Kill one with 3 pistol shots. Let HP reach 0: haul lost, Garage loads.
6. Truck. Step out at 3 s of the hold: the progress bar resets. Hold 5 s: payout.
7. Clock. Press F6 (clock 8 s). Check: the 60 s warning shows, then the gate closes and the haul is lost.
8. Economy check. A run with 4 common nodes fills 8 slots and gives about 340 scrap on average (up to 800) and about 0.8 fuel cells on average. A run with 4 deep nodes gives about 505 scrap and 1.0 fuel cell on average (target 0.8–1.2 fuel cells). One run must cover a 60 scrap repair and still make progress.

---

### Step 4 — Loop closure

**Goal:** one closed, saved loop with no cheat keys: junkyard → scrap, fuel, parts → bench or repairs → arena → prize → rating gate → junkyard.

**What to build**

1. **Fuel entry.** The arena takes 1 fuel cell when the fight loads. Refunds do not exist.
2. **Wreck and repair.** While wrecked, the arena button is blocked. Add a «Repair: 60 scrap» button. It uses 1 repair kit if you hold one. Otherwise it takes 60 scrap. It then clears the wrecked flag.
3. **Part bench.** A placeholder for crafting and traders. «Part bench: 200 scrap». Pick a slot and get 1 Uncommon part for that slot. Disabled when scrap is under 200.
4. **League gate.** Show both leagues. Junkyard Bouts needs rating 0 and is playable. Circuit needs rating 18: show LOCKED under 18, then OPEN but «Not in prototype» at 18 or more. Read the gate from the mech rating.
5. **Garage main screen.** Box mech, rating, scrap, fuel cells, repair kits, three buttons: «Junkyard run», «Junkyard Bouts (1 fuel)», and «Part bench (200 scrap)». The repair button shows only when wrecked.
6. **Save.** Persist equipped parts, stash parts, scrap, fuel cells, repair kits, and the wrecked flag on every change. Load on boot. Add New Game.
7. **Remove the test keys.** Delete F1–F6 and every cheat button. The game must work without them.

**Numbers**

- Starter: rating 12, 2 fuel cells, 0 scrap, 0 repair kits, not wrecked.
- Costs: arena entry 1 fuel cell. Repair 60 scrap or 1 kit. Bench 200 scrap for 1 Uncommon part.
- Prizes: win in Junkyard Bouts gives 150–300 scrap and 1 part (60% Common, 40% Uncommon, random slot). No refunds. Lose and draw give nothing.
- Rating steps: each Common → Uncommon swap adds 1. Circuit opens at 18 (all six Uncommon).
- Fuel income: a good run gives 0.8–1.2 fuel cells, so the loop does not stall.

**How to test (the Phase A gate)**

Start a new save. Use no debug keys.

1. **Cycle 1 — earn and lose.** Run the junkyard. Take a mix of common and deep nodes. Exit by truck. Check the summary. Then start Junkyard Bouts and lose on purpose. Check: fuel −1, wrecked, arena blocked. Repair: check scrap −60, or one kit used, and wrecked cleared.
2. **Cycle 2 — climb.** Run the junkyard again. Buy 1 Uncommon part at the bench for a slot you own at Common. Check: scrap −200 and rating +1. Win a fight. Check: +150–300 scrap, +1 part, no fuel refund, not wrecked.
3. **Cycle 3 — prove.** Win twice more on fuel from the junkyard. Buy parts until the rating is 18. Check: Circuit flips from LOCKED to OPEN.
4. **No soft lock.** Set the save to 0 scrap, 0 fuel, and wrecked. Check: the junkyard is still open, the truck still pays out, and you can earn scrap, fuel, and a repair again.
5. **Save and reload.** Exit Play and re-enter. Check: rating, stash, scrap, fuel, kits, and wrecked flag match the last state. Break the file with the wrong text by hand. Check: the game starts a new save and does not crash.
6. **Gate.** One full sitting from New Game to Circuit OPEN, with wins and losses, no cheat commands, no blocked state.

### Phase B — The raid layer

Phase B adds the raid loop to the Phase A spine. It uses boxes only, one map (Mecha Depot), and the same on-foot controls, save file, and stash from Phase A.

**Setup common to Phase B**

- New scene: Raid_MechaDepot, built from boxes. Reuse from Phase A: first-person controller, placeholder pistol, health, stash, save file, scavenger logic, and HUD text.
- New stash items: key cards and carried loot. Add an «in hand» state for items you bring into a raid.
- Debug keys for Steps 5–9 only. F7 adds 1 of each card type in the Garage. F8 sets the raid clock to 14:50. F9 sets the raid clock to 17:50. F10 runs 100 room rolls into the log. F11 rolls the primary vault table 100 times into the log. A debug Leave button in the pause menu ends a raid with no loss and no gain. Remove all of them at the end of Step 9.
- Two prototype loot rules, until Phase C: personal weapons and gear are named placeholder items that go to the stash and cannot be used yet. A blueprint roll becomes an Epic mech part.
- Raid entry: Garage button «Raid: Mecha Depot (1 fuel cell)». Blocked when the mech is wrecked or fuel is short. Take the fuel when the raid loads. The mech stays in the Garage during the raid.

---

### Step 5 — The map, room spots, and the mission-start roll

**Goal:** a 90 × 90 m box map where every raid rolls its rooms into 12 tagged spots, with a briefing before the clock starts.

**What to build**

1. **Map.** Floor 90 × 90 m, outer walls 4 m high, a few cover boxes. Player spawn at the south edge. 12 candidate spots at least 15 m apart. Each spot is a box room 8 × 4 × 8 with one door and a spot number.
2. **Room spot component.** Fields: spot number, zone name, and allowed room types. Vault: all 12 spots. Armory: 8 spots. Motor pool: 6 spots. Side room: all 12 spots.
3. **Mission manager roll at raid start.**
   - 1 primary vault spot (vault spot).
   - 1 secondary vault spot (a different vault spot, at least 40 m from the primary).
   - 1–2 armory spots: 50% for 1, 50% for 2.
   - 1–2 motor pool spots: 50% for 1, 50% for 2.
   - 2–4 side room spots: equal odds of 2, 3, or 4.
   - No spot twice. Each picked spot gets its room type. Log the result: spot numbers and types.
4. **Briefing panel at raid load.** Lists the room types in this raid, for example «1 primary vault, 1 secondary vault, 2 armories, 1 motor pool, 3 side rooms». Not the spots. A Continue button starts the clock.
5. **Side rooms.** Open doorway, no lock. A loot container inside (Step 8).
6. **Raiders.** 6 red capsules with the Phase A scavenger logic: 60 HP, 3 m/s, 10 damage per second at 2 m. Put 12 candidate spawn points around the map, at least 5 m clear of rooms and cover. At raid start, after the vault roll, spawn the 6 raiders at the 6 candidate points farthest from the primary vault door. The nearest must be at least 50 m from that door. They stay out of rooms for now.

**Numbers**

- Map 90 × 90 m. 12 spots, at least 15 m apart. Vault spots: 12. Armory spots: 8. Motor pool spots: 6. Side room spots: 12.
- Roll: 1 primary vault, 1 secondary vault (40 m apart or more), 1–2 armories, 1–2 motor pools, 2–4 side rooms. 6–10 rooms out of 12 spots.
- Raider spawns: 12 candidate points. After the vault roll, use the 6 farthest from the primary vault door. The nearest spawn is at least 50 m from the door.
- Raid clock 18:00. Paused during the briefing. Different roll seed each raid.
- F10: 100 rolls.

**How to test**

1. Start a raid. Check: the briefing lists the room types, the clock waits at 18:00, and Continue starts it.
2. Compare the logged roll with the map: exactly 1 primary and 1 secondary vault, at least 40 m apart, 1–2 armories, 1–2 motor pools, 2–4 side rooms, no spot used twice.
3. Press F10. Check: all 100 rolls pass the rules, all 12 spots appear as vaults across the roll set, and no vault pair starts under 40 m apart.
4. Run 5 raids. Check: vault spots and room types change between raids. The briefing never names a spot.
5. Walk within 20 m of a side room. Check: its icon appears on the map. All other rooms stay off the map.
6. Set the same seed on two raids: identical rooms. Set different seeds: different rooms.
7. Raider spawns. Run 5 raids. Check: all 6 raiders stand at candidate points, the nearest spawn is at least 50 m from the primary vault door, and the spawns move when the vault spot changes. Log the nearest distance.

---

### Step 6 — Locked doors, key cards, and the map

**Goal:** four door types with hold-to-open, one-use cards, a bring-in card picker in the Garage, and door pings on the map.

**What to build**

1. **Card items.** 4 types, 1 slot each: Primary Vault Card, Secondary Vault Card, Armory Card, Motor Pool Card. Stored in the stash.
2. **Garage card picker.** «Bring cards: up to 2». Pick from owned cards. Picked cards move from the stash to «in hand» for the next raid.
3. **Doors.** A door box 3 × 3 × 0.4 on each room. Fields: required card type and hold time: Primary vault 20 s, Secondary vault 5 s, Armory 8 s, Motor pool 15 s.
   - Look at the door: shows «Needs [card name]» or «Hold F to open».
   - Hold F to fill a progress bar. Release F: progress resets.
   - No matching card: holding F does nothing and «Need [card name]» shows.
   - On finish: use 1 matching card, open the door in 0.5 s, and leave it open for the raid.
4. **Map overlay on M.** 90 × 90 outline, square for each known spot, player arrow.
   - Pings: a carried card pings every matching door. A card found in a raid pings on pickup. A used card removes its ping.
   - Side rooms show within 20 m.
   - Exfil icons come in Step 9.
5. **Card pickup.** From loot containers (Step 8), or from F7 in the Garage.
6. **Debug Leave button** in the pause menu: ends the raid with no loss and no gain. Removed in Step 9.

**Numbers**

- Hold times: primary vault 20 s, secondary vault 5 s, armory 8 s, motor pool 15 s.
- 1 card per door, used at open. Bring-in cap: 2. Cards fill 1 slot.
- Ping: one icon per matching door. Two armories: both ping.
- Side room reveal: within 20 m.

**How to test**

1. Press F7 in the Garage. Bring 1 Primary Vault Card. Enter the raid and open the map: only the primary vault spot pings.
2. Walk to that door. Hold F for 15 s and release: progress resets, the door stays shut, the card is not used.
3. Hold 20 s: the card is used, the door opens, and the ping goes away.
4. Walk to the secondary vault holding only a Primary Vault Card: «Need Secondary Vault Card», holding does nothing.
5. Bring 1 Armory Card and 1 Motor Pool Card: both spots ping. Open the armory (8 s) and the motor pool (15 s). Each uses the right card and clears its ping.
6. Bring no cards: no room pings. Walk within 20 m of a side room: its icon appears.
7. Pick up a card from a container: its door pings at once.
8. Check the stash card count in the Garage after bringing cards. Leave with the debug button: unused cards return to the stash, used cards do not.

---

### Step 7 — The primary vault alarm

**Goal:** opening the primary vault fires one alarm, shows a 30 s map marker, and spawns the vault loot only at that moment.

**What to build**

1. **Alarm on door open.** Fires once per raid. Top banner for 4 s: «ALARM: Primary vault opened — [zone name]». No player name.
2. **Map marker.** Pulsing vault icon at that spot for 30 s. After 30 s the spot stays on the map with an «opened» icon.
3. **Zone names.** Give the 12 spots simple names (Crane Bay, Office, Fuel Dock, and so on). The banner uses the spot name.
4. **Vault loot timing.** Create the primary vault container at the moment the door opens, with its Step 8 roll. Not before.
5. **Alarm flag** on the room so a second alarm cannot fire.

**Numbers**

- Hold 20 s (Step 6). Banner 4 s. Map marker 30 s. 1 alarm per raid.
- Head start: raiders spawn at least 50 m from the primary vault door. 50 m takes about 17 s at 3 m/s and about 12 s at 4 m/s. The 5 m/s stopwatch walk in test 7 takes 10 s or more.
- Loot: 1 top item roll, 2 bonus rolls, 300–600 scrap (Step 8).

**How to test**

1. Start a raid with no cards. Check: no alarm fires, and the primary vault has no container before the door opens.
2. Enter with a Primary Vault Card and hold the door 20 s. At the open moment check: banner shows the spot name, marker appears on the map, and the container exists in the room. The banner has no player name.
3. Wait 30 s: the marker is gone, and the spot still shows as opened.
4. Open the secondary vault, armory, or motor pool: no banner and no marker.
5. Release at 19 s of a 20 s hold: no alarm and no container.
6. Walk back through the open vault door: no second banner.
7. Stopwatch check: walk from the primary vault door to the nearest raider spawn at 5 m/s. It must take 10 s or more (50 m or more). Log the distance and the time. Repeat on 5 rolls with the vault at different spots: every raid must pass.

---

### Step 8 — Raid loot, carry, and loot tables

**Goal:** loot containers with rolls from the vault tables, an 8-slot bag, heavy-part slow, and card pickups that ping.

**What to build**

1. **Loot items.** Reuse the 24 mech part assets from Phase A, plus: 4 key cards, 2 placeholder personal weapons (Marksman Rifle R, Plasma Cutter E), 2 placeholder gear items (Armor Plate U, Shield Belt R), fuel cells, and scrap.
2. **Bag.** 8 slots. Slot sizes below. Heavy parts slow you. Show slot pips, a speed value, and scrap on the HUD.
3. **Loot container.** Box 1 × 1 × 1. Press F to open a panel with the rolled items and scrap. Click an item to take it. If slots are free, it moves to the bag. If not, «Bag full» shows and the item stays. Scrap is taken with 0 slots. G drops the selected bag item at your feet.
4. **Vault rolls.** Use section 7.4 with the two Phase B rules: blueprint → Epic mech part. Personal weapon and gear → placeholder items. Roll once, when the container spawns.
5. **Spawn timing.** Primary and secondary vault containers at their door open. Armory, motor pool, and side room containers at raid start, inside their rooms.
6. **Placeholder room contents until Phase C.** Armory: 1 Armor Plate U, 2 Armory Cards, 50–100 scrap. Motor pool: 1 mech part (U 55%, R 40%, E 5%), 1 fuel cell, 50–150 scrap. Side room: 50–150 scrap and a 20% chance of any card.
7. **Test key F11:** roll the primary vault table 100 times and log the result counts.

**Numbers**

- Bag: 8 slots. Slot sizes: card 1, gear 1, fuel cell 1, arms 2, core 2, personal weapon 2, mech weapon 2 (heavy), chassis 3 (heavy), legs 3 (heavy).
- Speed: 5 m/s × 0.92 per heavy part carried. 1 heavy: 4.6 m/s. 2 heavy: 4.23 m/s. 3 heavy: 3.89 m/s.
- Primary vault: 1 top item, 2 bonus rolls, 300–600 scrap. Secondary vault: 1 main roll, 2 fill rolls, 150–300 scrap.
- Placeholder rooms: as listed above.

**How to test**

1. Open the primary vault and take the container contents. Check: the panel lists the rolled items and scrap, and each result matches a row of the table. Log the roll.
2. Press F11. Check: 100 rolls, every top-item and bonus-item chance is within 5 points of the table, and every item class shows up.
3. Take an Epic chassis: 3 slots fill and speed reads 4.6 m/s. Add legs: 4.23 m/s. Drop both with G: speed returns to 5 m/s.
4. Fill the bag to 8/8. Try one more item: «Bag full», and it stays in the container.
5. Take scrap: 0 slots used, and the scrap count rises.
6. Before the vault door opens, the container cannot be seen or used. The armory and motor pool containers exist behind their closed doors from raid start.
7. Take a card from an armory container: its door ping appears at once.
8. Check the secondary vault (1 main, 2 fill, 150–300 scrap) and the placeholder room lists.

---

### Step 9 — Exfil, death, and loss

**Goal:** three exfil types with clock rules and channel holds, clean exfil saves the haul, death or timeout loses it, unused cards return, and the debug tools are removed. All three exfil types, including the hot exfil, ship in this step.

**What to build**

1. **Exfil spots and types.** Three fixed candidate spots. Roll their types at raid start: Hot = the spot nearest the primary vault. Quiet = the spot farthest from the two vaults. Standard = the third spot. Each zone is a 6 × 6 m green floor box with a sign: CLOSED, OPEN, or LOCKED.
2. **Map icons.** Standard and quiet icons show from raid start. The hot icon shows when it opens.
3. **Clock events.** 03:00 standard opens. 12:00 hot opens if it is still locked, and «6 minutes left» shows. 15:00 standard closes. 16:00 «Last call» banner. 18:00 raid ends.
4. **Channel.** Standard 10 s, quiet 15 s, hot 10 s. Stand in the zone and hold. A progress bar shows. Stepping out, or taking 1 damage or more, resets it. On finish: end the raid with a payout.
5. **Payout summary.** Bag items go to the stash, scrap is added, unused carried cards return to the stash. Fuel is not refunded. The mech is not wrecked.
6. **Loss.** Death or 18:00: bag items and carried cards are lost. The stash is not touched. The summary shows «Lost».
7. **Hot exfil ping.** When a player starts to channel at the hot exfil, show a map ping there for 10 s.
8. **Remove the debug tools:** F7–F11 and the debug Leave button.
9. **Garage.** Add «Raid: Mecha Depot (1 fuel cell)» with checks for wrecked and fuel. Keep the card picker.

**Numbers**

- Raid clock 18:00. Standard: 03:00–15:00, 10 s. Quiet: all raid, 15 s. Hot: opens at the alarm or at 12:00, 10 s channel, 10 s ping on channel start.
- Damage of 1 or more resets the hold.
- Raid entry: 1 fuel cell, no refund. 6 raiders per raid. Player 100 HP.
- Stash rule example: 5 cards in stash, bring 2, use 1, exfil → stash has 4.

**How to test**

1. Enter with 1 fuel cell, 2 cards, and an empty bag. At 0:10 the standard zone shows CLOSED «opens 03:00». Stand in the quiet zone for 15 s: you leave. Check the summary: unused cards are back in the stash, fuel is spent, the mech is not wrecked.
2. Hold the standard zone. Step out at 6 s: the bar resets. Hold 10 s: you leave.
3. Take a raider hit at 5 s of a hold: the bar resets.
4. Press F8 (clock 14:50): the standard zone closes 10 s later. Press F9 (clock 17:50): at 18:00 the raid ends and the haul is lost. Check: bag items and cards are gone, stash unchanged.
5. Hot exfil. At 11:00 it shows LOCKED. In a new raid open the primary vault at 2:00: the hot exfil opens at once and shows on the map. Start the channel there: the ping shows for 10 s.
6. In a raid where no vault opens, at 12:00 check: the hot exfil opens and «6 minutes left» shows.
7. Let raiders kill you while carrying parts and cards. Check: bag and carried cards are lost, the stash is unchanged, and the mech is not wrecked.
8. Card math. Put 5 cards in the stash, bring 2, use 1, exfil. Check: the stash has 4. Die with 2 in hand: the stash keeps 3.
9. With no debug keys: do one full raid from the Garage (bring cards, open the primary vault, carry loot, exfil) and check the stash rises. Do one raid and die: the stash is unchanged. Exit Play and re-enter: the state is saved.
10. Phase B gate: three raids in a row with no debug keys: one exfil with vault loot, one exfil through the quiet exfil, and one death. The stash matches the rules each time. Then run one full Phase A loop (junkyard, arena, bench) to check nothing broke.

### Phase C — Content and depth

Phase C completes the game on the Phase A and B spine. It adds the full rooms and loot tables, all four leagues with 13 rivals, the other six maps, blueprints, crafting and traders, and a real loadout for the pilot. Each step ends in a playable build.

**Setup common to Phase C**

- Reuse the Phase A and B systems: save file, stash, Garage, Arena, raid controller, and map. All seven raid maps share one raid controller and one `MapDefinition` data asset each.
- New data assets: personal weapons, gear, blueprints, leagues, rivals, and maps. Fields are given in each step.
- Save file: add gear, loadout, unlocked blueprints, the league that wrecked the mech, and the Championship win flag. If an old save lacks a field, fill it with the default. New Game also adds Pistol C and Armor Plate C to the stash.
- Test keys for Steps 10–14 only. F2 adds one Epic part for each slot (Chassis, Core, Legs, Arms, Machine Gun, Scatter Cannon). F3 sets rival HP to 50 (Arena). F7 adds 1 of each card type. F8 sets the arena clock to 10 s. F9 sets the raid clock to 2:50; each press moves to the next: 5:50, 9:50, 14:50, 17:50, then back to 2:50. F10 rolls 100 room lists for the current map, and 100 rolls of each loot or prize table, into the log. F11 adds 1 fuel cell. F12 adds 500 scrap (in a raid: to your carried scrap). Remove all of them at the end of Step 14.

---

### Step 10 — Full rooms and full loot tables

**Goal:** replace the Phase B placeholders with the full tables: armory, motor pool, typed side rooms, loose crates, raid variants, and the full personal item pool.

**What to build**

1. **Item assets.** Add 8 personal weapons and 21 gear items as stash items (inert until Step 14). Add a blueprint item: tier (Rare or Epic) plus one part (Chassis, Core, Legs, Arms, or a mech weapon family; a weapon family is picked at random when it drops). Delete the 4 Phase B placeholder items. Gear list: Armor Plate C/U/R/E; Backpack Rig C/U/R; Scope, Suppressor, and Grip C/U/R; Ammo C; Medkit C/U; Grenade U; Shield Belt R.
2. **Side room types.** Each side room rolls a type, equal odds: Tool shed, Fuel store, Supply cache, Office safe (the Trader stall arrives in Step 13). Door break: Tool shed 3 s, Fuel store open, Supply cache 3 s, Office safe 5 s. Hold F to break, like a door.
   - Tool shed: 100–250 scrap, 1 common gear, 40% repair kit, 10% Armory Card.
   - Fuel store: 2 fuel cells, 50–100 scrap, 15% Motor Pool Card.
   - Supply cache: 1 Ammo C, 1 medkit (C 70%, U 30%), 1 common weapon (Pistol 50%, SMG 50%), 15% Secondary Vault Card.
   - Office safe: 150–350 scrap, 25% any card (4 types equal), 5% blueprint (Rare 75%, Epic 25%).
   - Common gear roll (used by tool sheds and crates): Armor Plate C 50%; otherwise Scope C, Suppressor C, or Grip C at equal odds.
3. **Armory table.** 2 weapons (50%) or 3 weapons (50%). Each weapon: Pistol 20%, SMG 25%, Shotgun 20%, Assault Rifle 25%, Marksman Rifle 8%, Rail Rifle 2%. Plus 2 Ammo C, 1 armor (C 60%, U 30%, R 10%), 1 attachment (Scope, Suppressor, or Grip at equal odds; tier C 50%, U 40%, R 10%), 1 card roll (Armory 60%, Secondary Vault 30%, Motor Pool 10%), and 50–100 scrap.
4. **Motor pool table.** 2 mech part rolls: tier U 55%, R 40%, E 5%; kind Legs, Arms, Core, Chassis, or Mech weapon at equal odds (20% each). A mech weapon part is Machine Gun or Scatter Cannon 50/50 (six families come in Step 11). Plus 1 fuel cell, 1 card roll (Motor Pool 50%, Armory 30%, Secondary Vault 20%), and 50–150 scrap.
5. **Loose crates.** 10 per map at fixed spots: 30–80 scrap, 30% Ammo C, 15% common gear, 3% any card.
6. **Vault tables made whole.** Primary vault top item now rolls as written in section 7.4: Blueprint 30% (Rare 50%, Epic 50%), Epic Core or Chassis 35%, Epic personal weapon 20%, Primary Vault Card 15%. Bonus rolls, the secondary vault, and scrap use the section 7.4 tables unchanged.
7. **Raid variants.** Roll at mission start, 1 in 6 raids. 5 in 6: no variant.
   - Variant 1: 2 armories, 0 motor pools.
   - Variant 2: 2 secondary vaults (all three vaults at least 40 m apart), side rooms 1–3.
   - Variant 3: 2 motor pools; the hot exfil opens only at 15:00 and ignores the vault alarm. Variant 3 wins over map traits: the hot exfil opens only at 15:00.
   - The briefing adds one line: «Variant: …».
8. **Blueprints.** 1 carry slot. They go to the stash at exfil (and are lost on death, like any carried item). Unlocking and crafting come in Step 13. Personal weapons and gear stay inert in the stash until Step 14.

**Numbers**

- Side room types: 4 types, 25% each. Side rooms per raid: 2–4.
- Loose crates: 10 per map. Raid variants: 1 in 6.
- Blueprint tier: Rare 50% / Epic 50% from the primary vault top item; Rare 75% / Epic 25% from an office safe.

**How to test**

1. Open an armory. Check the list: 2–3 weapons, 2 Ammo C, 1 armor, 1 attachment, 1 card, scrap. Compare each item with the table.
2. Press F10. Check: 100 rolls. Every category with a chance of 10% or more is within 5 points of its table, and every item appears at least once.
3. Open a motor pool. Check: exactly 2 mech parts (tier U/R/E), 1 fuel cell, 1 card, 50–150 scrap. Part kinds and tiers match the F10 log.
4. Open each side room type. Check the door break time, the contents, and the card chance. Open 20 office safes across raids: about 1 blueprint and 5 cards.
5. Loose crate: check scrap, and on the F10 log about 30% ammo, 15% common gear, 3% cards.
6. Variants. Check the F10 log: about 1 roll in 6 has a variant (11–25 of 100), and each of the three variants shows up.
   - Variant 1: briefing lists 2 armories, 0 motor pools. Both armories open.
   - Variant 2: briefing lists 2 secondary vaults. F7 gives 2 Secondary Vault Cards; both rooms ping and open. All three vaults are at least 40 m apart.
   - Variant 3: briefing lists 2 motor pools. Open the primary vault: the hot exfil stays LOCKED. Press F9 to 14:50: at 15:00 the hot exfil opens. The standard exfil closes at 15:00 as normal.
7. Blueprint: find one in a vault or safe. Check: it fills 1 slot, it is listed in the stash after exfil, and it has no craft button yet. Carry one and die: it is gone.
8. One full Phase B raid still works: roll, alarm, loot, exfil, and loss rules.

---

### Step 11 — Leagues, rival pilots, wagers, and the championship

**Goal:** all four leagues playable with 13 rivals in 4 styles, the 4 new mech weapon families, wagers, overdrive, and the Championship reward.

**What to build**

1. **New weapon families.** Add 4 families, each at 4 tiers (16 new mech part assets; 40 part assets in total). All use the tier damage multiplier from section 5.3.

| Weapon | Firing | Damage | Rate | Range | Heat | Special |
|---|---|---|---|---|---|---|
| Autocannon | hitscan | 30 | 2/s | 45 m | 9 | None |
| Plasma Repeater | ball at 45 m/s | 45 | 1.2/s | 35 m | 15 | Ball vanishes at 35 m |
| Rocket Pod | rocket at 25 m/s | 80 | 0.5/s | 60 m | 25 | Splash 4 m: 80 within 2 m, 40 from 2 to 4 m. No self damage |
| Rail Cannon | charge 1.2 s, then hitscan | 180 | 0.4/s | 90 m | 40 | Aim line while charging. Passes catwalk floors and 1 m cover blocks. Stops at mechs, 4 m pillars, and the ground. Dash or jump cancels the charge. 2.5 s between shots |

2. **League data.** One asset per league:

| League | Gate | Prize scrap | Prize part | Blueprint | Repair | Wager |
|---|---|---|---|---|---|---|
| Junkyard Bouts | 0 | 150–300 | Common 60% / Uncommon 40% | 5% | 60 | 50 |
| Circuit | 18 | 400–700 | 1 Rare | 15% | 120 | 100 |
| Prime Circuit | 28 | 900–1,500 | 1 Epic | 35% | 220 | 200 |
| Championship | 40 | 2,000–3,000 | 1 Epic, plus Champion's Chassis on the first win | 60% | 350 | 500 |

   - Part kind: Chassis, Core, Legs, Arms, or Mech weapon at equal odds (20% each). A mech weapon part rolls a random family of the 6.
   - Blueprint tier: Rare in Junkyard Bouts and Circuit; Epic in Prime and Championship. Blueprints go to the stash (unlock comes in Step 13).
   - Champion's Chassis: Epic, slot Chassis, rating 8, health 2,200. One only, on the first Championship win (save flag). Later wins give the normal prize.
3. **Rival roster.** 13 rivals.

| Rival | League | Style | Build | Weapons | Rating |
|---|---|---|---|---|---|
| Rustfang | Junkyard Bouts | Brawler | All Common | Machine Gun + Scatter Cannon | 12 |
| Grease Trap | Junkyard Bouts | Skirmisher | All Common | Machine Gun + Scatter Cannon | 12 |
| Soot King | Junkyard Bouts | Bombardier | All Common | Rocket Pod + Machine Gun | 12 |
| Volt Hound | Circuit | Skirmisher | All Uncommon | Plasma Repeater + Machine Gun | 18 |
| Cinder Jack | Circuit | Brawler | All Uncommon | Scatter Cannon + Machine Gun | 18 |
| Pylon | Circuit | Sniper | All Uncommon | Rail Cannon + Autocannon | 18 |
| Longspur | Prime Circuit | Sniper | All Rare | Rail Cannon + Autocannon | 30 |
| Gutter | Prime Circuit | Skirmisher | All Rare | Plasma Repeater + Machine Gun | 30 |
| Mudslinger | Prime Circuit | Bombardier | All Rare | Rocket Pod + Autocannon | 30 |
| Big Mama | Championship | Bombardier | All Epic | Rocket Pod + Plasma Repeater | 48 |
| Ironjaw | Championship | Brawler | All Epic | Scatter Cannon + Machine Gun | 48 |
| Deadeye | Championship | Sniper | All Epic | Rail Cannon + Autocannon | 48 |
| Static | Championship | Skirmisher | All Epic | Plasma Repeater + Machine Gun | 48 |

4. **Rival brain.** The 5 checks per second from section 5.4, plus the 4 style rules:
   - Brawler: same as Rustfang in Phase A.
   - Skirmisher: hold 30 m (band 25–35 m), circle left or right. Back off when the player is under 20 m. Dash away when the player is under 12 m.
   - Bombardier: hold 40 m (band 35–50 m). Fire rockets from 20 m or more. Move to the nearest pillar while a gun is cooling.
   - Sniper: pick a spot with a sight line of 50 m or more. Charge the rail only with line of sight to the player. Back off when the player is under 25 m.

| League | Reaction delay | Aim error | Heat care | Cover and tricks |
|---|---|---|---|---|
| Junkyard Bouts | 0.8 s | ±8° | Stops only at overheat | Fights in the open |
| Circuit | 0.55 s | ±4° | Stops at 85% | Uses the nearest pillar while cooling |
| Prime Circuit | 0.35 s | ±2° | Stops at 80% | Dodges heavy shots; flanks and keeps cover |
| Championship | 0.25 s | ±1° | Stops at 75% | Baits overheat; predicts your dash; uses overdrive once at 50% HP |

   - Dodge heavy shot: jump or dash sideways when a rail aim line points at it or a rocket is within 15 m, after the reaction delay. Cost 20 energy.
   - Bait overheat: when the player's fired gun is at 80 heat or more, close to 20 m and hold fire until the lock starts.
   - Predict dash: during a player dash, aim at the player's position plus velocity × 0.3 s.
5. **Fight setup screen.** Choose a rival or Random, choose the wager (league value or none), and choose overdrive (load 1 extra fuel cell, yes or no). Entry still needs 1 fuel cell, an unwrecked mech, and the league rating gate. The Garage shows all 4 leagues. Under the gate: LOCKED. At or over the gate: OPEN.
6. **Wagers.** Take the stake at fight load. Win: pay back 2× the wager with the prize (100 staked → 200 back). Lose: the stake is lost, and the repair cost still applies. Draw: the stake comes back.
7. **Overdrive.** Needs the extra fuel cell loaded at setup. Press R: 4 s, +40% fire rate, +25% speed, no heat gain. One use per match.
8. **Repair by league.** Save the league that wrecked the mech. The Garage repair button shows that league's cost: 60, 120, 220, or 350 scrap. If you hold a repair kit, it uses 1 kit instead.
9. **HUD and match.** Rival name, league, wager, overdrive timer, rail charge bar, and aim line.

**Numbers**

- Gates: 0 / 18 / 28 / 40. All Uncommon = 18. Five Rare + one Uncommon = 28. Four Epic + two Rare = 42. All Epic = 48.
- Wagers: 50 / 100 / 200 / 500. Win pays 2× the wager. Overdrive: 4 s, once per match, 1 extra fuel cell.
- Repairs: 60 / 120 / 220 / 350. Prizes and blueprint odds: see the league table.

**How to test**

1. Autocannon: 2 shots/s, 30 base damage, no hit past 45 m, heat 9 per shot.
2. Plasma Repeater: 35 m flight takes about 0.78 s. No hit at 40 m. One Common hit does 45.
3. Rocket Pod: 30 m flight takes 1.2 s. Hit does 80. A target 3 m from the blast takes 40. A target 5 m away takes 0. A dash at 20 m dodges it. Firing at a wall 5 m away does not hurt you.
4. Rail Cannon: hold LMB. The aim line shows and the charge bar fills in 1.2 s. A shot does 180. Release at 0.5 s: no shot. A shot through the catwalk floor and through a 1 m cover block still hits. A pillar stops it. Dash cancels the charge. Next shot fires 2.5 s after the last one.
5. Gates. With rating 12: only Junkyard Bouts is open. Equip all Uncommon parts (rating 18): Circuit opens. Equip five Rare + one Uncommon (rating 28): Prime opens. Equip four Epic + two Rare (rating 42): Championship opens. F2 (all Epic, 48): all 4 open.
6. Rivals. In Circuit, check: Skirmisher holds 25–35 m and backs off under 20 m. Bombardier holds 35–50 m. Sniper takes a 50 m sight line. Circuit rivals stop firing at 85% heat. Prime rivals stop at 80% and dodge a rocket at 15 m after 0.35 s. Championship rivals stop at 75%, hold fire at 20 m when your gun passes 80 heat, and use overdrive at 50% HP.
7. Wagers. Start with 1,000 scrap in Circuit, wager 100, and win with F3: check scrap = 1,000 + prize + 100 (1,000 − 100 stake + 200 back). Lose: check scrap = 1,000 − 100 − 120. Draw with F8: check the 100 comes back, no prize, no wreck.
8. Overdrive. Entry takes 1 fuel for the fight and 1 for overdrive. Press R: Autocannon goes 2/s → 2.8/s, speed 6 → 7.5 m/s, and heat stays 0 while firing. After 4 s it ends. R again does nothing.
9. Championship. First win: 2,000–3,000 scrap, 1 Epic part, 60% Epic blueprint, and Champion's Chassis in the stash (health 2,200 when equipped, rating 8). Win again: no second Champion's Chassis.
10. Repair: lose in Prime Circuit: the repair button shows 220 scrap. Lose in Junkyard Bouts: 60 scrap.
11. Press F10. Check: 100 rolls of each league's prize table. Scrap stays in range, part tiers match the table, and blueprint odds of 15% or more are within 5 points.
12. One full match per league with no keys: each league can be won and lost fairly, and the 3:00 clock and draw rules still work.

---

### Step 12 — The remaining six maps

**Goal:** seven raid maps, all built from boxes and driven by map data, each with its own spots, enemies, and trait. Build Raiders Base first and pass its tests before the other five.

**What to build**

1. **Map definition asset.** Fields: name, floor size, 10–18 spots (position, zone name, allowed room types), 3 exfil candidate spots, 10 loose crate spots, enemy spawn list, and trait.
2. **Layout builder.** One script builds floor, walls, spawn, spot rooms, exfil zones, and crates from the asset. Mecha Depot moves onto it unchanged.
3. **Map table.** Spots column: total spots / spots that allow an armory / spots that allow a motor pool. Vaults and side rooms can go in any spot.

| Map | Spots | Floor | Enemies | Trait |
|---|---|---|---|---|
| Mecha Depot | 12 / 8 / 6 | 90 × 90 | 6 raiders | None |
| Raiders Base | 14 / 10 / 7 | 90 × 90 | 8 raiders, 4 turrets | Fortified: 2 armories always |
| Cyberpunk City | 18 / 12 / 9 | 120 × 90 | 10 raiders, 2 turrets | Crowded: vaults at least 30 m apart; hot exfil opens at 10:00 |
| Mad Scientist's Lab | 12 / 8 / 6 | 90 × 90 | 4 raiders, 4 creatures | Rare parts: the secondary vault main roll is always a Rare mech part |
| Goblin Town | 14 / 10 / 6 | 90 × 90 | 10 goblins | Low risk: standard exfil 01:30–16:00; 2 side rooms are trader stalls |
| Dungeon | 16 / 11 / 8 | 90 × 120 | 6 creatures, 1 boss | Boss: boss in the primary vault room; container locked until it dies |
| Klown Playground + Funhouse | 10 / 7 / 5 | 90 × 90 | 6 klowns | Twist: at 06:00 the standard and quiet exfils close and the hot exfil opens |

4. **Enemy types.** Raiders, goblins, and klowns use the existing scavenger logic. New:
   - Turret: a box 1.5 × 1.5 × 1.5 on a post at a fixed spot. HP 40, range 20 m, line of sight needed, 10 damage every 0.8 s, turns at 90° per second. Player weapons destroy it.
   - Creature: 90 HP, 4 m/s, 10 damage per second at 2 m.
   - Boss (Dungeon only): 500 HP, 4 m/s, 20 damage at 3 m every 1.5 s, no gun. Spawns in the primary vault room when its door opens. The vault container shows «Locked» and opens only when the boss dies.
   - Enemy speeds: raider 3 m/s (60 HP), goblin 3 m/s (60 HP), klown 4 m/s (60 HP). All deal 10 damage per second at 2 m except the boss.
5. **Traits.** Code each row of the table as a flag on the map asset. The Klown twist: at 06:00 close the standard and quiet zones and open the hot exfil (if it is still locked; keep the hot exfil open if the vault opened earlier).
6. **Garage raid screen.** List the 7 maps. Pick a map, then variant, cards, and entry as in Phase B.
7. **Exfil types per map.** Same rule as Step 9: hot = the candidate nearest the primary vault; quiet = the farthest from the vaults; standard = the third.

**Numbers**

- Ranges: vaults at least 40 m apart (30 m in Cyberpunk City). Hot exfil opens at 12:00 (10:00 in Cyberpunk City; 15:00 in variant 3; or when the primary vault opens).
- Turret 40 HP, 20 m, 10 damage per 0.8 s. Creature 90 HP, 4 m/s. Boss 500 HP, 4 m/s, 20 damage per 1.5 s. Turrets: 4 on Raiders Base, 2 on Cyberpunk City.
- Loose crates: 10 per map. Exfil candidate spots: 3 per map.

**How to test**

1. For each of the 7 maps: enter a raid. Check that the briefing and room list match the map roll. Press F10: 100 room lists, no spot used twice, counts in range, vault distance held (40 m; 30 m on Cyberpunk City), and every spot appears as a vault.
2. Count enemies in each map: matches the table. Check a turret: stand 10 m away in the open, it lands 10 damage every 0.8 s. Step behind a pillar: no hits. Kill it with 2 pistol hits.
3. Raiders Base: every raid has 2 armories (and 0 motor pools in variant 1). Turrets stand at their fixed spots.
4. Cyberpunk City: F10 shows no vault pair under 30 m. Press F9 to 9:50: the hot exfil is LOCKED. At 10:00 it opens.
5. Mad Scientist's Lab: open a secondary vault. Check: the main roll is a Rare mech part every time. Creatures move at 4 m/s and take 5 pistol hits (90 HP).
6. Goblin Town: the standard exfil opens at 01:30. Press F9 to 2:50: it is OPEN. Press F9 to 14:50: it is still OPEN past 15:00. Press F9 to 17:50: it is CLOSED (it closed at 16:00). Two side rooms have a «Trader» sign.
7. Dungeon: open the primary vault. Check: alarm fires, the boss appears in the room, and the container says «Locked». Kill the boss (25 pistol hits). Check: the container opens. Die to the boss: haul lost.
8. Klown Playground + Funhouse: F9 to 5:50: the standard and quiet exfils are open. At 06:00 both close and the hot exfil opens. If the primary vault opened at 2:00, the hot exfil is already open at 5:50.
9. Variants roll on every map: run 12 raids on one map, about 2 have a variant.
10. Run one full raid on each map with an exfil, and one death on two maps. Check the stash rules.
11. The Step 5–9 Mecha Depot tests still pass.

---

### Step 13 — Blueprints, crafting, and traders

**Goal:** blueprints unlock parts, the bench crafts Uncommon, Rare, and Epic parts, and trader stalls sell cards, fuel, and gear for carried scrap.

**What to build**

1. **Blueprint items.** Tier (Rare or Epic) plus one part: Chassis, Core, Legs, Arms, or a mech weapon family. Example names: «Rare Legs blueprint», «Epic Rocket Pod blueprint».
   - Carry: 1 slot. On exfil, the blueprint adds its part to «Unlocked blueprints» in the save. On death it is lost.
   - A second copy of an unlocked blueprint does nothing. Blueprints in the stash are inert items until unlocked.
   - A blueprint picked in a raid cannot be crafted during that raid.
2. **Blueprint sources.** Primary vault top item: 30% (Rare 50%, Epic 50%). Office safe: 5% (Rare 75%, Epic 25%). Arena prizes: 5% Rare (Junkyard Bouts), 15% Rare (Circuit), 35% Epic (Prime Circuit), 60% Epic (Championship).
3. **Part bench.** Rebuild the Step 4 bench as a list of craftable parts.
   - Uncommon: any part, no blueprint. 200 scrap. Pick a slot; a weapon slot picks one of the 6 families.
   - Rare: needs its blueprint unlocked. 250 scrap.
   - Epic: needs its blueprint unlocked. 500 scrap.
   - A crafted part goes to the stash. Crafting does not use up the blueprint; you can craft the same part again.
   - A disabled button shows the reason: «Need blueprint» or «Need 250 scrap».
   - A second panel lists unlocked blueprints and which parts they unlock.
4. **Trader stall.** Add it to the side room type roll: 5 types, 20% each. Build it as a counter box, a keeper box, and a sign. Press F to open the shop.
   - The stall takes carried scrap only (scrap in your bag).
   - Stock per stall: 1 of each card (Armory 100, Motor Pool 150, Secondary Vault 250, Primary Vault 500), 2 fuel cells (250 each), and 1 of each gear item below.
   - Gear: Armor Plate C 100, Armor Plate U 200, Shield Belt R 350, Medkit C 100, Ammo C 50, Scope C 80.
   - Bought items go to the bag with normal slot rules (card 1, gear 1, fuel cell 1). No space: «Bag full» and no scrap is taken. Short on scrap: «Need [price] scrap». Sold-out items grey out.
5. **Goblin Town.** Turn on the stall trait: 2 side rooms are always trader stalls.
6. **Garage.** Add the craft list, the blueprint list, and a bench button. Save unlocked blueprints.

**Numbers**

- Craft: Uncommon 200 scrap, Rare 250 scrap + blueprint, Epic 500 scrap + blueprint.
- Stall prices: cards 100 / 150 / 250 / 500. Fuel cell 250. Gear 50–350 as listed.
- Blueprint tiers: Rare in Junkyard Bouts and Circuit; Epic in Prime Circuit and Championship.

**How to test**

1. Blueprint exfil. Find a Rare blueprint, exfil, and open the Garage. Check: the blueprint list shows it, the bench lists the part, and crafting takes 250 scrap and adds the part to the stash. Equip it: rating and box change. Craft it again: another 250 scrap and a second part.
2. Blueprint lost. Carry a blueprint and die. Check: it is not unlocked, and the bench does not list it.
3. During the raid: a Vault blueprint in the bag has no craft button.
4. Uncommon. Press F12 (500 scrap) in the Garage and craft an Uncommon Rocket Pod: scrap 300, part in the stash. At 150 scrap the button says «Need 200 scrap».
5. Rare at 200 scrap: «Need 250 scrap». After F12: enabled.
6. Epic. With an Epic blueprint and 500 scrap: craft it. Check: the part's slot, tier, and weapon family match the blueprint name.
7. Duplicate. Exfil with a second copy of an unlocked blueprint: no change. One unlock still allows crafting.
8. Press F10. Check: primary vault top item is a blueprint in about 30 of 100 rolls, and office safes give about 5 in 100.
9. Trader. Press F7, enter a raid, find a stall, and press F12 (500 carried scrap). Buy an Armory Card (100): check carried scrap 400 and the card in the bag (1 slot), and an armory door pings if one exists. Buy a Primary Vault Card (500): «Need 500 scrap». Press F12 again (carried scrap 900), buy the Primary Vault Card: check scrap 400. Sold-out items are greyed. Fill the bag to 8/8 and try to buy: «Bag full», scrap unchanged.
10. Exfil with bought cards, fuel, and gear: all go to the stash.
11. Goblin Town: every raid has 2 trader stalls, and both open a shop.
12. Full run with no keys: collect loose crate scrap, buy an Armory Card at a stall, open the armory with it, exfil. Then carry a vault blueprint out and craft it.

---

### Step 14 — Personal weapons, gear, and the raid loadout

**Goal:** personal weapons and gear work on foot, the Garage loadout picks what you carry into a raid, and brought gear is lost on death like all carried items.

**What to build**

1. **Loadout screen** (Garage, before raid entry). Slots: Weapon (1), Attachment (0–1, for that weapon), Armor (1), Rig (0–1). Keep the card picker (up to 2). Add a «Bring» list from the stash: Ammo C, Medkit C/U, Grenade U, Shield Belt R.
   - At raid load, all loadout and brought items leave the stash and become carried or equipped. On exfil they return to the stash. On death they are lost.
   - Cards and brought items must fit the bag at start (8 + rig bonus − items).
   - Without a weapon the raid button says «Pick a weapon». Default loadout: Pistol C + Armor Plate C when owned.
   - Raids only. The Junkyard keeps its unlimited placeholder pistol and takes no loadout.
2. **Personal weapons.** Replace the placeholder pistol with Pistol C. Fixed tier per weapon; no tier multiplier.

| Weapon | Tier | Damage | Rate | Range | Magazine | Notes |
|---|---|---|---|---|---|---|
| Pistol | C | 20 | 2/s | 30 m | 12 | None |
| SMG | C | 12 | 8/s | 20 m | 30 | 4° spread |
| Shotgun | U | 8 × 5 pellets | 0.9/s | 12 m | 6 | 9° cone |
| Assault Rifle | U | 16 | 6/s | 35 m | 30 | 2° spread |
| Marksman Rifle | R | 55 | 1.2/s | 60 m | 10 | None |
| Rail Rifle | R | 120 | 0.35/s | 80 m | 5 | 1.0 s charge with aim line; passes 1 m cover and catwalk floors; dash or jump cancels |
| Plasma Cutter | E | 70 | 1.0/s | 30 m | 12 | Ball at 40 m/s |
| Siege Hammer | E | 180 | 0.7/s | 3 m | — | Melee, no ammo |

   - Reserve: 3 magazines at raid start. Auto-reload takes 1.5 s when the magazine is empty. Q also reloads. With 0 reserve the weapon does not fire.
3. **Attachments.** One per weapon, fitted in the Garage.

| Attachment | C | U | R |
|---|---|---|---|
| Scope | range +20% | range +35% | range +50% |
| Grip | fire rate +10% | fire rate +15% | fire rate +20% |
| Suppressor | gunfire heard within 15 m | 10 m | 5 m |

   - Without a suppressor, gunfire is heard within 25 m.
4. **Gear effects.**

| Item | Slots | Effect |
|---|---|---|
| Armor Plate C / U / R / E | worn | Max HP 125 / 150 / 180 / 220 (base 100) |
| Backpack Rig C / U / R | worn | +2 / +3 / +4 bag slots (base 8) |
| Scope / Grip / Suppressor C / U / R | fitted to a weapon | See the attachment table |
| Ammo C | 1 | +2 magazines (brought in, or picked up and used at once) |
| Medkit C / U | 1 | H: 2 s hold, heal 50 / 100 HP, 1 use |
| Grenade U | 1 | T: throw at 20 m/s, 3 s fuse, 120 damage in 4 m to enemies and turrets |
| Shield Belt R | 1 | Active while in the bag: 50 shield HP, takes damage before health, recharges after 6 s without damage |

   - Medkit: taking damage cancels the hold and the medkit is not used.
   - Grenade: no self damage.
5. **Enemy alert rule** (replaces the always-chase behavior). Raiders, creatures, goblins, and klowns stand still until they see the player (25 m, clear line of sight) or hear a shot (25 m). Klowns and the boss chase as soon as the raid starts. Turrets are unchanged (20 m, line of sight).
6. **Garage gear screens.** Lists for weapons, armor, rigs, attachments, and consumables, with equip and remove. A count shows for each consumable. Fit an attachment from the weapon entry.
7. **HUD.** HP, shield, weapon name, magazine, reserve, reload bar, charge bar, grenade count, and the existing slot pips and scrap.
8. **Save and cleanup.** Save gear, loadout, and unlocked blueprints. Remove all test keys: F2, F3, F7–F12.

**Numbers**

- Player on foot: 100 HP, 5 m/s, bag 8 slots. Weapon reserve: 3 magazines. Reload 1.5 s. Enemy alert range: 25 m by sight and by hearing.
- Armor: +25 / +50 / +80 / +120 HP. Rigs: +2 / +3 / +4 slots. Shield belt: 50 shield HP, 6 s recharge.
- Weapon damages: see the table. Starter pistol: 20 damage, 30 m, 12-round magazine.

**How to test**

1. Loadout. Press F7 and pick: SMG, Grip U, Armor Plate U, Backpack Rig C, 2 cards, 1 Medkit C, 1 Ammo C. Enter a raid. Check: HP 150, bag shows 10 slots, 6 are free (10 − 2 cards − 1 medkit − 1 ammo), and the SMG is in hand. Remove the weapon: the raid button says «Pick a weapon».
2. SMG. Hold fire: 30 shots in about 3.75 s, auto-reload 1.5 s, reserve 3 → 2. Empty all 4 magazines: the gun stops firing. Q reloads a half-empty magazine. With Grip U: about 9.2 shots/s. With Ammo C brought: reserve 5.
3. Each weapon. Shotgun at 5 m: 5 pellets can hit (40 damage); at 15 m: 0. Assault Rifle: 4 hits kill a 60 HP raider. Marksman Rifle: 2 hits (110). Rail Rifle: 1 hit (120) kills. Plasma Cutter: 1 hit (70) kills, 30 m range, ball takes 0.75 s to 30 m. Siege Hammer: 180 at 3 m, no hit at 4 m. Check each rate and magazine size against the table.
4. Attachments. Scope C on Marksman Rifle: range 60 → 72 m (hit at 70 m). Grip R on SMG: 8 → 9.6 shots/s. Suppressor C: fire 20 m from an idle raider: it stays still. Fire at 10 m: it chases. No suppressor: fire at 20 m: it chases.
5. Armor. Equip C / U / R / E: HP reads 125 / 150 / 180 / 220. Health and shield both show on the HUD.
6. Rig. Equip C / U / R: bag shows 10 / 11 / 12 slots. With Rig R, fill all 12 and try a 13th item: «Bag full».
7. Medkit C. At 40 HP, hold H for 2 s: 90 HP and the medkit is used. Hold 1 s and release: no heal, medkit kept. Take a hit during the hold: cancelled, medkit kept.
8. Grenade U. From 8 m, throw T at 2 raiders standing 2 m apart: both die. Stand 2 m from the blast: you take no damage.
9. Shield Belt R. Take a 10 damage hit with the belt in the bag: shield 50 → 40, HP 100. After 6 s without damage: shield 50. With 0 shield, the next hit takes HP.
10. Death and exfil. Bring a weapon, armor, rig, cards, and a found part. Die: all of them are lost and the rest of the stash stays the same. Repeat and exfil: all of them return to the stash.
11. Save. Exit Play and re-enter: gear, loadout, and unlocked blueprints match.
12. No keys. New Game → junkyard run → buy and pick a loadout → raid → open a room and take loot → exfil → craft from a blueprint → win a Circuit fight. Check the whole path.
13. Regressions: one arena fight, one raid, and one junkyard run all still pass.

---

### Phase C gate

Start a new save. Use no debug keys. One sitting must reach all of this without a block:

- One full raid on Mecha Depot with a full loadout, one vault opened, and loot exfiltrated.
- One blueprint crafted at the bench.
- One trader stall used in Goblin Town.
- One win in Circuit and one win in Prime Circuit.
- All 7 maps entered at least once.
- Save and reload after each step with the same state.

## 10. Tuning numbers and resolved questions

- Head start between alarm and first rusher: about 15 s. Raiders spawn at least 50 m from the primary vault door (about 17 s at 3 m/s, about 12 s at 4 m/s; 10 s or more in the Step 7 walk test).
- Vault hold: 20 s primary, 5 s secondary.
- Marker time: 30 s.
- Raid length: 18 min.
- Junkyard length: 10 min. Crusher cycle: 90 s per section.
- Backpack: 8 slots. Heavy slow: 8% each.
- Bring-in card cap: 2.
- Raid variants: 1 in 6 raids. Loose crates: 10 per map.
- Wagers: 50 / 100 / 200 / 500 scrap by league. A win pays 2× the wager.
- Craft: Uncommon 200 scrap; Rare 250 scrap + blueprint; Epic 500 scrap + blueprint.
- Turret: 40 HP, 20 m, 10 damage every 0.8 s. Boss: 500 HP, 4 m/s, 20 damage every 1.5 s.
- Fuel cost: 1 fuel cell per raid or arena fight.
- Starter rating: 12. League gates: 18, 28, 40.
- Arena clock: 3:00. Heat lock at 100%, unlock at 40%. Arena pit: 70 m across.
- Resolved (Step 9): the hot exfil stays in the first raid build (Phase B). It uses the same zone, clock, and channel code as the other two exfils. The map traits and Variant 3 also use it.
- Resolved (section 5): the arena stays against rival pilots only. It has no player-against-player matches. The plan has no network play, and all wagers and repairs stay tied to rival fights.
- Resolved in Step 13: a blueprint unlocks the part, and the craft costs scrap (Rare 250, Epic 500).
- Resolved in Step 7: the vault head start fits the 90 × 90 m maps. Raiders spawn at least 50 m from the primary vault door.
- Resolved (section 1): the raid is against rival raiders in the single-player build. Player-against-player raids are a later mode and need network play.
