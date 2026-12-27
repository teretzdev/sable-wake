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

