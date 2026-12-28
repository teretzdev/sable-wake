# 34 — Mecha Strike Arena → action-game rules

Decision: Sable-Wake is a **real-time action game**, not turn-based. Mecha Strike Arena (MSA) mechanics are refit into action equivalents below. No dice pools, no initiative table, no "your turn/my turn."

Source: `Downloads/Mecha_Strike_Arena_1.1.pdf` (extracted, not played). Plugs into `Garage.md`, `Arena.md`, `Junkyard.md`, `33-three-towns.md`. Full imported rules: `35-mecha-strike-arena-reference.md`.

## Core conversion table

| MSA (turn-based) | Action-game equivalent | Where it lives |
|---|---|---|
| Frame / Weapon / Core / Aegis / Sensor cards | 6 part slots: Chassis, Core, Legs, Arms, WeaponL, WeaponR | `Garage.md` §1.2 |
| Tier multipliers (C/U/R/E) on stats | Same tier math, applied to part stats in real time | `Garage.md` §1.4 |
| Hit point boxes per card | Health bar + per-part condition (green/yellow/red/crippled) | `Arena.md` combat |
| Impairing Damage table (card goes to d8s) | Part gets disabled: weapon jams, core drains slower, legs slow, arms punch weaker | `Arena.md` damage |
| d10 Strike roll vs Defence | Hit = crosshair on target + weapon spread; damage range from weapon stat | `Arena.md` §1.3 |
| Evade (Dodge/Parry dice) | Active dodge (Shift dash) and block (hold E / melee parry window) | `Arena.md` §1.2 |
| Inertia tokens (momentum) | Physics momentum + dash cooldown + energy cost | `Arena.md` §1.2 |
| Turn phases (Arena/Initiative/Player) | Continuous combat, no turns | `Arena.md` §1.5 |
| Arena Phase / Recover between turns | Passive regen / repair only in Garage between matches | `Garage.md` §1.10 |
| Volume template / cover quarters | Real-time line-of-sight + cover check (obscured hitbox %) | `Arena.md` terrain |
| Ramming / Collisions | Physics collision damage on impact | `Arena.md` movement |
| Leap / Climb / Descend | Jump + dash + ledge grab, energy-gated | `Arena.md` §1.2 |
| Overdrive (4s boost, extra fuel) | Same, active button R | `Arena.md` §1.1 |
| 3:00 match clock, health % win | Same | `Arena.md` §1.1 |
| Wager stake (50/100/200/500 scrap) | Same | `Arena.md` §1.1 |

## Combat flow (real-time)

1. **Entry:** 1 fuel cell, unwrecked mech, league rating met. Load Arena.
2. **Fight:** real-time 1v1. WASD move, mouse aim, LMB/RMB fire weapons, E melee, Shift dash, Space jump, R overdrive.
3. **Heat:** each weapon tracks its own heat. Fire builds heat; overheat locks that weapon until cooled.
4. **Damage:** hits reduce rival health. Hit a part's damage threshold → that part is impaired (weapon jams, core drains, legs slow). Health to 0 = destroyed.
5. **End:** time out → higher health % wins. Win = prize + 2× stake. Lose = wrecked mech, repair cost. Draw = stake returns.
6. **Result:** 3 s, back to Garage.

## Part condition (replaces Impairing Damage table)

Each part has a condition bar. Taking damage to a location degrades that part:
- **Weapon:** jam chance increases, damage drops
- **Core:** energy regen slows
- **Legs:** move speed drops
- **Arms:** punch damage/range drops
- **Chassis:** health max drops
- **Core destroyed:** mech destroyed

Repair in Garage between matches (scrap or repair kit per `Garage.md` §1.10).

## Movement (replaces inertia tokens)

- WASD relative to camera, momentum-based (mech has mass, doesn't stop instantly)
- Dash (Shift): short burst, 20 energy, 1.2 s cooldown — replaces "spend inertia to move"
- Jump (Space): 15 energy, replaces climbing/leaping with ledge detection
- Ramming: collide at speed → damage both mechs based on relative velocity and mass

## Heat (unchanged from action design)

Per-weapon heat. 100% = lock. Unlocks at 40%. Cools 20/s while locked. Overdrive = no heat for 4 s.

## Town-to-town action loop

| Town | Action activity | Feeds |
|---|---|---|
| **breachline** | Junkyard scavenging on foot (real-time, crusher timer), garage build | Parts/scrap → Garage loadout |
| **sable wake** | Arena 1v1 matches (real-time combat) | Prize scrap/parts → Garage |
| **ironhold** | Raid exfil (real-time, squad or solo) | Rare parts/blueprints → Garage |

## What to drop from MSA for the action version

- d10 dice pools, dice-off, critical hit on 10 — replace with hit probability / spread / crit range
- Initiative table and turn order — remove entirely
- Volume templates / quarter-cover measurement — replace with real-time LOS + cover %
- Inertia token bookkeeping — replace with physics momentum + energy
- Auxiliaries with separate activation — replace with drone/wingman AI that acts continuously
- Impair Table dice rolls — replace with part condition thresholds

## Open decisions

- Is combat lock-on or free-aim? (recommend free-aim with aim assist at close range)
- Do impaired parts repair automatically between matches, or cost scrap? (recommend scrap cost)
- Can you switch mechs mid-town, or only in Garage? (recommend Garage only)

Source of truth: `Garage.md`, `Arena.md`, `Junkyard.md`, `33-three-towns.md`. This doc overrides any turn-based language in those files.
