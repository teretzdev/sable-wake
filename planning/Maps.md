# SABLE-WAKE — Maps and Raid Maps

## 1. Seven Raid Maps (Phase 12)

| Map | Floor | Spots | Armory Spots | Motor Pool Spots | Enemies | Trait |
|-----|-------|-------|--------------|------------------|---------|-------|
| **Mecha Depot** | 90 × 90 | 12 | 8 | 6 | 6 raiders | None |
| **Raiders Base** | 90 × 90 | 14 | 10 (always 2 in variant 1) | 7 | 8 raiders, 4 turrets | Fortified |
| **Cyberpunk City** | 120 × 90 | 18 | 12 | 9 | 10 raiders, 2 turrets | Crowded: vaults ≥30m apart; hot exfil at 10:00 |
| **Mad Scientist's Lab** | 90 × 90 | 12 | 8 | 6 | 4 raiders, 4 creatures | Rare parts: secondary vault always rare mech part |
| **Goblin Town** | 90 × 90 | 14 | 10 | 6 | 10 goblins | Low risk: standard exfil 01:30–16:00; 2 side rooms trader stalls |
| **Dungeon** | 90 × 120 | 16 | 11 | 8 | 6 creatures, 1 boss | Boss in vault; container locked until boss dies |
| **Klown Playground + Funhouse** | 90 × 90 | 10 | 7 | 5 | 6 klowns | At 06:00 standard/quiet exfil close, hot exfil opens |

## 2. Map Details

### Mecha Depot
- 12 candidate spots, ≥15 m apart
- 8 armory spots, 6 motor pool spots
- Standard raid variant: 1 primary vault, 1 secondary vault, 1–2 armories, 1–2 motor pools, 2–4 side rooms
- Raiders: 6 red capsules

### Raiders Base
- 14 candidate spots
- **Fortified trait:** 2 armories always (variant 1: 0 motor pools)
- 4 turrets at fixed spots (HP 40, 20 m range, 90°/s turn, 10 damage/0.8s)

### Cyberpunk City
- 18 candidate spots
- **Crowded trait:** vaults at least 30 m apart (vs 40 m elsewhere)
- **Hot exfil at 10:00:** opens regardless of vault state
- 2 turrets

### Mad Scientist's Lab
- **Rare parts trait:** secondary vault main roll always a Rare mech part
- 4 creatures (90 HP, 4 m/s, 10 dmg/s at 2m) alongside 4 raiders

### Goblin Town
- Standard exfil opens at 01:30 (not 03:00)
- Standard exfil closes at 16:00
- Two side rooms are trader stalls
- 10 goblins (same stats as raiders)

### Dungeon
- 90 × 120 m (larger than other maps)
- 16 candidate spots, 11 armory spots, 8 motor pool spots
- **Boss trait:** 500 HP, 4 m/s, 20 dmg at 3 m every 1.5 s
- Boss spawns in primary vault room when door opens
- Vault container shows "Locked" and opens only when boss dies

### Klown Playground + Funhouse
- **Twist:** at 06:00, standard and quiet exfil close and hot exfil opens
- If primary vault opened early (e.g., at 2:00), hot exfil already open at 5:50
- 6 klowns (same stats as raiders, but chase from raid start)

## 3. Map Logic per Step

### Step 5 — Mission Roll
- 12+ spots, at least 15 m apart
- Roll: 1 primary vault, 1 secondary (≥40 m apart), 1–2 armories, 1–2 motor pools, 2–4 side rooms
- No spot used twice
- Log: spot numbers and types

### Step 6 — Room & Door Logic
- 12 door types with hold times
- Card items (4 types)
- Map overlay pings

### Step 7 — Vault Alarm
- Alarm on door open
- 4 s banner, 30 s marker

### Step 8 — Loot Tables
- All room loot tables filled out
- 8-slot bag with slot sizes

### Step 9 — Exfil
- 3 exfil types: Standard (03:00–15:00), Quiet, Hot (12:00 or alarm)
- Clock events: 12:00 hot opens, 15:00 standard closes, 16:00 last call, 18:00 raid ends
- 10 s channel hold with reset on damage/step out

### Phase 13 — Trader Stalls (Goblin Town)
- 2 side rooms always trader stalls
- Press F to open shop, buy with carried scrap

## 4. Map Numbers Reference

| Item | Value |
|------|-------|
| Candidate spots (Mecha Depot) | 12 |
| Min vault distance | 40 m (30 m Cyberpunk City) |
| Raid duration | 18:00 |
| Turrets (Raiders Base) | 4 |
| Turrets (Cyberpunk City) | 2 |
| Loose crates per map | 10 |
| Enemies (typical raid) | 6–10 raiders |
