# SABLE-WAKE — The Arena

## 1. Overview

The arena is the payoff. You bring your built mech to fight a rival pilot's mech in a 1v1 match.

### 1.1 Match Rules
- **Win condition:** reduce rival mech to 0 health
- **Clock:** 3:00. If time runs out, higher health percent wins
- **Tie:** draw, no prize, no repair cost
- **Entry:** 1 fuel cell (2 with overdrive), unwrecked mech, league rating ≥ minimum
- **Wager:** stake 50, 100, 200, or 500 scrap (league value), or none
- **Overdrive:** optional 4 s boost (+40% fire rate, +25% speed, no heat) using extra fuel cell

### 1.2 Controls
| Action | Input | Notes |
|--------|-------|-------|
| Move | W A S D | Relative to camera |
| Aim | Mouse | Upper body turns to aim |
| Fire L | Left mouse | Left weapon only |
| Fire R | Right mouse | Right weapon only |
| Melee punch | E | 4 m range, 1.5 s cooldown, 40 damage (Common) |
| Jump | Space | 15 energy, 1.6 m height |
| Dash | Left Shift | 20 energy, 1.2 s cooldown |
| Overdrive | R | Needs 1 extra fuel cell, 4 s boost |

### 1.3 Weapon Behavior
- **Heat is the limit:** 10 per second after 1.2 s without fire
- **Overheat:** 100% = lock, unlocks at 40% (cool 20/s)
- **Independent weapons:** one can be locked while other fires
- **Damage multiplier:** Common×1.0, Uncommon×1.2, Rare×1.45, Epic×1.8
- **Heat per shot:** see table below

| Weapon | Base Damage | Rate | Range | Heat per Shot |
|--------|-------------|------|-------|---------------|
| Machine Gun | 12 | 8/s | 25 m | 3 |
| Autocannon | 30 | 2/s | 45 m | 9 |
| Scatter Cannon | 18 × 5 pellets | 0.8/s | 15 m | 22 |
| Plasma Repeater | 45 | 1.2/s | 35 m | 15 |
| Rocket Pod | 80 + 4 m splash | 0.5/s | 60 m | 25 |
| Rail Cannon | 180 | 0.4/s | 90 m | 40 |

### 1.4 Heat Management
- Cool 10 per second after 1.2 s without firing
- Lock at 100% → unlock at 40% → cool 20 per second while locked
- Full lock lasts 3 s (40 → 100 → 40)

### 1.5 Punch
- 4 m range
- 40 damage (Common arms)
- 1.5 s cooldown
- Pushes rival 3 m

### Combat AI Tool
- **Emerald AI 2025** (Black Horizon, paid Unity asset, Unity 2020–6, **owned**): patrol, chase, attack, strafe, cover, dodge, 100+ animations
- Used for guards, enemies, and mech rivals in the Unity phase
- Test with CIVIL demo town together early in Unity phase
- Do not use for town life NPCs (CIVIL-AI-SYSTEM owns town life)

### 1.5 Match Flow
1. **Entry:** 1 fuel cell, unwrecked mech, league rating met
2. **Clock starts** at 3:00
3. **Fight:** 1v1, no respawns, no healing
4. **Win:** prize + 2× stake
5. **Lose:** no prize, wrecked mech, repair cost
6. **Draw:** no prize, no wreck, stake returns
7. **Result screen:** 3 s, then back to Garage

---

## 2. Arena Test Checklist

1. Entry: 1 fuel cell, unwrecked mech → Arena loads ✓
2. Movement: 25 m walk in 5 s ✓
3. Jump: 1.6 m height, 15 energy cost ✓
4. Dash: 8 m in 0.2 s, 20 energy, 1.2 s cooldown ✓
5. Machine Gun heat: 34th shot locks gun (OVERHEAT) ✓
6. Range: 5 m → all 5 scatter pellets land (90 dmg) ✓
7. Punch: 4 m range, 40 damage, 1.5 s cooldown ✓
8. Rival: runs straight in, fires at 25 m, punches at 4 m ✓
9. Win: press F4 (rival HP 50) → WIN screen, +150–300 scrap, +1 part ✓
10. Lose: let Rustfang kill you → LOSE screen, wrecked, 60 scrap repair ✓
11. Draw: F5 (clock 10 s) → DRAW, no prize, no wreck ✓
12. No cheat keys: fight can be won/loss fairly ✓