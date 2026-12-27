# SABLE-WAKE — The Raid

## Combat AI Tool
- **Emerald AI 2025** (Black Horizon, paid Unity asset, Unity 2020–6, **owned**): patrol, chase, attack, strafe, cover, dodge, 100+ animations
- Used for guards, enemies, mech rivals in the Unity phase
- Test with CIVIL demo town together early in Unity phase
- Not for town life NPCs (CIVIL-AI-SYSTEM owns town life)

## 1. Overview

A raid is 18 minutes. You drop in on foot, loot side rooms, find cards, and exfil with rare and epic parts, cards, and blueprints.

### 1.1 Raid Flow
| Time | Event |
|------|-------|
| 00:00 | Drop in. Briefing shows room list, not exact spots. |
| 00:00–03:00 | Loot side rooms. Find key cards. |
| 03:00 | Standard exfil opens. |
| Any time | Matching card can open a vault early. |
| 12:00 | Hot exfil unlocks. Warn: 6 min left. |
| 15:00 | Standard exfil closes. |
| 16:00 | Last call. |
| 18:00 | Raid ends. Players still inside lose haul. |

### 1.2 Room Types
| Room | Lock | Hold | Loot |
|------|------|------|------|
| Primary Vault | Primary Vault Card | 20 s | Best loot (blueprints, epic parts) |
| Secondary Vault | Secondary Vault Card | 5 s | Rare parts, fuel, gear |
| Armory | Armory Card | 8 s | Personal weapons, ammo, armor, attachments |
| Motor Pool | Motor Pool Card | 15 s | Heavy mech parts, fuel |
| Side Rooms | Open, or break-in | 3-5 s | Low loot, small card chance |

### 1.3 Key Cards
| Card | Where it drops | Risk |
|------|----------------|------|
| Primary Vault Card | Rare. Primary vault, office safe | High (alarm) |
| Secondary Vault Card | Common. Supply cache, armory, loose loot | Low |
| Armory Card | Common. Tool shed, armory, office safe | Low |
| Motor Pool Card | Uncommon. Fuel store, motor pool, office safe | Medium |

- **Bring-in cap:** 2 cards per raid
- Cards fill 1 slot each
- Unmatched cards return to stash at exfil
- Death: cards in hand lost

### 1.4 Exfil Types
| Exfil | Open | Channel | Note |
|------|------|---------|------|
| Standard | 03:00–15:00 | 10 s | Middle of map |
| Quiet | All raid | 15 s | Far from vaults. No ping |
| Hot | Opens at primary vault or 12:00 | 10 s | Near vault area; ping on channel start |

- **Exfil costs:** 1 fuel cell per raid
- **Damage of 1+ resets hold**
- On exfil: carried items, unused cards, scrap go to stash. Fuel not refunded.
- Death/18:00: carried items and cards lost. Stash not touched.

### 1.5 Primary Vault Alarm
- Fires once at door open
- 4 s banner: «ALARM: Primary vault opened — [zone name]» (no player name)
- 30 s map marker at spot
- Vault container spawns at open moment

### 1.6 Map Roll (Mecha Depot)
- 12 candidate spots, at least 15 m apart
- **1 primary vault spot**, **1 secondary vault spot** (different, ≥40 m apart)
- **1–2 armories** (50/50)
- **1–2 motor pools** (50/50)
- **2–4 side rooms** (equal odds of 2/3/4)
- No spot twice
- Raider spawns: 6 farthest from primary vault door, nearest ≥50 m away
- Briefing shows room types, not spots

### 1.7 Enemy Stats
| Enemy | HP | Speed | Attack |
|-------|----|-------|--------|
| Raider | 60 | 3 m/s | 10 damage/s at 2 m |
| Goblin | 60 | 3 m/s | 10 damage/s at 2 m |
| Klown | 60 | 4 m/s | 10 damage/s at 2 m |
| Creature | 90 | 4 m/s | 10 damage/s at 2 m |
| Turret | 40 | 90°/s turn | 10 damage every 0.8 s, 20 m LOS |
| Boss (Dungeon) | 500 | 4 m/s | 20 damage at 3 m every 1.5 s |

Alert rule: stand still until they see you (25 m, clear LOS) or hear a shot (25 m).

---

## 2. Raid Loot (Placeholder Phase B, Full in Phase C)

### Primary Vault
- Top item (1 roll): Blueprint 30% (Rare 50%, Epic 50%), Epic Core/Chassis 35%, Epic personal weapon 20%, Primary Vault Card 15%
- Bonus roll (2 rolls): Rare mech part 30%, Rare weapon 25%, Rare gear 15%, Primary Vault Card 5%, Secondary Vault Card 10%, Scrap 15%
- Scrap: 300–600

### Secondary Vault
- Main roll (1 roll): Rare mech part 35%, Rare weapon 30%, Rare gear 20%, Secondary Vault Card 15%
- Fill roll (2 rolls): Uncommon gear 30%, Uncommon weapon 25%, Fuel cell 15%, Secondary Vault Card 10%, Scrap 20%
- Scrap: 150–300

### Armory (Phase B placeholder)
- 1 Armor Plate U, 2 Armory Cards, 50–100 scrap

### Motor Pool (Phase B placeholder)
- 1 mech part (U 55%, R 40%, E 5%), 1 fuel cell, 50–150 scrap

### Side Room (Phase B placeholder)
- 50–150 scrap, 20% chance of any card

---

## 3. Raid Test Checklist (Phase B)

1. Briefing lists room types, not spots ✓
2. Clock waits at 18:00 during briefing ✓
3. Mission roll: 1 primary, 1 secondary (≥40 m apart), 1-2 armories, 1-2 motor pools, 2-4 side rooms ✓
4. No spot used twice ✓
5. F10: 100 rolls all pass rules ✓
6. Walk within 20 m of side room → icon appears ✓
7. Primary vault door with card: hold 20 s → alarm, marker, container ✓
8. Release at 19 s → no alarm ✓
9. Exfil via quiet zone 15 s → haul saved ✓
10. Death/18:00 → haul lost, stash unchanged ✓
11. Debug tools F7-F11, debug Leave removed in Step 9 ✓

---

## 4. Raid Variants (Phase C)

- **Variant 1 (1 in 6):** 2 armories, 0 motor pools
- **Variant 2 (1 in 6):** 2 secondary vaults (all three ≥40 m apart), side rooms 1-3
- **Variant 3 (1 in 6):** 2 motor pools; hot exfil opens at 15:00, ignores vault alarm
- Briefing adds one line: «Variant: …»