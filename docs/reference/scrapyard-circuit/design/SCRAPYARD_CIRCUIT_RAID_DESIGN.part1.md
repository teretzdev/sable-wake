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

