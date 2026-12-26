# SABLE-WAKE — Garage

## 1. Overview

The Garage is where you build your mech, manage your stash, craft parts, and start runs. Three scenes in Phase A: Garage, Arena, Junkyard. One `GameState` object holds the save and carries it across scenes.

### 1.1 Main Screen
- Box mech built from 6 part slots
- Show rating, scrap, fuel cells, repair kits
- Buttons: «Junkyard run», «Junkyard Bouts (1 fuel)», «Part bench (200 scrap)»
- Repair button shows only when wrecked
- New Game button

### 1.2 Part Slots and Tiers
- **Slots:** Chassis, Core, Legs, Arms, WeaponL, WeaponR
- **Tiers:** Common, Uncommon, Rare, Epic

### 1.3 Part Assets
- 24 PartDefinition assets:
  - Chassis, Core, Legs, Arms: 4 tiers each (16)
  - Weapon families (Phase A: Machine Gun, Scatter Cannon): 4 tiers each (8)
- Fields: id, name, slot, tier, rating, damage, fire rate, range, heat per shot

### 1.4 Stat Rules
| Stat | Source | Base | Tier Multipliers |
|------|--------|------|-------------------|
| Health (Chassis) | Chassis | 1,000 | C×1, U×1.25, R×1.6, E×2.0 |
| Energy (Core) | Core | 60 | C×1.33, U×1.33, R×1.83, E×2.5 |
| Speed (Legs) | Legs | 5 m/s | C×1, U×1.2, R×1.4, E×1.6 |
| Punch Damage (Arms) | Arms | 40 | C×1, U×1.5, R×2.25, E×3.25 |
| Weapon Damage | Weapons | Base × tier multiplier | C×1.0, U×1.2, R×1.45, E×1.8 |

- **Mech Rating** = sum of 6 part ratings: C=2, U=3, R=5, E=8
- **Starter Mech:** all Common, rating 12
- **All Uncommon:** rating 18 (Circuit gate)
- **All Rare:** rating 30
- **All Epic:** rating 48 (Championship gate)

### 1.5 Box Mech Layout
- Chassis: 2 × 1.5 × 1.5
- Leg boxes: 0.4 × 1.5 × 0.4 (two)
- Arm boxes: 0.4 × 0.8 × 0.4 (two, on sides)
- Core cube: 0.6 (on top)
- Weapon box: 0.3 × 0.3 × 1.5 (one on each arm)
- Tint each box by part tier: Common grey, Uncommon green, Rare blue, Epic purple

### 1.6 Stash Items
- Owned parts (from junkyard, raids, arena prizes)
- Equipped parts (6 slots)
- Scrap
- Fuel cells
- Repair kits
- Wrecked flag
- Key cards (later phases)
- Blueprints (later phases)
- Personal gear and weapons (Phase C)

### 1.7 Save File
- JSON at `Application.persistentDataPath/save.json`
- Write on every change
- Load on boot
- If bad, start a new save

### 1.8 Part Bench
- **Uncommon:** any part, 200 scrap, pick a slot
- **Rare:** needs blueprint, 250 scrap
- **Epic:** needs blueprint, 500 scrap
- Crafting adds part to stash
- Blueprint unlocks part (Phase 13)

### 1.9 League Gates
| League | Min Rating | Button state |
|--------|------------|--------------|
| Junkyard Bouts | 0 | OPEN |
| Circuit | 18 | LOCKED under 18, OPEN at 18+ |
| Prime Circuit | 28 | LOCKED under 28, OPEN at 28+ |
| Championship | 40 | LOCKED under 40, OPEN at 40+ |

### 1.10 Repair
- **Repair cost by league that wrecked the mech:** 60 / 120 / 220 / 350 scrap
- Repair uses 1 repair kit if you hold one, otherwise scrap cost
- Blocked while wrecked: arena buttons show «Mech is wrecked»

### 1.11 Test Keys (Phase A only)
- F1: adds 1 Uncommon part
- F2: adds 100 scrap
- F3: adds 1 fuel cell
- F4: sets rival HP to 50 (Arena)
- F5: sets clock to 10 s (Arena)
- F6: makes you take no damage (Arena) or sets run clock to 8 s (Junkyard)
- Remove all test keys at end of Phase A

---

## 2. Garage Test Checklist

1. New game: 6 Common boxes, rating 12, fuel 2 ✓
2. WeaponL slot list: only Machine Gun and Scatter Cannon ✓
3. F1 + equip Uncommon in matching slot: rating +1, box green ✓
4. All Uncommon: rating 18 ✓
5. Exit Play / enter Play: state preserved ✓
6. New Game: back to starter (rating 12, 2 fuel, 0 scrap) ✓
7. League gate: Circuit LOCKED at 12 ✓
8. Repair while wrecked: scrap −60 or kit used ✓
9. Part bench at 0 scrap: «Need 200 scrap» ✓
10. After F2 (100 scrap): bench enabled ✓