# SABLE-WAKE — The Junkyard

## 1. Overview

The Junkyard is the starter location. It is always open, costs nothing, and has no locked doors or vaults. It is the only safe income in the game, paying for repairs after a lost arena fight and fuel for the next arena fight and raid.

### 1.1 Layout
- **6 sections** at x = 10, 35, 60, 85, 110, 135
- **Sections 1-3**: Common junk
- **Sections 4-5**: Deep junk
- **Section 6**: Wreck node (best scrap)
- Each section holds 8 junk nodes

### 1.2 Player on Foot
- Blue capsule character
- 100 HP, 5 m/s movement
- Placeholder pistol: 20 damage, 2 shots per second, 30 m range, no ammo limit
- No sprint, no reload

### 1.3 Junk Nodes
- **Hold F for 2.5 seconds** to salvage
- **Common nodes (sections 1-3)**:
  - 55% chance: 100–200 scrap
  - 20% chance: Common part
  - 20% chance: 1 fuel cell
  - 5% chance: +50 scrap (card slot)
- **Deep nodes (sections 4-5)**:
  - 45% chance: 200–350 scrap
  - 20% chance: Uncommon part
  - 25% chance: 1 fuel cell
  - 5% chance: repair kit
  - 5% chance: +50 scrap (card slot)
- **Wreck node (section 6)**:
  - 37% chance: 300–500 scrap
  - 35% chance: Uncommon part
  - 8% chance: Rare part
  - 20% chance: 2 fuel cells

### 1.4 Salvage
- Hold F for 2.5 seconds to fill 2 carry slots (common/deep) or 4 slots (wreck node)
- Release F or move more than 0.5 m to cancel
- If free slots are too few, show «Bag full» and take nothing

### 1.5 Scavengers
- 2 green capsules per section in sections 3-6 (8 total)
- 60 HP, 3 m/s speed
- 10 damage per second at 2 m range
- Three pistol hits kill one

### 1.6 Crusher
- Orange box 8 × 6 × 8 that hovers at y = 10
- Sweeps sections 1 → 6 in order
- Each section takes 90 seconds: 10 s warning (horn + flashing light), 3 s slam
- If player is on section pad at slam, run ends and haul is lost

### 1.6 Exit
- Truck at the gate
- Hold 5 seconds to leave
- 60-second warning on HUD
- At 10:00, gate closes and haul is lost

### 1.7 Payout
- Junk breaks into scrap automatically
- Parts, fuel cells, and repair kits go to stash
- Bag is cleared on exit

---

## 2. Junkyard Node Rolls

| Node Type | Chance | Result |
|-----------|--------|--------|
| Common (1-3) | 55% | 100–200 scrap |
| | 20% | Common part |
| | 20% | 1 fuel cell |
| | 5% | +50 scrap (card slot) |
| Deep (4-5) | 45% | 200–350 scrap |
| | 20% | Uncommon part |
| | 25% | 1 fuel cell |
| | 5% | repair kit |
| | 5% | +50 scrap (card slot) |
| Wreck (6) | 37% | 300–500 scrap |
| | 35% | Uncommon part |
| | 8% | Rare part |
| | 20% | 2 fuel cells |

### 1.8 Scavenger Stats
- 60 HP
- 3 m/s speed
- 10 damage per second at 2 m range
- 3 pistol hits kill one

### 1.9 Crusher Stats
- 90 s cycle: 10 s warning, 3 s slam
- Moves through sections 1 → 6 in order
- Repeats every 90 seconds

### 1.9 Timer and Exit
- 10:00 run clock
- 60 s warning on HUD
- Exit truck: 5 s hold to leave
- Gate closes at 10:00, haul lost

---

## 2. Junkyard Run Test Checklist

1. Hold F on a node → 2.5 s → node vanishes, 2 slots fill ✓
2. Take 4 common nodes → 8/8 slots filled ✓
3. Try 5th item → «Bag full», no pickup ✓
4. Exit by truck → summary matches rolled results ✓
5. Stand on section 1 during horn → run ends at slam ✓
6. Stand next to scavenger → 10 HP/s damage ✓
7. Step out at 3 s of truck hold → progress resets ✓
8. Clock 8 s test → gate closes at 10:00 ✓
9. Economy check: 4 common nodes → ~340 scrap, ~0.8 fuel cells ✓; 4 deep nodes → ~505 scrap, ~1.0 fuel cell (target 0.8–1.2) ✓
10. No cheat keys → full junkyard run works ✓