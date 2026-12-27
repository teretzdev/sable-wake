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

