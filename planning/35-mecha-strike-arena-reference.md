# 35 — Mecha Strike Arena (v1.1) — imported rules reference

Source: `Downloads/Mecha_Strike_Arena_1.1.pdf` (Dare Games Oz, 2016/2017). Extracted and imported into the Sable-Wake planning project.

Purpose: source material for mech design, combat, and arena systems. Sable-Wake is a **real-time action game**, so turn-based MSA mechanics are shown here as reference and adapted to action form in `34-action-combat.md`. Nothing here is assumed to ship as-is.

---

## 1. Mech anatomy (cards)

A mecha is built from attached cards on a **base card**:

| Card type | What it provides | Notes |
|---|---|---|
| **Base card** | Layout diagram, size keyword, number of card slots | Denoted by shadowed, horizontally split pyramid |
| **Character (pilot)** | Statistics like Aim, Martial, Control; always directly involved | One per mech |
| **Weapon** | Damage, rate, range, heat; one weapon directly involved per Strike | Left/right slots |
| **Core** | Energy stat; size keyword (Small/Medium/Large) | Matches base size keyword |
| **Aegis (armor)** | Hit point / damage boxes; some have Repair [X] keyword | |
| **Sensor** | Targeting stat | |
| **System / Auxiliary** | Optional attached cards (Small/Medium/Large keyword must match base) | Drones, support units |

**Size keywords:** Small / Medium / Large. Cards can only attach to a base card sharing the same size keyword (e.g. a Medium Core only on a Medium base).

**Volume template:** All models of the same size keyword occupy the same volume, regardless of physical shape. Used for cover and area-of-effect checks.

---

## 2. Dice and numbers

- **d10** = ten-sided die. Most rolls use d10 pools (e.g. 3d10).
- **d8** = used when a card is **Impaired** (penalty dice).
- **D2** = d10 where odd = 1, even = 2.
- **D5** = d10 grouped 1-2→1, 3-4→2, 5-6→3, 7-8→4, 9-10→5.
- Modifiers: `+N` adds after the roll, `-N` subtracts. Halving rounds up. Multiply/divide before add/subtract.
- **Rerolls:** once only, second result must be kept. Reroll lower numbers before higher numbers. Rerolls can crit.
- **Dice off:** each player rolls 1d10; highest roll chooses the outcome. Ties reroll.

---

## 3. Statistics and keywords

- **Directly Involved:** a card is directly involved when one of its statistics is referenced or it's relevant to a Strike. Only one weapon is directly involved per Strike (the one chosen).
- **Keywords** (italic on every card): what a model can/cannot do, modify strikes or phases, change gameplay. When non-base cards have Auxiliary/Small/Medium/Large keywords they may only attach to a matching base card.
- **Critical [X]:** keyword only affects Strikes that scored 1+ Critical hits and weren't fully evaded.
- **Restricted [X/Y]:** card may only attach to particular base types or alliances.
- **Rule priority (conflicts):** non-activating player's cards first → activating player's cards second → core rules last.

---

## 4. Game round (turn-based — reference only)

Each round: **Arena Phase → Initiative Phase → Player Phase**.

**Arena Phase:** resolve recurring damage → check tokens & effects → resolve excess inertia → recover.

**Initiative Phase:** roll for initiative → initiative table.

**Player Phase:** Auxiliary Turn (if any) → Movement Phase → Combat Phase → Dash Phase.

Each model's turn: Movement Phase (Move, Rotation, Accelerate/Decelerate) → Combat Phase (Initial Strike, Main Turn) → Dash Phase.

**Action game note:** Sable-Wake drops rounds and initiative. Combat is continuous real-time. See `34-action-combat.md` for the adaptation.

---

## 5. Movement (inertia system — reference)

- **Inertia tokens:** gained by Accelerating, lost by Decelerating. Face-up = available to spend; face-down = spent. Discard face-up before face-down when spending.
- **Move:** flip inertia tokens face-down to move inches equal to tokens spent.
- **Power Thrusters:** spend energy for extra movement / rotate once more.
- **Energy Tokens / Strike Tokens:** tracked per model.
- **Climbing / Descending:** move up or down ledges.
- **Falling damage:** damage from falls.
- **Ramming:** collide with another model; damage based on relative speed and mass.

**Action game adaptation:** physics momentum + dash/jump energy costs replace inertia tokens. WASD move relative to camera; dash (Shift) is a short burst; jump (Space) handles ledges; ramming = physics collision damage.

---

## 6. Terrain and cover

| Terrain | Effect |
|---|---|
| **Hard** | Impedes movement; cover |
| **Rough** | Slows movement |
| **Soft** | Cover |
| **Dangerous** | Lava, acid, warp — deals damage or destroys on contact |

**Cover:** requires ¼ of the target's volume template to be obscured.
- **Hard cover:** attacker rerolls damage dice.
- **Soft cover:** attacker rerolls strike dice.
- **Back Strike:** striking a model in its rear arc (entire base within rear arc).

**Action game adaptation:** real-time line-of-sight + cover check (obscured hitbox %). No tape measures or volume templates.

---

## 7. Combat (strike sequence — reference)

**Strike Sequence:**
1. **Visibility** — can the attacker see the target?
2. **Range** — is the target within weapon range?
3. **Attacking and Defending** — attacker rolls strike dice, defender may evade.
4. **Strike Roll** — dice pool = relevant statistics (e.g. Aim + Targeting for ranged, Martial + Targeting for melee).
5. **Evade** — defender spends inertia to roll Dodge/Parry dice.
6. **Strike damage & Effects** — apply damage, mark impaired boxes, trigger keywords.
7. **Cleanup** — end of strike.

**Evade:** defender spends inertia tokens to roll Dodge or Parry dice to cancel successes.

**Other combat rules:**
- **Damage:** hit point boxes fill row by row. Hitting a solid-border box triggers Impairing Damage.
- **Impairing Damage:** roll on the card's Impair Table; a specific card (weapon, core, character) becomes Impaired — its dice drop to d8s, stats degrade.
- **Power Weapon / Bomb Attacks / Area of Effect Weapons:** special weapon types.
- **Back Strike / Snap Strike / Defensive Strike:** positional and reactive strikes.

**Action game adaptation:**
- Hit = crosshair on target + weapon spread (no dice pool).
- Damage range from weapon stat; crit range replaces critical hits.
- Evade → active dash (Shift) and block/parry (hold E).
- Impairing Damage → part condition bar (green/yellow/red/crippled); crippled part disabled until repaired.
- No positional strike types; facing and cover handled in real time.

---

## 8. Arena structure (reference)

- **Win condition:** reduce rival mech to 0 health.
- **Clock:** 3:00. Time out → higher health % wins. Tie = draw.
- **Entry:** 1 fuel cell (2 with overdrive), unwrecked mech, league rating ≥ minimum.
- **Wager:** stake scrap (50/100/200/500). Win: prize + 2× stake. Lose: no prize, wrecked mech, repair cost. Draw: no prize, no wreck, stake returns.
- **Overdrive:** optional 4 s boost (+40% fire rate, +25% speed, no heat) using extra fuel cell.

This matches `Arena.md` §1.1 exactly — already imported into Sable-Wake.

---

## 9. Heat (already in Sable-Wake)

- Heat builds per shot; 100% = weapon lock; unlocks at 40%; cools 20/s while locked; full lock lasts 3 s.
- Overdrive = no heat for 4 s.

Already in `Arena.md` §1.3–1.4.

---

## 10. What to import vs. adapt for Sable-Wake

| Import as-is | Adapt to action | Drop (turn-based only) |
|---|---|---|
| Mech card anatomy (frame + weapons + core + aegis + sensor) | Part condition → real-time degradation | d10 dice pools, dice-off, initiative table |
| Tier multipliers (C/U/R/E) on part stats | Heat per shot, overdrive | Inertia tokens, volume templates, tape measures |
| Arena round structure (3:00 clock, wager, overdrive) | Movement = physics momentum + energy | Rounds, phases, auxiliary separate activations |
| Terrain types (Hard/Rough/Soft/Dangerous) | Cover = real-time LOS + obscured % | Impair Table dice rolls |
| Back strike (rear arc) | Facing matters in real time | |

---

## Source of truth

- `Downloads/Mecha_Strike_Arena_1.1.pdf` — original rules (reference only)
- `planning/34-action-combat.md` — how these rules become real-time action in Sable-Wake
- `planning/Garage.md`, `planning/Arena.md`, `planning/Junkyard.md` — existing Sable-Wake systems this plugs into
- `planning/33-three-towns.md` — town layout (breachline / sable wake / ironhold)
