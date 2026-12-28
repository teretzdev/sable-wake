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

